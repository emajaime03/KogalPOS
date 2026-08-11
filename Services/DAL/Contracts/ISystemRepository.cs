using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.DAL.Contracts
{
    public interface ISystemRepository
    {
        void Backup(string ruta);

        void Restore(string ruta);

        /// <summary>
        /// Indica si el motor de SQL Server corre en la misma máquina que la aplicación.
        /// Si no lo hace, la aplicación no puede dejarle archivos a mano y las rutas de
        /// backup/restore tienen que ser válidas para el servidor.
        /// </summary>
        bool MotorEsLocal();

        /// <summary>
        /// Indica si la cuenta con la que corre el servicio de SQL Server puede leer el archivo.
        /// Ojo: no alcanza con que lo vea el usuario de la aplicación, porque el BACKUP y el
        /// RESTORE los ejecuta el motor con su propia cuenta.
        /// </summary>
        bool MotorPuedeLeerArchivo(string ruta);

        /// <summary>
        /// Ídem <see cref="MotorPuedeLeerArchivo"/> pero para una carpeta de destino.
        /// </summary>
        bool MotorPuedeAccederCarpeta(string ruta);

        /// <summary>
        /// Cuenta de Windows con la que corre el servicio de SQL Server
        /// (por ejemplo "NT Service\MSSQLSERVER"). Devuelve null si no se pudo consultar.
        /// </summary>
        string ObtenerCuentaServicioMotor();
    }
}
