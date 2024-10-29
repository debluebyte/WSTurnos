using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.DA.Conection
{
    public class ParametersInfo
    {
        public ParametersInfo() { }
        public ParametersInfo(string argName, SqlDbType argType, object argValue)
        {
            try
            {
                Name = argName;
                Type = argType;
                Value = argValue;

            }
            catch (Exception ex) { throw ex; }
        }

        public string Name { get; set; }
        public SqlDbType Type { get; set; }
        public object Value { get; set; }
    }
}
