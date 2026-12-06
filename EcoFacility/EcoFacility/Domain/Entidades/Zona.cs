using System.ComponentModel;
using System.Text.Json.Serialization;
using EcoFacility.Contracts;

namespace EcoFacility.Domain.Entidades;

/// <summary>
/// Espacio físico con medidor propio (aula, oficina, biblioteca...).
/// Tiene coordenadas en el plano del piso para la representación espacial.
/// </summary>
public class Zona : IEntidad
{
    private string _codigo = "ZONA";
    private string _nombre = "Zona";
    private double _largo = 8;
    private double _ancho = 6;
    private double _alto = 3;
    private double _x;
    private double _y;
    private int _capacidad = 30;

    [Browsable(false)]
    public int Id { get; set; }

    [Category("1. Identificación"), DisplayName("Código"), Description("Código único de la zona. También identifica su medidor.")]
    public string Codigo { get => _codigo; set => _codigo = Validacion.Texto(value, "Código", 20).ToUpperInvariant(); }

    [Category("1. Identificación"), DisplayName("Nombre")]
    public string Nombre { get => _nombre; set => _nombre = Validacion.Texto(value, "Nombre", 60); }

    [Category("1. Identificación"), DisplayName("Tipo de zona")]
    public TipoZona Tipo { get; set; }

    [Category("2. Dimensiones (m)"), DisplayName("Largo")]
    public double Largo { get => _largo; set => _largo = Validacion.Rango(value, 1, 100, "Largo"); }

    [Category("2. Dimensiones (m)"), DisplayName("Ancho")]
    public double Ancho { get => _ancho; set => _ancho = Validacion.Rango(value, 1, 100, "Ancho"); }

    [Category("2. Dimensiones (m)"), DisplayName("Alto")]
    public double Alto { get => _alto; set => _alto = Validacion.Rango(value, 2, 10, "Alto"); }

    [Category("3. Ubicación en el plano (m)"), DisplayName("Coordenada X"), Description("Esquina inferior izquierda de la zona en el plano del piso.")]
    public double X { get => _x; set => _x = Validacion.Rango(value, 0, 500, "Coordenada X"); }

    [Category("3. Ubicación en el plano (m)"), DisplayName("Coordenada Y")]
    public double Y { get => _y; set => _y = Validacion.Rango(value, 0, 500, "Coordenada Y"); }

    [Category("4. Uso"), DisplayName("Capacidad (personas)")]
    public int Capacidad { get => _capacidad; set => _capacidad = Validacion.Rango(value, 0, 1000, "Capacidad"); }

    [Browsable(false)]
    public List<Equipo> Equipos { get; set; } = new List<Equipo>();

    [JsonIgnore, Category("5. Calculado"), DisplayName("Medidor")]
    public string CodigoMedidor => "MED-" + Codigo;

    [JsonIgnore, Category("5. Calculado"), DisplayName("Área (m²)")]
    public double Area => Math.Round(Largo * Ancho, 2);

    [JsonIgnore, Category("5. Calculado"), DisplayName("Volumen (m³)")]
    public double Volumen => Math.Round(Largo * Ancho * Alto, 2);

    [JsonIgnore, Category("5. Calculado"), DisplayName("Potencia instalada (kW)")]
    public double PotenciaInstaladaKW => Math.Round(Equipos.Sum(e => e.PotenciaTotalW) / 1000.0, 3);

    [JsonIgnore, Category("5. Calculado"), DisplayName("Cantidad de equipos")]
    public int CantidadEquipos => Equipos.Sum(e => e.Cantidad);

    /// <summary>Suma la potencia (kW) de los equipos de una categoría.</summary>
    public double PotenciaPorCategoriaKW(CategoriaEquipo categoria) =>
        Equipos.Where(e => e.Categoria == categoria).Sum(e => e.PotenciaTotalW) / 1000.0;

    public override string ToString() => $"{Codigo} - {Nombre}";
}

/// <summary>Equipo eléctrico dentro de una zona (luminarias, aires, computadores...).</summary>
public class Equipo
{
    private string _nombre = "Equipo";
    private double _potenciaW = 100;
    private int _cantidad = 1;

    [Category("Datos"), DisplayName("Nombre")]
    public string Nombre { get => _nombre; set => _nombre = Validacion.Texto(value, "Nombre del equipo", 60); }

    [Category("Datos"), DisplayName("Categoría")]
    public CategoriaEquipo Categoria { get; set; }

    [Category("Datos"), DisplayName("Cantidad")]
    public int Cantidad { get => _cantidad; set => _cantidad = Validacion.Rango(value, 1, 500, "Cantidad"); }

    [Category("Eléctrico"), DisplayName("Potencia unitaria (W)")]
    public double PotenciaW { get => _potenciaW; set => _potenciaW = Validacion.Rango(value, 1, 20000, "Potencia"); }

    [JsonIgnore, Category("Eléctrico"), DisplayName("Potencia total (W)")]
    public double PotenciaTotalW => PotenciaW * Cantidad;

    public Equipo() { }

    public Equipo(string nombre, CategoriaEquipo categoria, double potenciaW, int cantidad)
    {
        Nombre = nombre;
        Categoria = categoria;
        PotenciaW = potenciaW;
        Cantidad = cantidad;
    }

    public override string ToString() => $"{Cantidad} x {Nombre} ({PotenciaW:N0} W)";
}
