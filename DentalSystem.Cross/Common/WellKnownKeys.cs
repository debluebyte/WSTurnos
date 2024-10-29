using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Cross.Common
{
    public class WellKnownKeys
    {
        public struct SessionKeys
        {

            public const int CURRENT_ID_IVA105 = 13;
            public const int CURRENT_ID_IVA21 = 14;
            public const int CURRENT_ID_IVA27 = 15;

            public const string ACTION_RETURN_FIND_DERMATOLOGIST = "ACTION_RETURN_FIND_DERMATOLOGIST";
            public const string CONTROLLER_RETURN_FIND_DERMATOLOGIST = "CONTROLLER_RETURN_FIND_DERMATOLOGIST";

            public const string ID_CLIENT_FIND = "ID_CLIENT_FIND";
            public const string CURRENT_USER = "CURRENT_USER";
            public const string GENERIC_EXCEPTION = "GENERIC_EXCEPTION";
            public const string MODULO_QUE_DIO_ERROR = "MODULO_QUE_DIO_ERROR";
            public const string GRID_DATA_EXPORT = "GRID_DATA_EXPORT";
            public const string CURRENT_COMPANY = "CURRENT_COMPANY";
            public const string CLIENTSTATUS_LIST = "CLIENTSTATUS_LIST";
            public const string CATEGORIAIMPOSITIVA_LIST = "CATEGORIAIMPOSITIVA_LIST";
            public const string ACCESS_TICKET_WSFE = "ACCESS_TICKET_WSFE";
            public const string ACCESS_TICKET_PERCEPCION = "ACCESS_TICKET_PERCEPCION";
            public const string ACCESS_TICKET_ERROR = "ACCESS_TICKET_ERROR";
            public const string MODULES = "MODULES";
            public const string CERTIFICATE_DATA = "CERTIFICATE_DATA";
            public const string FACTURA_CABECERA = "FACTURA_CABECERA";
            public const string ERR_CRITICAL_DFA = "ERR_CRITICAL_DFA";

            public const string MOSTRAR_MENSAJE_BIENVENIDA = "MOSTRAR_MENSAJE_BIENVENIDA";

            public const string TIPO_DE_USUARIO = "TIPO_DE_USUARIO";

            public const string LISTADO_DE_PREPARADOS_SELECCIONADOS = "LISTADO_DE_PREPARADOS_SELECCIONADOS";
            public const string LISTADO_DE_DETALLES_SELECCIONADOS = "LISTADO_DE_DETALLES_SELECCIONADOS";
        }
        public struct DataManipulation
        {
            public struct Operation
            {
                public const string Add = "add";
                public const string Edit = "edit";
                public const string Delete = "del";
            }
            public struct Sorting
            {
                public const string Ascending = "asc";
                public const string Descending = "desc";
            }
        }

        public struct Resources
        {
            public struct Images
            {
                public const string Root = "../../Images/";
                public const string Common = Root + "Common/";
            }
            public struct Files
            {
                public const string Root = "../Files/";
            }
        }

        public struct UserTypesKeys
        {
            public const string USER_TYPE_ADMINISTRADOR = "Administrador";
            public const string USER_TYPE_EMPLEADO = "Empleado";
            public const string USER_TYPE_Cliente = "Cliente";
            public const string USER_TYPE_Proveedor = "Proveedor";
            public const string USER_TYPE_VENDEDOR = "Vendedor";
            public const string USER_TYPE_MARKETING = "Marketing";

            public const string USER_TYPE_Compras = "Compras";
            public const string USER_TYPE_Ventas = "Ventas";
            public const string USER_TYPE_Deposito = "Deposito";
        }
    }
}
