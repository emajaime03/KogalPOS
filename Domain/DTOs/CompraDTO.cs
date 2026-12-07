using Domain.Enums;
using System;
using System.Collections.Generic;

namespace Domain.DTOs
{
    /// <summary>
    /// Orden de compra enriquecida para listado y detalle.
    /// </summary>
    public class CompraDTO
    {
        public Guid IdCompra { get; set; }
        public int NroCompra { get; set; }
        public DateTime Fecha { get; set; }
        public E_EstadoCompra Estado { get; set; }
        public Guid IdProveedor { get; set; }
        public string DescripcionProveedor { get; set; }
        public string Observaciones { get; set; }
        public decimal Total { get; set; }
        public List<CompraItemDTO> Items { get; set; }

        public CompraDTO()
        {
            IdCompra = Guid.Empty;
            NroCompra = 0;
            Fecha = DateTime.Now;
            Estado = E_EstadoCompra.Pendiente;
            IdProveedor = Guid.Empty;
            DescripcionProveedor = string.Empty;
            Observaciones = string.Empty;
            Total = 0;
            Items = new List<CompraItemDTO>();
        }
    }
}
