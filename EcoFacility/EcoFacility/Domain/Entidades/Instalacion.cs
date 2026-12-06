using System.ComponentModel;
using System.Text.Json.Serialization;

namespace EcoFacility.Domain.Entidades;

/// <summary>
/// Raíz de la jerarquía física: Universidad → Bloques → Pisos → Zonas → Equipos.
/// </summary>
public class Instalacion
{
    private string _nombre = "Universidad";
    private string _sede = "Sede";
    private string _ciudad = "Ciudad";

    [Category("Datos generales"), DisplayName("Nombre")]
    public string Nombre { get => _nombre; set => _nombre = Validacion.Texto(value, "Nombre", 120); }

    [Category("Datos generales"), DisplayName("Sede")]
    public string Sede { get => _sede; set => _sede = Validacion.Texto(value, "Sede", 80); }

    [Category("Datos generales"), DisplayName("Ciudad")]
    public string Ciudad { get => _ciudad; set => _ciudad = Validacion.Texto(value, "Ciudad", 80); }

    [Browsable(false)]
    public List<Bloque> Bloques { get; set; } = new List<Bloque>();

    [JsonIgnore, Category("Calculado"), DisplayName("Cantidad de bloques")]
    public int CantidadBloques => Bloques.Count;

    public override string ToString() => $"{Nombre} - {Sede}";
}

public class Bloque
{
    private string _nombre = "Bloque";
    private string _descripcion = "";

    [Browsable(false)]
    public int Id { get; set; }

    [Category("Datos"), DisplayName("Nombre")]
    public string Nombre { get => _nombre; set => _nombre = Validacion.Texto(value, "Nombre del bloque", 60); }

    [Category("Datos"), DisplayName("Descripción")]
    public string Descripcion { get => _descripcion; set => _descripcion = value?.Trim() ?? ""; }

    [Browsable(false)]
    public List<Piso> Pisos { get; set; } = new List<Piso>();

    [JsonIgnore, Category("Calculado"), DisplayName("Cantidad de pisos")]
    public int CantidadPisos => Pisos.Count;

    public override string ToString() => Nombre;
}

public class Piso
{
    private int _numero = 1;
    private double _alturaEntrepiso = 3.5;

    [Category("Datos"), DisplayName("Número de piso")]
    public int Numero { get => _numero; set => _numero = Validacion.Rango(value, 1, 20, "Número de piso"); }

    [Category("Datos"), DisplayName("Altura de entrepiso (m)"), Description("Se usa para calcular la coordenada Z del piso.")]
    public double AlturaEntrepiso { get => _alturaEntrepiso; set => _alturaEntrepiso = Validacion.Rango(value, 2, 10, "Altura de entrepiso"); }

    [Browsable(false)]
    public List<Zona> Zonas { get; set; } = new List<Zona>();

    [JsonIgnore, Category("Calculado"), DisplayName("Cantidad de zonas")]
    public int CantidadZonas => Zonas.Count;

    /// <summary>Coordenada Z (altura del piso sobre el suelo) en metros.</summary>
    [JsonIgnore, Category("Calculado"), DisplayName("Coordenada Z (m)")]
    public double CoordenadaZ => (Numero - 1) * AlturaEntrepiso;

    public override string ToString() => $"Piso {Numero}";
}
