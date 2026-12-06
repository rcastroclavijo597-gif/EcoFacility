using EcoFacility.Contracts;
using EcoFacility.Domain.Entidades;
using EcoFacility.Tools.Algoritmos;

namespace EcoFacility.Services;

/// <summary>
/// Registra y consulta lecturas.
/// ESTRUCTURA SELECCIONADA: Dictionary&lt;zonaId, List&lt;Lectura&gt;&gt; (índice por medidor).
/// Cada lista queda ordenada por fecha, así un rango de fechas se ubica con
/// búsqueda binaria (O(log n)) en vez de recorrer todas las lecturas.
/// </summary>
public class ServicioConsumo
{
    private readonly IRepositorio<Lectura> _repositorio;
    private readonly Dictionary<int, List<Lectura>> _porZona = new Dictionary<int, List<Lectura>>();

    public ServicioConsumo(IRepositorio<Lectura> repositorio)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        foreach (var lectura in _repositorio.ObtenerTodos())
            AgregarAlIndice(lectura);
    }

    /// <summary>Fecha de la lectura más reciente (los indicadores se calculan respecto a ella).</summary>
    public DateTime FechaReferencia { get; private set; } = DateTime.MinValue;
    public bool TieneDatos => FechaReferencia != DateTime.MinValue;
    public int TotalLecturas => _repositorio.Contar();
    public IEnumerable<int> ZonasConDatos => _porZona.Keys;

    private void AgregarAlIndice(Lectura lectura)
    {
        if (!_porZona.TryGetValue(lectura.ZonaId, out var lista))
        {
            lista = new List<Lectura>();
            _porZona[lectura.ZonaId] = lista;
        }

        if (lista.Count > 0 && lista[^1].FechaHora > lectura.FechaHora)
        {
            // Llega desordenada: se inserta en su posición usando búsqueda binaria.
            int posicion = Busqueda.LimiteInferior(lista, lectura.FechaHora, l => l.FechaHora);
            lista.Insert(posicion, lectura);
        }
        else
        {
            lista.Add(lectura);
        }

        if (lectura.FechaHora > FechaReferencia)
            FechaReferencia = lectura.FechaHora;
    }

    public void Registrar(Lectura lectura)
    {
        if (lectura == null) throw new ArgumentNullException(nameof(lectura));
        _repositorio.Agregar(lectura);
        AgregarAlIndice(lectura);
    }

    public void RegistrarVarias(IEnumerable<Lectura> lecturas)
    {
        var lista = lecturas.ToList();
        _repositorio.AgregarVarios(lista);
        foreach (var lectura in lista)
            AgregarAlIndice(lectura);
    }

    public void Limpiar()
    {
        _repositorio.Limpiar();
        _porZona.Clear();
        FechaReferencia = DateTime.MinValue;
    }

    public Lectura UltimaLectura(int zonaId) =>
        _porZona.TryGetValue(zonaId, out var lista) && lista.Count > 0 ? lista[^1] : null;

    /// <summary>Lecturas de una zona en el intervalo [desde, hasta).</summary>
    public IEnumerable<Lectura> LecturasEnRango(int zonaId, DateTime desde, DateTime hasta)
    {
        if (!_porZona.TryGetValue(zonaId, out var lista)) yield break;

        int i = Busqueda.LimiteInferior(lista, desde, l => l.FechaHora);
        for (; i < lista.Count && lista[i].FechaHora < hasta; i++)
            yield return lista[i];
    }

    public double ConsumoZona(int zonaId, DateTime desde, DateTime hasta) =>
        LecturasEnRango(zonaId, desde, hasta).Sum(l => l.ConsumoKWh);

    public double ConsumoTotal(DateTime desde, DateTime hasta) =>
        _porZona.Keys.Sum(id => ConsumoZona(id, desde, hasta));

    /// <summary>Consumo total del campus por hora.</summary>
    public List<(DateTime Hora, double Consumo)> SerieHorariaTotal(DateTime desde, DateTime hasta)
    {
        var acumulado = new SortedDictionary<DateTime, double>();
        foreach (var id in _porZona.Keys)
            foreach (var lectura in LecturasEnRango(id, desde, hasta))
            {
                acumulado.TryGetValue(lectura.FechaHora, out double valor);
                acumulado[lectura.FechaHora] = valor + lectura.ConsumoKWh;
            }
        return acumulado.Select(par => (par.Key, par.Value)).ToList();
    }

    /// <summary>Consumo total del campus por día.</summary>
    public List<(DateTime Dia, double Consumo)> SerieDiariaTotal(DateTime desde, DateTime hasta)
    {
        var acumulado = new SortedDictionary<DateTime, double>();
        foreach (var id in _porZona.Keys)
            foreach (var lectura in LecturasEnRango(id, desde, hasta))
            {
                var dia = lectura.FechaHora.Date;
                acumulado.TryGetValue(dia, out double valor);
                acumulado[dia] = valor + lectura.ConsumoKWh;
            }
        return acumulado.Select(par => (par.Key, par.Value)).ToList();
    }

    /// <summary>
    /// Matriz P[día, hora] con el consumo (kWh) de una zona o de todo el campus (zonaId = null).
    /// Es la "superficie" que integra el módulo matemático.
    /// </summary>
    public double[,] MatrizDiaHora(int? zonaId, DateTime primerDia, int dias)
    {
        var matriz = new double[dias, 24];
        IEnumerable<int> ids = zonaId.HasValue ? new[] { zonaId.Value } : _porZona.Keys.ToArray();
        DateTime inicio = primerDia.Date;

        foreach (var id in ids)
            foreach (var lectura in LecturasEnRango(id, inicio, inicio.AddDays(dias)))
            {
                int dia = (lectura.FechaHora.Date - inicio).Days;
                matriz[dia, lectura.FechaHora.Hour] += lectura.ConsumoKWh;
            }
        return matriz;
    }
}
