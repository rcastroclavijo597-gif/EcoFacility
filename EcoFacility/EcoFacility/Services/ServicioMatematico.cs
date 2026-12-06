using System.ComponentModel;
using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Tools.Algoritmos;
using EcoFacility.Tools.Matematicas;

namespace EcoFacility.Services;

public class ResultadoFuncion
{
    public ParametrosConsumo Parametros { get; set; }
    public double Ocupacion { get; set; }
    public double Temperatura { get; set; }
    public double Valor { get; set; }
    public double GradienteO { get; set; }
    public double GradienteT { get; set; }
    public double NumericoO { get; set; }
    public double NumericoT { get; set; }
    public double Magnitud => Math.Sqrt(GradienteO * GradienteO + GradienteT * GradienteT);
}

public class AsignacionLagrange
{
    [DisplayName("Zona")] public string Zona { get; set; }
    [DisplayName("Tipo")] public string Tipo { get; set; }
    [DisplayName("Consumo actual (kWh)")] public double ConsumoKWh { get; set; }
    [DisplayName("Peso incomodidad (w)")] public double Peso { get; set; }
    [DisplayName("Reducción x (kWh)")] public double ReduccionKWh { get; set; }
    [DisplayName("Reducción (%)")] public double ReduccionPorcentaje { get; set; }
    [DisplayName("Consumo objetivo (kWh)")] public double ConsumoObjetivoKWh { get; set; }
    [DisplayName("Ahorro ($)")] public double AhorroPesos { get; set; }
}

public class ResultadoLagrange
{
    public int Dias { get; set; }
    public double Porcentaje { get; set; }
    public double Lambda { get; set; }
    public double ConsumoTotalKWh { get; set; }
    public double ReduccionObjetivoKWh { get; set; }
    public double SumaReduccionesKWh { get; set; }
    public double CostoIncomodidad { get; set; }
    public double AhorroTotalPesos { get; set; }
    public List<AsignacionLagrange> Asignaciones { get; set; } = new List<AsignacionLagrange>();
}

public class ResultadoIntegrales
{
    public double AreaNumerica { get; set; }
    public double AreaExacta { get; set; }
    public double VolumenNumerico { get; set; }
    public double VolumenExacto { get; set; }
    public double MasaAireKg { get; set; }
    public double EnergiaEnfriarAireKWh { get; set; }
    public double ConsumoClimaHoraKWh { get; set; }
    public double BtuRecomendados { get; set; }
    public double BtuInstalados { get; set; }
}

public class ResultadoEnergiaAcumulada
{
    public DateTime PrimerDia { get; set; }
    public int Dias { get; set; }
    public double Integral { get; set; }
    public double SumaDirecta { get; set; }
    public double Costo { get; set; }
    public double PromedioDiario { get; set; }
    public int HoraPico { get; set; }
    public double[] PerfilHorario { get; set; } = new double[24];
}

/// <summary>
/// MÓDULO MATEMÁTICO (Cálculo Multivariable): función de consumo, gradiente,
/// optimización con multiplicadores de Lagrange e integrales dobles y triples.
/// </summary>
public class ServicioMatematico
{
    // Propiedades físicas del aire
    public const double DensidadAireSuelo = 1.18;      // kg/m³ a nivel del piso
    public const double GradienteDensidad = 0.004;     // kg/m³ que disminuye por cada metro de altura
    public const double CalorEspecificoAire = 1.005;   // kJ/(kg·°C)
    public const double RenovacionesPorHora = 6;
    public const double CoeficienteRendimiento = 3;    // COP típico de un aire acondicionado
    public const double BtuPorM2ClimaCalido = 600;     // regla práctica para clima cálido
    public const double BtuPorWatt = 10;               // relación aproximada en equipos de 12.000 BTU ≈ 1.200 W

    private readonly ServicioConsumo _consumo;
    private readonly ServicioInstalacion _instalacion;
    private readonly Func<Configuracion> _configuracion;

    public ServicioMatematico(ServicioConsumo consumo, ServicioInstalacion instalacion, Func<Configuracion> configuracion)
    {
        _consumo = consumo;
        _instalacion = instalacion;
        _configuracion = configuracion;
    }

    // ===================== 1. Función multivariable y gradiente =====================

    public ResultadoFuncion EvaluarFuncion(Zona zona, double ocupacion, double temperatura)
    {
        if (zona == null) throw new DatosInvalidosException("Seleccione una zona.");
        if (ocupacion < 0 || ocupacion > 1) throw new DatosInvalidosException("La ocupación debe estar entre 0 y 1.");
        if (temperatura < 0 || temperatura > 50) throw new DatosInvalidosException("La temperatura debe estar entre 0 y 50 °C.");

        var p = ModeloConsumo.ObtenerParametros(zona);
        var (gradO, gradT) = ModeloConsumo.GradienteAnalitico(p, ocupacion, temperatura);
        var (numO, numT) = CalculoNumerico.GradienteNumerico((o, t) => ModeloConsumo.Evaluar(p, o, t), ocupacion, temperatura);

        return new ResultadoFuncion
        {
            Parametros = p,
            Ocupacion = ocupacion,
            Temperatura = temperatura,
            Valor = ModeloConsumo.Evaluar(p, ocupacion, temperatura),
            GradienteO = gradO,
            GradienteT = gradT,
            NumericoO = numO,
            NumericoT = numT
        };
    }

    // ===================== 2. Optimización con multiplicadores de Lagrange =====================

    /// <summary>Peso de incomodidad: qué tan "costoso" es para la universidad reducir consumo en ese tipo de zona.</summary>
    public static double PesoIncomodidad(TipoZona tipo) => tipo switch
    {
        TipoZona.Biblioteca => 3.0,
        TipoZona.Aula => 2.5,
        TipoZona.AulaAmplia => 2.5,
        TipoZona.Cafeteria => 2.0,
        TipoZona.Oficina => 1.5,
        TipoZona.Gimnasio => 1.2,
        TipoZona.SalonGrados => 1.0,
        _ => 2.0
    };

    /// <summary>
    /// Reparte una meta de reducción R entre las zonas minimizando la incomodidad:
    ///
    ///   Minimizar  C(x) = Σ wᵢ · xᵢ² / Eᵢ
    ///   Sujeto a   g(x) = Σ xᵢ − R = 0
    ///
    ///   L = Σ wᵢ xᵢ² / Eᵢ − λ (Σ xᵢ − R)
    ///   ∂L/∂xᵢ = 2 wᵢ xᵢ / Eᵢ − λ = 0   ⇒   xᵢ = λ Eᵢ / (2 wᵢ)
    ///   Σ xᵢ = R                        ⇒   λ = 2R / Σ (Eᵢ / wᵢ)
    ///
    /// Como w ≥ 1 y R ≤ 30 % del total, siempre se cumple xᵢ &lt; Eᵢ.
    /// </summary>
    public ResultadoLagrange OptimizarReduccion(double porcentaje, int dias)
    {
        if (porcentaje <= 0 || porcentaje > 30)
            throw new DatosInvalidosException("La meta de reducción debe estar entre 0,1 % y 30 %.");
        if (dias < 1 || dias > 60)
            throw new DatosInvalidosException("El periodo debe estar entre 1 y 60 días.");
        if (!_consumo.TieneDatos)
            throw new DatosInvalidosException("No hay lecturas registradas para optimizar.");

        DateTime fin = _consumo.FechaReferencia.AddHours(1);
        DateTime desde = fin.AddDays(-dias);

        var datos = new List<(Zona Zona, double E, double W)>();
        foreach (var zona in _instalacion.Zonas)
        {
            double energia = _consumo.ConsumoZona(zona.Id, desde, fin);
            if (energia > 0) datos.Add((zona, energia, PesoIncomodidad(zona.Tipo)));
        }
        if (datos.Count == 0)
            throw new DatosInvalidosException("No hay consumo en el periodo seleccionado.");

        double total = datos.Sum(d => d.E);
        double reduccion = total * porcentaje / 100.0;
        double sumaEsobreW = datos.Sum(d => d.E / d.W);
        double lambda = 2 * reduccion / sumaEsobreW;
        double tarifa = _configuracion().TarifaKWh;

        var resultado = new ResultadoLagrange
        {
            Dias = dias,
            Porcentaje = porcentaje,
            Lambda = lambda,
            ConsumoTotalKWh = total,
            ReduccionObjetivoKWh = reduccion,
            AhorroTotalPesos = reduccion * tarifa
        };

        foreach (var d in datos)
        {
            double x = lambda * d.E / (2 * d.W);
            resultado.SumaReduccionesKWh += x;
            resultado.CostoIncomodidad += d.W * x * x / d.E;
            resultado.Asignaciones.Add(new AsignacionLagrange
            {
                Zona = d.Zona.ToString(),
                Tipo = d.Zona.Tipo.ToString(),
                ConsumoKWh = Math.Round(d.E, 2),
                Peso = d.W,
                ReduccionKWh = Math.Round(x, 2),
                ReduccionPorcentaje = Math.Round(x / d.E * 100, 1),
                ConsumoObjetivoKWh = Math.Round(d.E - x, 2),
                AhorroPesos = Math.Round(x * tarifa, 0)
            });
        }

        Ordenamiento.QuickSort(resultado.Asignaciones, (a, b) => b.ReduccionKWh.CompareTo(a.ReduccionKWh));
        return resultado;
    }

    // ===================== 3. Integrales dobles y triples =====================

    /// <summary>
    /// Área = ∬_R dA, Volumen = ∭_E dV y masa de aire = ∭_E ρ(z) dV con ρ(z) = 1,18 − 0,004·z
    /// (el aire caliente sube, por eso es menos denso arriba).
    /// Energía para enfriar el aire: Q = m · cp · ΔT.
    /// </summary>
    public ResultadoIntegrales CalcularIntegralesZona(Zona zona, double deltaT)
    {
        if (zona == null) throw new DatosInvalidosException("Seleccione una zona.");
        if (deltaT <= 0 || deltaT > 30) throw new DatosInvalidosException("La diferencia de temperatura debe estar entre 0 y 30 °C.");

        double area = CalculoNumerico.IntegralDoble((x, y) => 1.0, 0, zona.Largo, 0, zona.Ancho, 60);
        double volumen = CalculoNumerico.IntegralTriple((x, y, z) => 1.0, 0, zona.Largo, 0, zona.Ancho, 0, zona.Alto, 30);
        double masa = CalculoNumerico.IntegralTriple((x, y, z) => DensidadAireSuelo - GradienteDensidad * z,
            0, zona.Largo, 0, zona.Ancho, 0, zona.Alto, 30);

        double energiaKJ = masa * CalorEspecificoAire * deltaT;
        double energiaKWh = energiaKJ / 3600.0;

        return new ResultadoIntegrales
        {
            AreaNumerica = area,
            AreaExacta = zona.Largo * zona.Ancho,
            VolumenNumerico = volumen,
            VolumenExacto = zona.Largo * zona.Ancho * zona.Alto,
            MasaAireKg = masa,
            EnergiaEnfriarAireKWh = energiaKWh,
            ConsumoClimaHoraKWh = energiaKWh * RenovacionesPorHora / CoeficienteRendimiento,
            BtuRecomendados = area * BtuPorM2ClimaCalido,
            BtuInstalados = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Climatizacion) * 1000 * BtuPorWatt
        };
    }

    /// <summary>
    /// Energía acumulada como integral doble de la superficie P(día, hora):
    ///   E = ∫ ∫ P(d, h) dh dd  ≈  Σ Σ P(dᵢ, hⱼ) · Δh · Δd   (regla del punto medio, Δh = 1 h, Δd = 1 día)
    /// Cada lectura horaria representa el punto medio de su hora.
    /// </summary>
    public ResultadoEnergiaAcumulada EnergiaAcumulada(int? zonaId, int dias)
    {
        if (dias < 1 || dias > 60) throw new DatosInvalidosException("El periodo debe estar entre 1 y 60 días.");
        if (!_consumo.TieneDatos) throw new DatosInvalidosException("No hay lecturas registradas.");

        DateTime primerDia = _consumo.FechaReferencia.Date.AddDays(-(dias - 1));
        double[,] matriz = _consumo.MatrizDiaHora(zonaId, primerDia, dias);
        double integral = CalculoNumerico.IntegralDobleDatos(matriz, 1.0, 1.0);

        var resultado = new ResultadoEnergiaAcumulada
        {
            PrimerDia = primerDia,
            Dias = dias,
            Integral = integral,
            Costo = integral * _configuracion().TarifaKWh,
            PromedioDiario = integral / dias
        };

        for (int d = 0; d < dias; d++)
            for (int h = 0; h < 24; h++)
            {
                resultado.SumaDirecta += matriz[d, h];
                resultado.PerfilHorario[h] += matriz[d, h];
            }

        int pico = 0;
        for (int h = 1; h < 24; h++)
            if (resultado.PerfilHorario[h] > resultado.PerfilHorario[pico]) pico = h;
        resultado.HoraPico = pico;
        return resultado;
    }
}
