using DAL.Factories;
using Domain.BLL;
using Domain.DTOs.Reportes;
using Services.Domain.BLL.Base;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    /// <summary>
    /// Reportes del bloque Reportes. Sólo lectura: arma los Req de cada reporte, valida el
    /// período y devuelve las filas ya calculadas. La UI sólo las muestra con XtraReports.
    /// Generar un reporte no se registra en la bitácora.
    /// </summary>
    public class ReportesBLL
    {
        #region "SINGLETON"
        private readonly static ReportesBLL _instance = new ReportesBLL();
        public static ReportesBLL Current
        {
            get
            {
                return _instance;
            }
        }
        private ReportesBLL() { }
        #endregion

        #region "VENTAS POR PERIODO"
        public ResReporteVentas Ventas(ReqReporteVentas req)
        {
            ResReporteVentas res = new ResReporteVentas { Filas = new List<FilaReporteVentas>() };

            if (!ValidarPeriodo(req.FechaDesde, req.FechaHasta, res))
            {
                return res;
            }

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    res.Filas = context.Repositories.ReportesRepository.Ventas(
                        req.FechaDesde.Date, req.FechaHasta.Date.AddDays(1),
                        req.IdCliente, req.IdArticulo, req.Estado);
                }
                res.Success = true;
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo generar el reporte.";
                ex.Handle(this);
            }

            return res;
        }
        #endregion

        #region "RANKING DE CLIENTES"
        public ResReporteRankingClientes RankingClientes(ReqReporteRankingClientes req)
        {
            ResReporteRankingClientes res = new ResReporteRankingClientes { Filas = new List<FilaRankingClientes>() };

            if (!ValidarPeriodo(req.FechaDesde, req.FechaHasta, res))
            {
                return res;
            }

            try
            {
                List<FilaRankingClientes> filas;
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    filas = context.Repositories.ReportesRepository.RankingClientes(
                        req.FechaDesde.Date, req.FechaHasta.Date.AddDays(1));
                }

                // El porcentaje es sobre lo comprado por todos los clientes, no sólo los que se muestran.
                decimal totalGeneral = filas.Sum(f => f.Total);
                for (int i = 0; i < filas.Count; i++)
                {
                    filas[i].Puesto = i + 1;
                    filas[i].TicketPromedio = Math.Round(filas[i].Total / filas[i].CantidadCompras, 2);
                    filas[i].Porcentaje = totalGeneral == 0 ? 0 : Math.Round(filas[i].Total * 100 / totalGeneral, 2);
                }

                res.Filas = req.Cantidad.HasValue ? filas.Take(req.Cantidad.Value).ToList() : filas;
                res.Success = true;
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo generar el reporte.";
                ex.Handle(this);
            }

            return res;
        }
        #endregion

        #region "COMPRAS POR PROVEEDOR"
        public ResReporteProveedores Proveedores(ReqReporteProveedores req)
        {
            ResReporteProveedores res = new ResReporteProveedores { Filas = new List<FilaReporteProveedores>() };

            if (!ValidarPeriodo(req.FechaDesde, req.FechaHasta, res))
            {
                return res;
            }

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    res.Filas = context.Repositories.ReportesRepository.Proveedores(
                        req.FechaDesde.Date, req.FechaHasta.Date.AddDays(1), req.IdProveedor);
                }
                res.Success = true;
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo generar el reporte.";
                ex.Handle(this);
            }

            return res;
        }
        #endregion

        #region "STOCK"
        public ResReporteStockActual StockActual(ReqReporteStockActual req)
        {
            ResReporteStockActual res = new ResReporteStockActual { Filas = new List<FilaStockActual>() };

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    res.Filas = context.Repositories.ReportesRepository.StockActual(req.IdCatalogo);
                }
                res.Success = true;
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo generar el reporte.";
                ex.Handle(this);
            }

            return res;
        }

        public ResReporteMovimientosStock MovimientosStock(ReqReporteMovimientosStock req)
        {
            ResReporteMovimientosStock res = new ResReporteMovimientosStock { Filas = new List<FilaMovimientoStock>() };

            if (!ValidarPeriodo(req.FechaDesde, req.FechaHasta, res))
            {
                return res;
            }

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    res.Filas = context.Repositories.ReportesRepository.MovimientosStock(
                        req.FechaDesde.Date, req.FechaHasta.Date.AddDays(1), req.IdArticulo, req.Tipo);
                }
                res.Success = true;
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo generar el reporte.";
                ex.Handle(this);
            }

            return res;
        }
        #endregion

        #region "VALIDACIONES"
        /// <summary>
        /// Días completos: "hasta" incluye todo ese día. Desde no puede ser posterior a hasta.
        /// </summary>
        private static bool ValidarPeriodo(DateTime desde, DateTime hasta, ResBase res)
        {
            if (desde.Date > hasta.Date)
            {
                res.Success = false;
                res.Message = "La fecha desde no puede ser posterior a la fecha hasta.";
                return false;
            }
            return true;
        }
        #endregion
    }
}
