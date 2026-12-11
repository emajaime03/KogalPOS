using Services.Domain.Enums;
using System;
using System.Diagnostics;

namespace Services.Domain
{
    /// <summary>
    /// Entrada de la bitácora de actividad (tabla Bitacora de kogalpos_services).
    /// Sólo se inserta: no se modifica ni se da de baja, por eso no tiene Estado.
    /// </summary>
    public class Bitacora
    {
        public long IdBitacora { get; set; }

        public DateTime Fecha { get; set; }

        public string Usuario { get; set; }

        public E_ModulosBitacora Modulo { get; set; }

        public E_AccionesBitacora Accion { get; set; }

        public TraceLevel Nivel { get; set; }

        public string Detalle { get; set; }

        public Bitacora()
        {
            Usuario = string.Empty;
            Nivel = TraceLevel.Info;
            Detalle = string.Empty;
        }
    }
}
