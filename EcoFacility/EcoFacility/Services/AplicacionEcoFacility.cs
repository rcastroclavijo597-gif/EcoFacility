using EcoFacility.Domain.Entidades;
using EcoFacility.Infrastructure;
using EcoFacility.Persistence;
using EcoFacility.Tools.Estructuras;

namespace EcoFacility.Services;

public class ResultadoProcesamiento
{
    public int Lecturas { get; set; }
    public List<Alerta> NuevasAlertas { get; } = new List<Alerta>();
}

/// <summary>
/// Raíz de composición: crea y conecta todos los servicios (inyección de dependencias manual).
/// La interfaz gráfica solo trabaja con esta clase.
/// </summary>
public class AplicacionEcoFacility : IDisposable
{
    public ContextoDatos Datos { get; }
    public ServicioInstalacion Instalaciones { get; }
    public ServicioConsumo Consumo { get; }
    public ServicioAlertas Alertas { get; }
    public ServicioIndicadores Indicadores { get; }
    public ServicioHistoricos Historicos { get; }
    public ServicioMatematico Matematico { get; }
    public ServicioRedElectrica Red { get; }
    public ServicioAutenticacion Autenticacion { get; }
    public SimuladorTiempoReal Simulador { get; }
    public ExportadorCsv Exportador { get; } = new ExportadorCsv();

    /// <summary>Cola de eventos: el simulador encola lecturas y la interfaz las procesa.</summary>
    public ColaEnlazada<Lectura> ColaLecturas { get; } = new ColaEnlazada<Lectura>();

    public Configuracion Configuracion => Datos.RepoConfiguracion.Obtener();

    public AplicacionEcoFacility(ContextoDatos datos)
    {
        Datos = datos ?? throw new ArgumentNullException(nameof(datos));
        Func<Configuracion> configuracion = () => Datos.RepoConfiguracion.Obtener();

        Instalaciones = new ServicioInstalacion(datos.RepoInstalacion);
        Consumo = new ServicioConsumo(datos.RepoLecturas);
        Alertas = new ServicioAlertas(datos.RepoAlertas);
        Autenticacion = new ServicioAutenticacion(datos.RepoUsuarios);
        Indicadores = new ServicioIndicadores(Consumo, Instalaciones, Alertas, configuracion);
        Historicos = new ServicioHistoricos(Consumo, Instalaciones, configuracion);
        Matematico = new ServicioMatematico(Consumo, Instalaciones, configuracion);
        Red = new ServicioRedElectrica(Instalaciones, Consumo, configuracion);
        Simulador = new SimuladorTiempoReal(() => Instalaciones.InstantaneaSimulacion, configuracion, ColaLecturas);
    }

    public bool NecesitaHistorico => !Consumo.TieneDatos;

    /// <summary>
    /// PROCESO ASÍNCRONO: genera el histórico simulado (por defecto 30 días, una lectura por hora y zona)
    /// en segundo plano e informa el avance con IProgress.
    /// </summary>
    public async Task GenerarHistoricoAsync(IProgress<int> progreso)
    {
        var cfg = Configuracion;
        var zonasSimulacion = Instalaciones.InstantaneaSimulacion;
        var zonasPorId = Instalaciones.Zonas.ToDictionary(z => z.Id);
        int dias = cfg.DiasHistoricoInicial;

        DateTime ahora = DateTime.Now;
        DateTime fin = new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, 0, 0);
        DateTime inicio = fin.AddDays(-dias);
        DateTime limiteAtendidas = fin.AddDays(-2);

        var (lecturas, alertas) = await Task.Run(() =>
        {
            var generador = new GeneradorLecturas(2026);
            var listaLecturas = new List<Lectura>();
            var listaAlertas = new List<Alerta>();
            int totalHoras = (int)(fin - inicio).TotalHours;

            for (int h = 0; h < totalHoras; h++)
            {
                DateTime fecha = inicio.AddHours(h);
                foreach (var zona in zonasSimulacion)
                {
                    var lectura = generador.Generar(zona, fecha, cfg);
                    listaLecturas.Add(lectura);

                    var alerta = ServicioAlertas.Evaluar(lectura, zonasPorId[zona.ZonaId], cfg);
                    if (alerta == null) continue;

                    if (fecha < limiteAtendidas)
                    {
                        // Las alertas antiguas aparecen como ya atendidas en el historial.
                        alerta.Atendida = true;
                        alerta.AtendidaPor = "sistema";
                        alerta.FechaAtencion = fecha.AddHours(2);
                    }
                    listaAlertas.Add(alerta);
                }

                if (h % 24 == 0) progreso?.Report(h * 100 / totalHoras);
            }
            return (listaLecturas, listaAlertas);
        });

        Consumo.RegistrarVarias(lecturas);
        Alertas.RegistrarVarias(alertas);
        progreso?.Report(100);
        await Datos.GuardarTodoAsync();
    }

    public async Task RegenerarHistoricoAsync(IProgress<int> progreso)
    {
        Sesion.ExigirAdministrador();
        await DetenerSimulacionAsync();
        ColaLecturas.Limpiar();
        Consumo.Limpiar();
        Alertas.Limpiar();
        await GenerarHistoricoAsync(progreso);
    }

    public void IniciarSimulacion()
    {
        Sesion.ExigirOperacion();
        DateTime desde = Consumo.TieneDatos ? Consumo.FechaReferencia.AddHours(1) : DateTime.Now.Date.AddHours(DateTime.Now.Hour);
        Simulador.Iniciar(desde);
    }

    public Task DetenerSimulacionAsync() => Simulador.DetenerAsync();

    /// <summary>Saca las lecturas pendientes de la cola, las registra y evalúa alertas.</summary>
    public ResultadoProcesamiento ProcesarCola(int maximo = 5000)
    {
        var resultado = new ResultadoProcesamiento();
        var cfg = Configuracion;

        while (resultado.Lecturas < maximo && ColaLecturas.IntentarDesencolar(out var lectura))
        {
            Consumo.Registrar(lectura);
            resultado.Lecturas++;

            var alerta = ServicioAlertas.Evaluar(lectura, Instalaciones.ObtenerZona(lectura.ZonaId), cfg);
            if (alerta != null)
            {
                Alertas.Registrar(alerta);
                resultado.NuevasAlertas.Add(alerta);
            }
        }
        return resultado;
    }

    public void GuardarTodo() => Datos.GuardarTodo();
    public Task GuardarTodoAsync() => Datos.GuardarTodoAsync();

    public void Dispose() => Simulador.Dispose();
}
