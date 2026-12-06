using EcoFacility.Contracts;
using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Persistence;

/// <summary>
/// Implementación del patrón Repository que guarda una colección de entidades en un archivo JSON.
/// Mantiene en memoria una lista y un diccionario (índice por Id → búsqueda O(1)).
/// Más adelante se puede reemplazar por un repositorio de base de datos sin tocar los servicios.
/// </summary>
public class RepositorioJson<T> : IRepositorio<T> where T : class, IEntidad
{
    private readonly string _ruta;
    private readonly ISerializador _serializador;
    private readonly List<T> _elementos;
    private readonly Dictionary<int, T> _indice = new Dictionary<int, T>();
    private readonly object _candado = new object();
    private readonly SemaphoreSlim _escritura = new SemaphoreSlim(1, 1);
    private int _siguienteId;

    public RepositorioJson(string ruta, ISerializador serializador)
    {
        _ruta = ruta ?? throw new ArgumentNullException(nameof(ruta));
        _serializador = serializador ?? throw new ArgumentNullException(nameof(serializador));

        _elementos = Cargar();
        foreach (var elemento in _elementos)
            _indice[elemento.Id] = elemento;
        _siguienteId = _elementos.Count == 0 ? 1 : _elementos.Max(e => e.Id) + 1;
    }

    private List<T> Cargar()
    {
        try
        {
            if (!File.Exists(_ruta)) return new List<T>();
            string json = File.ReadAllText(_ruta);
            if (string.IsNullOrWhiteSpace(json)) return new List<T>();
            return _serializador.Deserializar<List<T>>(json) ?? new List<T>();
        }
        catch (PersistenciaException ex)
        {
            throw new PersistenciaException($"Error en el archivo '{Path.GetFileName(_ruta)}': {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PersistenciaException($"No se pudo leer el archivo '{Path.GetFileName(_ruta)}'.", ex);
        }
    }

    public IReadOnlyList<T> ObtenerTodos()
    {
        lock (_candado) return new List<T>(_elementos);
    }

    public T ObtenerPorId(int id)
    {
        lock (_candado) return _indice.TryGetValue(id, out var elemento) ? elemento : null;
    }

    public void Agregar(T entidad)
    {
        if (entidad == null) throw new ArgumentNullException(nameof(entidad));
        lock (_candado)
        {
            entidad.Id = _siguienteId++;
            _elementos.Add(entidad);
            _indice[entidad.Id] = entidad;
        }
    }

    public void AgregarVarios(IEnumerable<T> entidades)
    {
        if (entidades == null) throw new ArgumentNullException(nameof(entidades));
        lock (_candado)
        {
            foreach (var entidad in entidades)
            {
                entidad.Id = _siguienteId++;
                _elementos.Add(entidad);
                _indice[entidad.Id] = entidad;
            }
        }
    }

    public void Actualizar(T entidad)
    {
        if (entidad == null) throw new ArgumentNullException(nameof(entidad));
        lock (_candado)
        {
            if (!_indice.TryGetValue(entidad.Id, out var actual))
                throw new DatosInvalidosException($"No existe un registro con Id {entidad.Id}.");

            if (!ReferenceEquals(actual, entidad))
            {
                int posicion = _elementos.IndexOf(actual);
                _elementos[posicion] = entidad;
                _indice[entidad.Id] = entidad;
            }
        }
    }

    public bool Eliminar(int id)
    {
        lock (_candado)
        {
            if (!_indice.TryGetValue(id, out var elemento)) return false;
            _elementos.Remove(elemento);
            _indice.Remove(id);
            return true;
        }
    }

    public void Limpiar()
    {
        lock (_candado)
        {
            _elementos.Clear();
            _indice.Clear();
            _siguienteId = 1;
        }
    }

    public int Contar()
    {
        lock (_candado) return _elementos.Count;
    }

    public void Guardar()
    {
        List<T> copia;
        lock (_candado) copia = new List<T>(_elementos);

        _escritura.Wait();
        try
        {
            Escribir(_serializador.Serializar(copia));
        }
        finally
        {
            _escritura.Release();
        }
    }

    /// <summary>Guarda en segundo plano para no congelar la interfaz.</summary>
    public async Task GuardarAsync()
    {
        List<T> copia;
        lock (_candado) copia = new List<T>(_elementos);

        await _escritura.WaitAsync().ConfigureAwait(false);
        try
        {
            await Task.Run(() => Escribir(_serializador.Serializar(copia))).ConfigureAwait(false);
        }
        finally
        {
            _escritura.Release();
        }
    }

    /// <summary>Escribe primero en un archivo temporal y luego lo reemplaza (evita archivos corruptos).</summary>
    private void Escribir(string json)
    {
        try
        {
            string carpeta = Path.GetDirectoryName(_ruta);
            if (!string.IsNullOrEmpty(carpeta)) Directory.CreateDirectory(carpeta);
            string temporal = _ruta + ".tmp";
            File.WriteAllText(temporal, json);
            File.Move(temporal, _ruta, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PersistenciaException($"No se pudo guardar el archivo '{Path.GetFileName(_ruta)}'.", ex);
        }
    }
}

/// <summary>Repositorio JSON para un único objeto (configuración o estructura de la instalación).</summary>
public class RepositorioObjetoJson<T> : IRepositorioObjeto<T> where T : class, new()
{
    private readonly string _ruta;
    private readonly ISerializador _serializador;
    private readonly SemaphoreSlim _escritura = new SemaphoreSlim(1, 1);
    private T _objeto;

    public bool ExistiaArchivo { get; }

    public RepositorioObjetoJson(string ruta, ISerializador serializador, Func<T> crearPorDefecto = null)
    {
        _ruta = ruta ?? throw new ArgumentNullException(nameof(ruta));
        _serializador = serializador ?? throw new ArgumentNullException(nameof(serializador));

        ExistiaArchivo = File.Exists(ruta);
        _objeto = ExistiaArchivo ? Cargar() : null;

        if (_objeto == null)
        {
            _objeto = crearPorDefecto != null ? crearPorDefecto() : new T();
            Guardar();
        }
    }

    private T Cargar()
    {
        try
        {
            string json = File.ReadAllText(_ruta);
            return string.IsNullOrWhiteSpace(json) ? null : _serializador.Deserializar<T>(json);
        }
        catch (PersistenciaException ex)
        {
            throw new PersistenciaException($"Error en el archivo '{Path.GetFileName(_ruta)}': {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PersistenciaException($"No se pudo leer el archivo '{Path.GetFileName(_ruta)}'.", ex);
        }
    }

    public T Obtener() => _objeto;

    public void Establecer(T objeto)
    {
        _objeto = objeto ?? throw new ArgumentNullException(nameof(objeto));
    }

    public void Guardar()
    {
        string json = _serializador.Serializar(_objeto);
        _escritura.Wait();
        try { Escribir(json); }
        finally { _escritura.Release(); }
    }

    public async Task GuardarAsync()
    {
        string json = _serializador.Serializar(_objeto);
        await _escritura.WaitAsync().ConfigureAwait(false);
        try { await Task.Run(() => Escribir(json)).ConfigureAwait(false); }
        finally { _escritura.Release(); }
    }

    private void Escribir(string json)
    {
        try
        {
            string carpeta = Path.GetDirectoryName(_ruta);
            if (!string.IsNullOrEmpty(carpeta)) Directory.CreateDirectory(carpeta);
            string temporal = _ruta + ".tmp";
            File.WriteAllText(temporal, json);
            File.Move(temporal, _ruta, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PersistenciaException($"No se pudo guardar el archivo '{Path.GetFileName(_ruta)}'.", ex);
        }
    }
}
