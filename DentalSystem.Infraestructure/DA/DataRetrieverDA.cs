using DentalSystem.Cross.Domain;
using DentalSystem.Infraestructure.DA.Conection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.DA
{
    internal class DataRetrieverDA
    {
        public DataSet PresupuestoTextoTipo(int Centro, int Codigo)
        {
            try
            {
                List<ParametersInfo> pPar = new List<ParametersInfo>
                {
                    new ParametersInfo() { Name = "@Centro",   Value = Centro,  Type=SqlDbType.Int },
                    new ParametersInfo() { Name = "@Codigo",   Value = Codigo,  Type=SqlDbType.Int }
                };

                return new ConnManager().executeSp("SP_PresupuestoTextoTipo", pPar);
            }
            catch (Exception) { throw; }
        }

        public void PresupuestoRechazar(int Centro, int Codigo)
        {
            try
            {
                List<ParametersInfo> pPar = new List<ParametersInfo>
                {
                    new ParametersInfo() { Name = "@Centro",   Value = Centro,  Type=SqlDbType.Int },
                    new ParametersInfo() { Name = "@Codigo",   Value = Codigo,  Type=SqlDbType.Int }
                };

                new ConnManager().executeSp("SP_PresupuestoRechazar", pPar);
            }
            catch (Exception) { throw; }
        }
    }
}