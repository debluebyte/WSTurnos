using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.DA.Conection
{
    public class ConnManager
    {
        private static ConnManager instance;
        public static ConnManager GetInstance
        {
            get
            {
                if (instance == null)
                    instance = new ConnManager();

                return instance;
            }
        }

        #region Private Functions
        private SqlParameter[] parametersAdd(List<ParametersInfo> argParameters)
        {
            try
            {
                List<SqlParameter> list = new List<SqlParameter>();
                int pCharPos = 0;
                foreach (ParametersInfo argPar in argParameters)
                {
                    pCharPos = argPar.Name.IndexOf("@");

                    if (pCharPos < 0) { argPar.Name = "@" + argPar.Name; }
                    list.Add(new SqlParameter(argPar.Name, argPar.Value));
                }

                return list.ToArray();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static void setParameters(SqlParameterCollection commandParameters, IDictionary<string, object> parameters, bool isStructured = false)
        {
            Func<string, object, SqlParameter> newParameterFunc = (key, value) =>
            {
                var parameter = new SqlParameter();
                parameter.Value = parameters[key] ?? DBNull.Value;
                parameter.ParameterName = $"@{key}";
                if (isStructured) parameter.SqlDbType = SqlDbType.Structured;
                return parameter;
            };

            foreach (var key in parameters.Keys)
                commandParameters.Add(newParameterFunc(key, parameters[key]));
        }
        #endregion

        #region Public functions
        public DataSet executeSp(string argProcedureName, List<ParametersInfo> argParameters, string ConnectionName = "activeConn")
        {
            SqlDataAdapter pSqlDa = new SqlDataAdapter();
            try
            {
                //using (SqlConnection connection = new SqlConnection(DBBConnection.GetConnectionString))
                using (SqlConnection connection = new SqlConnection(new DBBConnection().GetConnectionString_Custom(ConnectionName)))
                {
                    using (SqlCommand pSqlCommand = new SqlCommand(argProcedureName, connection))
                    {
                        DataSet pDataSet = new DataSet();
                        pSqlCommand.CommandTimeout = 30;
                        pSqlCommand.CommandType = CommandType.StoredProcedure;
                        if (!(argParameters == null))
                        {
                            pSqlCommand.Parameters.AddRange(parametersAdd(argParameters));
                        }

                        pSqlCommand.Connection.Open();
                        pSqlDa.SelectCommand = pSqlCommand;
                        pSqlDa.Fill(pDataSet);

                        return pDataSet;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public DataSet executeSp(string argProcedureName, List<ParametersInfo> argParameters, SqlTransaction transaction)
        {
            SqlDataAdapter pSqlDa = new SqlDataAdapter();
            try
            {
                SqlCommand pSqlCommand = new SqlCommand(argProcedureName, transaction.Connection);

                DataSet pDataSet = new DataSet();
                pSqlCommand.CommandTimeout = 30;
                pSqlCommand.CommandType = CommandType.StoredProcedure;
                if (!(argParameters == null))
                {
                    pSqlCommand.Parameters.AddRange(parametersAdd(argParameters));
                }

                pSqlCommand.Transaction = transaction;

                pSqlDa.SelectCommand = pSqlCommand;
                pSqlDa.Fill(pDataSet);

                return pDataSet;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void executeSpNonQuery(string argProcedureName, List<ParametersInfo> argParameters, string ConnectionName = "activeConn")
        {
            try
            {
                //using (SqlConnection connection = new SqlConnection(DBBConnection.GetConnectionString))
                using (SqlConnection connection = new SqlConnection(new DBBConnection().GetConnectionString_Custom(ConnectionName)))
                {
                    using (SqlCommand pSqlCommand = new SqlCommand(argProcedureName, connection))
                    {
                        pSqlCommand.CommandTimeout = 30;
                        pSqlCommand.CommandType = CommandType.StoredProcedure;

                        pSqlCommand.Parameters.AddRange(parametersAdd(argParameters));

                        pSqlCommand.Connection.Open();
                        pSqlCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void executeSpNonQuery(string argProcedureName, List<ParametersInfo> argParameters, SqlTransaction transaction)
        {
            try
            {
                SqlCommand pSqlCommand = new SqlCommand(argProcedureName, transaction.Connection);
                pSqlCommand.CommandTimeout = 30;
                pSqlCommand.CommandType = CommandType.StoredProcedure;

                pSqlCommand.Parameters.AddRange(parametersAdd(argParameters));
                pSqlCommand.Transaction = transaction;

                pSqlCommand.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public DataSet executeSql(string argProcedureName, string ConnectionName = "activeConn")
        {
            SqlDataAdapter pSqlDa = new SqlDataAdapter();
            try
            {
                //using (SqlConnection connection = new SqlConnection(DBBConnection.GetConnectionString))
                using (SqlConnection connection = new SqlConnection(new DBBConnection().GetConnectionString_Custom(ConnectionName)))
                {
                    using (SqlCommand pSqlCommand = new SqlCommand(argProcedureName, connection))
                    {
                        DataSet pDataSet = new DataSet();

                        //if (DBBConnection.GetInstance().sqlConn.State != ConnectionState.Open)
                        //    DBBConnection.GetInstance().sqlConn.Open();
                        pSqlDa.SelectCommand = pSqlCommand;

                        pSqlCommand.Connection.Open();
                        pSqlDa.Fill(pDataSet);

                        return pDataSet;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public SqlTransaction BeginTransaction()
        {
            SqlConnection connection = new SqlConnection(DBBConnection.GetConnectionString);
            connection.Open();

            return connection.BeginTransaction();
        }
        public void CommitTransaction(SqlTransaction transaction) { transaction.Commit(); }
        public void RollBackTransaction(SqlTransaction transaction) { transaction.Rollback(); }
        public void CloseTransaction(SqlTransaction transaction) { transaction.Dispose(); }


        #endregion
    }
}
