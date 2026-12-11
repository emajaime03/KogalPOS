using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using Services.BLL.Services;
using Services.Domain;
using Services.Domain.BLL;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using UI.Formularios.Base;
using UI.Helpers;

namespace UI.Formularios.Administrador.Bitacora
{
    /// <summary>
    /// Consulta de la bitácora de actividad (tabla Bitacora de kogalpos_services).
    /// Sólo lectura: filtros arriba, grilla y exportación a Excel de la base.
    /// </summary>
    public partial class frmBitacora : frmBaseGrilla
    {
        #region "PROPIEDADES"
        private const int DiasPorDefecto = 7;

        private LayoutControl layoutFiltros;
        private DateEdit dteDesde;
        private DateEdit dteHasta;
        private ComboBoxEdit cmbUsuario;
        private ComboBoxEdit cmbModulo;
        private ComboBoxEdit cmbNivel;
        private TextEdit txtTexto;
        private SimpleButton btnBuscar;
        private LayoutControlItem lciDesde, lciHasta, lciUsuario, lciModulo, lciNivel, lciTexto;

        // Textos (claves de traducción) de los enums. La clave siempre es el texto en español.
        private static readonly Dictionary<E_ModulosBitacora, string> TextosModulo = new Dictionary<E_ModulosBitacora, string>
        {
            { E_ModulosBitacora.Seguridad, "Seguridad" },
            { E_ModulosBitacora.Usuarios, "Usuarios" },
            { E_ModulosBitacora.Familias, "Familias" },
            { E_ModulosBitacora.CopiasSeguridad, "Copias de Seguridad" },
            { E_ModulosBitacora.Proveedores, "Proveedores" },
            { E_ModulosBitacora.Compras, "Compras" },
            { E_ModulosBitacora.Recepciones, "Recepciones" },
            { E_ModulosBitacora.Articulos, "Artículos" },
            { E_ModulosBitacora.AjustesStock, "Ajustes de Stock" },
            { E_ModulosBitacora.Catalogos, "Catálogos" },
            { E_ModulosBitacora.Clientes, "Clientes" },
            { E_ModulosBitacora.ListasDePrecios, "Listas de Precios" },
            { E_ModulosBitacora.Ventas, "Ventas" }
        };

        private static readonly Dictionary<E_AccionesBitacora, string> TextosAccion = new Dictionary<E_AccionesBitacora, string>
        {
            { E_AccionesBitacora.Login, "Inicio de sesión" },
            { E_AccionesBitacora.LoginFallido, "Inicio de sesión fallido" },
            { E_AccionesBitacora.ErrorIntegridad, "Error de integridad" },
            { E_AccionesBitacora.CierreSesion, "Cierre de sesión" },
            { E_AccionesBitacora.Alta, "Creación" },
            { E_AccionesBitacora.Modificacion, "Modificación" },
            { E_AccionesBitacora.Baja, "Eliminación" },
            { E_AccionesBitacora.Restauracion, "Restauración" },
            { E_AccionesBitacora.Envio, "Envío" },
            { E_AccionesBitacora.Anulacion, "Anulación" },
            { E_AccionesBitacora.Backup, "Backup" },
            { E_AccionesBitacora.Restore, "Restore" }
        };

        private static readonly Dictionary<TraceLevel, string> TextosNivel = new Dictionary<TraceLevel, string>
        {
            { TraceLevel.Info, "Información" },
            { TraceLevel.Warning, "Advertencia" },
            { TraceLevel.Error, "Error" }
        };

        /// <summary>
        /// Opción de un combo de filtro: el valor viaja al Req y el texto se traduce.
        /// </summary>
        private class OpcionFiltro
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
        /// Fila de la grilla con los enums ya traducidos.
        /// </summary>
        private class FilaBitacora
        {
            public DateTime Fecha { get; set; }
            public string Usuario { get; set; }
            public string Modulo { get; set; }
            public string Accion { get; set; }
            public string Nivel { get; set; }
            public string Detalle { get; set; }
        }
        #endregion

        #region "CONSTRUCTOR"
        public frmBitacora(GlobalCliente sesion) : base(sesion)
        {
            InitializeComponent();

            MostrarBotonNuevo = false;
            MostrarBotonDetalle = false;

            CrearFiltros();
            CargarCombos();
        }
        #endregion

        #region "METODOS"
        private void CrearFiltros()
        {
            layoutFiltros = new LayoutControl { Name = "layoutFiltros", Dock = DockStyle.Top, Height = 64 };
            layoutFiltros.Root.GroupBordersVisible = false;
            layoutFiltros.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(4);

            DateTime hoy = DateTime.Today;
            dteDesde = CrearDateEdit("dteDesde", hoy.AddDays(-DiasPorDefecto));
            dteHasta = CrearDateEdit("dteHasta", hoy);
            cmbUsuario = ControlFactory.CrearComboBox("cmbUsuario");
            cmbModulo = ControlFactory.CrearComboBox("cmbModulo");
            cmbNivel = ControlFactory.CrearComboBox("cmbNivel");
            txtTexto = ControlFactory.CrearTextEdit("txtTexto", 100);
            txtTexto.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) CargarPantalla(); };

            btnBuscar = new SimpleButton { Name = "btnBuscar" };
            ButtonStyleHelper.AplicarEstiloPrimario(btnBuscar);
            btnBuscar.Click += (s, e) => CargarPantalla();

            lciDesde = AgregarFiltro(dteDesde, null, 120);
            lciHasta = AgregarFiltro(dteHasta, lciDesde, 120);
            lciUsuario = AgregarFiltro(cmbUsuario, lciHasta, 200);
            lciModulo = AgregarFiltro(cmbModulo, lciUsuario, 170);
            lciNivel = AgregarFiltro(cmbNivel, lciModulo, 130);
            lciTexto = AgregarFiltro(txtTexto, lciNivel, 0);
            var lciBuscar = AgregarFiltro(btnBuscar, lciTexto, 110);
            lciBuscar.TextVisible = false;

            this.Controls.Add(layoutFiltros);
        }

        private static DateEdit CrearDateEdit(string nombre, DateTime valor)
        {
            var dte = new DateEdit { Name = nombre, EditValue = valor };
            dte.Properties.Appearance.Font = UI.Helpers.FontHelper.FuenteBase;
            dte.Properties.Appearance.Options.UseFont = true;
            dte.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            dte.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            dte.Properties.EditFormat.FormatType = FormatType.DateTime;
            dte.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            dte.Properties.Mask.EditMask = "dd/MM/yyyy";
            dte.Properties.Mask.UseMaskAsDisplayFormat = true;
            dte.Properties.ShowClear = false;
            return dte;
        }

        private LayoutControlItem AgregarFiltro(Control control, LayoutControlItem anterior, int ancho)
        {
            layoutFiltros.Controls.Add(control);

            LayoutControlItem item = anterior == null
                ? layoutFiltros.Root.AddItem(string.Empty, control)
                : layoutFiltros.Root.AddItem(string.Empty, control, anterior, InsertType.Right);

            item.TextLocation = Locations.Top;
            ControlFactory.ConfigurarLayoutItem(item);

            if (ancho > 0)
            {
                item.SizeConstraintsType = SizeConstraintsType.Custom;
                item.MinSize = new System.Drawing.Size(ancho, 0);
                item.MaxSize = new System.Drawing.Size(ancho, 0);
            }

            return item;
        }

        private void CargarCombos()
        {
            var usuarios = new List<OpcionFiltro> { new OpcionFiltro { Valor = null, Clave = "Todos", Traducir = true } };
            var resUsuarios = UsuarioBLL.Current.ObtenerLista(new ReqUsuariosObtener(this.Sesion));
            if (resUsuarios.Usuarios != null)
            {
                usuarios.AddRange(resUsuarios.Usuarios
                    .OrderBy(u => u.UserName)
                    .Select(u => new OpcionFiltro { Valor = u.UserName, Clave = u.UserName }));
            }
            LlenarCombo(cmbUsuario, usuarios);

            var modulos = new List<OpcionFiltro> { new OpcionFiltro { Valor = null, Clave = "Todos", Traducir = true } };
            modulos.AddRange(TextosModulo.Select(m => new OpcionFiltro { Valor = m.Key, Clave = m.Value, Traducir = true }));
            LlenarCombo(cmbModulo, modulos);

            var niveles = new List<OpcionFiltro> { new OpcionFiltro { Valor = null, Clave = "Todos", Traducir = true } };
            niveles.AddRange(TextosNivel.Select(n => new OpcionFiltro { Valor = n.Key, Clave = n.Value, Traducir = true }));
            LlenarCombo(cmbNivel, niveles);
        }

        private static void LlenarCombo(ComboBoxEdit combo, List<OpcionFiltro> opciones)
        {
            combo.Properties.Items.Clear();
            combo.Properties.Items.AddRange(opciones);
            combo.SelectedIndex = 0;
        }

        private static void RefrescarSeleccion(ComboBoxEdit combo)
        {
            int indice = combo.SelectedIndex;
            combo.SelectedIndex = -1;
            combo.SelectedIndex = indice;
        }

        private static object ValorSeleccionado(ComboBoxEdit combo)
        {
            return (combo.SelectedItem as OpcionFiltro)?.Valor;
        }
        #endregion

        #region "OVERRIDES"
        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            this.Text = "Bitácora".Translate();

            lciDesde.Text = "Desde".Translate();
            lciHasta.Text = "Hasta".Translate();
            lciUsuario.Text = "Usuario".Translate();
            lciModulo.Text = "Módulo".Translate();
            lciNivel.Text = "Nivel".Translate();
            lciTexto.Text = "Texto".Translate();
            btnBuscar.Text = "Buscar".Translate();

            // Los combos muestran ToString(), que traduce, pero guardan el texto ya mostrado:
            // se vuelve a seleccionar el mismo ítem para que lo recalculen.
            RefrescarSeleccion(cmbUsuario);
            RefrescarSeleccion(cmbModulo);
            RefrescarSeleccion(cmbNivel);

            foreach (GridColumn columna in GridViewPrincipal.Columns)
            {
                columna.Caption = TituloColumna(columna.FieldName);
            }
        }

        protected override void ConfigurarColumnas()
        {
            var colFecha = CrearColumna(nameof(FilaBitacora.Fecha), TituloColumna(nameof(FilaBitacora.Fecha)), width: 130);
            colFecha.DisplayFormat.FormatType = FormatType.DateTime;
            colFecha.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm:ss";

            AgregarColumnas(
                colFecha,
                CrearColumna(nameof(FilaBitacora.Usuario), TituloColumna(nameof(FilaBitacora.Usuario)), width: 160),
                CrearColumna(nameof(FilaBitacora.Modulo), TituloColumna(nameof(FilaBitacora.Modulo)), width: 130),
                CrearColumna(nameof(FilaBitacora.Accion), TituloColumna(nameof(FilaBitacora.Accion)), width: 150),
                CrearColumna(nameof(FilaBitacora.Nivel), TituloColumna(nameof(FilaBitacora.Nivel)), width: 100),
                CrearColumna(nameof(FilaBitacora.Detalle), TituloColumna(nameof(FilaBitacora.Detalle)), width: 450)
            );
        }

        private static string TituloColumna(string fieldName)
        {
            switch (fieldName)
            {
                case nameof(FilaBitacora.Fecha): return "Fecha".Translate();
                case nameof(FilaBitacora.Usuario): return "Usuario".Translate();
                case nameof(FilaBitacora.Modulo): return "Módulo".Translate();
                case nameof(FilaBitacora.Accion): return "Acción".Translate();
                case nameof(FilaBitacora.Nivel): return "Nivel".Translate();
                case nameof(FilaBitacora.Detalle): return "Detalle".Translate();
                default: return fieldName;
            }
        }

        protected override void CargarPantalla()
        {
            var req = new ReqBitacoraBuscar(this.Sesion)
            {
                FechaDesde = dteDesde.DateTime,
                FechaHasta = dteHasta.DateTime,
                Usuario = ValorSeleccionado(cmbUsuario) as string,
                Modulo = ValorSeleccionado(cmbModulo) as E_ModulosBitacora?,
                Nivel = ValorSeleccionado(cmbNivel) as TraceLevel?,
                Texto = txtTexto.Text
            };

            var res = BitacoraBLL.Current.Buscar(req);
            if (!res.Success)
            {
                XtraMessageBox.Show(res.Message.Translate(), "Atención".Translate(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EstablecerDataSource(res.Registros.Select(b => new FilaBitacora
            {
                Fecha = b.Fecha,
                Usuario = b.Usuario,
                Modulo = Traducir(TextosModulo, b.Modulo),
                Accion = Traducir(TextosAccion, b.Accion),
                Nivel = Traducir(TextosNivel, b.Nivel),
                Detalle = b.Detalle
            }).ToList());
        }

        private static string Traducir<T>(Dictionary<T, string> textos, T valor)
        {
            return textos.TryGetValue(valor, out string clave) ? clave.Translate() : valor.ToString();
        }

        public override void Update<T>(T value, object data = null)
        {
            base.Update(value, data);

            // Módulo, acción y nivel se traducen al cargar: se recarga para verlos en el idioma nuevo.
            if (E_FormsServicesValues.Idioma.Equals(value))
            {
                CargarPantalla();
            }
        }
        #endregion
    }
}
