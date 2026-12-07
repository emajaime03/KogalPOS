using System;

namespace Domain
{
    public class RecepcionDetalle
    {
        public Guid IdRecepcionDetalle { get; set; }
        public Guid IdRecepcion { get; set; }
        public Guid IdArticulo { get; set; }
        public decimal Cantidad { get; set; }

        public RecepcionDetalle()
        {
            IdRecepcionDetalle = Guid.Empty;
            IdRecepcion = Guid.Empty;
            IdArticulo = Guid.Empty;
            Cantidad = 0;
        }
    }
}
