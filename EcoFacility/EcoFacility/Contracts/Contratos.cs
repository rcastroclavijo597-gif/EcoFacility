namespace EcoFacility.Contracts;

/// <summary>
/// Toda entidad que se guarda en un repositorio tiene un identificador numérico único.
/// </summary>
public interface IEntidad
{
    int Id { get; set; }
}

/// <summary>
/// Contrato del patrón Repository para colecciones de entidades.
/// La capa de servicios solo conoce esta interfaz, no sabe si los datos
/// están en un archivo JSON o en una base de datos (facilita migrar después).
/// </summary>
public interface IRepositorio<T> where T : class, IEntidad
{
    IReadOnlyList<T> ObtenerTodos();
    T ObtenerPorId(int id);
    void Agregar(T entidad);
    void AgregarVarios(IEnumerable<T> entidades);
    void Actualizar(T entidad);
    bool Eliminar(int id);
    void Limpiar();
    int Contar();
    void Guardar();
    Task GuardarAsync();
}

/// <summary>
/// Repositorio para un único objeto (por ejemplo la configuración o la instalación).
/// </summary>
public interface IRepositorioObjeto<T> where T : class, new()
{
    T Obtener();
    void Establecer(T objeto);
    void Guardar();
    Task GuardarAsync();
}

/// <summary>
/// Contrato para convertir objetos a texto y viceversa (serializar / deserializar).
/// </summary>
public interface ISerializador
{
    string Serializar<T>(T objeto);
    T Deserializar<T>(string texto);
}
