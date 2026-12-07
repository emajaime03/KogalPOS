using System;

namespace Domain.DTOs
{
    /// <summary>
    /// Línea de la recepción. CantidadPedida viene de la compra (solo lectura);
    /// Cantidad es lo que realmente llegó (editable, nunca mayor a lo pedido).
    /// </summary>
    public class RecepcionItemDTO
    {
        public Guid IdArticulo { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal CantidadPedida { get; set; }
        public decimal Cantidad { get; set; }

        public RecepcionItemDTO()
        {
            IdArticulo = Guid.Empty;
            Codigo = string.Empty;
            Descripcion = string.Empty;
            CantidadPedida = 0;
            Cantidad = 0;
        }
    }
}
