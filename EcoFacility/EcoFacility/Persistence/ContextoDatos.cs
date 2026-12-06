using EcoFacility.Contracts;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Fabricas;

namespace EcoFacility.Persistence;

/// <summary>
/// Reúne todos los repositorios de la aplicación. Los datos se guardan en la carpeta "Datos"
/// junto al ejecutable: instalacion.json, configuracion.json, usuarios.json, lecturas.json y alertas.json.
/// </summary>
public class ContextoDatos
{
    public string Carpeta { get; }
    public IRepositorioObjeto<Instalacion> RepoInstalacion { get; }
    public IRepositorioObjeto<Configuracion> RepoConfiguracion { get; }
    public IRepositorio<Usuario> RepoUsuarios { get; }
    public IRepositorio<Lectura> RepoLecturas { get; }
    public IRepositorio<Alerta> RepoAlertas { get; }

    public ContextoDatos(string carpeta, ISerializador serializador)
    {
        Carpeta = carpeta ?? throw new ArgumentNullException(nameof(carpeta));
        try
        {
            Directory.CreateDirectory(carpeta);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PersistenciaException($"No se pudo crear la carpeta de datos '{carpeta}'.", ex);
        }

        RepoInstalacion = new RepositorioObjetoJson<Instalacion>(Path.Combine(carpeta, "instalacion.json"), serializador,
            FabricaInstalacion.CrearUniversidadPopularCesarAguachica);
        RepoConfiguracion = new RepositorioObjetoJson<Configuracion>(Path.Combine(carpeta, "configuracion.json"), serializador,
            () => new Configuracion());
        RepoUsuarios = new RepositorioJson<Usuario>(Path.Combine(carpeta, "usuarios.json"), serializador);
        RepoLecturas = new RepositorioJson<Lectura>(Path.Combine(carpeta, "lecturas.json"), serializador);
        RepoAlertas = new RepositorioJson<Alerta>(Path.Combine(carpeta, "alertas.json"), serializador);

        if (RepoUsuarios.Contar() == 0)
        {
            RepoUsuarios.AgregarVarios(FabricaUsuarios.CrearIniciales());
            RepoUsuarios.Guardar();
        }
    }

    public void GuardarTodo()
    {
        RepoInstalacion.Guardar();
        RepoConfiguracion.Guardar();
        RepoUsuarios.Guardar();
        RepoLecturas.Guardar();
        RepoAlertas.Guardar();
    }

    public Task GuardarTodoAsync() => Task.WhenAll(
        RepoInstalacion.GuardarAsync(),
        RepoConfiguracion.GuardarAsync(),
        RepoUsuarios.GuardarAsync(),
        RepoLecturas.GuardarAsync(),
        RepoAlertas.GuardarAsync());
}
