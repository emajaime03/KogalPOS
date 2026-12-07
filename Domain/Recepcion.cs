using Services.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Domain
{
    public class Recepcion
    {
        public Guid IdRecepcion { get; set; }
        public int NroRecepcion { get; set; }
        public Guid IdCompra { get; set; }
        public DateTime Fecha { get; set; }
        public E_Estados Estado { get; set; }
        public string Observaciones { get; set; }
        public List<RecepcionDetalle> Items { get; set; }

        public Recepcion()
        {
            IdRecepcion = Guid.Empty;
            NroRecepcion = 0;
            IdCompra = Guid.Empty;
            Fecha = DateTime.Now;
            Estado = E_Estados.Activo;
            Observaciones = string.Empty;
            Items = new List<RecepcionDetalle>();
        }
    }
}
