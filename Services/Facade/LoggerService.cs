using Services.Domain;
using System;
using System.Diagnostics;
using Services.BLL.Services;

namespace Services.Facade
{
    public static class LoggerService
    {
        public static void WriteLog(Log log)
        {
            LoggerBLL.WriteLog(log);
        }

        public static void WriteException(Exception ex)
        {
            WriteException(ex, null);
        }

        public static void WriteException(Exception ex, string origen)
        {
            // ex.ToString() incluye tipo, mensaje, stack trace y todas las InnerException.
            string mensaje = string.IsNullOrEmpty(origen)
                ? ex.ToString()
                : $"Origen: {origen}{Environment.NewLine}{ex}";

            LoggerBLL.WriteLog(new Log(mensaje, string.Empty, TraceLevel.Error));
        }
    }
}
