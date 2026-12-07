using Domain.Enums;
using System;
using System.Collections.Generic;

namespace Domain
{
    public class Compra
    {
        public Guid IdCompra { get; set; }
        public int NroCompra { get; set; }
        public DateTime Fecha { get; set; }
        public E_EstadoCompra Estado { get; set; }
        public Guid IdProveedor { get; set; }
        public string Observaciones { get; set; }
        public decimal Total { get; set; }
        public List<CompraDetalle> Items { get; set; }

        public Compra()
        {
            IdCompra = Guid.Empty;
            NroCompra = 0;
            Fecha = DateTime.Now;
            Estado = E_EstadoCompra.Pendiente;
            IdProveedor = Guid.Empty;
            Observaciones = string.Empty;
            Total = 0;
            Items = new List<CompraDetalle>();
        }
    }
}
