using BLL.Services;
using Domain.BLL;
using Domain.DTOs;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using UI.Formularios.Base;

namespace UI.Formularios.Recepciones
{
    public partial class frmRecepciones : frmBaseGrilla
    {
        public frmRecepciones(Services.Domain.GlobalCliente sesion) : base(sesion)
        {
        }

        protected override void ConfigurarTextos()
        {
            base.ConfigurarTextos();
            this.Text = "Recepciones".Translate();
        }

        protected override void ConfigurarColumnas()
        {
            AgregarColumnas(
                CrearColumna(nameof(RecepcionDTO.IdRecepcion), "ID", visible: false),
                CrearColumna(nameof(RecepcionDTO.NroRecepcion), "Nº Recepción".Translate()),
                CrearColumna(nameof(RecepcionDTO.Fecha), "Fecha".Translate()),
                CrearColumna(nameof(RecepcionDTO.NroCompra), "Nº Compra".Translate()),
                CrearColumna(nameof(RecepcionDTO.DescripcionProveedor), "Proveedor".Translate()),
                CrearColumna(nameof(RecepcionDTO.Estado), "Estado".Translate())
            );
        }

        protected override void CargarPantalla()
        {
            var res = RecepcionesBLL.Current.ObtenerLista(new ReqRecepcionesObtener(this.Sesion));
            EstablecerDataSource(res.Recepciones);
        }

        protected override void OnNuevoClick()
        {
            FormulariosManager.RecepcionABM();
        }

        protected override void OnDetalleClick()
        {
            var recepcion = ObtenerFilaSeleccionada<RecepcionDTO>();
            if (recepcion != null)
            {
                FormulariosManager.RecepcionABM(recepcion.IdRecepcion);
            }
        }

        public override void Update<T>(T value, object data = null)
        {
            base.Update(value, data);

            if (E_FormsServicesValues.Recepcion.Equals(value))
            {
                CargarPantalla();
            }
        }
    }
}
