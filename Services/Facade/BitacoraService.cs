using Services.BLL.Services;
using Services.Domain;
using Services.Domain.Enums;
using System.Diagnostics;

namespace Services.Facade
{
    /// <summary>
    /// Punto de entrada de la bitácora de actividad para las BLL (de Services y de negocio).
    /// Se llama con una línea después de confirmar la operación, igual que ex.Handle(this)
    /// para las excepciones. Nunca lanza excepciones.
    /// </summary>
    public static class BitacoraService
    {
        public static void Registrar(GlobalCliente sesion, E_ModulosBitacora modulo, E_AccionesBitacora accion,
            string detalle, TraceLevel nivel = TraceLevel.Info)
        {
            BitacoraBLL.Current.Registrar(sesion?.UsuarioLogin?.UserName, modulo, accion, detalle, nivel);
        }

        /// <summary>
        /// Para los casos sin sesión (login): se indica el nombre de usuario.
        /// </summary>
        public static void Registrar(string usuario, E_ModulosBitacora modulo, E_AccionesBitacora accion,
            string detalle, TraceLevel nivel = TraceLevel.Info)
        {
            BitacoraBLL.Current.Registrar(usuario, modulo, accion, detalle, nivel);
        }
    }
}
