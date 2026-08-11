using System;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;

namespace Services.DAL.Tools.Helpers
{
    /// <summary>
    /// SQL Server ejecuta BACKUP y RESTORE con la cuenta de su propio servicio
    /// (por ejemplo "NT Service\MSSQLSERVER"), no con la del usuario que está usando la
    /// aplicación. Esa cuenta no tiene permisos sobre el perfil del usuario —Documentos,
    /// Escritorio, OneDrive—, así que apuntar un backup o un restore directamente a esas
    /// carpetas falla con "Operating system error 5 (Acceso denegado)".
    ///
    /// Esta clase provee una carpeta en ProgramData a la que acceden los dos: la aplicación
    /// deja o retira ahí los archivos y el motor lee o escribe ahí. Así el usuario puede
    /// elegir la carpeta que quiera para sus backups.
    /// </summary>
    internal static class CarpetaIntermediaBackup
    {
        private const string SUBCARPETA = @"KogalPOS\BackupTemporal";

        /// <summary>
        /// Devuelve la carpeta intermedia, creándola y ajustando sus permisos si hace falta.
        /// </summary>
        /// <param name="cuentaServicioMotor">
        /// Cuenta de Windows del servicio de SQL Server. Puede ser null: en ese caso se confía
        /// en los permisos que ProgramData ya otorga.
        /// </param>
        public static string Preparar(string cuentaServicioMotor)
        {
            string ruta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                SUBCARPETA);

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
            }

            OtorgarPermisos(ruta, cuentaServicioMotor);
            LimpiarSobrantes(ruta);

            return ruta;
        }

        /// <summary>
        /// Borra un archivo intermedio. Es limpieza, no una operación crítica: si falla, se ignora
        /// y el archivo lo va a levantar la limpieza de la próxima ejecución.
        /// </summary>
        public static void Descartar(string rutaArchivo)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(rutaArchivo) && File.Exists(rutaArchivo))
                {
                    File.Delete(rutaArchivo);
                }
            }
            catch
            {
            }
        }

        private static void OtorgarPermisos(string ruta, string cuentaServicioMotor)
        {
            try
            {
                DirectorySecurity permisos = Directory.GetAccessControl(ruta);
                bool huboCambios = false;

                // El usuario de la aplicación necesita control total para poder BORRAR los .bak
                // que genera el motor: esos archivos quedan a nombre de la cuenta del servicio y
                // sin un permiso explícito no se pueden eliminar.
                huboCambios |= AgregarRegla(permisos, WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl);

                // La cuenta del servicio necesita escribir los backups y leer los que dejamos acá.
                huboCambios |= AgregarRegla(permisos, ResolverCuenta(cuentaServicioMotor), FileSystemRights.Modify);

                if (huboCambios)
                {
                    Directory.SetAccessControl(ruta, permisos);
                }
            }
            catch
            {
                // Si no se pueden ajustar los permisos seguimos igual: es probable que ya estén
                // bien de una ejecución anterior. Si realmente faltan, el error concreto va a
                // aparecer al hacer el backup o el restore, que es donde se entiende.
            }
        }

        private static bool AgregarRegla(DirectorySecurity permisos, IdentityReference identidad, FileSystemRights derechos)
        {
            if (identidad == null)
                return false;

            permisos.AddAccessRule(new FileSystemAccessRule(
                identidad,
                derechos,
                InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                PropagationFlags.None,
                AccessControlType.Allow));

            return true;
        }

        private static IdentityReference ResolverCuenta(string cuenta)
        {
            if (string.IsNullOrWhiteSpace(cuenta))
                return null;

            // sys.dm_server_services informa "LocalSystem", que no es un nombre que Windows
            // sepa resolver; el nombre real de esa cuenta es NT AUTHORITY\SYSTEM.
            if (cuenta.Equals("LocalSystem", StringComparison.OrdinalIgnoreCase))
            {
                cuenta = @"NT AUTHORITY\SYSTEM";
            }

            try
            {
                return new NTAccount(cuenta).Translate(typeof(SecurityIdentifier));
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Elimina archivos que hayan quedado de operaciones interrumpidas, para que la carpeta
        /// no crezca sin control.
        /// </summary>
        private static void LimpiarSobrantes(string ruta)
        {
            try
            {
                DateTime limite = DateTime.UtcNow.AddDays(-1);

                foreach (string archivo in Directory.GetFiles(ruta, "*.bak").Where(a => File.GetLastWriteTimeUtc(a) < limite))
                {
                    Descartar(archivo);
                }
            }
            catch
            {
            }
        }
    }
}
