using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Domain.Enums
{
    public enum E_Patentes
    {
        #region ADMIN
        Admin = 1,
        Bitacora = 2,
        #endregion

        #region COMPRAS
        Proveedores = 20,
        Compras = 21,
        Recepciones = 22,
        #endregion

        #region INVENTARIO
        Articulos = 40,
        AjustesStock = 41,
        Catalogos = 42,
        #endregion

        #region VENTAS
        Clientes = 60,
        ListasDePrecios = 61,
        PuntoDeVenta = 62,
        Ventas = 63,
        #endregion

        #region REPORTES
        ReporteVentas = 80,
        ReporteClientes = 81,
        ReporteProveedores = 82,
        ReporteStock = 83,
        #endregion
    }
}
