namespace UI.Formularios.Compras
{
    partial class frmCompraABM
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lkpProveedor = new DevExpress.XtraEditors.LookUpEdit();
            this.txtFecha = new DevExpress.XtraEditors.TextEdit();
            this.txtEstado = new DevExpress.XtraEditors.TextEdit();
            this.txtTotal = new DevExpress.XtraEditors.TextEdit();
            this.memoObservaciones = new DevExpress.XtraEditors.MemoEdit();
            this.gridItems = new DevExpress.XtraGrid.GridControl();
            this.gridViewItems = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnAgregarFila = new DevExpress.XtraEditors.SimpleButton();
            this.btnQuitarFila = new DevExpress.XtraEditors.SimpleButton();
            this.layoutControlHijo = new DevExpress.XtraLayout.LayoutControl();
            this.RootHijo = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciProveedor = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciFecha = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciEstado = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTotal = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciObservaciones = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciGridItems = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnAgregar = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnQuitar = new DevExpress.XtraLayout.LayoutControlItem();
            this.esiEspacioBotones = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSuperior)).BeginInit();
            this.pnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlInferior)).BeginInit();
            this.pnlInferior.SuspendLayout();
            this.panelContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpProveedor.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFecha.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEstado.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoObservaciones.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlHijo)).BeginInit();
            this.layoutControlHijo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RootHijo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciProveedor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciFecha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEstado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTotal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciObservaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnAgregar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnQuitar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.esiEspacioBotones)).BeginInit();
            this.SuspendLayout();
            //
            // pnlSuperior
            //
            this.pnlSuperior.Size = new System.Drawing.Size(910, 68);
            //
            // pnlInferior
            //
            this.pnlInferior.Location = new System.Drawing.Point(0, 609);
            this.pnlInferior.Size = new System.Drawing.Size(910, 68);
            //
            // panelContenido
            //
            this.panelContenido.Controls.Add(this.layoutControlHijo);
            this.panelContenido.Size = new System.Drawing.Size(910, 541);
            //
            // sepSuperior
            //
            this.sepSuperior.Size = new System.Drawing.Size(910, 1);
            //
            // sepInferior
            //
            this.sepInferior.Size = new System.Drawing.Size(910, 1);
            //
            // lkpProveedor
            //
            this.lkpProveedor.Location = new System.Drawing.Point(128, 14);
            this.lkpProveedor.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lkpProveedor.Name = "lkpProveedor";
            this.lkpProveedor.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpProveedor.Properties.NullText = "";
            this.lkpProveedor.Size = new System.Drawing.Size(325, 22);
            this.lkpProveedor.StyleController = this.layoutControlHijo;
            this.lkpProveedor.TabIndex = 0;
            //
            // txtFecha
            //
            this.txtFecha.Location = new System.Drawing.Point(571, 14);
            this.txtFecha.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtFecha.Name = "txtFecha";
            this.txtFecha.Properties.ReadOnly = true;
            this.txtFecha.Size = new System.Drawing.Size(325, 22);
            this.txtFecha.StyleController = this.layoutControlHijo;
            this.txtFecha.TabIndex = 1;
            //
            // txtEstado
            //
            this.txtEstado.Location = new System.Drawing.Point(128, 40);
            this.txtEstado.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.Properties.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(325, 22);
            this.txtEstado.StyleController = this.layoutControlHijo;
            this.txtEstado.TabIndex = 2;
            //
            // txtTotal
            //
            this.txtTotal.Location = new System.Drawing.Point(571, 40);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Properties.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(325, 22);
            this.txtTotal.StyleController = this.layoutControlHijo;
            this.txtTotal.TabIndex = 3;
            //
            // memoObservaciones
            //
            this.memoObservaciones.Location = new System.Drawing.Point(128, 66);
            this.memoObservaciones.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.memoObservaciones.Name = "memoObservaciones";
            this.memoObservaciones.Size = new System.Drawing.Size(768, 48);
            this.memoObservaciones.StyleController = this.layoutControlHijo;
            this.memoObservaciones.TabIndex = 4;
            //
            // gridItems
            //
            this.gridItems.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gridItems.Location = new System.Drawing.Point(14, 138);
            this.gridItems.MainView = this.gridViewItems;
            this.gridItems.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gridItems.Name = "gridItems";
            this.gridItems.Size = new System.Drawing.Size(882, 347);
            this.gridItems.TabIndex = 5;
            this.gridItems.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewItems});
            //
            // gridViewItems
            //
            this.gridViewItems.DetailHeight = 353;
            this.gridViewItems.GridControl = this.gridItems;
            this.gridViewItems.Name = "gridViewItems";
            this.gridViewItems.OptionsView.ShowGroupPanel = false;
            //
            // btnAgregarFila
            //
            this.btnAgregarFila.Location = new System.Drawing.Point(14, 489);
            this.btnAgregarFila.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAgregarFila.Name = "btnAgregarFila";
            this.btnAgregarFila.Size = new System.Drawing.Size(171, 38);
            this.btnAgregarFila.StyleController = this.layoutControlHijo;
            this.btnAgregarFila.TabIndex = 6;
            this.btnAgregarFila.Text = "Agregar Artículo";
            //
            // btnQuitarFila
            //
            this.btnQuitarFila.Location = new System.Drawing.Point(189, 489);
            this.btnQuitarFila.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnQuitarFila.Name = "btnQuitarFila";
            this.btnQuitarFila.Size = new System.Drawing.Size(171, 38);
            this.btnQuitarFila.StyleController = this.layoutControlHijo;
            this.btnQuitarFila.TabIndex = 7;
            this.btnQuitarFila.Text = "Quitar Artículo";
            //
            // layoutControlHijo
            //
            this.layoutControlHijo.Controls.Add(this.lkpProveedor);
            this.layoutControlHijo.Controls.Add(this.txtFecha);
            this.layoutControlHijo.Controls.Add(this.txtEstado);
            this.layoutControlHijo.Controls.Add(this.txtTotal);
            this.layoutControlHijo.Controls.Add(this.memoObservaciones);
            this.layoutControlHijo.Controls.Add(this.gridItems);
            this.layoutControlHijo.Controls.Add(this.btnAgregarFila);
            this.layoutControlHijo.Controls.Add(this.btnQuitarFila);
            this.layoutControlHijo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlHijo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlHijo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.layoutControlHijo.Name = "layoutControlHijo";
            this.layoutControlHijo.Root = this.RootHijo;
            this.layoutControlHijo.Size = new System.Drawing.Size(910, 541);
            this.layoutControlHijo.TabIndex = 0;
            //
            // RootHijo
            //
            this.RootHijo.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.RootHijo.GroupBordersVisible = false;
            this.RootHijo.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciProveedor,
            this.lciFecha,
            this.lciEstado,
            this.lciTotal,
            this.lciObservaciones,
            this.lciGridItems,
            this.lciBtnAgregar,
            this.lciBtnQuitar,
            this.esiEspacioBotones});
            this.RootHijo.Name = "RootHijo";
            this.RootHijo.Size = new System.Drawing.Size(910, 541);
            this.RootHijo.TextVisible = false;
            //
            // lciProveedor
            //
            this.lciProveedor.Control = this.lkpProveedor;
            this.lciProveedor.Location = new System.Drawing.Point(0, 0);
            this.lciProveedor.Name = "lciProveedor";
            this.lciProveedor.Size = new System.Drawing.Size(443, 26);
            this.lciProveedor.Text = "Proveedor:";
            this.lciProveedor.TextSize = new System.Drawing.Size(110, 16);
            //
            // lciFecha
            //
            this.lciFecha.Control = this.txtFecha;
            this.lciFecha.Location = new System.Drawing.Point(443, 0);
            this.lciFecha.Name = "lciFecha";
            this.lciFecha.Size = new System.Drawing.Size(443, 26);
            this.lciFecha.Text = "Fecha:";
            this.lciFecha.TextSize = new System.Drawing.Size(110, 16);
            //
            // lciEstado
            //
            this.lciEstado.Control = this.txtEstado;
            this.lciEstado.Location = new System.Drawing.Point(0, 26);
            this.lciEstado.Name = "lciEstado";
            this.lciEstado.Size = new System.Drawing.Size(443, 26);
            this.lciEstado.Text = "Estado:";
            this.lciEstado.TextSize = new System.Drawing.Size(110, 16);
            //
            // lciTotal
            //
            this.lciTotal.Control = this.txtTotal;
            this.lciTotal.Location = new System.Drawing.Point(443, 26);
            this.lciTotal.Name = "lciTotal";
            this.lciTotal.Size = new System.Drawing.Size(443, 26);
            this.lciTotal.Text = "Total:";
            this.lciTotal.TextSize = new System.Drawing.Size(110, 16);
            //
            // lciObservaciones
            //
            this.lciObservaciones.Control = this.memoObservaciones;
            this.lciObservaciones.Location = new System.Drawing.Point(0, 52);
            this.lciObservaciones.Name = "lciObservaciones";
            this.lciObservaciones.Size = new System.Drawing.Size(886, 52);
            this.lciObservaciones.Text = "Observaciones:";
            this.lciObservaciones.TextSize = new System.Drawing.Size(110, 16);
            //
            // lciGridItems
            //
            this.lciGridItems.Control = this.gridItems;
            this.lciGridItems.Location = new System.Drawing.Point(0, 104);
            this.lciGridItems.Name = "lciGridItems";
            this.lciGridItems.Size = new System.Drawing.Size(886, 371);
            this.lciGridItems.Text = "Artículos de la Compra";
            this.lciGridItems.TextLocation = DevExpress.Utils.Locations.Top;
            this.lciGridItems.TextSize = new System.Drawing.Size(110, 16);
            //
            // lciBtnAgregar
            //
            this.lciBtnAgregar.Control = this.btnAgregarFila;
            this.lciBtnAgregar.Location = new System.Drawing.Point(0, 475);
            this.lciBtnAgregar.MaxSize = new System.Drawing.Size(175, 42);
            this.lciBtnAgregar.MinSize = new System.Drawing.Size(175, 42);
            this.lciBtnAgregar.Name = "lciBtnAgregar";
            this.lciBtnAgregar.Size = new System.Drawing.Size(175, 42);
            this.lciBtnAgregar.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnAgregar.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnAgregar.TextVisible = false;
            //
            // lciBtnQuitar
            //
            this.lciBtnQuitar.Control = this.btnQuitarFila;
            this.lciBtnQuitar.Location = new System.Drawing.Point(175, 475);
            this.lciBtnQuitar.MaxSize = new System.Drawing.Size(175, 42);
            this.lciBtnQuitar.MinSize = new System.Drawing.Size(175, 42);
            this.lciBtnQuitar.Name = "lciBtnQuitar";
            this.lciBtnQuitar.Size = new System.Drawing.Size(175, 42);
            this.lciBtnQuitar.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnQuitar.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnQuitar.TextVisible = false;
            //
            // esiEspacioBotones
            //
            // Rellena lo que queda de la fila de Agregar / Quitar para que esos dos
            // botones sigan anclados a la izquierda.
            this.esiEspacioBotones.Location = new System.Drawing.Point(350, 475);
            this.esiEspacioBotones.Name = "esiEspacioBotones";
            this.esiEspacioBotones.Size = new System.Drawing.Size(536, 42);
            //
            // frmCompraABM
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 677);
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "frmCompraABM";
            this.Text = "Compras";
            ((System.ComponentModel.ISupportInitialize)(this.pnlSuperior)).EndInit();
            this.pnlSuperior.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlInferior)).EndInit();
            this.pnlInferior.ResumeLayout(false);
            this.panelContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lkpProveedor.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFecha.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEstado.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoObservaciones.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlHijo)).EndInit();
            this.layoutControlHijo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.RootHijo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciProveedor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciFecha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEstado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTotal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciObservaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnAgregar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnQuitar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.esiEspacioBotones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit lkpProveedor;
        private DevExpress.XtraEditors.TextEdit txtFecha;
        private DevExpress.XtraEditors.TextEdit txtEstado;
        private DevExpress.XtraEditors.TextEdit txtTotal;
        private DevExpress.XtraEditors.MemoEdit memoObservaciones;
        private DevExpress.XtraGrid.GridControl gridItems;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewItems;
        private DevExpress.XtraEditors.SimpleButton btnAgregarFila;
        private DevExpress.XtraEditors.SimpleButton btnQuitarFila;

        // Variables del LayoutControl
        private DevExpress.XtraLayout.LayoutControl layoutControlHijo;
        private DevExpress.XtraLayout.LayoutControlGroup RootHijo;
        private DevExpress.XtraLayout.LayoutControlItem lciProveedor;
        private DevExpress.XtraLayout.LayoutControlItem lciFecha;
        private DevExpress.XtraLayout.LayoutControlItem lciEstado;
        private DevExpress.XtraLayout.LayoutControlItem lciTotal;
        private DevExpress.XtraLayout.LayoutControlItem lciObservaciones;
        private DevExpress.XtraLayout.LayoutControlItem lciGridItems;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnAgregar;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnQuitar;
        private DevExpress.XtraLayout.EmptySpaceItem esiEspacioBotones;
    }
}
