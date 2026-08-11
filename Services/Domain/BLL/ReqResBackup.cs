using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Domain.BLL.Base;

namespace Services.Domain.BLL
{
    // === BACKUP ===
    public class ReqBackupRealizar : ReqBase
    {
        public ReqBackupRealizar(GlobalCliente sesion) : base(sesion)
        {
        }

        public string RutaArchivo { get; set; }
    }

    public class ResBackupRealizar : ResBase
    {
    }

    // === INSPECCIÓN DE UNA CARPETA DE BACKUP ===

    /// <summary>
    /// Un archivo .bak de una tanda de backup, ya resuelto contra la configuración:
    /// se sabe a qué base de datos corresponde y de cuándo es.
    /// </summary>
    public class BackupEncontrado
    {
        /// <summary>Nombre de la entrada en ConnectionStrings, tomado del nombre del archivo.</summary>
        public string NombreConexion { get; set; }

        /// <summary>Nombre real de la base de datos de destino. Es lo que se le muestra al usuario.</summary>
        public string NombreBase { get; set; }

        public string RutaArchivo { get; set; }

        public DateTime FechaBackup { get; set; }
    }

    public class ReqBackupInspeccionar : ReqBase
    {
        public ReqBackupInspeccionar(GlobalCliente sesion) : base(sesion)
        {
        }

        /// <summary>Carpeta de una tanda de backup (KogalPOS_Backup_{timestamp}).</summary>
        public string RutaCarpeta { get; set; }
    }

    public class ResBackupInspeccionar : ResBase
    {
        public ResBackupInspeccionar()
        {
            Backups = new List<BackupEncontrado>();
            Ignorados = new List<string>();
        }

        /// <summary>Backups de la carpeta que corresponden a una base de datos configurada.</summary>
        public List<BackupEncontrado> Backups { get; private set; }

        /// <summary>Archivos .bak que se van a saltear porque no corresponden a ninguna base configurada.</summary>
        public List<string> Ignorados { get; private set; }
    }

    // === RESTORE ===
    public class ReqBackupRestaurar : ReqBase
    {
        public ReqBackupRestaurar(GlobalCliente sesion) : base(sesion)
        {
        }

        /// <summary>
        /// Carpeta de la tanda de backup a restaurar. Se restauran todas las bases que haya
        /// adentro, igual que el backup las genera todas juntas: si se restaura una sola, las
        /// bases quedan en fechas distintas y los datos dejan de ser coherentes entre sí.
        /// </summary>
        public string RutaCarpeta { get; set; }
    }

    public class ResBackupRestaurar : ResBase
    {
        public ResBackupRestaurar()
        {
            BasesRestauradas = new List<string>();
            BasesConError = new List<string>();
        }

        public List<string> BasesRestauradas { get; private set; }

        public List<string> BasesConError { get; private set; }
    }
}
