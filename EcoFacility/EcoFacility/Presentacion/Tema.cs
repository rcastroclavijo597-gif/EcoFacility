using System.Globalization;
using EcoFacility.Domain.Consumo;

namespace EcoFacility.Presentacion
{
    public static class Tema
    {
        public static readonly Color Primario = Color.FromArgb(22, 101, 52);
        public static readonly Color PrimarioClaro = Color.FromArgb(220, 252, 231);
        public static readonly Color Fondo = Color.FromArgb(244, 246, 244);
        public static readonly Color Texto = Color.FromArgb(31, 41, 55);
        public static readonly Color TextoSecundario = Color.FromArgb(107, 114, 128);
        public static readonly Color Borde = Color.FromArgb(209, 213, 219);

        public static readonly Color Critica = Color.FromArgb(220, 38, 38);
        public static readonly Color Alta = Color.FromArgb(234, 88, 12);
        public static readonly Color Media = Color.FromArgb(202, 138, 4);
        public static readonly Color Exito = Color.FromArgb(22, 163, 74);

        public static readonly Font Subtitulo = new Font("Segoe UI Semibold", 10f);
        public static readonly Font Pequena = new Font("Segoe UI", 8.5f);
        public static readonly Font ValorGrande = new Font("Segoe UI", 18f, FontStyle.Bold);

        public static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-CO");

        public static string Kwh(double valor) => valor.ToString("N1", Cultura) + " kWh";
        public static string Pesos(double valor) => "$ " + valor.ToString("N0", Cultura);

        public static Color ColorNivel(NivelAlerta nivel)
        {
            switch (nivel)
            {
                case NivelAlerta.Critica: return Critica;
                case NivelAlerta.Alta: return Alta;
                default: return Media;
            }
        }

        public static Color Escala(double t)
        {
            if (double.IsNaN(t)) t = 0;
            t = Math.Clamp(t, 0, 1);

            Color desde, hasta;
            double u;
            if (t < 0.5)
            {
                desde = Color.FromArgb(34, 197, 94);
                hasta = Color.FromArgb(250, 204, 21);
                u = t / 0.5;
            }
            else
            {
                desde = Color.FromArgb(250, 204, 21);
                hasta = Color.FromArgb(239, 68, 68);
                u = (t - 0.5) / 0.5;
            }

            return Color.FromArgb(
                (int)(desde.R + (hasta.R - desde.R) * u),
                (int)(desde.G + (hasta.G - desde.G) * u),
                (int)(desde.B + (hasta.B - desde.B) * u));
        }
    }
}
