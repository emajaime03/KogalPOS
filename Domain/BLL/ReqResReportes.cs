using Domain.DTOs.Reportes;
using Domain.Enums;
using Services.Domain;
using Services.Domain.BLL.Base;
using System;
using System.Collections.Generic;

namespace Domain.BLL
{
    #region "VENTAS POR PERIODO"
    public class ReqReporteVentas : ReqBase
    {
        public ReqReporteVentas(GlobalCliente sesion) : base(sesion) { }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public Guid? IdCliente { get; set; }
        public Guid? IdArticulo { get; set; }
        public E_EstadoVenta Estado { get; set; }
    }

    public class ResReporteVentas : ResBase
    {
        public List<FilaReporteVentas> Filas { get; set; }
    }
    #endregion

    #region "RANKING DE CLIENTES"
    public class ReqReporteRankingClientes : ReqBase
    {
        public ReqReporteRankingClientes(GlobalCliente sesion) : base(sesion) { }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }

        /// <summary>
        /// Cantidad de clientes a mostrar. Null = todos.
        /// </summary>
        public int? Cantidad { get; set; }
    }

    public class ResReporteRankingClientes : ResBase
    {
        public List<FilaRankingClientes> Filas { get; set; }
    }
    #endregion

    #region "COMPRAS POR PROVEEDOR"
    public class ReqReporteProveedores : ReqBase
    {
        public ReqReporteProveedores(GlobalCliente sesion) : base(sesion) { }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public Guid? IdProveedor { get; set; }
    }

    public class ResReporteProveedores : ResBase
    {
        public List<FilaReporteProveedores> Filas { get; set; }
    }
    #endregion

    #region "STOCK ACTUAL"
    public class ReqReporteStockActual : ReqBase
    {
        public ReqReporteStockActual(GlobalCliente sesion) : base(sesion) { }
        public Guid? IdCatalogo { get; set; }
    }

    public class ResReporteStockActual : ResBase
    {
        public List<FilaStockActual> Filas { get; set; }
    }
    #endregion

    #region "MOVIMIENTOS DE STOCK"
    public class ReqReporteMovimientosStock : ReqBase
    {
        public ReqReporteMovimientosStock(GlobalCliente sesion) : base(sesion) { }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public Guid? IdArticulo { get; set; }
        public E_TipoMovimientoStock? Tipo { get; set; }
    }

    public class ResReporteMovimientosStock : ResBase
    {
        public List<FilaMovimientoStock> Filas { get; set; }
    }
    #endregion
}
