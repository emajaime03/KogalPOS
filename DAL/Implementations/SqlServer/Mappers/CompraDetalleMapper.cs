using Domain;
using System;

namespace DAL.Implementations.SqlServer.Mappers
{
    public sealed class CompraDetalleMapper
    {
        #region singleton
        private readonly static CompraDetalleMapper _instance = new CompraDetalleMapper();

        public static CompraDetalleMapper Current
        {
            get { return _instance; }
        }

        private CompraDetalleMapper() { }
        #endregion

        /// <summary>
        /// Columnas esperadas: IdCompraDetalle, IdCompra, IdArticulo, Cantidad, PrecioUnitario, Subtotal
        /// </summary>
        public CompraDetalle Fill(object[] values)
        {
            CompraDetalle d = new CompraDetalle();
            d.IdCompraDetalle = Guid.Parse(values[0].ToString());
            d.IdCompra = Guid.Parse(values[1].ToString());
            d.IdArticulo = Guid.Parse(values[2].ToString());
            d.Cantidad = Convert.ToDecimal(values[3]);
            d.PrecioUnitario = Convert.ToDecimal(values[4]);
            d.Subtotal = Convert.ToDecimal(values[5]);

            return d;
        }
    }
}
