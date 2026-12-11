using Services.Domain;
using Services.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Services.DAL.Contracts
{
    public interface IBitacoraRepository
    {
        void Add(Bitacora obj);

        /// <summary>
        /// Devuelve las entradas entre fechaDesde (inclusive) y fechaHasta (exclusive),
        /// de la más nueva a la más vieja. Los filtros en null o vacíos no se aplican.
        /// </summary>
        List<Bitacora> Buscar(DateTime fechaDesde, DateTime fechaHasta, string usuario,
            E_ModulosBitacora? modulo, TraceLevel? nivel, string texto);
    }
}
