using EcoFacility.Domain.Entidades;
using EcoFacility.Services;
using EcoFacility.Tools.Estructuras;

namespace EcoFacility.Infrastructure;

/// <summary>
/// PROCESO ASÍNCRONO: simula los medidores en un hilo en segundo plano (Task).
/// Cada intervalo genera las lecturas de una hora para todas las zonas y las deja
/// en la cola de eventos (ColaEnlazada). La interfaz las procesa sin congelarse.
/// </summary>
public class SimuladorTiempoReal : IDisposable
{
    private readonly Func<IReadOnlyList<DatosSimulacionZona>> _obtenerZonas;
    private readonly Func<Configuracion> _obtenerConfiguracion;
    private readonly ColaEnlazada<Lectura> _cola;
    private readonly GeneradorLecturas _generador = new GeneradorLecturas();
    private CancellationTokenSource _cancelacion;
    private Task _tarea;
    private long _ticksFechaSimulada;

    /// <summary>Se dispara (desde el hilo del simulador) si ocurre un error inesperado.</summary>
    public event EventHandler<Exception> ErrorOcurrido;

    public SimuladorTiempoReal(Func<IReadOnlyList<DatosSimulacionZona>> obtenerZonas,
        Func<Configuracion> obtenerConfiguracion, ColaEnlazada<Lectura> cola)
    {
        _obtenerZonas = obtenerZonas ?? throw new ArgumentNullException(nameof(obtenerZonas));
        _obtenerConfiguracion = obtenerConfiguracion ?? throw new ArgumentNullException(nameof(obtenerConfiguracion));
        _cola = cola ?? throw new ArgumentNullException(nameof(cola));
    }

    public bool EnEjecucion => _tarea != null && !_tarea.IsCompleted;

    /// <summary>Hora simulada que se generará en el siguiente ciclo (lectura segura entre hilos).</summary>
    public DateTime FechaSimulada => new DateTime(Interlocked.Read(ref _ticksFechaSimulada));

    public void Iniciar(DateTime desde)
    {
        if (EnEjecucion) return;
        Interlocked.Exchange(ref _ticksFechaSimulada, desde.Ticks);
        _cancelacion = new CancellationTokenSource();
        var token = _cancelacion.Token;
        _tarea = Task.Run(() => BucleAsync(token));
    }

    private async Task BucleAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                var configuracion = _obtenerConfiguracion();
                var fecha = FechaSimulada;

                foreach (var zona in _obtenerZonas())
                    _cola.Encolar(_generador.Generar(zona, fecha, configuracion));

                Interlocked.Exchange(ref _ticksFechaSimulada, fecha.AddHours(1).Ticks);
                await Task.Delay(configuracion.IntervaloSimulacionMs, token);
            }
        }
        catch (OperationCanceledException)
        {
            // Detención normal solicitada por el usuario.
        }
        catch (Exception ex)
        {
            ErrorOcurrido?.Invoke(this, ex);
        }
    }

    public async Task DetenerAsync()
    {
        if (_cancelacion == null) return;
        _cancelacion.Cancel();
        try
        {
            if (_tarea != null) await _tarea;
        }
        finally
        {
            _cancelacion.Dispose();
            _cancelacion = null;
        }
    }

    /// <summary>Detención síncrona (se usa al cerrar la aplicación).</summary>
    public void Detener()
    {
        if (_cancelacion == null) return;
        _cancelacion.Cancel();
        try
        {
            _tarea?.Wait(3000);
        }
        catch (AggregateException)
        {
            // La tarea terminó cancelada o con error: no impide cerrar.
        }
        _cancelacion.Dispose();
        _cancelacion = null;
    }

    public void Dispose() => Detener();
}
