using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraReports.UI;
using Services.Domain;
using Services.Domain.BLL.Base;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using UI.Formularios.Base;
using UI.Helpers;
using UI.Reportes;

namespace UI.Formularios.Reportes
{
    /// <summary>
    /// Base de las pantallas de reportes: filtros arriba, grilla con los datos (con totales al pie)
    /// y, si el reporte lo usa, un gráfico de barras abajo. Al abrir se carga con los filtros por
    /// defecto y cada cambio de filtro vuelve a consultar. "Imprimir" arma el mismo contenido con
    /// XtraReports (vista previa para imprimir o exportar a PDF/Excel).
    /// Cada hija crea sus filtros con Agregar*, llama a InicializarFormulario() al final del
    /// constructor y devuelve los datos en Consultar().
    /// </summary>
    public class frmReporteBase : frmBaseGrilla
    {
        #region "PROPIEDADES"
        private LayoutControl layoutFiltros;
        private SimpleButton btnImprimir;
        private ChartControl grafico;
        private bool barrasHorizontales;
        private readonly List<LayoutControlItem> filtros = new List<LayoutControlItem>();

        /// <summary>
        /// Último resultado mostrado: es lo que se imprime.
        /// </summary>
        private ResultadoReporte ultimo;

        /// <summary>
        /// Evita consultar mientras se arma la pantalla o se re-traducen los combos.
        /// </summary>
        private bool suspenderCarga = true;

        /// <summary>
        /// Opción de un combo de filtro: el valor viaja al Req y el texto se traduce si corresponde.
        /// </summary>
        protected class OpcionFiltro
        {
            public object Valor { get; set; }
            public string Clave { get; set; }
            public bool Traducir { get; set; }

            public override string ToString()
            {
                return Traducir ? Clave.Translate() : Clave;
            }
        }

        /// <summary>
        /// Lo que devuelve cada reporte: filas (ya con textos traducidos), columnas, totales para
        /// el impreso y, opcionalmente, los puntos del gráfico (propiedades Argumento y Valor).
        /// </summary>
        protected class ResultadoReporte
        {
            public ResBase Respuesta { get; set; }
            public IList Filas { get; set; }
            public List<ColumnaReporte> Columnas { get; set; }
            public List<KeyValuePair<string, string>> Totales { get; set; }
            public string TituloGrafico { get; set; }
            public IList PuntosGrafico { get; set; }
        }
        #endregion

        #region "CONSTRUCTOR"
        /// <summary>
        /// Sólo para el diseñador de Visual Studio.
        /// </summary>
        protected frmReporteBase() : base() { }

        protected frmReporteBase(GlobalCliente sesion) : base(sesion)
        {
            MostrarBotonNuevo = false;
            MostrarBotonDetalle = false;

            layoutFiltros = new LayoutControl { Name = "layoutFiltros", Dock = DockStyle.Top, Height = 64 };
            layoutFiltros.Root.GroupBordersVisible = false;
            layoutFiltros.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(4);
            Controls.Add(layoutFiltros);

            // Imprimir es una acción del listado (como Actualizar y Exportar), no de los filtros.
            btnImprimir = new SimpleButton { Name = "btnImprimir" };
            btnImprimir.ImageOptions.Image = DevExpress.Images.ImageResourceCache.Default.GetImage("images/print/print_32x32.png");
            btnImprimir.Click += (s, e) => Imprimir();
            AgregarBotonBarra(btnImprimir);
        }
        #endregion

        #region "FILTROS"
        protected DateEdit AgregarFecha(DateTime valor)
        {
            var dte = new DateEdit { EditValue = valor };
            dte.Properties.Appearance.Font = UI.Helpers.FontHelper.FuenteBase;
            dte.Properties.Appearance.Options.UseFont = true;
            dte.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            dte.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            dte.Properties.EditFormat.FormatType = FormatType.DateTime;
            dte.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            dte.Properties.Mask.EditMask = "dd/MM/yyyy";
            dte.Properties.Mask.UseMaskAsDisplayFormat = true;
            dte.Properties.ShowClear = false;
            AgregarFiltro(dte, 120);
            return dte;
        }

        /// <summary>
        /// Desde = 1 de enero del año en curso, Hasta = hoy.
        /// </summary>
        protected void AgregarPeriodo(out DateEdit desde, out DateEdit hasta)
        {
            DateTime hoy = DateTime.Today;
            desde = AgregarFecha(new DateTime(hoy.Year, 1, 1));
            hasta = AgregarFecha(hoy);
        }

        /// <summary>
        /// Combo con las opciones indicadas; queda elegida la primera.
        /// </summary>
        protected ComboBoxEdit AgregarCombo(IEnumerable<OpcionFiltro> opciones, int ancho = 200)
        {
            var combo = ControlFactory.CrearComboBox("cmbFiltro" + filtros.Count);
            combo.Properties.Items.AddRange(opciones.ToArray());
            combo.SelectedIndex = 0;
            AgregarFiltro(combo, ancho);
            return combo;
        }

        /// <summary>
        /// Opción "Todos" (valor null) seguida de los elementos, ordenados por texto.
        /// </summary>
        protected static List<OpcionFiltro> OpcionesConTodos<T>(IEnumerable<T> elementos, Func<T, Guid> id, Func<T, string> texto)
        {
            var opciones = new List<OpcionFiltro> { new OpcionFiltro { Valor = null, Clave = "Todos", Traducir = true } };
            if (elementos != null)
            {
                opciones.AddRange(elementos
                    .OrderBy(texto)
                    .Select(e => new OpcionFiltro { Valor = id(e), Clave = texto(e) }));
            }
            return opciones;
        }

        protected static object ValorSeleccionado(ComboBoxEdit combo)
        {
            return (combo.SelectedItem as OpcionFiltro)?.Valor;
        }

        private void AgregarFiltro(BaseEdit control, int ancho)
        {
            layoutFiltros.Controls.Add(control);
            LayoutControlItem item = filtros.Count == 0
                ? layoutFiltros.Root.AddItem(string.Empty, control)
                : layoutFiltros.Root.AddItem(string.Empty, control, filtros.Last(), InsertType.Right);
            item.TextLocation = Locations.Top;
            ControlFactory.ConfigurarLayoutItem(item);
            item.SizeConstraintsType = SizeConstraintsType.Custom;
            item.MinSize = new System.Drawing.Size(ancho, 0);
            item.MaxSize = new System.Drawing.Size(ancho, 0);

            control.EditValueChanged += (s, e) => { if (!suspenderCarga) CargarPantalla(); };
            filtros.Add(item);
        }

        /// <summary>
        /// Títulos de los filtros, en el orden en que se agregaron (claves en español).
        /// </summary>
        protected void TitulosFiltros(params string[] claves)
        {
            for (int i = 0; i < claves.Length && i < filtros.Count; i++)
            {
                filtros[i].Text = claves[i].Translate();
            }
        }

        /// <summary>
        /// Texto de los filtros aplicados para el encabezado del impreso: "Título: valor" de cada uno.
        /// </summary>
        private string TextoFiltros()
        {
            return string.Join("    ", filtros.Select(f => $"{f.Text}: {f.Control.Text}"));
        }
        #endregion

        #region "METODOS"
        /// <summary>
        /// Completa la fila de filtros y, si se pide, agrega el gráfico abajo.
        /// A partir de acá los cambios de filtro vuelven a consultar.
        /// </summary>
        protected void InicializarFormulario(bool conGrafico = false, bool graficoHorizontal = false)
        {
            // Espacio vacío al final para que los filtros conserven su ancho.
            if (filtros.Count > 0)
            {
                layoutFiltros.Root.AddItem(new EmptySpaceItem(), filtros.Last(), InsertType.Right);
            }

            if (conGrafico)
            {
                barrasHorizontales = graficoHorizontal;
                CrearGrafico(graficoHorizontal);
            }

            GridViewPrincipal.OptionsView.ShowFooter = true;
            suspenderCarga = false;
        }

        private void CrearGrafico(bool horizontal)
        {
            grafico = new ChartControl { Dock = DockStyle.Bottom, Height = 280 };
            grafico.Legend.Visibility = DefaultBoolean.False;
            grafico.Titles.Add(new ChartTitle());

            var serie = new Series("Valor", ViewType.Bar)
            {
                ArgumentScaleType = ScaleType.Qualitative,
                ArgumentDataMember = "Argumento"
            };
            serie.ValueDataMembers.AddRange(new[] { "Valor" });
            grafico.Series.Add(serie);

            if (grafico.Diagram is XYDiagram diagrama)
            {
                diagrama.Rotated = horizontal;
                diagrama.AxisX.Reverse = horizontal;
                diagrama.AxisY.Label.TextPattern = "{V:N0}";
            }

            Controls.Add(grafico);
        }

        /// <summary>
        /// Consulta con los filtros actuales. Implementar en cada reporte.
        /// </summary>
        protected virtual ResultadoReporte Consultar()
        {
            return null;
        }

        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            btnImprimir.Text = "Imprimir".Translate();
        }

        protected override void CargarPantalla()
        {
            var resultado = Consultar();
            if (resultado == null)
            {
                return;
            }

            if (!resultado.Respuesta.Success)
            {
                XtraMessageBox.Show(resultado.Respuesta.Message.Translate(), "Atención".Translate(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ultimo = resultado;
            ArmarColumnas(resultado.Columnas);
            EstablecerDataSource(resultado.Filas);

            if (grafico != null)
            {
                grafico.Titles[0].Text = resultado.TituloGrafico;
                grafico.DataSource = resultado.PuntosGrafico;
            }
        }

        /// <summary>
        /// Columnas de la grilla a partir de las del reporte (se rearman en cada carga para que
        /// tomen el idioma actual). Las marcadas con Sumar muestran el total al pie.
        /// </summary>
        private void ArmarColumnas(List<ColumnaReporte> columnas)
        {
            GridViewPrincipal.Columns.Clear();
            foreach (var c in columnas)
            {
                GridColumn columna = CrearColumna(c.Campo, c.Titulo);
                if (!string.IsNullOrEmpty(c.Formato))
                {
                    columna.DisplayFormat.FormatType = c.Formato.Contains("dd/") ? FormatType.DateTime : FormatType.Numeric;
                    columna.DisplayFormat.FormatString = c.Formato;
                }
                if (c.Sumar)
                {
                    columna.Summary.Add(SummaryItemType.Sum, c.Campo, c.Formato ?? "{0}");
                }
                AgregarColumnas(columna);
            }
        }

        /// <summary>
        /// Vista previa de XtraReports con lo que muestra la pantalla (imprimir, exportar a PDF/Excel).
        /// </summary>
        private void Imprimir()
        {
            if (ultimo == null || ultimo.Filas.Count == 0)
            {
                XtraMessageBox.Show("No hay datos para los filtros elegidos.".Translate(), "Atención".Translate(), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var reporte = new ReporteListado(Text, TextoFiltros(), Sesion?.UsuarioLogin?.UserName,
                ultimo.Filas, ultimo.Columnas, ultimo.Totales);
            if (ultimo.PuntosGrafico != null)
            {
                reporte.AgregarGrafico(ultimo.TituloGrafico, ultimo.PuntosGrafico, "Argumento", "Valor", barrasHorizontales);
            }

            using (var herramienta = new ReportPrintTool(reporte))
            {
                herramienta.ShowRibbonPreviewDialog();
            }
        }

        protected static string Moneda(decimal valor)
        {
            return valor.ToString("$ #,##0.00");
        }
        #endregion

        #region "EVENTOS"
        public override void Update<T>(T value, object data = null)
        {
            base.Update(value, data);

            if (E_FormsServicesValues.Idioma.Equals(value))
            {
                // Los combos guardan el texto ya mostrado: se reselecciona para que lo traduzcan.
                suspenderCarga = true;
                foreach (var combo in filtros.Select(f => f.Control).OfType<ComboBoxEdit>())
                {
                    int indice = combo.SelectedIndex;
                    combo.SelectedIndex = -1;
                    combo.SelectedIndex = indice;
                }
                suspenderCarga = false;

                // Las filas traen textos traducidos (estado, tipo, títulos): se vuelve a consultar.
                CargarPantalla();
            }
        }
        #endregion
    }
}
