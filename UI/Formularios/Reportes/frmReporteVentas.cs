using BLL.Services;
using DevExpress.XtraEditors;
using Domain.BLL;
using Domain.Enums;
using Services.Domain;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using UI.Reportes;

namespace UI.Formularios.Reportes
{
    /// <summary>
    /// Reporte "Ventas por Período": ventas de un rango de fechas, filtradas por cliente, artículo
    /// (ventas que lo incluyen; los importes son los de la venta completa) y estado.
    /// Gráfico de total por día.
    /// </summary>
    public class frmReporteVentas : frmReporteBase
    {
        #region "PROPIEDADES"
        private readonly DateEdit dteDesde;
        private readonly DateEdit dteHasta;
        private readonly ComboBoxEdit cmbCliente;
        private readonly ComboBoxEdit cmbArticulo;
        private readonly ComboBoxEdit cmbEstado;
        #endregion

        #region "CONSTRUCTOR"
        public frmReporteVentas(GlobalCliente sesion) : base(sesion)
        {
            AgregarPeriodo(out dteDesde, out dteHasta);

            var clientes = ClientesBLL.Current.ObtenerLista(new ReqClientesObtener(sesion)).Clientes;
            cmbCliente = AgregarCombo(OpcionesConTodos(clientes, c => c.IdCliente, c => c.Descripcion), 220);

            var articulos = ArticulosBLL.Current.ObtenerLista(new ReqArticulosObtener(sesion)).Articulos;
            cmbArticulo = AgregarCombo(OpcionesConTodos(articulos, a => a.IdArticulo, a => $"{a.Codigo} - {a.Descripcion}"), 220);

            cmbEstado = AgregarCombo(new[]
            {
                new OpcionFiltro { Valor = E_EstadoVenta.Cobrada, Clave = "Cobrada", Traducir = true },
                new OpcionFiltro { Valor = E_EstadoVenta.Anulada, Clave = "Anulada", Traducir = true }
            }, 130);

            InicializarFormulario(conGrafico: true);
        }
        #endregion

        #region "METODOS"
        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            Text = "Ventas por Período".Translate();
            TitulosFiltros("Desde", "Hasta", "Cliente", "Artículo", "Estado");
        }

        protected override ResultadoReporte Consultar()
        {
            var res = ReportesBLL.Current.Ventas(new ReqReporteVentas(Sesion)
            {
                FechaDesde = dteDesde.DateTime,
                FechaHasta = dteHasta.DateTime,
                IdCliente = ValorSeleccionado(cmbCliente) as Guid?,
                IdArticulo = ValorSeleccionado(cmbArticulo) as Guid?,
                Estado = (E_EstadoVenta)ValorSeleccionado(cmbEstado)
            });

            string consumidorFinal = "Consumidor Final".Translate();
            string estado = cmbEstado.Text;

            return new ResultadoReporte
            {
                Respuesta = res,
                Filas = res.Filas.Select(f => new
                {
                    f.NroVenta,
                    f.Fecha,
                    Cliente = string.IsNullOrEmpty(f.Cliente) ? consumidorFinal : f.Cliente,
                    Estado = estado,
                    f.Subtotal,
                    f.Descuento,
                    f.Total
                }).ToList(),
                Columnas = new List<ColumnaReporte>
                {
                    new ColumnaReporte { Campo = "NroVenta", Titulo = "Nº Venta".Translate(), Peso = 0.7f },
                    new ColumnaReporte { Campo = "Fecha", Titulo = "Fecha".Translate(), Peso = 1.2f, Formato = "{0:dd/MM/yyyy HH:mm}" },
                    new ColumnaReporte { Campo = "Cliente", Titulo = "Cliente".Translate(), Peso = 2f },
                    new ColumnaReporte { Campo = "Estado", Titulo = "Estado".Translate(), Peso = 0.8f },
                    new ColumnaReporte { Campo = "Subtotal", Titulo = "Subtotal".Translate(), Peso = 1f, Formato = "{0:$ #,##0.00}", AlinearDerecha = true, Sumar = true },
                    new ColumnaReporte { Campo = "Descuento", Titulo = "Descuento".Translate(), Peso = 1f, Formato = "{0:$ #,##0.00}", AlinearDerecha = true, Sumar = true },
                    new ColumnaReporte { Campo = "Total", Titulo = "Total".Translate(), Peso = 1f, Formato = "{0:$ #,##0.00}", AlinearDerecha = true, Sumar = true }
                },
                Totales = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Cantidad de ventas".Translate(), res.Filas.Count.ToString()),
                    new KeyValuePair<string, string>("Subtotal".Translate(), Moneda(res.Filas.Sum(f => f.Subtotal))),
                    new KeyValuePair<string, string>("Descuento".Translate(), Moneda(res.Filas.Sum(f => f.Descuento))),
                    new KeyValuePair<string, string>("Total".Translate(), Moneda(res.Filas.Sum(f => f.Total)))
                },
                TituloGrafico = "Ventas por día".Translate(),
                PuntosGrafico = res.Filas
                    .GroupBy(f => f.Fecha.Date)
                    .OrderBy(g => g.Key)
                    .Select(g => new { Argumento = g.Key.ToString("dd/MM/yy"), Valor = g.Sum(f => f.Total) })
                    .ToList()
            };
        }
        #endregion
    }
}
