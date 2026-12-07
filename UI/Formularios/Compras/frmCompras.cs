using BLL.Services;
using Domain.BLL;
using Domain.DTOs;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using UI.Formularios.Base;

namespace UI.Formularios.Compras
{
    public partial class frmCompras : frmBaseGrilla
    {
        public frmCompras(Services.Domain.GlobalCliente sesion) : base(sesion)
        {
        }

        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            this.Text = "Compras".Translate();
        }

        protected override void ConfigurarColumnas()
        {
            AgregarColumnas(
                CrearColumna(nameof(CompraDTO.IdCompra), "ID", visible: false),
                CrearColumna(nameof(CompraDTO.NroCompra), "Nº Compra".Translate()),
                CrearColumna(nameof(CompraDTO.Fecha), "Fecha".Translate()),
                CrearColumna(nameof(CompraDTO.DescripcionProveedor), "Proveedor".Translate()),
                CrearColumna(nameof(CompraDTO.Total), "Total".Translate()),
                CrearColumna(nameof(CompraDTO.Estado), "Estado".Translate())
            );
        }

        protected override void CargarPantalla()
        {
            var res = ComprasBLL.Current.ObtenerLista(new ReqComprasObtener(this.Sesion));
            EstablecerDataSource(res.Compras);
        }

        protected override void OnNuevoClick()
        {
            FormulariosManager.CompraABM();
        }

        protected override void OnDetalleClick()
        {
            var compra = ObtenerFilaSeleccionada<CompraDTO>();
            if (compra != null)
            {
                FormulariosManager.CompraABM(compra.IdCompra);
            }
        }

        public override void Update<T>(T value, object data = null)
        {
            base.Update(value, data);

            // Una recepción cambia el estado de la compra, así que también refresca esta grilla.
            if (E_FormsServicesValues.Compra.Equals(value) || E_FormsServicesValues.Recepcion.Equals(value))
            {
                CargarPantalla();
            }
        }
    }
}
