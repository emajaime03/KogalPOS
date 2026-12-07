using System;

namespace Domain.DTOs
{
    /// <summary>
    /// Línea de la orden de compra (grilla editable del ABM).
    /// </summary>
    public class CompraItemDTO
    {
        public Guid IdArticulo { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        /// <summary>Subtotal de la línea: Cantidad * PrecioUnitario.</summary>
        public decimal Subtotal => Cantidad * PrecioUnitario;

        public CompraItemDTO()
        {
            IdArticulo = Guid.Empty;
            Codigo = string.Empty;
            Descripcion = string.Empty;
            Cantidad = 0;
            PrecioUnitario = 0;
        }
    }
}
