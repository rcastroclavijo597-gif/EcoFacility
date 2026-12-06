using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using EcoFacility.Resources;

namespace EcoFacility.Presentation.Controles;

/// <summary>Utilidades de dibujo compartidas por las gráficas (hechas con GDI+, sin librerías externas).</summary>
internal static class Dibujo
{
    /// <summary>Redondea el máximo del eje a 1, 2, 5 o 10 × 10ⁿ.</summary>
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
        using var texto = new SolidBrush(Tema.Texto);
        using var gris = new SolidBrush(Tema.TextoSecundario);
        g.DrawString(titulo ?? "", Tema.Subtitulo, texto, 10, 8);
        if (!string.IsNullOrEmpty(unidad))
        {
            var medida = g.MeasureString(unidad, fuente);
            g.DrawString(unidad, fuente, gris, ancho - medida.Width - 10, 11);
        }
    }

    /// <summary>Dibuja 5 líneas guía horizontales con sus valores.</summary>
    public static void Guias(Graphics g, RectangleF area, double maximoEje, Font fuente)
    {
        using var lapiz = new Pen(Color.FromArgb(232, 234, 232));
        using var gris = new SolidBrush(Tema.TextoSecundario);
        for (int i = 0; i <= 4; i++)
        {
            float y = area.Bottom - area.Height * i / 4f;
            g.DrawLine(lapiz, area.Left, y, area.Right, y);
            string etiqueta = (maximoEje * i / 4).ToString(maximoEje < 10 ? "N1" : "N0");
            var medida = g.MeasureString(etiqueta, fuente);
            g.DrawString(etiqueta, fuente, gris, area.Left - medida.Width - 4, y - medida.Height / 2);
        }
    }

    public static string Recortar(Graphics g, string texto, Font fuente, float ancho)
    {
        if (string.IsNullOrEmpty(texto)) return "";
        if (g.MeasureString(texto, fuente).Width <= ancho) return texto;
        while (texto.Length > 1 && g.MeasureString(texto + "…", fuente).Width > ancho)
            texto = texto.Substring(0, texto.Length - 1);
        return texto + "…";
    }
}

/// <summary>Gráfica de barras verticales.</summary>
public class GraficoBarras : Control
{
    private List<(string Etiqueta, double Valor)> _datos = new List<(string Etiqueta, double Valor)>();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Titulo { get; set; } = "";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Unidad { get; set; } = "";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorBarra { get; set; } = Tema.Primario;

    public GraficoBarras()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = Color.White;
        Font = Tema.Pequena;
        Margin = new Padding(4);
    }

    public void EstablecerDatos(IEnumerable<(string Etiqueta, double Valor)> datos)
    {
        _datos = datos?.ToList() ?? new List<(string Etiqueta, double Valor)>();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        Dibujo.Preparar(g);
        Dibujo.Encabezado(g, Titulo, Unidad, Width, Font);

        using var texto = new SolidBrush(Tema.Texto);
        if (_datos.Count == 0)
        {
            g.DrawString("Sin datos", Font, texto, 10, 40);
            return;
        }

        var area = new RectangleF(55, 40, Width - 70, Height - 72);
        if (area.Width < 30 || area.Height < 30) return;

        double maximoEje = Dibujo.EscalaBonita(_datos.Max(d => d.Valor));
        Dibujo.Guias(g, area, maximoEje, Font);

        float anchoGrupo = area.Width / _datos.Count;
        float anchoBarra = Math.Max(2f, anchoGrupo * 0.65f);
        using var brocha = new SolidBrush(ColorBarra);

        for (int i = 0; i < _datos.Count; i++)
        {
            var dato = _datos[i];
            float alto = (float)(Math.Max(0, dato.Valor) / maximoEje * area.Height);
            float x = area.Left + i * anchoGrupo + (anchoGrupo - anchoBarra) / 2;
            g.FillRectangle(brocha, x, area.Bottom - alto, anchoBarra, alto);

            string valor = dato.Valor.ToString(dato.Valor < 10 ? "N1" : "N0");
            var medidaValor = g.MeasureString(valor, Font);
            if (medidaValor.Width <= anchoGrupo + 4)
                g.DrawString(valor, Font, texto, x + anchoBarra / 2 - medidaValor.Width / 2, area.Bottom - alto - medidaValor.Height);

            string etiqueta = Dibujo.Recortar(g, dato.Etiqueta, Font, anchoGrupo);
            var medidaEtiqueta = g.MeasureString(etiqueta, Font);
            g.DrawString(etiqueta, Font, texto, area.Left + i * anchoGrupo + anchoGrupo / 2 - medidaEtiqueta.Width / 2, area.Bottom + 4);
        }
    }
}

/// <summary>Gráfica de línea con área sombreada.</summary>
public class GraficoLineas : Control
{
    private List<(string Etiqueta, double Valor)> _datos = new List<(string Etiqueta, double Valor)>();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Titulo { get; set; } = "";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Unidad { get; set; } = "";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorLinea { get; set; } = Tema.Primario;

    public GraficoLineas()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = Color.White;
        Font = Tema.Pequena;
        Margin = new Padding(4);
    }

    public void EstablecerDatos(IEnumerable<(string Etiqueta, double Valor)> datos)
    {
        _datos = datos?.ToList() ?? new List<(string Etiqueta, double Valor)>();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        Dibujo.Preparar(g);
        Dibujo.Encabezado(g, Titulo, Unidad, Width, Font);

        using var gris = new SolidBrush(Tema.TextoSecundario);
        if (_datos.Count < 2)
        {
            g.DrawString("Sin datos suficientes", Font, gris, 10, 40);
            return;
        }

        var area = new RectangleF(55, 40, Width - 70, Height - 72);
        if (area.Width < 30 || area.Height < 30) return;

        double maximoEje = Dibujo.EscalaBonita(_datos.Max(d => d.Valor));
        Dibujo.Guias(g, area, maximoEje, Font);

        var puntos = new PointF[_datos.Count];
        for (int i = 0; i < _datos.Count; i++)
        {
            float x = area.Left + area.Width * i / (_datos.Count - 1);
            float y = area.Bottom - (float)(Math.Max(0, _datos[i].Valor) / maximoEje) * area.Height;
            puntos[i] = new PointF(x, y);
        }

        var poligono = new List<PointF>(puntos)
        {
            new PointF(puntos[^1].X, area.Bottom),
            new PointF(puntos[0].X, area.Bottom)
        };
        using (var relleno = new SolidBrush(Color.FromArgb(45, ColorLinea)))
            g.FillPolygon(relleno, poligono.ToArray());
        using (var lapiz = new Pen(ColorLinea, 2f))
            g.DrawLines(lapiz, puntos);

        int paso = Math.Max(1, _datos.Count / 8);
        for (int i = 0; i < _datos.Count; i += paso)
        {
            var medida = g.MeasureString(_datos[i].Etiqueta, Font);
            g.DrawString(_datos[i].Etiqueta, Font, gris, puntos[i].X - medida.Width / 2, area.Bottom + 4);
        }
    }
}

/// <summary>
/// Mapa de calor de una función de dos variables f(x, y): representa la superficie E(o, T).
/// </summary>
public class SuperficieCalor : Control
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<double, double, double> Funcion { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double XMin { get; set; } = 0;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double XMax { get; set; } = 1;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double YMin { get; set; } = 18;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double YMax { get; set; } = 38;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Titulo { get; set; } = "";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string EtiquetaX { get; set; } = "x";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string EtiquetaY { get; set; } = "y";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Unidad { get; set; } = "";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public PointF? Marcador { get; set; }

    public SuperficieCalor()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = Color.White;
        Font = Tema.Pequena;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        Dibujo.Preparar(g);
        Dibujo.Encabezado(g, Titulo, "", Width, Font);

        using var texto = new SolidBrush(Tema.Texto);
        if (Funcion == null)
        {
            g.DrawString("Seleccione una zona y presione Calcular.", Font, texto, 10, 40);
            return;
        }

        var area = new RectangleF(60, 40, Width - 160, Height - 90);
        if (area.Width < 40 || area.Height < 40) return;

        const int nx = 40, ny = 30;
        var valores = new double[nx, ny];
        double minimo = double.MaxValue, maximo = double.MinValue;
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < ny; j++)
            {
                double x = XMin + (XMax - XMin) * (i + 0.5) / nx;
                double y = YMin + (YMax - YMin) * (j + 0.5) / ny;
                double v = Funcion(x, y);
                valores[i, j] = v;
                minimo = Math.Min(minimo, v);
                maximo = Math.Max(maximo, v);
            }
        double rango = maximo - minimo;
        if (rango < 1e-12) rango = 1;

        float anchoCelda = area.Width / nx, altoCelda = area.Height / ny;
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < ny; j++)
            {
                using var brocha = new SolidBrush(Tema.Escala((valores[i, j] - minimo) / rango));
                g.FillRectangle(brocha, area.Left + i * anchoCelda, area.Bottom - (j + 1) * altoCelda, anchoCelda + 1, altoCelda + 1);
            }
        g.DrawRectangle(Pens.Gray, area.X, area.Y, area.Width, area.Height);

        for (int k = 0; k <= 4; k++)
        {
            double vx = XMin + (XMax - XMin) * k / 4;
            float px = area.Left + area.Width * k / 4;
            string tx = vx.ToString("0.##");
            var mx = g.MeasureString(tx, Font);
            g.DrawString(tx, Font, texto, px - mx.Width / 2, area.Bottom + 3);

            double vy = YMin + (YMax - YMin) * k / 4;
            float py = area.Bottom - area.Height * k / 4;
            string ty = vy.ToString("0.#");
            var my = g.MeasureString(ty, Font);
            g.DrawString(ty, Font, texto, area.Left - my.Width - 4, py - my.Height / 2);
        }

        var medidaX = g.MeasureString(EtiquetaX, Font);
        g.DrawString(EtiquetaX, Font, texto, area.Left + area.Width / 2 - medidaX.Width / 2, area.Bottom + 20);

        var estado = g.Save();
        var medidaY = g.MeasureString(EtiquetaY, Font);
        g.TranslateTransform(10, area.Top + area.Height / 2 + medidaY.Width / 2);
        g.RotateTransform(-90);
        g.DrawString(EtiquetaY, Font, texto, 0, 0);
        g.Restore(estado);

        if (Marcador.HasValue)
        {
            var m = Marcador.Value;
            float cx = area.Left + (float)((m.X - XMin) / (XMax - XMin)) * area.Width;
            float cy = area.Bottom - (float)((m.Y - YMin) / (YMax - YMin)) * area.Height;
            g.FillEllipse(Brushes.White, cx - 6, cy - 6, 12, 12);
            using var lapiz = new Pen(Color.Black, 2);
            g.DrawEllipse(lapiz, cx - 6, cy - 6, 12, 12);
        }

        float lx = area.Right + 24;
        for (int k = 0; k < 100; k++)
        {
            using var brocha = new SolidBrush(Tema.Escala(k / 99.0));
            g.FillRectangle(brocha, lx, area.Bottom - (k + 1) * area.Height / 100f, 16, area.Height / 100f + 1);
        }
        g.DrawString($"{maximo:N2} {Unidad}", Font, texto, lx + 20, area.Top - 6);
        g.DrawString($"{minimo:N2} {Unidad}", Font, texto, lx + 20, area.Bottom - 12);
    }
}

/// <summary>Tarjeta de indicador (KPI) del dashboard.</summary>
public class TarjetaIndicador : Panel
{
    private readonly Label _valor;
    private readonly Label _detalle;

    public TarjetaIndicador(string titulo)
    {
        BackColor = Color.White;
        Margin = new Padding(4);
        Padding = new Padding(12, 8, 8, 6);
        Dock = DockStyle.Fill;

        _detalle = new Label { Dock = DockStyle.Fill, Font = Tema.Pequena, ForeColor = Tema.TextoSecundario };
        _valor = new Label { Dock = DockStyle.Top, Height = 38, Font = Tema.ValorGrande, ForeColor = Tema.Primario, Text = "—" };
        var etiquetaTitulo = new Label { Dock = DockStyle.Top, Height = 22, Font = Tema.Subtitulo, ForeColor = Tema.Texto, Text = titulo };

        // El control con Dock = Fill se agrega primero; los de Dock = Top después (el último queda arriba).
        Controls.Add(_detalle);
        Controls.Add(_valor);
        Controls.Add(etiquetaTitulo);
    }

    public void Establecer(string valor, string detalle, Color? color = null)
    {
        _valor.Text = valor;
        _detalle.Text = detalle;
        _valor.ForeColor = color ?? Tema.Primario;
    }
}
