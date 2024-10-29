using DentalSystem.Cross.Domain;
using DentalSystem.Infraestructure.DA;
using DentalSystem.Infraestructure.Repositories.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.Repositories
{
    public class WebServiceLogRepo : RepositoryBase<WebServiceLog>
    {
        public override WebServiceLog Map(System.Data.DataRow dr)
        {
            WebServiceLog obj = new WebServiceLog
            {
                Id = Convert.ToInt32(dr["Id"]),
                MethodName = dr["MethodName"].ToString(),
                Parameters = dr["Parameters"].ToString(),
                ExecutionDate = Convert.ToDateTime(dr["ExecutionDate"].ToString()),
                Success = Convert.ToBoolean(dr["Success"]),
                ErrorMessage = dr["ErrorMessage"].ToString()
            };

            return obj;
        }

        public int Create(WebServiceLog logEntry)
        {
            using (DataSet ds = new WebServiceLogDA().Insert(logEntry))
            {
                return int.Parse(ds.Tables[0].Rows[0].ItemArray[0].ToString());
            }
        }

    }
}