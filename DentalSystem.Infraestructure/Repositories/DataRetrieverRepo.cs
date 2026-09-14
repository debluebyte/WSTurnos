using DentalSystem.Cross.Domain;
using DentalSystem.Infraestructure.DA;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.Repositories
{
    public class DataRetrieverRepo
    {
        public string PresupuestoTextoTipo(int Centro, int Codigo)
        {
            using (DataSet ds = new DataRetrieverDA().PresupuestoTextoTipo(Centro, Codigo))
            {
                return ds.Tables[0].Rows[0].ItemArray[0].ToString();
            }
        }

        public void PresupuestoRechazar(int Centro, int Codigo) =>
            new DataRetrieverDA().PresupuestoRechazar(Centro, Codigo);
    }
}