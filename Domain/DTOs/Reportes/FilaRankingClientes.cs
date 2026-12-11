namespace Domain.DTOs.Reportes
{
    /// <summary>
    /// Fila del reporte "Ranking de Clientes": lo comprado por un cliente en el período
    /// (sólo ventas cobradas; Consumidor Final no participa).
    /// </summary>
    public class FilaRankingClientes
    {
        public int Puesto { get; set; }
        public string Cliente { get; set; }

        /// <summary>
        /// Tipo y número de documento, por ejemplo "DNI 30123456". Vacío si no tiene.
        /// </summary>
        public string Documento { get; set; }

        public int CantidadCompras { get; set; }
        public decimal Total { get; set; }
        public decimal TicketPromedio { get; set; }

        /// <summary>
        /// Porcentaje del total comprado por todos los clientes en el período (0 a 100).
        /// </summary>
        public decimal Porcentaje { get; set; }
    }
}
