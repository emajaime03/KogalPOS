using Domain;
using Services.Domain.Enums;
using System;

namespace DAL.Implementations.SqlServer.Mappers
{
    public sealed class RecepcionMapper
    {
        #region singleton
        private readonly static RecepcionMapper _instance = new RecepcionMapper();

        public static RecepcionMapper Current
        {
            get { return _instance; }
        }

        private RecepcionMapper() { }
        #endregion

        /// <summary>
        /// Columnas esperadas: IdRecepcion, NroRecepcion, IdCompra, Fecha, Estado, Observaciones
        /// </summary>
        public Recepcion Fill(object[] values)
        {
            Recepcion r = new Recepcion();
            r.IdRecepcion = Guid.Parse(values[0].ToString());
            r.NroRecepcion = Convert.ToInt32(values[1]);
            r.IdCompra = Guid.Parse(values[2].ToString());
            r.Fecha = Convert.ToDateTime(values[3]);
            r.Estado = (E_Estados)Convert.ToInt32(values[4]);
            r.Observaciones = values[5] == DBNull.Value ? string.Empty : values[5].ToString();

            return r;
        }
    }
}
