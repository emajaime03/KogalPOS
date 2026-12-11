namespace Services.Domain.Enums
{
    /// <summary>
    /// Acción registrada en la bitácora.
    /// Se guarda como entero en Bitacora.Accion: no cambiar los valores existentes.
    /// </summary>
    public enum E_AccionesBitacora
    {
        Login = 1,
        LoginFallido = 2,
        ErrorIntegridad = 3,
        CierreSesion = 4,
        Alta = 10,
        Modificacion = 11,
        Baja = 12,
        Restauracion = 13,
        Envio = 14,
        Anulacion = 15,
        Backup = 20,
        Restore = 21
    }
}
