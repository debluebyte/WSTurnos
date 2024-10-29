using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Cross.Domain
{
    public class WebServiceLog : IEntityBase<WebServiceLog>
    {
        public int Id { get; set; }

        public string MethodName { get; set; }

        public string Parameters { get; set; }

        public DateTime? ExecutionDate { get; set; }

        public bool? Success { get; set; }

        public string ErrorMessage { get; set; }
        public bool Active { get; set; }
    }
}