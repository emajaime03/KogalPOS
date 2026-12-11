using BLL.Services;
using DevExpress.XtraEditors;
using Domain.BLL;
using Services.Domain;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using UI.Reportes;

namespace UI.Formularios.Reportes
{
    /// <summary>
    /// Reporte "Compras por Proveedor": cantidad de compras, costo total y tiempo promedio de
    /// entrega (fecha de la orden de compra → fecha de la recepción) por proveedor.
    /// </summary>
    public class frmReporteProveedores : frmReporteBase
    {
        #region "PROPIEDADES"
        private readonly DateEdit dteDesde;
        private readonly DateEdit dteHasta;
        private readonly ComboBoxEdit cmbProveedor;
        #endregion

        #region "CONSTRUCTOR"
        public frmReporteProveedores(GlobalCliente sesion) : base(sesion)
        {
            AgregarPeriodo(out dteDesde, out dteHasta);

            var proveedores = ProveedoresBLL.Current.ObtenerLista(new ReqProveedoresObtener(sesion)).Proveedores;
            cmbProveedor = AgregarCombo(OpcionesConTodos(proveedores, p => p.IdProveedor, p => p.Descripcion), 220);

            InicializarFormulario();
        }
        #endregion

        #region "METODOS"
        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            Text = "Compras por Proveedor".Translate();
            TitulosFiltros("Desde", "Hasta", "Proveedor");
        }

        protected override ResultadoReporte Consultar()
        {
            var res = ReportesBLL.Current.Proveedores(new ReqReporteProveedores(Sesion)
            {
                FechaDesde = dteDesde.DateTime,
                FechaHasta = dteHasta.DateTime,
                IdProveedor = ValorSeleccionado(cmbProveedor) as Guid?
            });

            // Promedio general ponderado por la cantidad de compras recibidas de cada proveedor.
            int recibidas = res.Filas.Sum(f => f.CantidadRecibidas);
            string promedioGeneral = recibidas == 0
                ? "-"
                : (res.Filas.Sum(f => (f.PromedioEntregaDias ?? 0) * f.CantidadRecibidas) / recibidas).ToString("N1");

            return new ResultadoReporte
            {
                Respuesta = res,
                Filas = res.Filas.Select(f => new
                {
                    f.Proveedor,
                    Cuit = f.Cuit.Length == 11 ? $"{f.Cuit.Substring(0, 2)}-{f.Cuit.Substring(2, 8)}-{f.Cuit.Substring(10)}" : f.Cuit,
                    f.CantidadCompras,
                    f.CantidadRecibidas,
                    f.CostoTotal,
                    f.PromedioEntregaDias
                }).ToList(),
                Columnas = new List<ColumnaReporte>
                {
                    new ColumnaReporte { Campo = "Proveedor", Titulo = "Proveedor".Translate(), Peso = 2.2f },
                    new ColumnaReporte { Campo = "Cuit", Titulo = "CUIT".Translate(), Peso = 1.2f },
                    new ColumnaReporte { Campo = "CantidadCompras", Titulo = "Compras".Translate(), Peso = 0.8f, AlinearDerecha = true, Sumar = true },
                    new ColumnaReporte { Campo = "CantidadRecibidas", Titulo = "Recibidas".Translate(), Peso = 0.8f, AlinearDerecha = true, Sumar = true },
                    new ColumnaReporte { Campo = "CostoTotal", Titulo = "Costo total".Translate(), Peso = 1.2f, Formato = "{0:$ #,##0.00}", AlinearDerecha = true, Sumar = true },
                    new ColumnaReporte { Campo = "PromedioEntregaDias", Titulo = "Entrega promedio (días)".Translate(), Peso = 1.3f, Formato = "{0:N1}", AlinearDerecha = true }
                },
                Totales = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Proveedores".Translate(), res.Filas.Count.ToString()),
                    new KeyValuePair<string, string>("Compras".Translate(), res.Filas.Sum(f => f.CantidadCompras).ToString()),
                    new KeyValuePair<string, string>("Recibidas".Translate(), recibidas.ToString()),
                    new KeyValuePair<string, string>("Costo total".Translate(), Moneda(res.Filas.Sum(f => f.CostoTotal))),
                    new KeyValuePair<string, string>("Entrega promedio (días)".Translate(), promedioGeneral)
                }
            };
        }
        #endregion
    }
}
