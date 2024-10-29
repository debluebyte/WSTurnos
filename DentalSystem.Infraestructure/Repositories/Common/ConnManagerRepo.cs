using DentalSystem.Infraestructure.DA.Conection;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.Repositories.Common
{
    public class ConnManagerRepo
    {
        public SqlTransaction BeginTransaction() => new ConnManager().BeginTransaction();
        public void CommitTransaction(SqlTransaction transaction) => new ConnManager().CommitTransaction(transaction);
        public void RollBackTransaction(SqlTransaction transaction) => new ConnManager().RollBackTransaction(transaction);
    }
}
