using System.Security.Cryptography;
using System.Text;

namespace EcoFacility.Tools.Seguridad
{
    public static class HashSeguro
    {
        private const string Sal = "EcoFacility-UPC-Aguachica";

        public static string Calcular(string texto)
        {
            if (texto == null) throw new ArgumentNullException(nameof(texto));
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(Sal + texto));
            return Convert.ToHexString(bytes);
        }
    }
}
