using DentalSystem.Cross.Domain;
using DentalSystem.Infraestructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Services
{
    public class WebServiceLogSrv
    {
        public int Create(WebServiceLog logEntry) => 
            new WebServiceLogRepo().Create(logEntry);

    }
}