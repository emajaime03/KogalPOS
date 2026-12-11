using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;

namespace UI.Reportes
{
    /// <summary>
    /// Columna de un ReporteListado. El título llega ya traducido.
    /// </summary>
    public class ColumnaReporte
    {
        public string Campo { get; set; }
        public string Titulo { get; set; }

        /// <summary>
        /// Ancho relativo respecto de las demás columnas.
        /// </summary>
        public float Peso { get; set; } = 1f;

        /// <summary>
        /// Formato del valor, por ejemplo "{0:N2}" o "{0:dd/MM/yyyy}". Vacío = tal cual.
        /// </summary>
        public string Formato { get; set; }

        public bool AlinearDerecha { get; set; }

        /// <summary>
        /// En pantalla, muestra la suma de la columna al pie de la grilla.
        /// </summary>
        public bool Sumar { get; set; }
    }

    /// <summary>
    /// Reporte tabular genérico que usan todos los reportes del sistema (XtraReports armado en código):
    /// encabezado con título, emisión y filtros aplicados; títulos de columnas en cada página;
    /// una fila por dato; totales al pie; gráfico opcional (XtraCharts) y "Página X de Y".
    /// Los textos llegan traducidos desde la pantalla que lo genera.
    /// </summary>
    public class ReporteListado : XtraReport
    {
        #region "PROPIEDADES"
        private const string Fuente = "Segoe UI";
        private static readonly Color ColorEncabezado = Color.FromArgb(235, 238, 242);
        private static readonly Color ColorLinea = Color.FromArgb(210, 214, 220);

        private readonly float _ancho;
        private readonly ReportFooterBand _pie;
        private float _altoPie;
        #endregion

        #region "CONSTRUCTOR"
        public ReporteListado(string titulo, string filtros, string usuario, object datos,
            IList<ColumnaReporte> columnas, IList<KeyValuePair<string, string>> totales)
        {
            PaperKind = PaperKind.A4;
            Margins = new Margins(50, 50, 50, 50);
            Font = new Font(Fuente, 9f);
            DisplayName = titulo;
            _ancho = PageWidth - Margins.Left - Margins.Right;

            Bands.Add(CrearEncabezado(titulo, filtros, usuario));
            Bands.Add(CrearTitulosColumnas(columnas));
            Bands.Add(CrearDetalle(columnas));
            _pie = CrearPie(totales);
            Bands.Add(_pie);
            Bands.Add(CrearPiePagina());

            DataSource = datos;
        }
        #endregion

        #region "METODOS"
        /// <summary>
        /// Agrega al pie un gráfico de barras (una serie) con los datos indicados.
        /// horizontal = barras acostadas, con el primer dato arriba (para rankings).
        /// </summary>
        public void AgregarGrafico(string titulo, object datos, string campoArgumento, string campoValor, bool horizontal)
        {
            var grafico = new XRChart
            {
                LocationF = new PointF(0, _altoPie + 15),
                SizeF = new SizeF(_ancho, 330),
                DataSource = datos,
                BorderColor = Color.Transparent
            };
            grafico.Legend.Visibility = DefaultBoolean.False;
            grafico.Titles.Add(new ChartTitle { Text = titulo, Font = new Font(Fuente, 11f, FontStyle.Bold) });

            var serie = new Series(titulo, ViewType.Bar)
            {
                ArgumentScaleType = ScaleType.Qualitative,
                ArgumentDataMember = campoArgumento
            };
            serie.ValueDataMembers.AddRange(new[] { campoValor });
            grafico.Series.Add(serie);

            if (grafico.Diagram is XYDiagram diagrama)
            {
                diagrama.Rotated = horizontal;
                diagrama.AxisX.Reverse = horizontal;
                diagrama.AxisY.Label.TextPattern = "{V:N0}";
            }

            _pie.Controls.Add(grafico);
            _altoPie += 15 + grafico.HeightF;
        }

        private ReportHeaderBand CrearEncabezado(string titulo, string filtros, string usuario)
        {
            var banda = new ReportHeaderBand { HeightF = 80 };

            banda.Controls.Add(new XRLabel
            {
                Text = titulo,
                Font = new Font(Fuente, 14f, FontStyle.Bold),
                BoundsF = new RectangleF(0, 0, _ancho, 28)
            });
            banda.Controls.Add(new XRLabel
            {
                Text = $"{"Emitido".Translate()}: {DateTime.Now:dd/MM/yyyy HH:mm}    {"Usuario".Translate()}: {usuario}",
                ForeColor = Color.DimGray,
                BoundsF = new RectangleF(0, 30, _ancho, 18)
            });
            banda.Controls.Add(new XRLabel
            {
                Text = filtros,
                Multiline = true,
                CanGrow = true,
                BoundsF = new RectangleF(0, 50, _ancho, 18)
            });

            return banda;
        }

        private PageHeaderBand CrearTitulosColumnas(IList<ColumnaReporte> columnas)
        {
            var banda = new PageHeaderBand { HeightF = 24 };
            var tabla = CrearTabla(columnas, c =>
            {
                var celda = CrearCelda(c);
                celda.Text = c.Titulo;
                celda.Font = new Font(Fuente, 9f, FontStyle.Bold);
                celda.BackColor = ColorEncabezado;
                return celda;
            });
            banda.Controls.Add(tabla);
            return banda;
        }

        private DetailBand CrearDetalle(IList<ColumnaReporte> columnas)
        {
            var banda = new DetailBand { HeightF = 22 };
            var tabla = CrearTabla(columnas, c =>
            {
                var celda = CrearCelda(c);
                celda.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{c.Campo}]"));
                if (!string.IsNullOrEmpty(c.Formato))
                {
                    celda.TextFormatString = c.Formato;
                }
                return celda;
            });
            banda.Controls.Add(tabla);
            return banda;
        }

        private ReportFooterBand CrearPie(IList<KeyValuePair<string, string>> totales)
        {
            var banda = new ReportFooterBand();
            float y = 10;

            foreach (var total in totales ?? new List<KeyValuePair<string, string>>())
            {
                banda.Controls.Add(new XRLabel
                {
                    Text = total.Key,
                    Font = new Font(Fuente, 9f, FontStyle.Bold),
                    TextAlignment = TextAlignment.MiddleRight,
                    BoundsF = new RectangleF(_ancho / 2, y, _ancho / 4, 20)
                });
                banda.Controls.Add(new XRLabel
                {
                    Text = total.Value,
                    TextAlignment = TextAlignment.MiddleRight,
                    BoundsF = new RectangleF(_ancho * 3 / 4, y, _ancho / 4, 20)
                });
                y += 20;
            }

            _altoPie = y;
            banda.HeightF = y + 5;
            return banda;
        }

        private PageFooterBand CrearPiePagina()
        {
            var banda = new PageFooterBand { HeightF = 24 };
            banda.Controls.Add(new XRPageInfo
            {
                PageInfo = PageInfo.NumberOfTotal,
                TextFormatString = "Página {0} de {1}".Translate(),
                TextAlignment = TextAlignment.MiddleRight,
                ForeColor = Color.DimGray,
                BoundsF = new RectangleF(0, 4, _ancho, 20)
            });
            return banda;
        }

        private XRTable CrearTabla(IList<ColumnaReporte> columnas, Func<ColumnaReporte, XRTableCell> crearCelda)
        {
            var tabla = new XRTable { BoundsF = new RectangleF(0, 0, _ancho, 22) };
            var fila = new XRTableRow();

            tabla.BeginInit();
            fila.Cells.AddRange(columnas.Select(crearCelda).ToArray());
            tabla.Rows.Add(fila);
            tabla.EndInit();

            return tabla;
        }

        private static XRTableCell CrearCelda(ColumnaReporte columna)
        {
            return new XRTableCell
            {
                Weight = columna.Peso,
                Padding = new PaddingInfo(4, 4, 2, 2),
                Borders = BorderSide.Bottom,
                BorderColor = ColorLinea,
                TextAlignment = columna.AlinearDerecha ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft
            };
        }
        #endregion
    }
}
