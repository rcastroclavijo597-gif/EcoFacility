using EcoFacility.Resources;

namespace EcoFacility.Presentation;

/// <summary>Las vistas que se refrescan al seleccionarlas o mientras corre el simulador.</summary>
public interface IActualizable
{
    void Actualizar();
    /// <summary>Si es verdadero, la vista se refresca cada segundo mientras llegan lecturas.</summary>
    bool ActualizarEnTiempoReal { get; }
}

/// <summary>Cuadros de diálogo estándar.</summary>
public static class Mensajes
{
    public static void Error(string mensaje) =>
        MessageBox.Show(mensaje, "EcoFacility - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void Advertencia(string mensaje) =>
        MessageBox.Show(mensaje, "EcoFacility", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Informacion(string mensaje) =>
        MessageBox.Show(mensaje, "EcoFacility", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirmar(string mensaje) =>
        MessageBox.Show(mensaje, "EcoFacility - Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}

/// <summary>Fábrica de controles con el estilo de la aplicación.</summary>
internal static class Ui
{
    public static Label Titulo(string texto) => new Label
    {
        Text = texto,
        AutoSize = true,
        Font = Tema.Titulo,
        ForeColor = Tema.Primario,
        Margin = new Padding(3, 8, 16, 3)
    };

    public static Label Etiqueta(string texto) => new Label
    {
        Text = texto,
        AutoSize = true,
        Font = Tema.Normal,
        ForeColor = Tema.Texto,
        Margin = new Padding(8, 11, 2, 3)
    };

    public static Label Nota(string texto) => new Label
    {
        Text = texto,
        AutoSize = true,
        Font = Tema.Pequena,
        ForeColor = Tema.TextoSecundario,
        Margin = new Padding(8, 12, 2, 3)
    };

    public static Button Boton(string texto, bool primario = true)
    {
        var boton = new Button
        {
            Text = texto,
            AutoSize = true,
            FlatStyle = FlatStyle.Flat,
            Font = Tema.Normal,
            Padding = new Padding(8, 2, 8, 2),
            Margin = new Padding(4, 6, 4, 4),
            Cursor = Cursors.Hand,
            BackColor = primario ? Tema.Primario : Color.White,
            ForeColor = primario ? Color.White : Tema.Primario,
            UseVisualStyleBackColor = false
        };
        boton.FlatAppearance.BorderColor = Tema.Primario;
        return boton;
    }

    public static ComboBox Combo(int ancho) => new ComboBox
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = ancho,
        Font = Tema.Normal,
        Margin = new Padding(3, 8, 8, 3)
    };

    public static NumericUpDown Numero(decimal minimo, decimal maximo, decimal valor, int decimales = 0, decimal incremento = 1) =>
        new NumericUpDown
        {
            Maximum = maximo,
            Minimum = minimo,
            DecimalPlaces = decimales,
            Increment = incremento,
            Value = valor,
            Width = 80,
            Font = Tema.Normal,
            Margin = new Padding(3, 8, 8, 3)
        };

    public static TextBox AreaTexto() => new TextBox
    {
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        Font = Tema.Monoespaciada,
        Dock = DockStyle.Fill,
        BackColor = Color.White,
        WordWrap = true,
        Margin = new Padding(4)
    };

    public static DataGridView Tabla()
    {
        var tabla = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            EnableHeadersVisualStyles = false,
            Font = Tema.Normal,
            Margin = new Padding(4)
        };
        tabla.ColumnHeadersDefaultCellStyle.BackColor = Tema.PrimarioClaro;
        tabla.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Texto;
        tabla.ColumnHeadersDefaultCellStyle.Font = Tema.Subtitulo;
        tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 247, 208);
        tabla.DefaultCellStyle.SelectionForeColor = Tema.Texto;
        return tabla;
    }

    /// <summary>Barra horizontal para filtros y botones.</summary>
    public static FlowLayoutPanel Barra() => new FlowLayoutPanel
    {
        Dock = DockStyle.Fill,
        WrapContents = false,
        AutoScroll = false,
        Margin = new Padding(0)
    };

    /// <summary>Tabla de diseño con filas de alto fijo (o -1 para ocupar el resto).</summary>
    public static TableLayoutPanel Filas(params int[] altos)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = altos.Length,
            Margin = new Padding(0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int alto in altos)
            panel.RowStyles.Add(alto < 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, alto));
        return panel;
    }

    /// <summary>Tabla de diseño con columnas por porcentaje.</summary>
    public static TableLayoutPanel Columnas(params float[] porcentajes)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = porcentajes.Length,
            RowCount = 1,
            Margin = new Padding(0)
        };
        foreach (float porcentaje in porcentajes)
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, porcentaje));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return panel;
    }

    /// <summary>Ejecuta una acción mostrando como advertencia los errores de negocio.</summary>
    public static void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (Domain.Excepciones.EcoFacilityException ex)
        {
            Mensajes.Advertencia(ex.Message);
        }
    }
}
