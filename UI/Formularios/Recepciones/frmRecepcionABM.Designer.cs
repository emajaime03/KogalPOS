namespace UI.Formularios.Recepciones
{
    partial class frmRecepcionABM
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
            this.lkpCompra = new DevExpress.XtraEditors.LookUpEdit();
            this.txtFecha = new DevExpress.XtraEditors.TextEdit();
            this.txtProveedor = new DevExpress.XtraEditors.TextEdit();
            this.txtEstado = new DevExpress.XtraEditors.TextEdit();
            this.memoObservaciones = new DevExpress.XtraEditors.MemoEdit();
            this.gridItems = new DevExpress.XtraGrid.GridControl();
            this.gridViewItems = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.layoutControlHijo = new DevExpress.XtraLayout.LayoutControl();
            this.RootHijo = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciCompra = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciFecha = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciProveedor = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciEstado = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciObservaciones = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciGridItems = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSuperior)).BeginInit();
            this.pnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlInferior)).BeginInit();
            this.pnlInferior.SuspendLayout();
            this.panelContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCompra.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFecha.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProveedor.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEstado.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoObservaciones.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlHijo)).BeginInit();
            this.layoutControlHijo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RootHijo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCompra)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciFecha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciProveedor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEstado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciObservaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridItems)).BeginInit();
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
            // lkpCompra
            //
            this.lkpCompra.Location = new System.Drawing.Point(128, 14);
            this.lkpCompra.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lkpCompra.Name = "lkpCompra";
            this.lkpCompra.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpCompra.Properties.NullText = "";
            this.lkpCompra.Size = new System.Drawing.Size(325, 22);
            this.lkpCompra.StyleController = this.layoutControlHijo;
            this.lkpCompra.TabIndex = 0;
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
            // txtProveedor
            //
            this.txtProveedor.Location = new System.Drawing.Point(128, 40);
            this.txtProveedor.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtProveedor.Name = "txtProveedor";
            this.txtProveedor.Properties.ReadOnly = true;
            this.txtProveedor.Size = new System.Drawing.Size(325, 22);
            this.txtProveedor.StyleController = this.layoutControlHijo;
            this.txtProveedor.TabIndex = 2;
            //
            // txtEstado
            //
            this.txtEstado.Location = new System.Drawing.Point(571, 40);
            this.txtEstado.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.Properties.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(325, 22);
            this.txtEstado.StyleController = this.layoutControlHijo;
            this.txtEstado.TabIndex = 3;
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
            this.gridItems.Size = new System.Drawing.Size(882, 389);
            this.gridItems.TabIndex = 5;
            this.gridItems.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewItems});
            //
            // gridViewItems
            //
            this.gridViewItems.DetailHeight = 395;
            this.gridViewItems.GridControl = this.gridItems;
            this.gridViewItems.Name = "gridViewItems";
            this.gridViewItems.OptionsView.ShowGroupPanel = false;
            //
            // layoutControlHijo
            //
            this.layoutControlHijo.Controls.Add(this.lkpCompra);
            this.layoutControlHijo.Controls.Add(this.txtFecha);
            this.layoutControlHijo.Controls.Add(this.txtProveedor);
            this.layoutControlHijo.Controls.Add(this.txtEstado);
            this.layoutControlHijo.Controls.Add(this.memoObservaciones);
            this.layoutControlHijo.Controls.Add(this.gridItems);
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
            this.lciCompra,
            this.lciFecha,
            this.lciProveedor,
            this.lciEstado,
            this.lciObservaciones,
            this.lciGridItems});
            this.RootHijo.Name = "RootHijo";
            this.RootHijo.Size = new System.Drawing.Size(910, 541);
            this.RootHijo.TextVisible = false;
            //
            // lciCompra
            //
            this.lciCompra.Control = this.lkpCompra;
            this.lciCompra.Location = new System.Drawing.Point(0, 0);
            this.lciCompra.Name = "lciCompra";
            this.lciCompra.Size = new System.Drawing.Size(443, 26);
            this.lciCompra.Text = "Compra:";
            this.lciCompra.TextSize = new System.Drawing.Size(110, 16);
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
            // lciProveedor
            //
            this.lciProveedor.Control = this.txtProveedor;
            this.lciProveedor.Location = new System.Drawing.Point(0, 26);
            this.lciProveedor.Name = "lciProveedor";
            this.lciProveedor.Size = new System.Drawing.Size(443, 26);
            this.lciProveedor.Text = "Proveedor:";
            this.lciProveedor.TextSize = new System.Drawing.Size(110, 16);
            //
            // lciEstado
            //
            this.lciEstado.Control = this.txtEstado;
            this.lciEstado.Location = new System.Drawing.Point(443, 26);
            this.lciEstado.Name = "lciEstado";
            this.lciEstado.Size = new System.Drawing.Size(443, 26);
            this.lciEstado.Text = "Estado:";
            this.lciEstado.TextSize = new System.Drawing.Size(110, 16);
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
            this.lciGridItems.Size = new System.Drawing.Size(886, 413);
            this.lciGridItems.Text = "Artículos a Recibir";
            this.lciGridItems.TextLocation = DevExpress.Utils.Locations.Top;
            this.lciGridItems.TextSize = new System.Drawing.Size(110, 16);
            //
            // frmRecepcionABM
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 677);
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "frmRecepcionABM";
            this.Text = "Recepciones";
            ((System.ComponentModel.ISupportInitialize)(this.pnlSuperior)).EndInit();
            this.pnlSuperior.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlInferior)).EndInit();
            this.pnlInferior.ResumeLayout(false);
            this.panelContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lkpCompra.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFecha.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProveedor.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEstado.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoObservaciones.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlHijo)).EndInit();
            this.layoutControlHijo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.RootHijo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCompra)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciFecha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciProveedor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEstado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciObservaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridItems)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit lkpCompra;
        private DevExpress.XtraEditors.TextEdit txtFecha;
        private DevExpress.XtraEditors.TextEdit txtProveedor;
        private DevExpress.XtraEditors.TextEdit txtEstado;
        private DevExpress.XtraEditors.MemoEdit memoObservaciones;
        private DevExpress.XtraGrid.GridControl gridItems;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewItems;

        // Variables del LayoutControl
        private DevExpress.XtraLayout.LayoutControl layoutControlHijo;
        private DevExpress.XtraLayout.LayoutControlGroup RootHijo;
        private DevExpress.XtraLayout.LayoutControlItem lciCompra;
        private DevExpress.XtraLayout.LayoutControlItem lciFecha;
        private DevExpress.XtraLayout.LayoutControlItem lciProveedor;
        private DevExpress.XtraLayout.LayoutControlItem lciEstado;
        private DevExpress.XtraLayout.LayoutControlItem lciObservaciones;
        private DevExpress.XtraLayout.LayoutControlItem lciGridItems;
    }
}
