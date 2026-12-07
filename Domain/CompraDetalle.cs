using System;

namespace Domain
{
    public class CompraDetalle
    {
        public Guid IdCompraDetalle { get; set; }
        public Guid IdCompra { get; set; }
        public Guid IdArticulo { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }

        public CompraDetalle()
        {
            IdCompraDetalle = Guid.Empty;
            IdCompra = Guid.Empty;
            IdArticulo = Guid.Empty;
            Cantidad = 0;
            PrecioUnitario = 0;
            Subtotal = 0;
        }
    }
}
