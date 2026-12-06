using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace EcoFacility.Presentacion.Controles
{
    internal static class Dibujo
    {
        public static double EscalaBonita(double maximo)
        {
            if (maximo <= 0 || double.IsNaN(maximo)) return 1;
            double exponente = Math.Pow(10, Math.Floor(Math.Log10(maximo)));
            double fraccion = maximo / exponente;
            double bonita = fraccion <= 1 ? 1 : fraccion <= 2 ? 2 : fraccion <= 5 ? 5 : 10;
            return bonita * exponente;
        }

        public static void Preparar(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static void Encabezado(Graphics g, string titulo, string unidad, int ancho, Font fuente)
        {
            using (SolidBrush texto = new SolidBrush(Tema.Texto))
            using (SolidBrush gris = new SolidBrush(Tema.TextoSecundario))
            {
                g.DrawString(titulo ?? string.Empty, Tema.Subtitulo, texto, 10, 8);
                if (!string.IsNullOrEmpty(unidad))
                {
                    SizeF medida = g.MeasureString(unidad, fuente);
                    g.DrawString(unidad, fuente, gris, ancho - medida.Width - 10, 11);
                }
            }
        }

        public static void Guias(Graphics g, RectangleF area, double maximoEje, Font fuente)
        {
            using (Pen lapiz = new Pen(Color.FromArgb(232, 234, 232)))
            using (SolidBrush gris = new SolidBrush(Tema.TextoSecundario))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float y = area.Bottom - area.Height * i / 4f;
                    g.DrawLine(lapiz, area.Left, y, area.Right, y);
                    string etiqueta = (maximoEje * i / 4).ToString(maximoEje < 10 ? "N1" : "N0");
                    SizeF medida = g.MeasureString(etiqueta, fuente);
                    g.DrawString(etiqueta, fuente, gris, area.Left - medida.Width - 4, y - medida.Height / 2);
                }
            }
        }
    }
}
