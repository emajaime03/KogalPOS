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
    /// Reporte "Movimientos de Stock": altas y bajas de stock del período (movimientos activos),
    /// filtradas por artículo y tipo, con totales de altas, bajas y neto en el impreso.
    /// </summary>
    public class frmReporteMovimientosStock : frmReporteBase
    {
        #region "PROPIEDADES"
        private readonly DateEdit dteDesde;
        private readonly DateEdit dteHasta;
        private readonly ComboBoxEdit cmbArticulo;
        private readonly ComboBoxEdit cmbTipo;
        #endregion

        #region "CONSTRUCTOR"
        public frmReporteMovimientosStock(GlobalCliente sesion) : base(sesion)
        {
            AgregarPeriodo(out dteDesde, out dteHasta);

            var articulos = ArticulosBLL.Current.ObtenerLista(new ReqArticulosObtener(sesion)).Articulos;
            cmbArticulo = AgregarCombo(OpcionesConTodos(articulos, a => a.IdArticulo, a => $"{a.Codigo} - {a.Descripcion}"), 220);

            cmbTipo = AgregarCombo(new[]
            {
                new OpcionFiltro { Valor = null, Clave = "Todos", Traducir = true },
                new OpcionFiltro { Valor = E_TipoMovimientoStock.Alta, Clave = "Alta", Traducir = true },
                new OpcionFiltro { Valor = E_TipoMovimientoStock.Baja, Clave = "Baja", Traducir = true }
            }, 120);

            InicializarFormulario();
        }
        #endregion

        #region "METODOS"
        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            Text = "Movimientos de Stock".Translate();
            TitulosFiltros("Desde", "Hasta", "Artículo", "Tipo");
        }

        protected override ResultadoReporte Consultar()
        {
            var res = ReportesBLL.Current.MovimientosStock(new ReqReporteMovimientosStock(Sesion)
            {
                FechaDesde = dteDesde.DateTime,
                FechaHasta = dteHasta.DateTime,
                IdArticulo = ValorSeleccionado(cmbArticulo) as Guid?,
                Tipo = ValorSeleccionado(cmbTipo) as E_TipoMovimientoStock?
            });

            string alta = "Alta".Translate();
            string baja = "Baja".Translate();
            decimal altas = res.Filas.Where(f => f.Tipo == E_TipoMovimientoStock.Alta).Sum(f => f.Cantidad);
            decimal bajas = res.Filas.Where(f => f.Tipo == E_TipoMovimientoStock.Baja).Sum(f => f.Cantidad);

            return new ResultadoReporte
            {
                Respuesta = res,
                Filas = res.Filas.Select(f => new
                {
                    f.Fecha,
                    Tipo = f.Tipo == E_TipoMovimientoStock.Alta ? alta : baja,
                    f.Codigo,
                    f.Articulo,
                    f.Cantidad
                }).ToList(),
                Columnas = new List<ColumnaReporte>
                {
                    new ColumnaReporte { Campo = "Fecha", Titulo = "Fecha".Translate(), Peso = 1.2f, Formato = "{0:dd/MM/yyyy HH:mm}" },
                    new ColumnaReporte { Campo = "Tipo", Titulo = "Tipo".Translate(), Peso = 0.8f },
                    new ColumnaReporte { Campo = "Codigo", Titulo = "Código".Translate(), Peso = 0.8f },
                    new ColumnaReporte { Campo = "Articulo", Titulo = "Artículo".Translate(), Peso = 2.2f },
                    new ColumnaReporte { Campo = "Cantidad", Titulo = "Cantidad".Translate(), Peso = 1f, Formato = "{0:N2}", AlinearDerecha = true }
                },
                Totales = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Unidades dadas de alta".Translate(), altas.ToString("N2")),
                    new KeyValuePair<string, string>("Unidades dadas de baja".Translate(), bajas.ToString("N2")),
                    new KeyValuePair<string, string>("Neto".Translate(), (altas - bajas).ToString("N2"))
                }
            };
        }
        #endregion
    }
}
