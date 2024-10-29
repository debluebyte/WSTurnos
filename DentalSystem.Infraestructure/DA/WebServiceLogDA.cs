using DentalSystem.Cross.Domain;
using DentalSystem.Infraestructure.DA.Conection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.DA
{
    internal class WebServiceLogDA : DABase<WebServiceLog>
    {
        public DataSet Insert(WebServiceLog logEntry)
        {
            try
            {
                List<ParametersInfo> pPar = new List<ParametersInfo>
                {
                    new ParametersInfo() { Name = "@MethodName",   Value = logEntry.MethodName,  Type=SqlDbType.VarChar },
                    new ParametersInfo() { Name = "@Parameters",   Value = logEntry.Parameters,  Type=SqlDbType.VarChar },
                    new ParametersInfo() { Name = "@ExecutionDate",Value = logEntry.ExecutionDate, Type=SqlDbType.DateTime },
                    new ParametersInfo() { Name = "@Success",      Value = logEntry.Success,     Type=SqlDbType.Bit },
                    new ParametersInfo() { Name = "@ErrorMessage", Value = logEntry.ErrorMessage,Type=SqlDbType.VarChar }
                };

                return new ConnManager().executeSp("WebServiceLog_Insert", pPar);
            }
            catch (Exception) { throw; }
        }

    }
}
