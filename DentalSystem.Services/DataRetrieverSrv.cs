using DentalSystem.Infraestructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Services
{
    public class DataRetrieverSrv
    {
        public string PresupuestoTextoTipo(int Centro, int Codigo)
            => new DataRetrieverRepo().PresupuestoTextoTipo(Centro, Codigo);

        public string PresupuestoRechazar(int Centro, int Codigo)
        {
            new DataRetrieverRepo().PresupuestoRechazar(Centro, Codigo);
            return "1";
        }
    }
}