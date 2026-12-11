namespace Domain.DTOs.Reportes
{
    /// <summary>
    /// Fila del reporte "Compras por Proveedor": compras (órdenes de compra no anuladas) de un
    /// proveedor en el período, su costo y el tiempo promedio de entrega.
    /// </summary>
    public class FilaReporteProveedores
    {
        public string Proveedor { get; set; }

        /// <summary>
        /// CUIT como se guarda: 11 dígitos sin guiones.
        /// </summary>
        public string Cuit { get; set; }

        public int CantidadCompras { get; set; }

        /// <summary>
        /// Compras con una recepción activa.
        /// </summary>
        public int CantidadRecibidas { get; set; }

        /// <summary>
        /// Suma del total de las órdenes de compra (lo pedido).
        /// </summary>
        public decimal CostoTotal { get; set; }

        /// <summary>
        /// Días promedio entre la fecha de la orden de compra y la de su recepción, sólo sobre
        /// las compras recibidas. Null si ninguna fue recibida.
        /// </summary>
        public decimal? PromedioEntregaDias { get; set; }
    }
}
