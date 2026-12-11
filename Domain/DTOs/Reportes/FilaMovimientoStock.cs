using Domain.Enums;
using System;

namespace Domain.DTOs.Reportes
{
    /// <summary>
    /// Fila del reporte "Movimientos de Stock": un artículo de un movimiento activo.
    /// La base no guarda el origen del movimiento (venta, recepción o ajuste): sólo el tipo.
    /// </summary>
    public class FilaMovimientoStock
    {
        public DateTime Fecha { get; set; }
        public E_TipoMovimientoStock Tipo { get; set; }
        public string Codigo { get; set; }
        public string Articulo { get; set; }
        public decimal Cantidad { get; set; }
    }
}
