using System.ComponentModel;

namespace EcoFacility.Presentacion.Controles
{
    public class GraficoBarras : Control
    {
        private List<(string Etiqueta, double Valor)> _datos = new List<(string Etiqueta, double Valor)>();

        [Category("EcoFacility"), DefaultValue("")]
        public string Titulo { get; set; } = string.Empty;

        [Category("EcoFacility"), DefaultValue("")]
        public string Unidad { get; set; } = string.Empty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Color ColorBarra { get; set; } = Tema.Primario;

        public GraficoBarras()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Font = Tema.Pequena;
        }

        public void EstablecerDatos(List<(string Etiqueta, double Valor)> datos)
        {
            _datos = datos ?? new List<(string Etiqueta, double Valor)>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Dibujo.Preparar(g);
            Dibujo.Encabezado(g, Titulo, Unidad, Width, Font);

            using (SolidBrush texto = new SolidBrush(Tema.Texto))
            using (SolidBrush brocha = new SolidBrush(ColorBarra))
            {
                if (_datos.Count == 0)
                {
                    g.DrawString("Sin datos", Font, texto, 10, 40);
                    return;
                }

                RectangleF area = new RectangleF(60, 40, Width - 75, Height - 72);
                if (area.Width < 30 || area.Height < 30) return;

                double maximoEje = Dibujo.EscalaBonita(_datos.Max(d => d.Valor));
                Dibujo.Guias(g, area, maximoEje, Font);

                float anchoGrupo = area.Width / _datos.Count;
                float anchoBarra = Math.Max(2f, anchoGrupo * 0.65f);

                for (int i = 0; i < _datos.Count; i++)
                {
                    (string etiqueta, double valor) = _datos[i];
                    float alto = (float)(Math.Max(0, valor) / maximoEje * area.Height);
                    float x = area.Left + i * anchoGrupo + (anchoGrupo - anchoBarra) / 2;
                    g.FillRectangle(brocha, x, area.Bottom - alto, anchoBarra, alto);

                    string textoValor = valor.ToString(valor < 10 ? "N1" : "N0");
                    SizeF medidaValor = g.MeasureString(textoValor, Font);
                    if (medidaValor.Width <= anchoGrupo + 4)
                        g.DrawString(textoValor, Font, texto, x + anchoBarra / 2 - medidaValor.Width / 2, area.Bottom - alto - medidaValor.Height);

                    SizeF medidaEtiqueta = g.MeasureString(etiqueta, Font);
                    g.DrawString(etiqueta, Font, texto, area.Left + i * anchoGrupo + anchoGrupo / 2 - medidaEtiqueta.Width / 2, area.Bottom + 4);
                }
            }
        }
    }
}
