using Domain.Enums;
using System;

namespace Domain.DTOs.Reportes
{
    /// <summary>
    /// Fila del reporte "Ventas por Período": una venta.
    /// </summary>
    public class FilaReporteVentas
    {
        public int NroVenta { get; set; }
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Nombre del cliente. Vacío si la venta es a Consumidor Final.
        /// </summary>
        public string Cliente { get; set; }

        public E_EstadoVenta Estado { get; set; }

        /// <summary>
        /// Total antes del descuento manual de la venta (Total + Descuento).
        /// </summary>
        public decimal Subtotal { get; set; }

        public decimal Descuento { get; set; }

        /// <summary>
        /// Total cobrado: ya tiene descontado el descuento.
        /// </summary>
        public decimal Total { get; set; }
    }
}
