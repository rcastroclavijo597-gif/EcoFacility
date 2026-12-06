using System.ComponentModel;
using System.Diagnostics;
using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Tools.Algoritmos;

namespace EcoFacility.Services;

/// <summary>Fila que se muestra en la tabla de históricos.</summary>
public class FilaHistorico
{
    [DisplayName("Fecha y hora")] public DateTime Fecha { get; set; }
    [DisplayName("Zona")] public string Zona { get; set; }
    [DisplayName("Ubicación")] public string Ubicacion { get; set; }
    [DisplayName("Tipo")] public string Tipo { get; set; }
    [DisplayName("Consumo (kWh)")] public double ConsumoKWh { get; set; }
    [DisplayName("Ocupación (%)")] public double OcupacionPct { get; set; }
    [DisplayName("Temperatura (°C)")] public double TemperaturaC { get; set; }
    [DisplayName("Costo ($)")] public double Costo { get; set; }
    [DisplayName("Clasificación")] public ClasificacionConsumo Clasificacion { get; set; }
}

public enum CriterioOrden { Fecha, Consumo, Zona, Temperatura, Ocupacion }
public enum AlgoritmoOrden { QuickSort, MergeSort }

/// <summary>
/// Búsqueda, ordenamiento y clasificación de históricos (Estructura de Datos).
/// </summary>
public class ServicioHistoricos
{
    private readonly ServicioConsumo _consumo;
    private readonly ServicioInstalacion _instalacion;
    private readonly Func<Configuracion> _configuracion;

    public ServicioHistoricos(ServicioConsumo consumo, ServicioInstalacion instalacion, Func<Configuracion> configuracion)
    {
        _consumo = consumo;
        _instalacion = instalacion;
        _configuracion = configuracion;
    }

    /// <summary>
    /// PROCESO ASÍNCRONO: arma las filas y las clasifica en segundo plano.
    /// El resultado sale ordenado por fecha (MergeSort, que es estable).
    /// </summary>
    public Task<List<FilaHistorico>> ConsultarAsync(int? zonaId, DateTime desde, DateTime hasta)
    {
        if (hasta <= desde)
            throw new DatosInvalidosException("La fecha final debe ser posterior a la fecha inicial.");

        double tarifa = _configuracion().TarifaKWh;
        var ids = zonaId.HasValue ? new List<int> { zonaId.Value } : _consumo.ZonasConDatos.ToList();

        // Se copian los datos en el hilo principal y se procesan en otro hilo.
        var paquetes = ids.Select(id =>
        {
            var zona = _instalacion.ObtenerZona(id);
            return new
            {
                Zona = zona,
                Nombre = zona?.ToString() ?? $"Zona eliminada (#{id})",
                Ubicacion = _instalacion.Ubicacion(id),
                Maximo = zona == null ? 0 : ModeloConsumo.ObtenerParametros(zona).MaximoKW,
                Lecturas = _consumo.LecturasEnRango(id, desde, hasta).ToList()
            };
        }).ToList();

        return Task.Run(() =>
        {
            var filas = new List<FilaHistorico>();
            foreach (var paquete in paquetes)
            {
                string tipo = paquete.Zona?.Tipo.ToString() ?? "-";
                foreach (var lectura in paquete.Lecturas)
                {
                    filas.Add(new FilaHistorico
                    {
                        Fecha = lectura.FechaHora,
                        Zona = paquete.Nombre,
                        Ubicacion = paquete.Ubicacion,
                        Tipo = tipo,
                        ConsumoKWh = lectura.ConsumoKWh,
                        OcupacionPct = Math.Round(lectura.Ocupacion * 100, 0),
                        TemperaturaC = lectura.TemperaturaC,
                        Costo = Math.Round(lectura.ConsumoKWh * tarifa, 0),
                        Clasificacion = Clasificar(lectura.ConsumoKWh, paquete.Maximo)
                    });
                }
            }
            return Ordenamiento.MergeSort(filas, (a, b) => a.Fecha.CompareTo(b.Fecha));
        });
    }

    /// <summary>
    /// Clasifica el consumo respecto a la potencia máxima de la zona:
    /// &lt; 25 % → Bajo, &lt; 70 % → Normal, en otro caso → Alto.
    /// </summary>
    public static ClasificacionConsumo Clasificar(double consumoKWh, double maximoKW)
    {
        if (maximoKW <= 0) return ClasificacionConsumo.Normal;
        double proporcion = consumoKWh / maximoKW;
        if (proporcion < 0.25) return ClasificacionConsumo.Bajo;
        if (proporcion < 0.70) return ClasificacionConsumo.Normal;
        return ClasificacionConsumo.Alto;
    }

    public static Dictionary<ClasificacionConsumo, int> ResumenClasificacion(IEnumerable<FilaHistorico> filas)
    {
        var resumen = new Dictionary<ClasificacionConsumo, int>
        {
            [ClasificacionConsumo.Bajo] = 0,
            [ClasificacionConsumo.Normal] = 0,
            [ClasificacionConsumo.Alto] = 0
        };
        foreach (var fila in filas)
            resumen[fila.Clasificacion]++;
        return resumen;
    }

    /// <summary>Ordena con el algoritmo elegido y mide el tiempo con Stopwatch.</summary>
    public (List<FilaHistorico> Resultado, double Milisegundos) Ordenar(List<FilaHistorico> filas,
        CriterioOrden criterio, AlgoritmoOrden algoritmo, bool descendente)
    {
        if (filas == null) throw new ArgumentNullException(nameof(filas));

        Comparison<FilaHistorico> comparar = criterio switch
        {
            CriterioOrden.Consumo => (a, b) => a.ConsumoKWh.CompareTo(b.ConsumoKWh),
            CriterioOrden.Zona => (a, b) => string.Compare(a.Zona, b.Zona, StringComparison.CurrentCulture),
            CriterioOrden.Temperatura => (a, b) => a.TemperaturaC.CompareTo(b.TemperaturaC),
            CriterioOrden.Ocupacion => (a, b) => a.OcupacionPct.CompareTo(b.OcupacionPct),
            _ => (a, b) => a.Fecha.CompareTo(b.Fecha)
        };

        if (descendente)
        {
            var ascendente = comparar;
            comparar = (a, b) => ascendente(b, a);
        }

        var cronometro = Stopwatch.StartNew();
        List<FilaHistorico> resultado;
        if (algoritmo == AlgoritmoOrden.QuickSort)
        {
            resultado = new List<FilaHistorico>(filas);
            Ordenamiento.QuickSort(resultado, comparar);
        }
        else
        {
            resultado = Ordenamiento.MergeSort(filas, comparar);
        }
        cronometro.Stop();
        return (resultado, cronometro.Elapsed.TotalMilliseconds);
    }

    /// <summary>Búsqueda binaria recursiva por fecha (la lista debe estar ordenada por fecha ascendente).</summary>
    public static int BuscarPorFecha(List<FilaHistorico> filasOrdenadas, DateTime fecha, out int comparaciones) =>
        Busqueda.LimiteInferior(filasOrdenadas, fecha, f => f.Fecha, out comparaciones);
}
