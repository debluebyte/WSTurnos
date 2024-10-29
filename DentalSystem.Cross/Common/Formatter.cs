using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace DentalSystem.Cross.Common
{
    public static class Formatter
    {
        public static class jSON
        {
            public static string ConvertToJSON(object obj)
            {
                string jSON = string.Empty;
                JavaScriptSerializer oSerializer = new JavaScriptSerializer();
                try
                {
                    /*
                        The value of the MaxJsonLength property applies only to the internal JavaScriptSerializer instance that is used by the
                        asynchronous communication layer to invoke Web services methods.
                    */
                    oSerializer.MaxJsonLength = Int32.MaxValue;
                    jSON = oSerializer.Serialize(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                return jSON;
            }
        }

        #region Text Format

        public static string ShortenText(string text, int length)
        {
            string shortened = text;
            if (text.Length > length)
            {
                shortened = text.Substring(0, length) + "..";
            }
            return shortened;
        }

        #endregion

        #region Image Conversion
        //public static class ByteArray
        //{
        //    public static byte[] imageToByteArray(System.Drawing.Image image, System.Drawing.Imaging.ImageFormat format)
        //    {
        //        MemoryStream ms = new MemoryStream();
        //        image.Save(ms, format);
        //        return ms.ToArray();
        //    }
        //    public static Image byteArrayToImage(byte[] byteArrayIn)
        //    {
        //        MemoryStream ms = new MemoryStream(byteArrayIn);
        //        Image returnImage = Image.FromStream(ms);
        //        return returnImage;
        //    }
        //}

        public static class Base64
        {
            public static string imageToBase64Encoding(byte[] image)
            {
                string base64Encoding = string.Empty;
                if (image != null)
                {
                    base64Encoding = Convert.ToBase64String(image);
                }
                return base64Encoding;
            }

            public static byte[] base64EncodingToImage(string base64Encoding)
            {
                byte[] image = new byte[] { };
                if (base64Encoding != null)
                {
                    image = Convert.FromBase64String(base64Encoding);
                }
                return image;
            }
        }
        #endregion

        #region Streams Conversion
        public static class IO_Stream
        {
            public static byte[] ToByteArray(Stream input)
            {
                byte[] buffer = new byte[input.Length];
                //byte[] buffer = new byte[16 * 1024];
                using (MemoryStream ms = new MemoryStream())
                {
                    int read;
                    while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        ms.Write(buffer, 0, read);
                    }
                    return ms.ToArray();
                }
            }
        }
        #endregion

        #region Exception Formatting
        public static class Exceptions
        {
            public static string GetAllInnerExceptions(Exception ex)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("{0}", ex.Message);
                while (ex.InnerException != null)
                {
                    sb.Append("|");
                    sb.AppendFormat("{0}", ex.Message);
                    ex = ex.InnerException;
                }
                return sb.ToString();
            }
        }

        #endregion

        #region Basic Types Conversion

        public static class BasicTypes
        {
            public static DateTime ParseDate(string value)
            {
                DateTime ret;
                if (!DateTime.TryParse(value, out ret))
                    ret = DateTime.MinValue; ;
                return ret;
            }
            public static float ParseFloat(string value)
            {
                float ret;
                if (!float.TryParse(value, out ret))
                    ret = -1;
                return ret;
            }
            public static Double ParseDouble(string value)
            {
                Double ret;
                if (!Double.TryParse(value, out ret))
                    ret = -1;
                return ret;
            }
            public static Int32 ParseInteger(string value)
            {
                Int32 ret;
                if (!Int32.TryParse(value, out ret))
                    ret = -1;
                return ret;
            }
            public static decimal ParseDecimal(string value)
            {
                try
                {
                    return Convert.ToDecimal(value, System.Globalization.CultureInfo.InvariantCulture);
                }
                catch (Exception) { throw; }
            }
            public static string ParseDecimal_DBS(string value)
            {
                try
                {
                    return decimal.Parse(value.Replace(",", "").Replace(".", CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator)).ToString();
                }
                catch (Exception) { throw; }
            }
        }
        #endregion
    }
}
