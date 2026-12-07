using Domain;
using System;

namespace DAL.Implementations.SqlServer.Mappers
{
    public sealed class RecepcionDetalleMapper
    {
        #region singleton
        private readonly static RecepcionDetalleMapper _instance = new RecepcionDetalleMapper();

        public static RecepcionDetalleMapper Current
        {
            get { return _instance; }
        }

        private RecepcionDetalleMapper() { }
        #endregion

        /// <summary>
        /// Columnas esperadas: IdRecepcionDetalle, IdRecepcion, IdArticulo, Cantidad
        /// </summary>
        public RecepcionDetalle Fill(object[] values)
        {
            RecepcionDetalle d = new RecepcionDetalle();
            d.IdRecepcionDetalle = Guid.Parse(values[0].ToString());
            d.IdRecepcion = Guid.Parse(values[1].ToString());
            d.IdArticulo = Guid.Parse(values[2].ToString());
            d.Cantidad = Convert.ToDecimal(values[3]);

            return d;
        }
    }
}
