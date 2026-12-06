using System.ComponentModel;
using EcoFacility.Domain.Entidades;
using EcoFacility.Resources;

namespace EcoFacility.Presentation.Controles;

/// <summary>
/// REPRESENTACIÓN ESPACIAL: dibuja el plano de un piso a escala usando las coordenadas (X, Y)
/// y dimensiones de cada zona, coloreado según su consumo (mapa de calor). Al hacer clic se
/// selecciona la zona.
/// </summary>
public class PlanoPiso : Control
{
    private List<Zona> _zonas = new List<Zona>();
    private Dictionary<int, double> _valores = new Dictionary<int, double>();
    private readonly Dictionary<int, RectangleF> _rectangulos = new Dictionary<int, RectangleF>();
    private double _maximo = 1;
    private string _unidad = "";
    private string _subtitulo = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

    public void Establecer(IEnumerable<Zona> zonas, Dictionary<int, double> valores, double maximo, string unidad, string subtitulo)
    {
        _zonas = zonas?.ToList() ?? new List<Zona>();
        _valores = valores ?? new Dictionary<int, double>();
        _maximo = maximo <= 0 ? 1 : maximo;
        _unidad = unidad ?? "";
        _subtitulo = subtitulo ?? "";
        if (Seleccionada != null && !_zonas.Contains(Seleccionada)) Seleccionada = null;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        Dibujo.Preparar(g);
        _rectangulos.Clear();

        using var texto = new SolidBrush(Tema.Texto);
        using var gris = new SolidBrush(Tema.TextoSecundario);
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

        using (var contorno = new Pen(Tema.Borde, 2))
            g.DrawRectangle(contorno, margen - 6, arriba - 6, (float)anchoMetros * escala + 12, (float)altoMetros * escala + 12);

        foreach (var zona in _zonas)
        {
            var r = new RectangleF(margen + (float)zona.X * escala, arriba + (float)zona.Y * escala,
                                   (float)zona.Largo * escala, (float)zona.Ancho * escala);
            _rectangulos[zona.Id] = r;

            _valores.TryGetValue(zona.Id, out double valor);
            using (var relleno = new SolidBrush(Tema.Escala(valor / _maximo)))
                g.FillRectangle(relleno, r);

            bool seleccionada = ReferenceEquals(zona, Seleccionada);
            using (var borde = new Pen(seleccionada ? Color.Black : Color.White, seleccionada ? 3f : 1.5f))
                g.DrawRectangle(borde, r.X, r.Y, r.Width, r.Height);

            string etiqueta = $"{zona.Codigo}\n{valor:N2}";
            var medida = g.MeasureString(etiqueta, Font);
            if (medida.Width < r.Width - 2 && medida.Height < r.Height - 2)
                g.DrawString(etiqueta, Font, texto, r.X + (r.Width - medida.Width) / 2, r.Y + (r.Height - medida.Height) / 2);
            else if (g.MeasureString(zona.Codigo, Font).Width < r.Width - 2)
                g.DrawString(zona.Codigo, Font, texto, r.X + 2, r.Y + 2);
        }

        // Leyenda de colores
        float yLeyenda = Height - abajo + 12;
        for (int i = 0; i < 100; i++)
        {
            using var brocha = new SolidBrush(Tema.Escala(i / 99.0));
            g.FillRectangle(brocha, margen + i * 2, yLeyenda, 2, 12);
        }
        g.DrawString($"0 {_unidad}", Font, gris, margen, yLeyenda + 14);
        string textoMaximo = $"{_maximo:N2} {_unidad}";
        g.DrawString(textoMaximo, Font, gris, margen + 200 - g.MeasureString(textoMaximo, Font).Width, yLeyenda + 14);

        // Escala gráfica de 10 m
        float x0 = margen + 250, largo = 10 * escala;
        using (var lapiz = new Pen(Tema.Texto, 2))
        {
            g.DrawLine(lapiz, x0, yLeyenda + 6, x0 + largo, yLeyenda + 6);
            g.DrawLine(lapiz, x0, yLeyenda, x0, yLeyenda + 12);
            g.DrawLine(lapiz, x0 + largo, yLeyenda, x0 + largo, yLeyenda + 12);
        }
        g.DrawString("10 m", Font, gris, x0, yLeyenda + 14);
        g.DrawString($"Origen (0, 0) en la esquina superior izquierda · Plano {anchoMetros:N1} m × {altoMetros:N1} m",
            Font, gris, x0 + largo + 20, yLeyenda + 2);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        foreach (var zona in _zonas)
        {
            if (_rectangulos.TryGetValue(zona.Id, out var r) && r.Contains(e.Location))
            {
                Seleccionada = zona;
                Invalidate();
                ZonaSeleccionada?.Invoke(this, zona);
                return;
            }
        }
    }
}
