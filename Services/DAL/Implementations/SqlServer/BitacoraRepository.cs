using Services.DAL.Contracts;
using Services.DAL.Contracts.UnitOfWork;
using Services.DAL.Implementations.SqlServer.Mappers;
using Services.Domain;
using Services.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;

namespace Services.DAL.Implementations.SqlServer
{
    /// <summary>
    /// Bitácora de actividad en la tabla Bitacora de kogalpos_services.
    /// Los errores técnicos y las excepciones no pasan por acá: van al log .txt
    /// (PlainText.LoggerRepository).
    /// </summary>
    public sealed class BitacoraRepository : Repository, IBitacoraRepository
    {
        public BitacoraRepository(SqlConnection context, SqlTransaction _transaction, IUnitOfWorkRepository unitOfWorkRepository)
            : base(context, _transaction, unitOfWorkRepository)
        {
        }

        public void Add(Bitacora obj)
        {
            // La fecha la pone el servidor (DEFAULT SYSDATETIME()), igual para todas las terminales.
            string query = "INSERT INTO Bitacora (Usuario, Modulo, Accion, Nivel, Detalle) " +
                           "VALUES (@Usuario, @Modulo, @Accion, @Nivel, @Detalle)";

            base.ExecuteNonQuery(query, CommandType.Text,
                new SqlParameter("@Usuario", SqlDbType.VarChar, 100) { Value = Recortar(obj.Usuario, 100) },
                new SqlParameter("@Modulo", SqlDbType.Int) { Value = (int)obj.Modulo },
                new SqlParameter("@Accion", SqlDbType.Int) { Value = (int)obj.Accion },
                new SqlParameter("@Nivel", SqlDbType.Int) { Value = (int)obj.Nivel },
                new SqlParameter("@Detalle", SqlDbType.NVarChar, 1000) { Value = Recortar(obj.Detalle, 1000) });
        }

        public List<Bitacora> Buscar(DateTime fechaDesde, DateTime fechaHasta, string usuario,
            E_ModulosBitacora? modulo, TraceLevel? nivel, string texto)
        {
            var registros = new List<Bitacora>();
            var parametros = new List<SqlParameter>
            {
                new SqlParameter("@FechaDesde", SqlDbType.DateTime2) { Value = fechaDesde },
                new SqlParameter("@FechaHasta", SqlDbType.DateTime2) { Value = fechaHasta }
            };

            var query = new StringBuilder(
                "SELECT IdBitacora, Fecha, Usuario, Modulo, Accion, Nivel, Detalle FROM Bitacora " +
                "WHERE Fecha >= @FechaDesde AND Fecha < @FechaHasta");

            if (!string.IsNullOrWhiteSpace(usuario))
            {
                query.Append(" AND Usuario = @Usuario");
                parametros.Add(new SqlParameter("@Usuario", SqlDbType.VarChar, 100) { Value = usuario });
            }

            if (modulo.HasValue)
            {
                query.Append(" AND Modulo = @Modulo");
                parametros.Add(new SqlParameter("@Modulo", SqlDbType.Int) { Value = (int)modulo.Value });
            }

            if (nivel.HasValue)
            {
                query.Append(" AND Nivel = @Nivel");
                parametros.Add(new SqlParameter("@Nivel", SqlDbType.Int) { Value = (int)nivel.Value });
            }

            if (!string.IsNullOrWhiteSpace(texto))
            {
                // El texto se busca literal: se escapan los comodines de LIKE.
                query.Append(" AND Detalle LIKE @Texto ESCAPE '\\'");
                parametros.Add(new SqlParameter("@Texto", SqlDbType.NVarChar, 1002) { Value = "%" + EscaparLike(texto.Trim()) + "%" });
            }

            query.Append(" ORDER BY Fecha DESC, IdBitacora DESC");

            using (var reader = base.ExecuteReader(query.ToString(), CommandType.Text, parametros.ToArray()))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);

                    registros.Add(BitacoraMapper.Current.Fill(data));
                }
            }

            return registros;
        }

        private static string Recortar(string valor, int largo)
        {
            if (string.IsNullOrEmpty(valor)) return string.Empty;
            return valor.Length <= largo ? valor : valor.Substring(0, largo);
        }

        private static string EscaparLike(string valor)
        {
            return valor.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
        }
    }
}
