using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;

namespace EcoFacility.Services;

/// <summary>
/// Potencias (kW) de una zona agrupadas por categoría. Son los parámetros de la función de consumo.
/// </summary>
public readonly record struct ParametrosConsumo(double BaseKW, double IluminacionKW, double ElectronicaKW, double ClimatizacionKW)
{
    /// <summary>Consumo máximo teórico en una hora (ocupación 1 y temperatura máxima).</summary>
    public double MaximoKW => BaseKW + IluminacionKW + ElectronicaKW + ClimatizacionKW;
}

/// <summary>Copia inmutable de los datos que necesita el simulador (se usa desde otro hilo).</summary>
public record DatosSimulacionZona(int ZonaId, TipoZona Tipo, ParametrosConsumo Parametros);

/// <summary>
/// FUNCIÓN DE CONSUMO MULTIVARIABLE (Cálculo Multivariable).
///
///   E(o, T) = Pb + (Pl + Pe)·o + Pa·o·g(T)          [kWh consumidos en una hora]
///   g(T)    = (T − 22) / (34 − 22), limitado a [0, 1]
///
/// o  = ocupación (0 a 1)          T  = temperatura exterior (°C)
/// Pb = carga base (neveras + 3 % de equipos en espera)
/// Pl = iluminación   Pe = electrónica   Pa = climatización
///
/// Gradiente:  ∂E/∂o = Pl + Pe + Pa·g(T)
///             ∂E/∂T = Pa·o·g'(T),  g'(T) = 1/12 si 22 &lt; T &lt; 34, si no 0
/// </summary>
public static class ModeloConsumo
{
    public const double TemperaturaMinima = 22;
    public const double TemperaturaMaxima = 34;
    public const double FraccionEspera = 0.03;

    public static ParametrosConsumo ObtenerParametros(Zona zona)
    {
        if (zona == null) throw new ArgumentNullException(nameof(zona));

        double refrigeracion = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Refrigeracion);
        double iluminacion = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Iluminacion);
        double electronica = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Electronica);
        double climatizacion = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Climatizacion);
        double baseKw = refrigeracion + FraccionEspera * (iluminacion + electronica + climatizacion);

        return new ParametrosConsumo(baseKw, iluminacion, electronica, climatizacion);
    }

    /// <summary>g(T): qué tan exigido está el aire acondicionado según la temperatura.</summary>
    public static double FactorClima(double temperatura) =>
        Math.Clamp((temperatura - TemperaturaMinima) / (TemperaturaMaxima - TemperaturaMinima), 0, 1);

    /// <summary>Derivada g'(T).</summary>
    public static double DerivadaFactorClima(double temperatura) =>
        temperatura > TemperaturaMinima && temperatura < TemperaturaMaxima
            ? 1.0 / (TemperaturaMaxima - TemperaturaMinima)
            : 0;

    /// <summary>Evalúa E(o, T).</summary>
    public static double Evaluar(ParametrosConsumo p, double ocupacion, double temperatura) =>
        p.BaseKW
        + (p.IluminacionKW + p.ElectronicaKW) * ocupacion
        + p.ClimatizacionKW * ocupacion * FactorClima(temperatura);

    /// <summary>Gradiente analítico ∇E = (∂E/∂o, ∂E/∂T).</summary>
    public static (double DeDo, double DeDt) GradienteAnalitico(ParametrosConsumo p, double ocupacion, double temperatura)
    {
        double deDo = p.IluminacionKW + p.ElectronicaKW + p.ClimatizacionKW * FactorClima(temperatura);
        double deDt = p.ClimatizacionKW * ocupacion * DerivadaFactorClima(temperatura);
        return (deDo, deDt);
    }
}
