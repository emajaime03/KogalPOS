using Services.DAL.Contracts;
using Services.DAL.Contracts.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.DAL.Implementations.SqlServer
{
    public class SystemRepository : Repository, ISystemRepository
    {
        /// <summary>Un backup o restore puede tardar bastante más que los 30 segundos por defecto.</summary>
        private const int TIMEOUT_OPERACION = 600;

        /// <summary>Las sentencias de control (ALTER DATABASE, sondeos) tienen que ser rápidas o fallar.</summary>
        private const int TIMEOUT_CONTROL = 60;

        public SystemRepository(SqlConnection context, SqlTransaction _transaction, IUnitOfWorkRepository unitOfWorkRepository)
            : base(context, _transaction, unitOfWorkRepository)
        {
        }

        #region "BACKUP / RESTORE"
        public void Backup(string ruta)
        {
            string nombreBase = _context.Database;
            string sentencia = $"BACKUP DATABASE [{Escapar(nombreBase)}] TO DISK = @ruta " +
                               "WITH FORMAT, INIT, MEDIANAME = N'KogalPOS_Backup', NAME = @nombre";

            using (SqlCommand cmd = new SqlCommand(sentencia, _context, _transaction))
            {
                cmd.CommandTimeout = TIMEOUT_OPERACION;
                cmd.Parameters.AddWithValue("@ruta", ruta);
                cmd.Parameters.AddWithValue("@nombre", $"Backup completo de {nombreBase}");
                cmd.ExecuteNonQuery();
            }
        }

        public void Restore(string ruta)
        {
            string nombreBase = _context.Database;

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(_context.ConnectionString);

            // El RESTORE necesita acceso exclusivo a la base, y la conexión del UnitOfWork
            // apunta justamente a ella. Si la dejamos abierta el motor no puede obtener ese
            // acceso exclusivo. La cerramos y vaciamos el pool para que ADO.NET tampoco la
            // reutilice por atrás. El Dispose del UnitOfWork tolera la conexión ya cerrada.
            SqlConnection.ClearPool(_context);
            _context.Close();

            // Toda la operación se ejecuta desde master: no se puede restaurar una base
            // estando conectado a ella.
            builder.InitialCatalog = "master";

            using (SqlConnection conexionMaster = new SqlConnection(builder.ConnectionString))
            {
                conexionMaster.Open();

                // Desconecta al resto de las sesiones para poder pisar la base.
                EjecutarControl(conexionMaster, $"ALTER DATABASE [{Escapar(nombreBase)}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE");

                try
                {
                    RestaurarDesdeArchivo(conexionMaster, nombreBase, ruta);
                }
                finally
                {
                    // Pase lo que pase hay que devolver la base a modo multiusuario. Si el
                    // RESTORE falla y este paso no se ejecuta, la base queda trabada en
                    // SINGLE_USER y la aplicación no se puede volver a conectar.
                    try
                    {
                        EjecutarControl(conexionMaster, $"ALTER DATABASE [{Escapar(nombreBase)}] SET MULTI_USER");
                    }
                    catch
                    {
                        // No enmascarar el error original del RESTORE, que es el que le sirve al usuario.
                    }
                }
            }
        }

        private void RestaurarDesdeArchivo(SqlConnection conexionMaster, string nombreBase, string ruta)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(new SqlParameter("@ruta", ruta));

            string clausulaMove = ConstruirClausulaMove(conexionMaster, nombreBase, ruta, parametros);

            string sentencia = $"RESTORE DATABASE [{Escapar(nombreBase)}] FROM DISK = @ruta WITH REPLACE{clausulaMove}";

            using (SqlCommand cmd = new SqlCommand(sentencia, conexionMaster))
            {
                cmd.CommandTimeout = TIMEOUT_OPERACION;
                cmd.Parameters.AddRange(parametros.ToArray());
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Arma las cláusulas MOVE para que los archivos .mdf/.ldf se restauren en la ubicación
        /// que hoy usa la base local, y no en la que tenía la máquina donde se hizo el backup.
        /// Sin esto, un backup traído de otra PC falla porque apunta a rutas que acá no existen.
        /// Si no se puede armar el mapeo con seguridad devuelve vacío y el RESTORE usa las rutas
        /// originales del backup.
        /// </summary>
        private string ConstruirClausulaMove(SqlConnection conexionMaster, string nombreBase, string ruta, List<SqlParameter> parametros)
        {
            try
            {
                List<KeyValuePair<string, string>> archivosDelBackup = LeerArchivosDelBackup(conexionMaster, ruta);
                List<KeyValuePair<string, string>> archivosActuales = LeerArchivosActuales(conexionMaster, nombreBase);

                if (archivosDelBackup.Count == 0 || archivosActuales.Count == 0)
                    return string.Empty;

                StringBuilder clausula = new StringBuilder();
                int indice = 0;

                foreach (string tipo in new[] { "D", "L" })
                {
                    List<string> logicosDelBackup = archivosDelBackup.Where(a => a.Value == tipo).Select(a => a.Key).ToList();
                    List<string> fisicosActuales = archivosActuales.Where(a => a.Value == tipo).Select(a => a.Key).ToList();

                    // Si la cantidad no coincide no hay un mapeo evidente: mejor no inventar.
                    if (logicosDelBackup.Count != fisicosActuales.Count)
                        return string.Empty;

                    for (int i = 0; i < logicosDelBackup.Count; i++)
                    {
                        string paramLogico = "@logico" + indice;
                        string paramFisico = "@fisico" + indice;

                        clausula.Append($", MOVE {paramLogico} TO {paramFisico}");
                        parametros.Add(new SqlParameter(paramLogico, logicosDelBackup[i]));
                        parametros.Add(new SqlParameter(paramFisico, fisicosActuales[i]));

                        indice++;
                    }
                }

                return clausula.ToString();
            }
            catch
            {
                // Si no se pudo leer el contenido del backup dejamos que el RESTORE lo intente
                // con las rutas originales; el motor va a dar el error concreto si no sirven.
                return string.Empty;
            }
        }

        /// <summary>Nombres lógicos y tipo ('D' datos / 'L' log) de los archivos contenidos en el .bak.</summary>
        private List<KeyValuePair<string, string>> LeerArchivosDelBackup(SqlConnection conexionMaster, string ruta)
        {
            List<KeyValuePair<string, string>> archivos = new List<KeyValuePair<string, string>>();

            using (SqlCommand cmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @ruta", conexionMaster))
            {
                cmd.CommandTimeout = TIMEOUT_CONTROL;
                cmd.Parameters.AddWithValue("@ruta", ruta);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    int posLogico = reader.GetOrdinal("LogicalName");
                    int posTipo = reader.GetOrdinal("Type");

                    while (reader.Read())
                    {
                        archivos.Add(new KeyValuePair<string, string>(
                            reader.GetString(posLogico),
                            reader[posTipo].ToString().Trim().ToUpperInvariant()));
                    }
                }
            }

            return archivos;
        }

        /// <summary>Rutas físicas y tipo ('D' / 'L') que usa hoy la base de destino.</summary>
        private List<KeyValuePair<string, string>> LeerArchivosActuales(SqlConnection conexionMaster, string nombreBase)
        {
            List<KeyValuePair<string, string>> archivos = new List<KeyValuePair<string, string>>();

            string consulta = @"SELECT physical_name, type_desc
                                FROM sys.master_files
                                WHERE database_id = DB_ID(@base)
                                ORDER BY file_id";

            using (SqlCommand cmd = new SqlCommand(consulta, conexionMaster))
            {
                cmd.CommandTimeout = TIMEOUT_CONTROL;
                cmd.Parameters.AddWithValue("@base", nombreBase);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string tipo = reader.GetString(1).Equals("LOG", StringComparison.OrdinalIgnoreCase) ? "L" : "D";
                        archivos.Add(new KeyValuePair<string, string>(reader.GetString(0), tipo));
                    }
                }
            }

            return archivos;
        }
        #endregion

        #region "SONDEOS DEL MOTOR"
        public bool MotorEsLocal()
        {
            try
            {
                string maquinaDelMotor = EjecutarEscalar("SELECT CONVERT(nvarchar(128), SERVERPROPERTY('MachineName'))") as string;

                return !string.IsNullOrWhiteSpace(maquinaDelMotor)
                    && string.Equals(maquinaDelMotor, Environment.MachineName, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public bool MotorPuedeLeerArchivo(string ruta)
        {
            return Sondear(ruta, "Existe");
        }

        public bool MotorPuedeAccederCarpeta(string ruta)
        {
            return Sondear(ruta, "EsDirectorio");
        }

        /// <summary>
        /// xp_fileexist devuelve 0 tanto si la ruta no existe como si el motor no tiene permiso
        /// sobre ella, que para nuestro caso es lo mismo: no puede usarla.
        /// </summary>
        private bool Sondear(string ruta, string columna)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return false;

            try
            {
                string consulta = $@"DECLARE @resultado TABLE (Existe INT, EsDirectorio INT, PadreExiste INT);
                                     INSERT INTO @resultado EXEC master.dbo.xp_fileexist @ruta;
                                     SELECT TOP 1 {columna} FROM @resultado;";

                object valor = EjecutarEscalar(consulta, new SqlParameter("@ruta", ruta));

                return valor != null && valor != DBNull.Value && Convert.ToInt32(valor) == 1;
            }
            catch
            {
                // Si no podemos sondear (por permisos del login) asumimos que no tiene acceso.
                // El llamador va a usar la carpeta intermedia, que funciona en cualquier caso.
                return false;
            }
        }

        public string ObtenerCuentaServicioMotor()
        {
            try
            {
                return EjecutarEscalar(@"SELECT TOP 1 service_account
                                         FROM sys.dm_server_services
                                         WHERE servicename LIKE 'SQL Server (%'") as string;
            }
            catch
            {
                return null;
            }
        }
        #endregion

        #region "AUXILIARES"
        private object EjecutarEscalar(string consulta, params SqlParameter[] parametros)
        {
            using (SqlCommand cmd = new SqlCommand(consulta, _context, _transaction))
            {
                cmd.CommandTimeout = TIMEOUT_CONTROL;
                cmd.Parameters.AddRange(parametros);
                return cmd.ExecuteScalar();
            }
        }

        private void EjecutarControl(SqlConnection conexion, string sentencia)
        {
            using (SqlCommand cmd = new SqlCommand(sentencia, conexion))
            {
                cmd.CommandTimeout = TIMEOUT_CONTROL;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// El nombre de la base no puede ir como parámetro (es un identificador, no un valor),
        /// así que se interpola entre corchetes duplicando los cierres para que no se pueda romper.
        /// </summary>
        private static string Escapar(string identificador)
        {
            return identificador == null ? string.Empty : identificador.Replace("]", "]]");
        }
        #endregion
    }
}
