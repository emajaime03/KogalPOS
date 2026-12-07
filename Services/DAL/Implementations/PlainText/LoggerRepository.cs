using System;
using Services.Domain;
using System.IO;
using Services.DAL.Contracts;

namespace Services.DAL.Implementations.PlainText
{
    internal class LoggerRepository : ILoggerRepository
    {
        #region Singleton
        private readonly static LoggerRepository _instance = new LoggerRepository();

        public static LoggerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        private LoggerRepository()
        {
            //Implement here the initialization code
        }
        #endregion

        private readonly string LoggerPath = ApplicationSettings.Current.LoggerPath;

        public void WriteLog(Log log)
        {
            try
            {
                WriteToFile(LoggerPath, FormatMessage(log));
            } catch { }
        }

        private string FormatMessage(Log log)
        {
            try
            {
                if (string.IsNullOrEmpty(log.Usuario))
                {
                    return $"{DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")} [LEVEL {log.TraceLevel.ToString()}] Mensaje: {log.Message}";
                } 

                return $"{DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")} [LEVEL {log.TraceLevel.ToString()}] User: {log.Usuario}, Mensaje: {log.Message}";
            } catch { }

            return "";
        }

        private void WriteToFile(string path, string message)
        {
            try
            {
                string carpeta = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(carpeta))
                    Directory.CreateDirectory(carpeta);

                using (StreamWriter str = new StreamWriter(path, true))
                {
                    str.WriteLine(message);
                }
            }
            catch (Exception ex)
            {
                // El logger no puede romper la aplicación, pero tampoco debe fallar en silencio:
                // se ve en la ventana Output de Visual Studio.
                System.Diagnostics.Debug.WriteLine($"[LoggerRepository] No se pudo escribir el log en '{path}': {ex.Message}");
                System.Diagnostics.Debug.WriteLine(message);
            }
        }
    }
}
