using Services.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Domain.DTOs
{
    /// <summary>
    /// Recepción enriquecida para listado y detalle.
    /// </summary>
    public class RecepcionDTO
    {
        public Guid IdRecepcion { get; set; }
        public int NroRecepcion { get; set; }
        public Guid IdCompra { get; set; }
        public int NroCompra { get; set; }
        public DateTime Fecha { get; set; }
        public E_Estados Estado { get; set; }
        public string DescripcionProveedor { get; set; }
        public string Observaciones { get; set; }
        public List<RecepcionItemDTO> Items { get; set; }

        public RecepcionDTO()
        {
            IdRecepcion = Guid.Empty;
            NroRecepcion = 0;
            IdCompra = Guid.Empty;
            NroCompra = 0;
            Fecha = DateTime.Now;
            Estado = E_Estados.Activo;
            DescripcionProveedor = string.Empty;
            Observaciones = string.Empty;
            Items = new List<RecepcionItemDTO>();
        }
    }
}
