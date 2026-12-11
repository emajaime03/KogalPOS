using BLL.Services;
using DevExpress.XtraEditors;
using Domain.BLL;
using Services.Domain;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using UI.Reportes;

namespace UI.Formularios.Reportes
{
    /// <summary>
    /// Reporte "Stock Actual": stock de los artículos activos, con sus catálogos y filtro por catálogo.
    /// </summary>
    public class frmReporteStock : frmReporteBase
    {
        #region "PROPIEDADES"
        private readonly ComboBoxEdit cmbCatalogo;
        #endregion

        #region "CONSTRUCTOR"
        public frmReporteStock(GlobalCliente sesion) : base(sesion)
        {
            var catalogos = CatalogosBLL.Current.ObtenerLista(new ReqCatalogosObtener(sesion)).Catalogos?
                .Where(c => c.Estado == E_Estados.Activo);
            cmbCatalogo = AgregarCombo(OpcionesConTodos(catalogos, c => c.IdCatalogo, c => c.Descripcion), 220);

            InicializarFormulario();
        }
        #endregion

        #region "METODOS"
        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            Text = "Stock Actual".Translate();
            TitulosFiltros("Catálogo");
        }

        protected override ResultadoReporte Consultar()
        {
            var res = ReportesBLL.Current.StockActual(new ReqReporteStockActual(Sesion)
            {
                IdCatalogo = ValorSeleccionado(cmbCatalogo) as Guid?
            });

            return new ResultadoReporte
            {
                Respuesta = res,
                Filas = res.Filas,
                Columnas = new List<ColumnaReporte>
                {
                    new ColumnaReporte { Campo = "Codigo", Titulo = "Código".Translate(), Peso = 0.8f },
                    new ColumnaReporte { Campo = "Descripcion", Titulo = "Descripción".Translate(), Peso = 2.2f },
                    new ColumnaReporte { Campo = "Catalogos", Titulo = "Catálogos".Translate(), Peso = 2f },
                    new ColumnaReporte { Campo = "StockActual", Titulo = "Stock Actual".Translate(), Peso = 1f, Formato = "{0:N2}", AlinearDerecha = true, Sumar = true }
                },
                Totales = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Artículos".Translate(), res.Filas.Count.ToString()),
                    new KeyValuePair<string, string>("Unidades en stock".Translate(), res.Filas.Sum(f => f.StockActual).ToString("N2"))
                }
            };
        }
        #endregion
    }
}
