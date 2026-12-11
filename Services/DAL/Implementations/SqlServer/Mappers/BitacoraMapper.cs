using Services.DAL.Contracts;
using Services.Domain;
using Services.Domain.Enums;
using System;
using System.Diagnostics;

namespace Services.DAL.Implementations.SqlServer.Mappers
{
    public sealed class BitacoraMapper : IObjectMapper<Bitacora>
    {
        #region singleton
        private readonly static BitacoraMapper _instance = new BitacoraMapper();

        public static BitacoraMapper Current
        {
            get
            {
                return _instance;
            }
        }

        private BitacoraMapper()
        {
        }
        #endregion

        /// <summary>
        /// Orden de columnas: IdBitacora, Fecha, Usuario, Modulo, Accion, Nivel, Detalle.
        /// </summary>
        public Bitacora Fill(object[] values)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.IdBitacora = Convert.ToInt64(values[0]);
            bitacora.Fecha = Convert.ToDateTime(values[1]);
            bitacora.Usuario = values[2].ToString();
            bitacora.Modulo = (E_ModulosBitacora)Convert.ToInt32(values[3]);
            bitacora.Accion = (E_AccionesBitacora)Convert.ToInt32(values[4]);
            bitacora.Nivel = (TraceLevel)Convert.ToInt32(values[5]);
            bitacora.Detalle = values[6].ToString();

            return bitacora;
        }
    }
}
