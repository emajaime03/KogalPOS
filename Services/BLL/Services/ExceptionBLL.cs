using Services.Facade;
using System;

namespace Services.BLL.Services
{
    internal static class ExceptionBLL
    {
        /// <summary>
        /// Registra la excepción completa (mensaje, stack trace e InnerException) en el log.
        /// No relanza: las BLL atrapan la excepción y devuelven un Res* con Success = false,
        /// así que relanzar acá rompería ese contrato y la excepción llegaría sin manejar a la UI.
        /// </summary>
        public static void Handle(Exception ex, object sender)
        {
            if (ex == null) return;

            string origen = sender?.GetType().FullName ?? "Desconocido";
            LoggerService.WriteException(ex, origen);
        }
    }
}
