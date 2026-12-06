using EcoFacility.Domain.Entidades;

namespace EcoFacility.Services;

/// <summary>Indicadores de eficiencia y sostenibilidad para el dashboard (Fundamentos de Administración).</summary>
public class ResumenIndicadores
{
    public DateTime FechaReferencia { get; set; }
    public double ConsumoUltimaHoraKWh { get; set; }
    public double ConsumoHoyKWh { get; set; }
    public double Consumo30DiasKWh { get; set; }
    public double Costo30Dias { get; set; }
    public double AreaTotalM2 { get; set; }
    public double KWhPorM2 { get; set; }
    public double KWhPorEstudiante { get; set; }
    public double EmisionesKgCO2 { get; set; }
    public double ConsumoSemanaActual { get; set; }
    public double ConsumoSemanaAnterior { get; set; }
    public double MetaSemanalKWh { get; set; }
    public double AhorroKWh { get; set; }
    public double AhorroMetaKWh { get; set; }
    public double AvanceMetaPorcentaje { get; set; }
    public double Co2EvitadoKg { get; set; }
    public double PotenciaInstaladaKW { get; set; }
    /// <summary>Energía consumida / energía máxima posible (potencia instalada × horas) × 100.</summary>
    public double FactorCargaPorcentaje { get; set; }
    public int AlertasPendientes { get; set; }
}

public class ServicioIndicadores
{
    private readonly ServicioConsumo _consumo;
    private readonly ServicioInstalacion _instalacion;
    private readonly ServicioAlertas _alertas;
    private readonly Func<Configuracion> _configuracion;

    public ServicioIndicadores(ServicioConsumo consumo, ServicioInstalacion instalacion,
        ServicioAlertas alertas, Func<Configuracion> configuracion)
    {
        _consumo = consumo;
        _instalacion = instalacion;
        _alertas = alertas;
        _configuracion = configuracion;
    }

    public ResumenIndicadores Calcular()
    {
        var cfg = _configuracion();
        var r = new ResumenIndicadores { AlertasPendientes = _alertas.CantidadPendientes };
        var zonas = _instalacion.Zonas;
        r.PotenciaInstaladaKW = zonas.Sum(z => z.PotenciaInstaladaKW);
        r.AreaTotalM2 = zonas.Sum(z => z.Area);

        if (!_consumo.TieneDatos) return r;

        DateTime fin = _consumo.FechaReferencia.AddHours(1); // límite exclusivo
        r.FechaReferencia = _consumo.FechaReferencia;
        r.ConsumoUltimaHoraKWh = _consumo.ConsumoTotal(_consumo.FechaReferencia, fin);
        r.ConsumoHoyKWh = _consumo.ConsumoTotal(_consumo.FechaReferencia.Date, fin);
        r.Consumo30DiasKWh = _consumo.ConsumoTotal(fin.AddDays(-30), fin);
        r.Costo30Dias = r.Consumo30DiasKWh * cfg.TarifaKWh;
        r.KWhPorM2 = r.AreaTotalM2 > 0 ? r.Consumo30DiasKWh / r.AreaTotalM2 : 0;
        r.KWhPorEstudiante = r.Consumo30DiasKWh / cfg.EstudiantesMatriculados;
        r.EmisionesKgCO2 = r.Consumo30DiasKWh * cfg.FactorEmisionKgCO2;

        // Meta semanal: reducir X % respecto a la semana anterior.
        r.ConsumoSemanaActual = _consumo.ConsumoTotal(fin.AddDays(-7), fin);
        r.ConsumoSemanaAnterior = _consumo.ConsumoTotal(fin.AddDays(-14), fin.AddDays(-7));
        r.MetaSemanalKWh = r.ConsumoSemanaAnterior * (1 - cfg.MetaAhorroPorcentaje / 100.0);
        r.AhorroKWh = r.ConsumoSemanaAnterior - r.ConsumoSemanaActual;
        r.AhorroMetaKWh = r.ConsumoSemanaAnterior - r.MetaSemanalKWh;
        r.AvanceMetaPorcentaje = r.AhorroMetaKWh > 0 ? r.AhorroKWh / r.AhorroMetaKWh * 100 : 0;
        r.Co2EvitadoKg = Math.Max(0, r.AhorroKWh) * cfg.FactorEmisionKgCO2;

        double energiaMaxima = r.PotenciaInstaladaKW * 24 * 30;
        r.FactorCargaPorcentaje = energiaMaxima > 0 ? r.Consumo30DiasKWh / energiaMaxima * 100 : 0;
        return r;
    }
}
