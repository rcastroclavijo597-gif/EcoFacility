using System.Globalization;

namespace EcoFacility.Tools
{
    public static class Csv
    {
        public const char Separador = ';';
        private const string FormatoFecha = "yyyy-MM-dd HH:mm";
        private static readonly CultureInfo Invariante = CultureInfo.InvariantCulture;

        public static string[] Partir(string linea, int camposEsperados)
        {
            string[] campos = linea.Split(Separador);
            if (campos.Length < camposEsperados)
                throw new FormatException($"se esperaban {camposEsperados} campos y hay {campos.Length}");
            return campos;
        }

        public static string Texto(string valor)
        {
            return (valor ?? string.Empty).Replace(Separador, ',').Replace('\n', ' ').Replace('\r', ' ');
        }

        public static string Numero(double valor) => valor.ToString(Invariante);
        public static double LeerDouble(string texto) => double.Parse(texto, Invariante);
        public static int LeerInt(string texto) => int.Parse(texto, Invariante);
        public static string Fecha(DateTime fecha) => fecha.ToString(FormatoFecha, Invariante);
        public static DateTime LeerFecha(string texto) => DateTime.ParseExact(texto, FormatoFecha, Invariante);
    }
}
