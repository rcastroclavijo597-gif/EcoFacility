using EcoFacility.Contracts;
using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Tools.Estructuras;

namespace EcoFacility.Services;

/// <summary>
/// Define la prioridad de una alerta: primero el nivel (Crítica &gt; Alta &gt; Media)
/// y, si empatan, la más reciente.
/// </summary>
public class ComparadorAlertas : IComparer<Alerta>
{
    public int Compare(Alerta a, Alerta b)
    {
        if (ReferenceEquals(a, b)) return 0;
        if (a == null) return -1;
        if (b == null) return 1;

        int comparacion = a.Nivel.CompareTo(b.Nivel);
        if (comparacion != 0) return comparacion;

        comparacion = a.FechaHora.CompareTo(b.FechaHora);
        if (comparacion != 0) return comparacion;

        return a.Id.CompareTo(b.Id);
    }
}

/// <summary>
/// Detecta y gestiona alertas. Las pendientes viven en un MONTÍCULO DE MÁXIMOS:
/// la más urgente siempre se obtiene en O(1) y se atiende en O(log n).
/// </summary>
public class ServicioAlertas
{
    private readonly IRepositorio<Alerta> _repositorio;
    private readonly MonticuloMaximo<Alerta> _pendientes = new MonticuloMaximo<Alerta>(new ComparadorAlertas());

    public ServicioAlertas(IRepositorio<Alerta> repositorio)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        foreach (var alerta in _repositorio.ObtenerTodos())
            if (!alerta.Atendida) _pendientes.Insertar(alerta);
    }

    public int CantidadPendientes => _pendientes.Cantidad;

    /// <summary>
    /// Reglas de alerta:
    ///  • En horario: consumo &gt; límite → Alta;  consumo &gt; 1,2 × límite → Crítica.
    ///  • Fuera de horario: consumo &gt; base + 10 % (luces + aires) → Media;  &gt; base + 40 % → Alta.
    /// Límite = factor de límite × potencia máxima teórica de la zona.
    /// </summary>
    public static Alerta Evaluar(Lectura lectura, Zona zona, Configuracion configuracion)
    {
        if (lectura == null || zona == null || configuracion == null) return null;

        var p = ModeloConsumo.ObtenerParametros(zona);
        double consumo = lectura.ConsumoKWh;
        NivelAlerta? nivel = null;
        TipoAlerta tipo;
        string mensaje;
        double referencia;

        if (PerfilOcupacion.EstaAbierto(lectura.FechaHora, configuracion))
        {
            tipo = TipoAlerta.Sobreconsumo;
            referencia = p.MaximoKW * configuracion.FactorLimite;
            if (consumo > referencia * 1.2) nivel = NivelAlerta.Critica;
            else if (consumo > referencia) nivel = NivelAlerta.Alta;
            mensaje = $"Consumo de {consumo:N2} kWh supera el límite de {referencia:N2} kWh ({(consumo / referencia - 1) * 100:N0} % por encima).";
        }
        else
        {
            tipo = TipoAlerta.FueraDeHorario;
            double cargaVariable = p.IluminacionKW + p.ClimatizacionKW;
            referencia = p.BaseKW + 0.1 * cargaVariable;
            double umbralAlto = p.BaseKW + 0.4 * cargaVariable;
            if (consumo > umbralAlto) nivel = NivelAlerta.Alta;
            else if (consumo > referencia) nivel = NivelAlerta.Media;
            mensaje = $"Consumo de {consumo:N2} kWh fuera del horario ({configuracion.HoraApertura}:00 a {configuracion.HoraCierre}:00). Posibles luces o aires encendidos.";
        }

        if (nivel == null) return null;

        return new Alerta
        {
            ZonaId = zona.Id,
            NombreZona = zona.ToString(),
            FechaHora = lectura.FechaHora,
            Nivel = nivel.Value,
            Tipo = tipo,
            Mensaje = mensaje,
            ConsumoKWh = consumo,
            LimiteKWh = Math.Round(referencia, 3)
        };
    }

    public void Registrar(Alerta alerta)
    {
        if (alerta == null) throw new ArgumentNullException(nameof(alerta));
        _repositorio.Agregar(alerta);
        if (!alerta.Atendida) _pendientes.Insertar(alerta);
    }

    public void RegistrarVarias(IEnumerable<Alerta> alertas)
    {
        var lista = alertas.ToList();
        _repositorio.AgregarVarios(lista);
        foreach (var alerta in lista)
            if (!alerta.Atendida) _pendientes.Insertar(alerta);
    }

    public Alerta VerSiguiente() => _pendientes.EstaVacio ? null : _pendientes.VerMaximo();

    /// <summary>Atiende la alerta más prioritaria (raíz del montículo).</summary>
    public Alerta AtenderSiguiente()
    {
        Sesion.ExigirOperacion();
        if (_pendientes.EstaVacio) return null;
        var alerta = _pendientes.ExtraerMaximo();
        MarcarAtendida(alerta);
        return alerta;
    }

    public bool Atender(int alertaId)
    {
        Sesion.ExigirOperacion();
        var alerta = _repositorio.ObtenerPorId(alertaId);
        if (alerta == null || alerta.Atendida) return false;
        _pendientes.Eliminar(a => a.Id == alertaId);
        MarcarAtendida(alerta);
        return true;
    }

    private void MarcarAtendida(Alerta alerta)
    {
        alerta.Atendida = true;
        alerta.AtendidaPor = Sesion.NombreUsuario;
        alerta.FechaAtencion = DateTime.Now;
        _repositorio.Actualizar(alerta);
    }

    /// <summary>Pendientes de mayor a menor prioridad (HeapSort sobre una copia).</summary>
    public List<Alerta> PendientesOrdenadas() => _pendientes.ObtenerOrdenados();

    public List<Alerta> Historial() =>
        _repositorio.ObtenerTodos().OrderByDescending(a => a.FechaHora).ThenByDescending(a => a.Nivel).ToList();

    public Dictionary<NivelAlerta, int> ConteoPendientesPorNivel()
    {
        var conteo = new Dictionary<NivelAlerta, int>
        {
            [NivelAlerta.Critica] = 0,
            [NivelAlerta.Alta] = 0,
            [NivelAlerta.Media] = 0
        };
        foreach (var alerta in _pendientes.ObtenerOrdenados())
            conteo[alerta.Nivel]++;
        return conteo;
    }

    public void Limpiar()
    {
        _repositorio.Limpiar();
        _pendientes.Limpiar();
    }
}
