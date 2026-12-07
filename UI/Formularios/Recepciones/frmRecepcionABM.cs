using BLL.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using Domain.BLL;
using Domain.DTOs;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using UI.Formularios.Base;
using UI.Helpers;

namespace UI.Formularios.Recepciones
{
    /// <summary>
    /// Registra la recepción de una compra enviada. La cantidad viene precargada con lo pedido
    /// pero se puede bajar: el stock sube solamente por lo que realmente llegó.
    /// Una recepción no se modifica; se anula (revirtiendo el stock) y se registra otra.
    /// </summary>
    public partial class frmRecepcionABM : frmBaseABM
    {
        #region "PROPIEDADES"
        private RecepcionDTO RecepcionActual { get; set; }
        private BindingList<RecepcionItemDTO> ItemsBinding { get; set; }
        private List<CompraDTO> ComprasDisponibles { get; set; }
        #endregion

        #region "CONSTRUCTOR"
        public frmRecepcionABM(Services.Domain.GlobalCliente sesion, Guid id = default) : base(sesion, id)
        {
            InitializeComponent();

            CargarComprasDisponibles();
            ConfigurarGrillaItems();

            lkpCompra.EditValueChanged += LkpCompra_EditValueChanged;

            InicializarFormulario();

            ControlFactory.ConfigurarLayoutItem(this.lciCompra, false);
            ControlFactory.ConfigurarLayoutItem(this.lciFecha, false);
            ControlFactory.ConfigurarLayoutItem(this.lciProveedor, false);
            ControlFactory.ConfigurarLayoutItem(this.lciEstado, false);
            ControlFactory.ConfigurarLayoutItem(this.lciObservaciones, false);
            ControlFactory.ConfigurarLayoutItem(this.lciGridItems, false);
        }
        #endregion

        #region "METODOS PRIVADOS"

        private void CargarComprasDisponibles()
        {
            var res = RecepcionesBLL.Current.ObtenerComprasARecibir(new ReqComprasARecibirObtener(this.Sesion));
            ComprasDisponibles = res.Compras ?? new List<CompraDTO>();

            // Texto legible en el combo: "Nº 7 - Distribuidora Sur"
            var origen = ComprasDisponibles
                .Select(c => new
                {
                    c.IdCompra,
                    Detalle = "Nº " + c.NroCompra + " - " + c.DescripcionProveedor
                })
                .ToList();

            lkpCompra.Properties.DataSource = origen;
            lkpCompra.Properties.ValueMember = "IdCompra";
            lkpCompra.Properties.DisplayMember = "Detalle";
            lkpCompra.Properties.Columns.Clear();
            lkpCompra.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Detalle", "Compra".Translate(), 300));
        }

        private void ConfigurarGrillaItems()
        {
            gridViewItems.Columns.Clear();

            var colCodigo = new GridColumn
            {
                FieldName = nameof(RecepcionItemDTO.Codigo),
                Caption = "Código".Translate(),
                Visible = true,
                Width = 100
            };
            colCodigo.OptionsColumn.AllowEdit = false;
            gridViewItems.Columns.Add(colCodigo);

            var colDescripcion = new GridColumn
            {
                FieldName = nameof(RecepcionItemDTO.Descripcion),
                Caption = "Artículo".Translate(),
                Visible = true,
                Width = 320
            };
            colDescripcion.OptionsColumn.AllowEdit = false;
            gridViewItems.Columns.Add(colDescripcion);

            var colPedida = new GridColumn
            {
                FieldName = nameof(RecepcionItemDTO.CantidadPedida),
                Caption = "Pedido".Translate(),
                Visible = true,
                Width = 110
            };
            colPedida.OptionsColumn.AllowEdit = false;
            colPedida.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colPedida.DisplayFormat.FormatString = "N2";
            gridViewItems.Columns.Add(colPedida);

            var colCantidad = new GridColumn
            {
                FieldName = nameof(RecepcionItemDTO.Cantidad),
                Caption = "A recibir".Translate(),
                Visible = true,
                Width = 110
            };
            var spnCantidad = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            spnCantidad.MinValue = 0;
            spnCantidad.MaxValue = 999999;
            spnCantidad.Increment = 1;
            spnCantidad.IsFloatValue = true;
            spnCantidad.EditFormat.FormatString = "N2";
            gridItems.RepositoryItems.Add(spnCantidad);
            colCantidad.ColumnEdit = spnCantidad;
            gridViewItems.Columns.Add(colCantidad);

            var colIdArticulo = new GridColumn
            {
                FieldName = nameof(RecepcionItemDTO.IdArticulo),
                Visible = false
            };
            gridViewItems.Columns.Add(colIdArticulo);
        }

        /// <summary>
        /// Al elegir la compra se precargan sus líneas con la cantidad pedida como default.
        /// </summary>
        private void LkpCompra_EditValueChanged(object sender, EventArgs e)
        {
            if (!EsNuevo || lkpCompra.EditValue == null) return;

            var compra = ComprasDisponibles.FirstOrDefault(c => c.IdCompra == (Guid)lkpCompra.EditValue);
            if (compra == null) return;

            txtProveedor.Text = compra.DescripcionProveedor;

            ItemsBinding = new BindingList<RecepcionItemDTO>(
                compra.Items.Select(i => new RecepcionItemDTO
                {
                    IdArticulo = i.IdArticulo,
                    Codigo = i.Codigo,
                    Descripcion = i.Descripcion,
                    CantidadPedida = i.Cantidad,
                    Cantidad = i.Cantidad
                }).ToList());

            gridItems.DataSource = ItemsBinding;
        }

        private string TraducirEstado(E_Estados estado)
        {
            return estado == E_Estados.Activo ? "Activa".Translate() : "Anulada".Translate();
        }

        #endregion

        #region "METODOS OVERRIDE"

        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            this.Text = EsNuevo ? "Nueva Recepción".Translate() : "Detalle Recepción".Translate();
            lciCompra.Text = "Compra".Translate();
            lciFecha.Text = "Fecha".Translate();
            lciProveedor.Text = "Proveedor".Translate();
            lciEstado.Text = "Estado".Translate();
            lciObservaciones.Text = "Observaciones".Translate();
            lciGridItems.Text = "Artículos a Recibir".Translate();
        }

        protected override void CargarDatos()
        {
            if (EsNuevo)
            {
                RecepcionActual = null;
                TipoPantalla = E_TipoPantalla.Nuevo;

                lkpCompra.EditValue = null;
                txtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                txtProveedor.Text = string.Empty;
                txtEstado.Text = TraducirEstado(E_Estados.Activo);
                memoObservaciones.Text = string.Empty;

                ItemsBinding = new BindingList<RecepcionItemDTO>();
                gridItems.DataSource = ItemsBinding;
            }
            else
            {
                var res = RecepcionesBLL.Current.Obtener(new ReqRecepcionObtener(this.Sesion) { Id = Id });

                if (!res.Success || res.Recepcion == null)
                {
                    XtraMessageBox.Show(res.Message.Translate(), "Error".Translate(),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                RecepcionActual = res.Recepcion;

                // La compra recepcionada ya no está entre las "a recibir": se agrega al origen
                // del combo para poder mostrarla.
                lkpCompra.Properties.DataSource = new[]
                {
                    new
                    {
                        IdCompra = res.Recepcion.IdCompra,
                        Detalle = "Nº " + res.Recepcion.NroCompra + " - " + res.Recepcion.DescripcionProveedor
                    }
                };
                lkpCompra.EditValue = res.Recepcion.IdCompra;

                txtFecha.Text = res.Recepcion.Fecha.ToString("dd/MM/yyyy HH:mm");
                txtProveedor.Text = res.Recepcion.DescripcionProveedor;
                txtEstado.Text = TraducirEstado(res.Recepcion.Estado);
                memoObservaciones.Text = res.Recepcion.Observaciones;

                ItemsBinding = new BindingList<RecepcionItemDTO>(res.Recepcion.Items);
                gridItems.DataSource = ItemsBinding;

                TipoPantalla = res.Recepcion.Estado == E_Estados.Activo
                    ? E_TipoPantalla.Visualizar
                    : E_TipoPantalla.VisualizarEliminado;
            }
        }

        protected override bool ValidarDatos()
        {
            if (lkpCompra.EditValue == null)
            {
                XtraMessageBox.Show("Debe seleccionar una compra".Translate(), "Validación".Translate(),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            gridViewItems.CloseEditor();
            gridViewItems.UpdateCurrentRow();

            if (ItemsBinding == null || !ItemsBinding.Any(i => i.Cantidad > 0))
            {
                XtraMessageBox.Show("Debe recibir al menos un artículo".Translate(), "Validación".Translate(),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (ItemsBinding.Any(i => i.Cantidad > i.CantidadPedida))
            {
                XtraMessageBox.Show("No se puede recibir más de lo pedido".Translate(), "Validación".Translate(),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        protected override bool GuardarDatos()
        {
            var req = new ReqRecepcionConfirmar(this.Sesion)
            {
                IdCompra = (Guid)lkpCompra.EditValue,
                Observaciones = memoObservaciones.Text,
                Items = new List<RecepcionItemDTO>(ItemsBinding)
            };

            var res = RecepcionesBLL.Current.Confirmar(req);

            if (!res.Success)
            {
                XtraMessageBox.Show(res.Message.Translate(), "Error".Translate(),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return res.Success;
        }

        protected override bool EliminarRegistro()
        {
            var res = RecepcionesBLL.Current.Anular(new ReqRecepcionAnular(this.Sesion) { Id = Id });

            if (!res.Success)
            {
                XtraMessageBox.Show(res.Message.Translate(), "Error".Translate(),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return res.Success;
        }

        protected override void OnTipoPantallaCambiado(E_TipoPantalla tipoPantalla)
        {
            ControlFactory.AplicarModo(
                esEditable: EsModoEdicion,
                textEdits: new TextEdit[] { this.lkpCompra, this.memoObservaciones },
                itemsLayout: new[] { this.lciCompra, this.lciFecha, this.lciProveedor, this.lciEstado, this.lciObservaciones, this.lciGridItems },
                grillas: new[] { this.gridViewItems }
            );

            // Fecha, Proveedor y Estado siempre son de sólo lectura.
            ControlFactory.AplicarModo(
                esEditable: false,
                textEdits: new TextEdit[] { this.txtFecha, this.txtProveedor, this.txtEstado }
            );

            // Una recepción confirmada no se modifica ni se restaura: sólo se anula.
            // Corre después del estado base, así que sólo deshabilita.
            btnModificar.Enabled = false;
            btnRestaurar.Enabled = false;

            if (RecepcionActual == null || RecepcionActual.Estado != E_Estados.Activo)
            {
                btnEliminar.Enabled = false;
            }
        }

        protected override E_FormsServicesValues? GetFormServiceValue()
        {
            return E_FormsServicesValues.Recepcion;
        }

        #endregion
    }
}
