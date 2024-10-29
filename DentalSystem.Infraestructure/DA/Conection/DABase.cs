using DentalSystem.Cross.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.DA.Conection
{
    public class DABase<T> where T : class, IEntityBase<T>, new()
    {
        public DataSet GetById(int id)
        {
            try
            {
                return ConnManager.GetInstance.executeSp(typeof(T).Name + "_GetById", new List<ParametersInfo>() {
                    new ParametersInfo() { Name = "@id",Value=id,Type=SqlDbType.Int}
            });
            }
            catch { throw; };
        }

        public DataSet GetAll()
        {
            try { return ConnManager.GetInstance.executeSp(typeof(T).Name + "_GetAll", null); }
            catch { throw; };
        }

        public void Delete(int id)
        {
            try
            {
                ConnManager.GetInstance.executeSpNonQuery(typeof(T).Name + "_Delete", new List<ParametersInfo>() {
                    new ParametersInfo() { Name = "@id",Value=id,Type=SqlDbType.Int}
            });
            }
            catch { throw; };
        }


    }
}
