using Domain;
using Services.DAL.Contracts;
using System;

namespace DAL.Contracts
{
    public interface IRecepcionRepository : IGenericRepository<Recepcion>
    {
        /// <summary>
        /// Recepción activa (no anulada) de una compra. Null si no tiene.
        /// Se usa para impedir que una compra se reciba dos veces.
        /// </summary>
        Recepcion GetActivaByCompra(Guid idCompra);
    }
}
