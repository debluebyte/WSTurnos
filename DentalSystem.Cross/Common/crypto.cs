using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Cross.Common
{
    public class crypto
    {
        #region Singleton
        private static crypto instance;

        public static crypto GetInstance
        {
            get
            {
                if (instance == null)
                    instance = new crypto();

                return instance;
            }
        }
        #endregion

        private string clave = "Dental*9731";

        // Función para cifrar una cadena.
        public string cifrar(string cadena)
        {

            byte[] llave; //Arreglo donde guardaremos la llave para el cifrado 3DES.

            byte[] arreglo = UTF8Encoding.UTF8.GetBytes(cadena); //Arreglo donde guardaremos la cadena descifrada.

            // Ciframos utilizando el Algoritmo MD5.
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            llave = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(clave));
            md5.Clear();

            //Ciframos utilizando el Algoritmo 3DES.
            TripleDESCryptoServiceProvider tripledes = new TripleDESCryptoServiceProvider();
            tripledes.Key = llave;
            tripledes.Mode = CipherMode.ECB;
            tripledes.Padding = PaddingMode.PKCS7;
            ICryptoTransform convertir = tripledes.CreateEncryptor(); // Iniciamos la conversión de la cadena
            byte[] resultado = convertir.TransformFinalBlock(arreglo, 0, arreglo.Length); //Arreglo de bytes donde guardaremos la cadena cifrada.
            tripledes.Clear();

            string resultadoCifrado = Convert.ToBase64String(resultado, 0, resultado.Length);

            resultadoCifrado = resultadoCifrado.Replace("/", "_").Replace("+", "-").Replace("=", ",");

            return resultadoCifrado; // Convertimos la cadena y la regresamos.
        }

        // Función para descifrar una cadena.
        public string descifrar(string cadena)
        {

            cadena = cadena.Replace("_", "/").Replace("-", "+").Replace(",", "=");

            byte[] llave;

            byte[] arreglo = Convert.FromBase64String(cadena); // Arreglo donde guardaremos la cadena descovertida.

            // Ciframos utilizando el Algoritmo MD5.
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            llave = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(clave));
            md5.Clear();

            //Ciframos utilizando el Algoritmo 3DES.
            TripleDESCryptoServiceProvider tripledes = new TripleDESCryptoServiceProvider();
            tripledes.Key = llave;
            tripledes.Mode = CipherMode.ECB;
            tripledes.Padding = PaddingMode.PKCS7;
            ICryptoTransform convertir = tripledes.CreateDecryptor();
            byte[] resultado = convertir.TransformFinalBlock(arreglo, 0, arreglo.Length);
            tripledes.Clear();

            string cadena_descifrada = UTF8Encoding.UTF8.GetString(resultado); // Obtenemos la cadena
            return cadena_descifrada; // Devolvemos la cadena
        }

        public string HashPassword(string password)
        {
            try
            {
                SHA1CryptoServiceProvider provider = new SHA1CryptoServiceProvider();

                byte[] data = System.Text.Encoding.ASCII.GetBytes(password);
                data = provider.ComputeHash(data);

                StringBuilder hashedPassword = new StringBuilder();
                string hexValue;

                foreach (byte bt in data)
                {
                    hexValue = bt.ToString("x2").ToUpper();
                    if (!String.IsNullOrEmpty(hexValue)
                        && hexValue.Length == 2
                        && String.Compare(hexValue.Substring(0, 1), "0") == 0)
                    {
                        hexValue = hexValue[1].ToString();
                    }
                    hashedPassword.Append(hexValue);
                }

                return hashedPassword.ToString();
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
