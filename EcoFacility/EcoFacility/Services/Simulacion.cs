using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;

namespace EcoFacility.Services;

/// <summary>
/// Perfiles de ocupación típicos por hora (0 a 23) de un día entre semana.
/// La universidad abre de lunes a sábado de 6:00 a 22:00.
/// </summary>
public static class PerfilOcupacion
{
    private static readonly double[] Aula =
        { 0, 0, 0, 0, 0, 0, .30, .85, .90, .85, .80, .75, .30, .20, .80, .85, .80, .70, .65, .70, .65, .50, 0, 0 };
    private static readonly double[] Oficina =
        { 0, 0, 0, 0, 0, 0, .10, .60, .90, .90, .90, .80, .30, .40, .90, .90, .85, .60, .20, .05, 0, 0, 0, 0 };
    private static readonly double[] Biblioteca =
        { 0, 0, 0, 0, 0, 0, .10, .30, .50, .60, .60, .50, .40, .40, .60, .70, .70, .60, .50, .40, .30, .10, 0, 0 };
    private static readonly double[] SalonGrados =
        { 0, 0, 0, 0, 0, 0, 0, .05, .10, .10, .10, .05, 0, 0, .10, .10, .10, .05, .05, 0, 0, 0, 0, 0 };
    private static readonly double[] Cafeteria =
        { 0, 0, 0, 0, 0, 0, .50, .70, .50, .40, .50, .90, 1.0, .80, .40, .40, .50, .60, .60, .50, .30, .10, 0, 0 };
    private static readonly double[] Gimnasio =
        { 0, 0, 0, 0, 0, 0, .60, .50, .30, .20, .20, .20, .30, .20, .20, .30, .50, .80, .90, .80, .60, .30, 0, 0 };

    public static bool EstaAbierto(DateTime fecha, Configuracion configuracion)
    {
        if (fecha.DayOfWeek == DayOfWeek.Sunday) return false;
        if (fecha.DayOfWeek == DayOfWeek.Saturday && !configuracion.AbreSabados) return false;
        return fecha.Hour >= configuracion.HoraApertura && fecha.Hour < configuracion.HoraCierre;
    }

    public static double Ocupacion(TipoZona tipo, DateTime fecha, Random azar)
    {
        double[] perfil = tipo switch
        {
            TipoZona.Oficina => Oficina,
            TipoZona.Biblioteca => Biblioteca,
            TipoZona.SalonGrados => SalonGrados,
            TipoZona.Cafeteria => Cafeteria,
            TipoZona.Gimnasio => Gimnasio,
            _ => Aula
        };

        double ocupacion = perfil[fecha.Hour];
        if (fecha.DayOfWeek == DayOfWeek.Saturday) ocupacion *= 0.5;
        if (tipo == TipoZona.SalonGrados && azar.NextDouble() < 0.03) ocupacion = 0.9; // evento especial
        if (ocupacion <= 0) return 0;

        double ruido = (azar.NextDouble() - 0.5) * 0.3;
        return Math.Clamp(ocupacion + ruido, 0, 1);
    }
}

/// <summary>
/// Genera lecturas simuladas usando la misma función de consumo E(o, T) del módulo matemático.
/// Incluye anomalías aleatorias (equipos olvidados encendidos y picos) para disparar alertas.
/// </summary>
public class GeneradorLecturas
{
    private readonly Random _azar;

    public GeneradorLecturas(int? semilla = null)
    {
        _azar = semilla.HasValue ? new Random(semilla.Value) : new Random();
    }

    /// <summary>Temperatura típica de Aguachica: entre 23 °C (madrugada) y 33 °C (2 p. m.).</summary>
    public double Temperatura(DateTime fecha) =>
        28 + 5 * Math.Sin(Math.PI * (fecha.Hour - 8) / 12.0) + (_azar.NextDouble() - 0.5) * 2;

    public Lectura Generar(DatosSimulacionZona zona, DateTime fechaHora, Configuracion configuracion)
    {
        var p = zona.Parametros;
        double temperatura = Temperatura(fechaHora);
        bool abierto = PerfilOcupacion.EstaAbierto(fechaHora, configuracion);
        double ocupacion = abierto ? PerfilOcupacion.Ocupacion(zona.Tipo, fechaHora, _azar) : 0;
        double consumo = ModeloConsumo.Evaluar(p, ocupacion, temperatura);

        double evento = _azar.NextDouble();
        if (!abierto && evento < 0.008)
        {
            // Anomalía: luces y aires olvidados encendidos fuera de horario.
            double factor = 0.2 + _azar.NextDouble() * 0.6;
            consumo += (p.IluminacionKW + p.ClimatizacionKW) * factor;
        }
        else if (abierto && evento < 0.006)
        {
            // Anomalía: pico de consumo (equipo averiado o sobrecarga).
            consumo *= 1.3 + _azar.NextDouble() * 0.5;
        }

        consumo *= 1 + (_azar.NextDouble() - 0.5) * 0.06; // ruido del medidor ±3 %

        return new Lectura
        {
            ZonaId = zona.ZonaId,
            FechaHora = fechaHora,
            ConsumoKWh = Math.Round(consumo, 3),
            Ocupacion = Math.Round(ocupacion, 2),
            TemperaturaC = Math.Round(temperatura, 1)
        };
    }
}
