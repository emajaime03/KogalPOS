using Services.Domain.BLL.Base;
using Services.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Services.Domain.BLL
{
    #region "BUSCAR"
    /// <summary>
    /// Filtros de la pantalla de bitácora. Un filtro en null (o texto vacío) no se aplica.
    /// Las fechas se toman como días completos.
    /// </summary>
    public class ReqBitacoraBuscar : ReqBase
    {
        public ReqBitacoraBuscar(GlobalCliente sesion) : base(sesion)
        {
        }

        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public string Usuario { get; set; }
        public E_ModulosBitacora? Modulo { get; set; }
        public TraceLevel? Nivel { get; set; }
        public string Texto { get; set; }
    }

    public class ResBitacoraBuscar : ResBase
    {
        public List<Bitacora> Registros { get; set; }

        public ResBitacoraBuscar()
        {
            Registros = new List<Bitacora>();
        }
    }
    #endregion
}
