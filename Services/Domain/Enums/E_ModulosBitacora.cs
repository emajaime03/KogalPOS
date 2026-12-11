namespace Services.Domain.Enums
{
    /// <summary>
    /// Módulo del sistema al que pertenece una entrada de la bitácora.
    /// Se guarda como entero en Bitacora.Modulo: no cambiar los valores existentes.
    /// </summary>
    public enum E_ModulosBitacora
    {
        #region ADMIN
        Seguridad = 1,
        Usuarios = 2,
        Familias = 3,
        CopiasSeguridad = 4,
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
        Ventas = 63,
        #endregion
    }
}
