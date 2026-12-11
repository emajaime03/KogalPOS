using BLL.Services;
using DevExpress.XtraEditors;
using Domain;
using DevExpress.XtraEditors.Controls;
using Domain.BLL;
using Domain.DTOs;
using Domain.Enums;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using UI.Formularios.Base;
using UI.Helpers;

namespace UI.Formularios.Clientes
{
    public partial class frmClientesABM : frmBaseABM
    {
        public frmClientesABM(Services.Domain.GlobalCliente sesion, Guid id = default) : base(sesion, id)
        {
            InitializeComponent();
            CargarComboTipoDocumento();
            CargarComboListaPrecio();
            InicializarFormulario();

            ControlFactory.ConfigurarLayoutItem(this.lciDescripcion, false);
            ControlFactory.ConfigurarLayoutItem(this.lciNroDocumento, false);
            ControlFactory.ConfigurarLayoutItem(this.lciTipoDocumento, false);
            ControlFactory.ConfigurarLayoutItem(this.lciListaPrecio, false);
        }

        #region "METODOS PRIVADOS"

        private void CargarComboTipoDocumento()
        {
            cmbTipoDocumento.Properties.Items.Clear();
            foreach (E_TipoDocumento tipo in Enum.GetValues(typeof(E_TipoDocumento)))
            {
                cmbTipoDocumento.Properties.Items.Add(tipo);
            }
        }

        /// <summary>
        /// Todas las listas activas, estén vigentes o no: la vigencia cambia con el tiempo y el POS
        /// usa la predeterminada cuando la del cliente no está vigente. Vacío = usar la predeterminada.
        /// </summary>
        private void CargarComboListaPrecio()
        {
            var listas = ListasPreciosBLL.Current
                .ObtenerLista(new ReqListaPreciosObtener(this.Sesion))
                .ListaPrecios?
                .Where(l => l.Estado == E_Estados.Activo)
                .ToList() ?? new List<ListaPrecioDTO>();

            lkpListaPrecio.Properties.DataSource = listas;
            lkpListaPrecio.Properties.ValueMember = nameof(ListaPrecioDTO.IdListaPrecio);
            lkpListaPrecio.Properties.DisplayMember = nameof(ListaPrecioDTO.Descripcion);
            lkpListaPrecio.Properties.Columns.Clear();
            lkpListaPrecio.Properties.Columns.Add(new LookUpColumnInfo(nameof(ListaPrecioDTO.Descripcion), "Lista de Precios".Translate()));
            lkpListaPrecio.Properties.ShowHeader = false;
            lkpListaPrecio.Properties.ShowFooter = false;

            // Botón "quitar": vuelve a "usar la predeterminada".
            lkpListaPrecio.ButtonClick += (s, e) =>
            {
                if (e.Button.Kind == ButtonPredefines.Delete && EsModoEdicion)
                    lkpListaPrecio.EditValue = null;
            };
        }

        private Guid? ListaPrecioSeleccionada()
        {
            return lkpListaPrecio.EditValue is Guid g && g != Guid.Empty ? g : (Guid?)null;
        }

        #endregion

        #region "METODOS OVERRIDE"

        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            this.Text = EsNuevo ? "Nuevo Cliente".Translate() : "Detalle de Cliente".Translate();
            lciDescripcion.Text = "Descripción".Translate();
            lciNroDocumento.Text = "Nro Documento".Translate();
            lciTipoDocumento.Text = "Tipo Documento".Translate();
            lciListaPrecio.Text = "Lista de Precios".Translate();
            lkpListaPrecio.Properties.NullText = "Predeterminada".Translate();
        }

        protected override void CargarDatos()
        {
            if (EsNuevo)
            {
                TipoPantalla = E_TipoPantalla.Nuevo;
                cmbTipoDocumento.SelectedIndex = 0;
                lkpListaPrecio.EditValue = null;
            }
            else
            {
                var res = ClientesBLL.Current.Obtener(new ReqClienteObtener(this.Sesion) { Id = Id });

                if (res.Success && res.Cliente != null)
                {
                    txtDescripcion.Text = res.Cliente.Descripcion;
                    txtNroDocumento.Text = res.Cliente.NroDocumento;
                    cmbTipoDocumento.SelectedItem = res.Cliente.TipoDocumento;
                    lkpListaPrecio.EditValue = res.Cliente.IdListaPrecio;

                    TipoPantalla = res.Cliente.Estado == E_Estados.Activo
                        ? E_TipoPantalla.Visualizar
                        : E_TipoPantalla.VisualizarEliminado;
                }
            }
        }

        protected override bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                XtraMessageBox.Show(
                    "La Descripción es obligatoria.".Translate(),
                    "Validación".Translate(),
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                txtDescripcion.Focus();
                return false;
            }

            return true;
        }

        protected override bool GuardarDatos()
        {
            if (EsNuevo)
            {
                var req = new ReqClienteInsertar(this.Sesion)
                {
                    Cliente = new Cliente
                    {
                        Descripcion = txtDescripcion.Text.Trim(),
                        NroDocumento = txtNroDocumento.Text.Trim(),
                        TipoDocumento = (E_TipoDocumento)cmbTipoDocumento.SelectedItem,
                        IdListaPrecio = ListaPrecioSeleccionada()
                    }
                };

                var res = ClientesBLL.Current.Insertar(req);
                return InformarResultado(res);
            }
            else
            {
                var req = new ReqClienteModificar(this.Sesion)
                {
                    Cliente = new Cliente
                    {
                        IdCliente = Id,
                        Descripcion = txtDescripcion.Text.Trim(),
                        NroDocumento = txtNroDocumento.Text.Trim(),
                        TipoDocumento = (E_TipoDocumento)cmbTipoDocumento.SelectedItem,
                        IdListaPrecio = ListaPrecioSeleccionada()
                    }
                };

                var res = ClientesBLL.Current.Modificar(req);
                return InformarResultado(res);
            }
        }

        protected override bool EliminarRegistro()
        {
            var res = ClientesBLL.Current.Eliminar(new ReqClienteEliminar(this.Sesion) { Id = Id });
            return res.Success;
        }

        protected override bool RestaurarRegistro()
        {
            var res = ClientesBLL.Current.Restaurar(new ReqClienteRestaurar(this.Sesion) { Id = Id });
            return InformarResultado(res);
        }

        protected override void OnTipoPantallaCambiado(E_TipoPantalla tipoPantalla)
        {
            ControlFactory.AplicarModo(
                esEditable: EsModoEdicion,
                textEdits: new[] { this.txtDescripcion, this.txtNroDocumento, this.cmbTipoDocumento, this.lkpListaPrecio },
                itemsLayout: new[] { this.lciDescripcion, this.lciNroDocumento, this.lciTipoDocumento, this.lciListaPrecio }
            );
        }

        protected override E_FormsServicesValues? GetFormServiceValue()
        {
            return E_FormsServicesValues.Cliente;
        }

        #endregion
    }
}
