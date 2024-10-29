using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Cross.Common
{
    public class LogErrDRS
    {
        static log4net.ILog log;

        #region Singleton
        private static LogErrDRS instance;

        public static LogErrDRS GetInstance
        {
            get
            {
                if (instance == null)
                    instance = new LogErrDRS();

                if (log == null) InitializeLog();


                return instance;
            }
        }
        #endregion

        #region Log
        private static void InitializeLog()
        {
            try
            {
                if (log == null)
                {
                    log = log4net.LogManager.GetLogger("Log4DRS");
                    log4net.Config.XmlConfigurator.Configure();
                }
            }
            catch { }
        }

        public void err(string msg, string metodo, Exception e = null)
        {
            if (e != null)
            {
                msg += e.Message;

                //foreach (Exception ex in e.InnerException)
                //{
                //    msg += ex.InnerException;
                //}
                //while (e.InnerException != null)
                //    msg += e.InnerException;
            }

            log.Error("Metodo: " + metodo + " - Error: " + msg);
        }

        public void Debug(string msg, string metodo)
        {
            log.Debug("Metodo: " + metodo + " - Mensaje: " + msg);
        }

        public void Info(string msg, string metodo)
        {
            log.Info("Metodo: " + metodo + " - Mensaje: " + msg);
        }
        #endregion
    }
}
