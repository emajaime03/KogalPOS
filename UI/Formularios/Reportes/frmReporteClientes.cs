using BLL.Services;
using DevExpress.XtraEditors;
using Domain.BLL;
using Services.Domain;
using Services.Facade.Extensions;
using System.Collections.Generic;
using System.Linq;
using UI.Reportes;

namespace UI.Formularios.Reportes
{
    /// <summary>
    /// Reporte "Ranking de Clientes": los clientes que más compraron en el período (ventas
    /// cobradas, sin Consumidor Final), con gráfico de barras.
    /// </summary>
    public class frmReporteClientes : frmReporteBase
    {
        #region "PROPIEDADES"
        private readonly DateEdit dteDesde;
        private readonly DateEdit dteHasta;
        private readonly ComboBoxEdit cmbCantidad;
        #endregion

        #region "CONSTRUCTOR"
        public frmReporteClientes(GlobalCliente sesion) : base(sesion)
        {
            AgregarPeriodo(out dteDesde, out dteHasta);
            cmbCantidad = AgregarCombo(new[]
            {
                new OpcionFiltro { Valor = 10, Clave = "10" },
                new OpcionFiltro { Valor = 20, Clave = "20" },
                new OpcionFiltro { Valor = 50, Clave = "50" },
                new OpcionFiltro { Valor = null, Clave = "Todos", Traducir = true }
            }, 100);

            InicializarFormulario(conGrafico: true, graficoHorizontal: true);
        }
        #endregion

        #region "METODOS"
        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            Text = "Ranking de Clientes".Translate();
            TitulosFiltros("Desde", "Hasta", "Mostrar");
        }

        protected override ResultadoReporte Consultar()
        {
            var res = ReportesBLL.Current.RankingClientes(new ReqReporteRankingClientes(Sesion)
            {
                FechaDesde = dteDesde.DateTime,
                FechaHasta = dteHasta.DateTime,
                Cantidad = ValorSeleccionado(cmbCantidad) as int?
            });

            return new ResultadoReporte
            {
                Respuesta = res,
                Filas = res.Filas,
                Columnas = new List<ColumnaReporte>
                {
                    new ColumnaReporte { Campo = "Puesto", Titulo = "Puesto".Translate(), Peso = 0.6f },
                    new ColumnaReporte { Campo = "Cliente", Titulo = "Cliente".Translate(), Peso = 2.2f },
                    new ColumnaReporte { Campo = "Documento", Titulo = "Documento".Translate(), Peso = 1.4f },
                    new ColumnaReporte { Campo = "CantidadCompras", Titulo = "Compras".Translate(), Peso = 0.8f, AlinearDerecha = true, Sumar = true },
                    new ColumnaReporte { Campo = "Total", Titulo = "Total".Translate(), Peso = 1.2f, Formato = "{0:$ #,##0.00}", AlinearDerecha = true, Sumar = true },
                    new ColumnaReporte { Campo = "TicketPromedio", Titulo = "Ticket promedio".Translate(), Peso = 1.2f, Formato = "{0:$ #,##0.00}", AlinearDerecha = true },
                    new ColumnaReporte { Campo = "Porcentaje", Titulo = "% del total".Translate(), Peso = 0.9f, Formato = "{0:N2} %", AlinearDerecha = true }
                },
                Totales = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Clientes".Translate(), res.Filas.Count.ToString()),
                    new KeyValuePair<string, string>("Compras".Translate(), res.Filas.Sum(f => f.CantidadCompras).ToString()),
                    new KeyValuePair<string, string>("Total".Translate(), Moneda(res.Filas.Sum(f => f.Total)))
                },
                TituloGrafico = "Total por cliente".Translate(),
                // "Puesto. Cliente" para que dos clientes con el mismo nombre no se junten en una barra.
                PuntosGrafico = res.Filas.Select(f => new { Argumento = $"{f.Puesto}. {f.Cliente}", Valor = f.Total }).ToList()
            };
        }
        #endregion
    }
}
