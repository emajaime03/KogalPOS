using Services.Domain;
using Services.DAL.Contracts;

namespace Services.DAL.Factories
{
    internal sealed class LoggerFactory
    {
        #region Singleton
        private readonly static LoggerFactory _instance = new LoggerFactory();

        public static LoggerFactory Current
        {
            get
            {
                return _instance;
            }
        }

        private LoggerFactory()
        {
            //Implement here the initialization code
        }
        #endregion

        private int loggerPersistance = ApplicationSettings.Current.LoggerPersistance;

        /// <summary>
        /// Log técnico (errores y excepciones). Va siempre a archivo para poder registrarse
        /// aunque la base no esté disponible. La actividad de los usuarios va a la bitácora
        /// en base (BitacoraBLL).
        /// </summary>
        public ILoggerRepository Logger()
        {
            switch (loggerPersistance)
            {
                case (int)ELoggerPersistance.File:
                    return Implementations.PlainText.LoggerRepository.Current;
                default:
                    return null;
            }
        }
    }

    internal enum ELoggerPersistance
    {
        File
    }
}
