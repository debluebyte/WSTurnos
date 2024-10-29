using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Cross.Common
{
    public class ResponseInfo
    {
        public ResponseInfo()
        {
            this.Result = true;
            this.Message = string.Empty;
            this.Value = null;
            this.Error = null;
            this.HayError = false;
            this.UserName = "";
        }

        public string NumeroOrden { get; set; }
        public string preparadosSeleccionados { get; set; }

        public string UserName { get; set; }
        public bool Result { get; set; }
        public string Message { get; set; }
        public string Modulo { get; set; }
        public object Value { get; set; }
        public object Paciente { get; set; }
        public object Error { get; set; }
        public bool HayError { get; set; }

        public int PrescriptionId { get; set; }
        public bool RedirectToSupplierBudgetNew { get; set; }
        public int RedirectToSupplierBudgetEditId { get; set; }
    }

    public class ResponseInfo<T>
        where T : new()
    {
        public T Value { get; set; }

        public bool Result { get; set; }
        public string Message { get; set; }
        public string Modulo { get; set; }

        public string Error { get; set; }
        public bool HayError { get; set; }

    }
}
