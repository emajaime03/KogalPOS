using Domain;
using Domain.Enums;
using Services.DAL.Contracts;
using System;
using System.Collections.Generic;

namespace DAL.Contracts
{
    public interface ICompraRepository : IGenericRepository<Compra>
    {
        /// <summary>
        /// Compras en estado Enviada, es decir pendientes de recepción.
        /// </summary>
        List<Compra> GetEnviadas();

        /// <summary>
        /// Cambia únicamente el estado de la compra (transiciones del circuito).
        /// </summary>
        void ActualizarEstado(Guid idCompra, E_EstadoCompra estado);
    }
}
