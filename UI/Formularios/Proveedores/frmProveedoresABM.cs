using BLL.Services;
using DevExpress.XtraEditors;
using Domain;
using Domain.BLL;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using System;
using UI.Formularios.Base;
using UI.Helpers;

namespace UI.Formularios.Proveedores
{
    public partial class frmProveedoresABM : frmBaseABM
    {
        public frmProveedoresABM(Services.Domain.GlobalCliente sesion, Guid id = default) : base(sesion, id)
        {
            InitializeComponent();
            InicializarFormulario();

            // 1. Estilizamos los "Labels" nativos del LayoutControl (false porque no son tÃ­tulos de secciÃ³n)
            ControlFactory.ConfigurarLayoutItem(this.lciDescripcion, false);
            ControlFactory.ConfigurarLayoutItem(this.lciCuit, false);
            ControlFactory.ConfigurarLayoutItem(this.lciEmail, false);
            ControlFactory.ConfigurarLayoutItem(this.lciCelular, false);

        }

        #region "METODOS OVERRIDE"

        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            this.Text = EsNuevo ? "Nuevo Proveedor".Translate() : "Detalle de Proveedor".Translate();
            lciDescripcion.Text = "Descripción".Translate();
            lciCuit.Text = "CUIT".Translate();
            lciEmail.Text = "Email".Translate();
            lciCelular.Text = "Celular".Translate();
        }

        protected override void CargarDatos()
        {
            if (EsNuevo)
            {
                TipoPantalla = E_TipoPantalla.Nuevo;
            }
            else
            {
                var res = ProveedoresBLL.Current.Obtener(new ReqProveedorObtener(this.Sesion) { Id = Id });

                if (res.Success && res.Proveedor != null)
                {
                    txtDescripcion.Text = res.Proveedor.Descripcion;
                    txtCuit.EditValue = res.Proveedor.Cuit;
                    txtEmail.Text = res.Proveedor.Email;
                    txtCelular.Text = res.Proveedor.Celular;

                    TipoPantalla = res.Proveedor.Estado == E_Estados.Activo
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

            if (string.IsNullOrWhiteSpace(ObtenerCuit()))
            {
                XtraMessageBox.Show(
                    "El CUIT es obligatorio.".Translate(),
                    "Validación".Translate(),
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                txtCuit.Focus();
                return false;
            }

            return true;
        }

        protected override bool GuardarDatos()
        {
            if (EsNuevo)
            {
                var req = new ReqProveedorInsertar(this.Sesion)
                {
                    Proveedor = new Proveedor
                    {
                        Descripcion = txtDescripcion.Text.Trim(),
                        Cuit = ObtenerCuit(),
                        Email = txtEmail.Text.Trim(),
                        Celular = txtCelular.Text.Trim()
                    }
                };

                var res = ProveedoresBLL.Current.Insertar(req);
                return InformarResultado(res);
            }
            else
            {
                var req = new ReqProveedorModificar(this.Sesion)
                {
                    Proveedor = new Proveedor
                    {
                        IdProveedor = Id,
                        Descripcion = txtDescripcion.Text.Trim(),
                        Cuit = ObtenerCuit(),
                        Email = txtEmail.Text.Trim(),
                        Celular = txtCelular.Text.Trim()
                    }
                };

                var res = ProveedoresBLL.Current.Modificar(req);
                return InformarResultado(res);
            }
        }

        protected override bool EliminarRegistro()
        {
            var res = ProveedoresBLL.Current.Eliminar(new ReqProveedorEliminar(this.Sesion) { Id = Id });
            return res.Success;
        }

        protected override bool RestaurarRegistro()
        {
            var res = ProveedoresBLL.Current.Restaurar(new ReqProveedorRestaurar(this.Sesion) { Id = Id });
            return InformarResultado(res);
        }

        protected override void OnTipoPantallaCambiado(E_TipoPantalla tipoPantalla)
        {
            ControlFactory.AplicarModo(
                EsModoEdicion, 
                textEdits: new[] { this.txtDescripcion, this.txtCuit, this.txtEmail, this.txtCelular },
                itemsLayout: new[] { this.lciDescripcion, this.lciCuit, this.lciEmail, this.lciCelular }
            );
        }

        protected override E_FormsServicesValues? GetFormServiceValue()
        {
            return E_FormsServicesValues.Proveedor;
        }

        #endregion

        #region "HELPERS"

        /// <summary>
        /// La máscara guarda sólo los dígitos (sin guiones) en EditValue.
        /// </summary>
        private string ObtenerCuit()
        {
            return txtCuit.EditValue?.ToString().Trim() ?? string.Empty;
        }

        #endregion
    }
}
