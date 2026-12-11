using Domain.DTOs.Reportes;
using Domain.Enums;
using System;
using System.Collections.Generic;

namespace DAL.Contracts
{
    /// <summary>
    /// Consultas de los reportes. Sólo lectura: no es un IGenericRepository porque las filas
    /// no son tablas, sino resultados ya agrupados para mostrar.
    /// Las fechas "hasta" son exclusivas (la BLL pasa el día siguiente al elegido).
    /// </summary>
    public interface IReportesRepository
    {
        List<FilaReporteVentas> Ventas(DateTime desde, DateTime hasta, Guid? idCliente, Guid? idArticulo, E_EstadoVenta estado);

        /// <summary>
        /// Todos los clientes con ventas cobradas en el período, de mayor a menor total.
        /// Puesto, ticket promedio y porcentaje los completa la BLL.
        /// </summary>
        List<FilaRankingClientes> RankingClientes(DateTime desde, DateTime hasta);

        /// <summary>
        /// Compras no anuladas por proveedor, filtradas por la fecha de la orden de compra.
        /// </summary>
        List<FilaReporteProveedores> Proveedores(DateTime desde, DateTime hasta, Guid? idProveedor);

        /// <summary>
        /// Artículos activos con su stock, opcionalmente sólo los de un catálogo.
        /// </summary>
        List<FilaStockActual> StockActual(Guid? idCatalogo);

        /// <summary>
        /// Ítems de los movimientos de stock activos del período (los eliminados no cuentan).
        /// </summary>
        List<FilaMovimientoStock> MovimientosStock(DateTime desde, DateTime hasta, Guid? idArticulo, E_TipoMovimientoStock? tipo);
    }
}
