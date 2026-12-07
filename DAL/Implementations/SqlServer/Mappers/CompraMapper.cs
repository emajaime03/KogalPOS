using Domain;
using Domain.Enums;
using System;

namespace DAL.Implementations.SqlServer.Mappers
{
    public sealed class CompraMapper
    {
        #region singleton
        private readonly static CompraMapper _instance = new CompraMapper();

        public static CompraMapper Current
        {
            get { return _instance; }
        }

        private CompraMapper() { }
        #endregion

        /// <summary>
        /// Columnas esperadas: IdCompra, NroCompra, Fecha, Estado, IdProveedor, Observaciones, Total
        /// </summary>
        public Compra Fill(object[] values)
        {
            Compra c = new Compra();
            c.IdCompra = Guid.Parse(values[0].ToString());
            c.NroCompra = Convert.ToInt32(values[1]);
            c.Fecha = Convert.ToDateTime(values[2]);
            c.Estado = (E_EstadoCompra)Convert.ToInt32(values[3]);
            c.IdProveedor = Guid.Parse(values[4].ToString());
            c.Observaciones = values[5] == DBNull.Value ? string.Empty : values[5].ToString();
            c.Total = Convert.ToDecimal(values[6]);

            return c;
        }
    }
}
