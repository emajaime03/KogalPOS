using BLL.Services;
using Domain;
using Domain.BLL;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using UI.Formularios.Base;

namespace UI.Formularios.Proveedores
{
    public partial class frmProveedores : frmBaseGrilla
    {
        public frmProveedores(Services.Domain.GlobalCliente sesion) : base(sesion)
        {
            // El CUIT se guarda como 11 dígitos; en la grilla se muestra como en el ABM (XX-XXXXXXXX-X).
            gridView.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Column.FieldName == nameof(Proveedor.Cuit) && e.Value is string cuit && cuit.Length == 11)
                    e.DisplayText = cuit.Substring(0, 2) + "-" + cuit.Substring(2, 8) + "-" + cuit.Substring(10, 1);
            };
        }

        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            this.Text = "Proveedores".Translate();
        }

        protected override void ConfigurarColumnas()
        {
            AgregarColumnas(
                CrearColumna(nameof(Proveedor.IdProveedor), "ID", visible: false),
                CrearColumna(nameof(Proveedor.Estado), "Estado".Translate()),
                CrearColumna(nameof(Proveedor.Descripcion), "Descripción".Translate()),
                CrearColumna(nameof(Proveedor.Cuit), "CUIT".Translate()),
                CrearColumna(nameof(Proveedor.Email), "Email".Translate()),
                CrearColumna(nameof(Proveedor.Celular), "Celular".Translate())
            );
        }

        protected override void CargarPantalla()
        {
            var res = ProveedoresBLL.Current.ObtenerLista(new ReqProveedoresObtener(this.Sesion));
            EstablecerDataSource(res.Proveedores);
        }

        protected override void OnNuevoClick()
        {
            FormulariosManager.ProveedoresABM();
        }

        protected override void OnDetalleClick()
        {
            var proveedor = ObtenerFilaSeleccionada<Proveedor>();
            if (proveedor != null)
            {
                FormulariosManager.ProveedoresABM(proveedor.IdProveedor);
            }
        }

        public override void Update<T>(T value, object data = null)
        {
            base.Update(value, data);

            if (E_FormsServicesValues.Proveedor.Equals(value))
            {
                CargarPantalla();
            }
        }
    }
}
