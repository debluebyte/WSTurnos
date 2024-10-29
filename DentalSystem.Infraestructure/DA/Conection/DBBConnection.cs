using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.DA.Conection
{
    public class DBBConnection
    {
        static DBBConnection _dbsConn = null;
        static SqlConnection _sqlConn = null;

        public DBBConnection() { }


        public static string GetConnectionString
        {
            get
            {
                try
                {
                    ConnectionStringSettingsCollection connections = ConfigurationManager.ConnectionStrings;
                    string _conn = connections[getActiveConn()].ConnectionString;
                    string _connDesencriptada = DentalSystem.Cross.Common.crypto.GetInstance.descifrar(_conn);
                    return _connDesencriptada;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public string GetConnectionString_Custom(string ConnectionName = "activeConn")
        {
            try
            {
                ConnectionStringSettingsCollection connections = ConfigurationManager.ConnectionStrings;
                string _conn = connections[getActiveConn(ConnectionName)].ConnectionString;
                string _connDesencriptada = DentalSystem.Cross.Common.crypto.GetInstance.descifrar(_conn);

                return _connDesencriptada;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static string getActiveConn(string ConnectionName = "activeConn")
        {
            return ConfigurationManager.AppSettings[ConnectionName];
            //return ConfigurationManager.AppSettings["activeConn"];
        }

    }
}
