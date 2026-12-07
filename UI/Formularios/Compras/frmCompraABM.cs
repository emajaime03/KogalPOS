using BLL.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using Domain;
using Domain.BLL;
using Domain.DTOs;
using Domain.Enums;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using UI.Formularios.Base;
using UI.Helpers;

namespace UI.Formularios.Compras
{
    public partial class frmCompraABM : frmBaseABM
    {
        #region "PROPIEDADES"
        private CompraDTO CompraActual { get; set; }
        private BindingList<CompraItemDTO> ItemsBinding { get; set; }
        private List<Articulo> ArticulosDisponibles { get; set; }
        private List<Proveedor> ProveedoresDisponibles { get; set; }

        /// <summary>
        /// Botones propios de esta pantalla, agregados a las botoneras de la base.
        /// </summary>
        private SimpleButton btnEnviar;
        private SimpleButton btnAceptarYEnviar;

        /// <summary>
        /// Id que devolvió el alta. En una compra nueva, Id sigue siendo Guid.Empty después
        /// de guardar, así que "Aceptar y Enviar" necesita el que generó el BLL.
        /// </summary>
        private Guid _idCompraGuardada;
        #endregion

        #region "CONSTRUCTOR"
        public frmCompraABM(Services.Domain.GlobalCliente sesion, Guid id = default) : base(sesion, id)
        {
            InitializeComponent();

            CargarCombos();
            ConfigurarGrillaItems();

            btnAgregarFila.Click += BtnAgregarFila_Click;
            btnQuitarFila.Click += BtnQuitarFila_Click;

            // Enviar al final de la botonera superior; Aceptar y Enviar entre Aceptar y Cancelar.
            btnEnviar = AgregarBotonSuperior("Enviar", BtnEnviar_Click);
            btnAceptarYEnviar = AgregarBotonInferior("Aceptar y Enviar", BtnAceptarYEnviar_Click, 1);

            InicializarFormulario();

            ControlFactory.ConfigurarLayoutItem(this.lciProveedor, false);
            ControlFactory.ConfigurarLayoutItem(this.lciFecha, false);
            ControlFactory.ConfigurarLayoutItem(this.lciEstado, false);
            ControlFactory.ConfigurarLayoutItem(this.lciTotal, false);
            ControlFactory.ConfigurarLayoutItem(this.lciObservaciones, false);
            ControlFactory.ConfigurarLayoutItem(this.lciGridItems, false);
        }
        #endregion

        #region "METODOS PRIVADOS"

        private void CargarCombos()
        {
            var resArticulos = ArticulosBLL.Current.ObtenerLista(new ReqArticulosObtener(this.Sesion));
            ArticulosDisponibles = resArticulos.Articulos ?? new List<Articulo>();

            var resProveedores = ProveedoresBLL.Current.ObtenerLista(new ReqProveedoresObtener(this.Sesion));
            ProveedoresDisponibles = resProveedores.Proveedores ?? new List<Proveedor>();

            lkpProveedor.Properties.DataSource = ProveedoresDisponibles;
            lkpProveedor.Properties.ValueMember = nameof(Proveedor.IdProveedor);
            lkpProveedor.Properties.DisplayMember = nameof(Proveedor.Descripcion);
            lkpProveedor.Properties.Columns.Clear();
            lkpProveedor.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo(nameof(Proveedor.Descripcion), "Descripción".Translate(), 200));
        }

        private void ConfigurarGrillaItems()
        {
            gridViewItems.Columns.Clear();

            // Columna Artículo (LookUpEdit)
            var colArticulo = new GridColumn
            {
                FieldName = nameof(CompraItemDTO.IdArticulo),
                Caption = "Artículo".Translate(),
                Visible = true,
                Width = 300
            };

            var lkpArticulo = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            lkpArticulo.DataSource = ArticulosDisponibles;
            lkpArticulo.ValueMember = nameof(Articulo.IdArticulo);
            lkpArticulo.DisplayMember = nameof(Articulo.Descripcion);
            lkpArticulo.NullText = "";
            lkpArticulo.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(nameof(Articulo.Codigo), "Código".Translate(), 80));
            lkpArticulo.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(nameof(Articulo.Descripcion), "Descripción".Translate(), 200));
            gridItems.RepositoryItems.Add(lkpArticulo);
            colArticulo.ColumnEdit = lkpArticulo;
            gridViewItems.Columns.Add(colArticulo);

            // Columna Código (readonly, se autocompleta al elegir el artículo)
            var colCodigo = new GridColumn
            {
                FieldName = nameof(CompraItemDTO.Codigo),
                Caption = "Código".Translate(),
                Visible = true,
                Width = 100
            };
            colCodigo.OptionsColumn.AllowEdit = false;
            gridViewItems.Columns.Add(colCodigo);

            // Columna Cantidad
            var colCantidad = new GridColumn
            {
                FieldName = nameof(CompraItemDTO.Cantidad),
                Caption = "Cantidad".Translate(),
                Visible = true,
                Width = 100
            };
            var spnCantidad = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            spnCantidad.MinValue = 0.01m;
            spnCantidad.MaxValue = 999999;
            spnCantidad.Increment = 1;
            spnCantidad.IsFloatValue = true;
            spnCantidad.EditFormat.FormatString = "N2";
            gridItems.RepositoryItems.Add(spnCantidad);
            colCantidad.ColumnEdit = spnCantidad;
            gridViewItems.Columns.Add(colCantidad);

            // Columna Precio Unitario
            var colPrecio = new GridColumn
            {
                FieldName = nameof(CompraItemDTO.PrecioUnitario),
                Caption = "Precio Unitario".Translate(),
                Visible = true,
                Width = 120
            };
            var spnPrecio = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            spnPrecio.MinValue = 0;
            spnPrecio.MaxValue = 99999999;
            spnPrecio.Increment = 1;
            spnPrecio.IsFloatValue = true;
            spnPrecio.EditFormat.FormatString = "N2";
            gridItems.RepositoryItems.Add(spnPrecio);
            colPrecio.ColumnEdit = spnPrecio;
            colPrecio.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colPrecio.DisplayFormat.FormatString = "$ #,##0.00";
            gridViewItems.Columns.Add(colPrecio);

            // Columna Subtotal (calculada en el DTO)
            var colSubtotal = new GridColumn
            {
                FieldName = nameof(CompraItemDTO.Subtotal),
                Caption = "Subtotal".Translate(),
                Visible = true,
                Width = 120
            };
            colSubtotal.OptionsColumn.AllowEdit = false;
            colSubtotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colSubtotal.DisplayFormat.FormatString = "$ #,##0.00";
            gridViewItems.Columns.Add(colSubtotal);

            // Columna oculta con la descripción del artículo
            var colDescripcion = new GridColumn
            {
                FieldName = nameof(CompraItemDTO.Descripcion),
                Visible = false
            };
            gridViewItems.Columns.Add(colDescripcion);

            gridViewItems.CellValueChanged += GridViewItems_CellValueChanged;
        }

        private void GridViewItems_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName == nameof(CompraItemDTO.IdArticulo) && e.Value != null)
            {
                Guid idArticulo = (Guid)e.Value;
                var articulo = ArticulosDisponibles.Find(a => a.IdArticulo == idArticulo);
                if (articulo != null)
                {
                    gridViewItems.SetRowCellValue(e.RowHandle, nameof(CompraItemDTO.Codigo), articulo.Codigo);
                    gridViewItems.SetRowCellValue(e.RowHandle, nameof(CompraItemDTO.Descripcion), articulo.Descripcion);
                }
            }

            // Cantidad y precio alimentan el Subtotal (calculado en el DTO) y el Total de la cabecera.
            // Se refresca sólo la fila editada para no cerrar el editor activo.
            gridViewItems.RefreshRow(e.RowHandle);
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = ItemsBinding != null ? ItemsBinding.Sum(i => i.Subtotal) : 0;
            txtTotal.Text = "$ " + total.ToString("N2");
        }

        private string TraducirEstado(E_EstadoCompra estado)
        {
            switch (estado)
            {
                case E_EstadoCompra.Pendiente: return "Pendiente".Translate();
                case E_EstadoCompra.Enviada: return "Enviada".Translate();
                case E_EstadoCompra.Recibida: return "Recibida".Translate();
                case E_EstadoCompra.Anulada: return "Anulada".Translate();
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Pasa la compra de Pendiente a Enviada. Avisa al usuario si el BLL la rechaza.
        /// </summary>
        private bool EnviarCompra(Guid id)
        {
            var res = ComprasBLL.Current.Enviar(new ReqCompraEnviar(this.Sesion) { Id = id });

            XtraMessageBox.Show(
                res.Message.Translate(),
                res.Success ? "Éxito".Translate() : "Error".Translate(),
                MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            return res.Success;
        }

        #endregion

        #region "EVENTOS BOTONES"

        private void BtnAgregarFila_Click(object sender, EventArgs e)
        {
            ItemsBinding.Add(new CompraItemDTO());
        }

        private void BtnQuitarFila_Click(object sender, EventArgs e)
        {
            int rowHandle = gridViewItems.FocusedRowHandle;
            if (rowHandle >= 0 && rowHandle < ItemsBinding.Count)
            {
                ItemsBinding.RemoveAt(rowHandle);
                ActualizarTotal();
            }
        }

        private void BtnEnviar_Click(object sender, EventArgs e)
        {
            var result = XtraMessageBox.Show(
                "¿Está seguro que desea enviar esta compra al proveedor?".Translate(),
                "Enviar".Translate(),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            if (EnviarCompra(Id))
            {
                // NotificarCambio dispara Update -> CargarDatos en este mismo formulario.
                NotificarCambio();
            }
        }

        /// <summary>
        /// Guarda la compra y, en la misma pasada, la envía al proveedor.
        /// </summary>
        private void BtnAceptarYEnviar_Click(object sender, EventArgs e)
        {
            EjecutarGuardado(() => EnviarCompra(EsNuevo ? _idCompraGuardada : Id));
        }

        #endregion

        #region "METODOS OVERRIDE"

        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            this.Text = EsNuevo ? "Nueva Compra".Translate() : "Detalle Compra".Translate();
            lciProveedor.Text = "Proveedor".Translate();
            lciFecha.Text = "Fecha".Translate();
            lciEstado.Text = "Estado".Translate();
            lciTotal.Text = "Total".Translate();
            lciObservaciones.Text = "Observaciones".Translate();
            lciGridItems.Text = "Artículos de la Compra".Translate();
            btnAgregarFila.Text = "Agregar Artículo".Translate();
            btnQuitarFila.Text = "Quitar Artículo".Translate();
            // Enviar y Aceptar y Enviar los retraduce la base: la clave está en su Tag.
        }

        protected override void CargarDatos()
        {
            if (EsNuevo)
            {
                CompraActual = null;
                TipoPantalla = E_TipoPantalla.Nuevo;

                lkpProveedor.EditValue = null;
                txtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                txtEstado.Text = TraducirEstado(E_EstadoCompra.Pendiente);
                memoObservaciones.Text = string.Empty;

                ItemsBinding = new BindingList<CompraItemDTO>();
                gridItems.DataSource = ItemsBinding;
            }
            else
            {
                var res = ComprasBLL.Current.Obtener(new ReqCompraObtener(this.Sesion) { Id = Id });

                if (!res.Success || res.Compra == null)
                {
                    XtraMessageBox.Show(res.Message.Translate(), "Error".Translate(),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                CompraActual = res.Compra;

                lkpProveedor.EditValue = res.Compra.IdProveedor;
                txtFecha.Text = res.Compra.Fecha.ToString("dd/MM/yyyy HH:mm");
                txtEstado.Text = TraducirEstado(res.Compra.Estado);
                memoObservaciones.Text = res.Compra.Observaciones;

                ItemsBinding = new BindingList<CompraItemDTO>(res.Compra.Items);
                gridItems.DataSource = ItemsBinding;

                TipoPantalla = res.Compra.Estado == E_EstadoCompra.Anulada
                    ? E_TipoPantalla.VisualizarEliminado
                    : E_TipoPantalla.Visualizar;
            }

            ActualizarTotal();
        }

        protected override bool ValidarDatos()
        {
            if (lkpProveedor.EditValue == null)
            {
                XtraMessageBox.Show("Debe seleccionar un proveedor".Translate(), "Validación".Translate(),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (ItemsBinding == null || ItemsBinding.Count == 0)
            {
                XtraMessageBox.Show("Debe agregar al menos un artículo a la compra".Translate(), "Validación".Translate(),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            foreach (var item in ItemsBinding)
            {
                if (item.IdArticulo == Guid.Empty)
                {
                    XtraMessageBox.Show("Todos los Items deben tener un Artículo seleccionado".Translate(),
                        "Validación".Translate(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (item.Cantidad <= 0)
                {
                    XtraMessageBox.Show("La cantidad debe ser mayor a cero".Translate(),
                        "Validación".Translate(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (item.PrecioUnitario < 0)
                {
                    XtraMessageBox.Show("El precio unitario debe ser mayor o igual a cero".Translate(),
                        "Validación".Translate(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        protected override bool GuardarDatos()
        {
            // Cierra la edición de la celda activa para no perder el último valor tipeado.
            gridViewItems.CloseEditor();
            gridViewItems.UpdateCurrentRow();

            var compra = new CompraDTO
            {
                IdCompra = Id,
                IdProveedor = (Guid)lkpProveedor.EditValue,
                Observaciones = memoObservaciones.Text,
                Items = new List<CompraItemDTO>(ItemsBinding)
            };

            if (EsNuevo)
            {
                var res = ComprasBLL.Current.Insertar(new ReqCompraInsertar(this.Sesion) { Compra = compra });
                if (!res.Success)
                {
                    XtraMessageBox.Show(res.Message.Translate(), "Error".Translate(),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // El BLL genera el Guid; queda guardado para "Aceptar y Enviar".
                    _idCompraGuardada = res.Compra.IdCompra;
                }
                return res.Success;
            }
            else
            {
                var res = ComprasBLL.Current.Modificar(new ReqCompraModificar(this.Sesion) { Compra = compra });
                if (!res.Success)
                {
                    XtraMessageBox.Show(res.Message.Translate(), "Error".Translate(),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return res.Success;
            }
        }

        protected override bool EliminarRegistro()
        {
            var res = ComprasBLL.Current.Anular(new ReqCompraAnular(this.Sesion) { Id = Id });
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
                textEdits: new TextEdit[] { this.lkpProveedor, this.memoObservaciones },
                itemsLayout: new[] { this.lciProveedor, this.lciFecha, this.lciEstado, this.lciTotal, this.lciObservaciones, this.lciGridItems },
                grillas: new[] { this.gridViewItems },
                botones: new[] { this.btnAgregarFila, this.btnQuitarFila }
            );

            // Fecha, Estado y Total siempre son de sólo lectura.
            ControlFactory.AplicarModo(
                esEditable: false,
                textEdits: new TextEdit[] { this.txtFecha, this.txtEstado, this.txtTotal }
            );

            AplicarRestriccionesPorEstado();
        }

        /// <summary>
        /// Restringe la botonera según el estado de la compra. Corre dentro del setter de
        /// TipoPantalla, justo después del estado base, así que sólo deshabilita: nunca
        /// vuelve a habilitar lo que la base ya apagó.
        /// </summary>
        private void AplicarRestriccionesPorEstado()
        {
            var estado = CompraActual != null ? CompraActual.Estado : E_EstadoCompra.Pendiente;

            // Sólo una compra Pendiente se modifica.
            if (estado != E_EstadoCompra.Pendiente) btnModificar.Enabled = false;

            // Anular es posible hasta que la mercadería se haya recibido.
            if (estado == E_EstadoCompra.Recibida || estado == E_EstadoCompra.Anulada) btnEliminar.Enabled = false;

            // Una compra anulada no se restaura.
            btnRestaurar.Enabled = false;

            btnEnviar.Enabled = !EsModoEdicion && !EsNuevo && estado == E_EstadoCompra.Pendiente;
            btnAceptarYEnviar.Enabled = EsModoEdicion && estado == E_EstadoCompra.Pendiente;
        }

        protected override E_FormsServicesValues? GetFormServiceValue()
        {
            return E_FormsServicesValues.Compra;
        }

        #endregion
    }
}
