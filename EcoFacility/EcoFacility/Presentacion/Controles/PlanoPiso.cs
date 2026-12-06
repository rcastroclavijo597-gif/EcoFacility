using System.ComponentModel;
using EcoFacility.Domain.Instalaciones;

namespace EcoFacility.Presentacion.Controles
{
    public class PlanoPiso : Control
    {
        private List<Zona> _zonas = new List<Zona>();
        private Dictionary<int, double> _valores = new Dictionary<int, double>();
        private readonly Dictionary<int, RectangleF> _rectangulos = new Dictionary<int, RectangleF>();
        private double _maximo = 1;
        private string _subtitulo = string.Empty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Zona Seleccionada { get; private set; }

        public event EventHandler<Zona> ZonaSeleccionada;

        public PlanoPiso()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Font = Tema.Pequena;
            Cursor = Cursors.Hand;
        }

        public void Establecer(List<Zona> zonas, Dictionary<int, double> valores, string subtitulo)
        {
            _zonas = zonas ?? new List<Zona>();
            _valores = valores ?? new Dictionary<int, double>();
            _maximo = _valores.Count == 0 ? 1 : Math.Max(0.001, _valores.Values.Max());
            _subtitulo = subtitulo ?? string.Empty;
            if (Seleccionada != null && !_zonas.Contains(Seleccionada)) Seleccionada = null;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Dibujo.Preparar(g);
            _rectangulos.Clear();

            using (SolidBrush texto = new SolidBrush(Tema.Texto))
            using (SolidBrush gris = new SolidBrush(Tema.TextoSecundario))
            {
                g.DrawString(_subtitulo, Tema.Subtitulo, texto, 10, 8);

                if (_zonas.Count == 0)
                {
                    g.DrawString("No hay zonas en este piso.", Font, gris, 10, 40);
                    return;
                }

                double anchoMetros = _zonas.Max(z => z.X + z.Largo);
                double altoMetros = _zonas.Max(z => z.Y + z.Ancho);
                const float margen = 30, arriba = 50, abajo = 55;
                float escala = (float)Math.Min((Width - 2 * margen) / anchoMetros, (Height - arriba - abajo) / altoMetros);
                if (escala <= 0) return;

                foreach (Zona zona in _zonas)
                {
                    RectangleF r = new RectangleF(margen + (float)zona.X * escala, arriba + (float)zona.Y * escala,
                                                  (float)zona.Largo * escala, (float)zona.Ancho * escala);
                    _rectangulos[zona.Id] = r;

                    _valores.TryGetValue(zona.Id, out double valor);
                    using (SolidBrush relleno = new SolidBrush(Tema.Escala(valor / _maximo)))
                        g.FillRectangle(relleno, r);

                    bool seleccionada = ReferenceEquals(zona, Seleccionada);
                    using (Pen borde = new Pen(seleccionada ? Color.Black : Color.White, seleccionada ? 3f : 1.5f))
                        g.DrawRectangle(borde, r.X, r.Y, r.Width, r.Height);

                    string etiqueta = $"{zona.Codigo}\n{valor:N1} kWh";
                    SizeF medida = g.MeasureString(etiqueta, Font);
                    if (medida.Width < r.Width - 2 && medida.Height < r.Height - 2)
                        g.DrawString(etiqueta, Font, texto, r.X + (r.Width - medida.Width) / 2, r.Y + (r.Height - medida.Height) / 2);
                    else
                        g.DrawString(zona.Codigo, Font, texto, r.X + 2, r.Y + 2);
                }

                float yLeyenda = Height - abajo + 12;
                for (int i = 0; i < 100; i++)
                {
                    using (SolidBrush brocha = new SolidBrush(Tema.Escala(i / 99.0)))
                        g.FillRectangle(brocha, margen + i * 2, yLeyenda, 2, 12);
                }
                g.DrawString("0 kWh", Font, gris, margen, yLeyenda + 14);
                string textoMaximo = $"{_maximo:N1} kWh";
                g.DrawString(textoMaximo, Font, gris, margen + 200 - g.MeasureString(textoMaximo, Font).Width, yLeyenda + 14);
                g.DrawString($"Origen (0, 0) arriba a la izquierda · Plano de {anchoMetros:N1} m × {altoMetros:N1} m",
                             Font, gris, margen + 230, yLeyenda);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            foreach (Zona zona in _zonas)
            {
                if (_rectangulos.TryGetValue(zona.Id, out RectangleF r) && r.Contains(e.Location))
                {
                    Seleccionada = zona;
                    Invalidate();
                    ZonaSeleccionada?.Invoke(this, zona);
                    return;
                }
            }
        }
    }
}
