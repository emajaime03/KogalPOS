using Services.DAL.Contracts;
using Services.DAL.Factories;
using Services.DAL.Tools.Helpers;
using Services.Domain;
using Services.Domain.BLL;
using Services.Domain.Enums;
using Services.Facade;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace Services.BLL.Services
{
    public class BackupBLL
    {
        #region "Singleton"
        private readonly static BackupBLL _instance = new BackupBLL();

        public static BackupBLL Current
        {
            get
            {
                return _instance;
            }
        }

        private BackupBLL()
        {
        }
        #endregion

        #region "BACKUP"
        public ResBackupRealizar RealizarBackup(ReqBackupRealizar req, GlobalCliente sesion)
        {
            ResBackupRealizar res = new ResBackupRealizar();

            // Ahora evaluamos RutaArchivo como una CARPETA de destino, no un archivo final.
            if (string.IsNullOrWhiteSpace(req.RutaArchivo))
            {
                res.Success = false;
                res.Message = "La ruta de la carpeta destino es requerida.";
                return res;
            }

            // Detectar si el usuario pasó un archivo en lugar de una carpeta
            if (File.Exists(req.RutaArchivo))
            {
                res.Success = false;
                res.Message = $"La ruta especificada es un archivo, no una carpeta: '{req.RutaArchivo}'. Seleccioná la carpeta donde guardar los backups.";
                return res;
            }

            // Crear la carpeta destino si no existe
            if (!Directory.Exists(req.RutaArchivo))
            {
                Directory.CreateDirectory(req.RutaArchivo);
            }

            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                int backupsRealizados = 0;
                List<string> errores = new List<string>();

                // Crear subcarpeta para esta tanda: {carpetaElegida}\KogalPOS_Backup_{timestamp}\
                string subFolder = Path.Combine(req.RutaArchivo, $"KogalPOS_Backup_{timestamp}");
                Directory.CreateDirectory(subFolder);

                // Iterar sobre las cadenas de conexión del config
                foreach (ConnectionStringSettings connSetting in ConfigurationManager.ConnectionStrings)
                {
                    // Ignorar la conexión por defecto de .NET y cadenas vacías
                    if (connSetting.Name == "LocalSqlServer" || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                    {
                        continue;
                    }

                    string fileName = $"{connSetting.Name}_Backup_{timestamp}.bak";
                    string fullPath = Path.Combine(subFolder, fileName);

                    try
                    {
                        using (var context = ApplicationFactory.UnitOfWork.Create(connSetting.ConnectionString))
                        {
                            GenerarBackup(context.Repositories.SystemRepository, subFolder, fileName, fullPath);
                        }

                        backupsRealizados++;
                        BitacoraService.Registrar(sesion, E_ModulosBitacora.CopiasSeguridad, E_AccionesBitacora.Backup,
                            $"Backup de la base '{connSetting.Name}' realizado en: {fullPath}");
                    }
                    catch (Exception exDb)
                    {
                        string errorMsj = $"Falló {connSetting.Name}: {exDb.Message}";
                        errores.Add(errorMsj);
                        BitacoraService.Registrar(sesion, E_ModulosBitacora.CopiasSeguridad, E_AccionesBitacora.Backup,
                            $"Falló el backup de la base '{connSetting.Name}': {exDb.Message}", TraceLevel.Error);
                        exDb.Handle(this);
                    }
                }

                // Evaluar el resultado final
                if (errores.Count == 0 && backupsRealizados > 0)
                {
                    res.Success = true;
                    res.Message = $"Se realizaron {backupsRealizados} backups exitosamente.";
                }
                else if (backupsRealizados > 0 && errores.Count > 0)
                {
                    res.Success = false; // O true, dependiendo de si consideras un éxito parcial como válido
                    res.Message = $"Se realizaron {backupsRealizados} backups. Hubo errores: {string.Join(" | ", errores)}";
                }
                else
                {
                    res.Success = false;
                    res.Message = $"No se pudo realizar ningún backup. Errores: {string.Join(" | ", errores)}";
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "Error general al procesar los backups: " + ex.Message;
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// El BACKUP lo escribe el motor con la cuenta de su servicio. Si esa cuenta llega a la
        /// carpeta elegida por el usuario, se escribe derecho ahí. Si no —el caso habitual cuando
        /// la carpeta está dentro del perfil del usuario o en OneDrive— el motor deja el archivo
        /// en la carpeta intermedia y la aplicación lo mueve al destino final con sus permisos.
        /// </summary>
        private void GenerarBackup(ISystemRepository repositorio, string carpetaDestino, string nombreArchivo, string rutaFinal)
        {
            if (repositorio.MotorPuedeAccederCarpeta(carpetaDestino))
            {
                repositorio.Backup(rutaFinal);
                return;
            }

            VerificarMotorLocal(repositorio, $"SQL Server no puede escribir en '{carpetaDestino}'");

            string rutaIntermedia = Path.Combine(
                CarpetaIntermediaBackup.Preparar(repositorio.ObtenerCuentaServicioMotor()),
                nombreArchivo);

            try
            {
                repositorio.Backup(rutaIntermedia);
                File.Copy(rutaIntermedia, rutaFinal, true);
            }
            finally
            {
                CarpetaIntermediaBackup.Descartar(rutaIntermedia);
            }
        }
        #endregion

        #region "INSPECCIÓN"
        /// <summary>
        /// Lee una carpeta de backup y resuelve, sin tocar nada, qué bases de datos se
        /// restaurarían y de cuándo son. Sirve para poder confirmar con el usuario ANTES
        /// de pisarle los datos.
        /// </summary>
        public ResBackupInspeccionar InspeccionarCarpeta(ReqBackupInspeccionar req, GlobalCliente sesion)
        {
            ResBackupInspeccionar res = new ResBackupInspeccionar();

            if (string.IsNullOrWhiteSpace(req.RutaCarpeta) || !Directory.Exists(req.RutaCarpeta))
            {
                res.Success = false;
                res.Message = "La carpeta de backup no existe.";
                return res;
            }

            try
            {
                foreach (string archivo in Directory.GetFiles(req.RutaCarpeta, "*.bak"))
                {
                    string nombreArchivo = Path.GetFileNameWithoutExtension(archivo);
                    string nombreConexion = ExtraerNombreConexion(nombreArchivo);

                    ConnectionStringSettings connSetting = nombreConexion == null
                        ? null
                        : ConfigurationManager.ConnectionStrings[nombreConexion];

                    if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                    {
                        res.Ignorados.Add(Path.GetFileName(archivo));
                        continue;
                    }

                    res.Backups.Add(new BackupEncontrado
                    {
                        NombreConexion = nombreConexion,
                        NombreBase = ObtenerNombreBase(connSetting.ConnectionString) ?? nombreConexion,
                        RutaArchivo = archivo,
                        FechaBackup = ExtraerFecha(nombreArchivo) ?? File.GetLastWriteTime(archivo)
                    });
                }

                if (res.Backups.Count == 0)
                {
                    res.Success = false;
                    res.Message = $"La carpeta '{req.RutaCarpeta}' no contiene backups de las bases de datos configuradas. " +
                                   "Seleccioná una carpeta 'KogalPOS_Backup_...' generada por el sistema.";
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "Error al leer la carpeta de backup: " + ex.Message;
                ex.Handle(this);
            }

            return res;
        }
        #endregion

        #region "RESTORE"
        /// <summary>
        /// Restaura TODAS las bases de datos que haya en la carpeta, del mismo modo en que el
        /// backup las genera todas juntas. Restaurar una sola dejaría, por ejemplo, los usuarios
        /// y permisos de una fecha con los datos de negocio de otra.
        /// </summary>
        public ResBackupRestaurar RealizarRestore(ReqBackupRestaurar req, GlobalCliente sesion)
        {
            ResBackupRestaurar res = new ResBackupRestaurar();

            ResBackupInspeccionar inspeccion = InspeccionarCarpeta(
                new ReqBackupInspeccionar(sesion) { RutaCarpeta = req.RutaCarpeta }, sesion);

            if (!inspeccion.Success)
            {
                res.Success = false;
                res.Message = inspeccion.Message;
                return res;
            }

            string usuario = sesion?.UsuarioLogin?.UserName ?? "Sistema";

            foreach (BackupEncontrado backup in inspeccion.Backups)
            {
                try
                {
                    string connectionString = ConfigurationManager.ConnectionStrings[backup.NombreConexion].ConnectionString;

                    // Sin transacción: un RESTORE no puede ejecutarse dentro de una.
                    using (var context = ApplicationFactory.UnitOfWork.Create(connectionString, false))
                    {
                        AplicarRestore(context.Repositories.SystemRepository, backup.RutaArchivo);
                    }

                    res.BasesRestauradas.Add(backup.NombreBase);
                    BitacoraService.Registrar(usuario, E_ModulosBitacora.CopiasSeguridad, E_AccionesBitacora.Restore,
                        $"Restore de '{backup.NombreBase}' realizado desde: {backup.RutaArchivo}", TraceLevel.Warning);
                }
                catch (Exception ex)
                {
                    res.BasesConError.Add($"{backup.NombreBase}: {ex.Message}");
                    BitacoraService.Registrar(usuario, E_ModulosBitacora.CopiasSeguridad, E_AccionesBitacora.Restore,
                        $"Falló el restore de '{backup.NombreBase}' desde {backup.RutaArchivo}: {ex.Message}", TraceLevel.Error);
                    ex.Handle(this);
                }
            }

            ArmarResultadoRestore(res);

            return res;
        }

        private void ArmarResultadoRestore(ResBackupRestaurar res)
        {
            if (res.BasesConError.Count == 0)
            {
                res.Success = true;
                res.Message = $"Se restauraron {res.BasesRestauradas.Count} bases de datos: {string.Join(", ", res.BasesRestauradas)}.";
                return;
            }

            if (res.BasesRestauradas.Count == 0)
            {
                res.Success = false;
                res.Message = $"No se restauró ninguna base de datos. Errores: {string.Join(" | ", res.BasesConError)}";
                return;
            }

            // Estado mixto: es el peor escenario y no se puede disimular. Las bases quedaron
            // en fechas distintas y los datos entre ellas ya no se corresponden.
            res.Success = false;
            res.Message = $"ATENCIÓN: la restauración quedó incompleta. Se restauró: {string.Join(", ", res.BasesRestauradas)}. " +
                          $"NO se restauró: {string.Join(" | ", res.BasesConError)}. " +
                          "Las bases quedaron en fechas distintas: resolvé el error y volvé a restaurar la carpeta completa antes de seguir operando.";
        }

        /// <summary>
        /// Contracara de <see cref="GenerarBackup"/>: si el motor no puede leer el .bak donde está
        /// —perfil del usuario, OneDrive, un pendrive— la aplicación se lo copia a la carpeta
        /// intermedia, el motor restaura desde ahí y después se borra la copia.
        /// </summary>
        private void AplicarRestore(ISystemRepository repositorio, string rutaArchivo)
        {
            if (repositorio.MotorPuedeLeerArchivo(rutaArchivo))
            {
                repositorio.Restore(rutaArchivo);
                return;
            }

            VerificarMotorLocal(repositorio, $"SQL Server no puede leer el archivo '{rutaArchivo}'");

            string rutaIntermedia = Path.Combine(
                CarpetaIntermediaBackup.Preparar(repositorio.ObtenerCuentaServicioMotor()),
                Path.GetFileName(rutaArchivo));

            try
            {
                File.Copy(rutaArchivo, rutaIntermedia, true);
                repositorio.Restore(rutaIntermedia);
            }
            finally
            {
                CarpetaIntermediaBackup.Descartar(rutaIntermedia);
            }
        }
        #endregion

        #region "AUXILIARES"
        /// <summary>Separador que usa el nombre de archivo: {NombreConexion}_Backup_{timestamp}.bak</summary>
        private const string SEPARADOR_ARCHIVO = "_Backup_";

        private static string ExtraerNombreConexion(string nombreArchivo)
        {
            int corte = nombreArchivo.IndexOf(SEPARADOR_ARCHIVO, StringComparison.Ordinal);
            return corte > 0 ? nombreArchivo.Substring(0, corte) : null;
        }

        private static DateTime? ExtraerFecha(string nombreArchivo)
        {
            int corte = nombreArchivo.IndexOf(SEPARADOR_ARCHIVO, StringComparison.Ordinal);
            if (corte < 0)
                return null;

            string marca = nombreArchivo.Substring(corte + SEPARADOR_ARCHIVO.Length);
            DateTime fecha;

            return DateTime.TryParseExact(marca, "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha)
                ? fecha
                : (DateTime?)null;
        }

        private static string ObtenerNombreBase(string cadenaConexion)
        {
            try
            {
                return new SqlConnectionStringBuilder(cadenaConexion).InitialCatalog;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// La carpeta intermedia sólo sirve si el motor corre en esta misma máquina. Contra un
        /// servidor remoto no hay forma de acercarle el archivo, así que conviene decirlo claro
        /// en lugar de dejar que falle con el error crudo del motor.
        /// </summary>
        private void VerificarMotorLocal(ISystemRepository repositorio, string motivo)
        {
            if (repositorio.MotorEsLocal())
                return;

            throw new InvalidOperationException(
                $"{motivo} y el motor está en otra máquina, así que la aplicación no puede acercarle el archivo. " +
                "Usá una carpeta accesible para el servidor de base de datos.");
        }
        #endregion
    }
}
