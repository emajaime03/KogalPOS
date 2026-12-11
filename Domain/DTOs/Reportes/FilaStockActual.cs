namespace Domain.DTOs.Reportes
{
    /// <summary>
    /// Fila del reporte "Stock Actual": un artículo activo con su stock y sus catálogos.
    /// </summary>
    public class FilaStockActual
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// Catálogos activos del artículo, separados por coma. Vacío si no tiene.
        /// </summary>
        public string Catalogos { get; set; }

        public decimal StockActual { get; set; }
    }
}
