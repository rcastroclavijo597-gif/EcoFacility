using EcoFacility.Contracts;
using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Tools.Seguridad;

namespace EcoFacility.Services;

/// <summary>
/// Usuario que inició sesión y permisos según su rol:
///   Administrador → planeación y organización (todo).
///   Operador      → dirección (simulador y alertas).
///   Consultor     → control (solo consulta).
/// </summary>
public static class Sesion
{
    public static Usuario UsuarioActual { get; private set; }

    public static void Iniciar(Usuario usuario) => UsuarioActual = usuario ?? throw new ArgumentNullException(nameof(usuario));
    public static void Cerrar() => UsuarioActual = null;

    public static bool EsAdministrador => UsuarioActual?.Rol == Rol.Administrador;
    public static bool PuedeOperar => UsuarioActual != null && UsuarioActual.Rol != Rol.Consultor;
    public static string NombreUsuario => UsuarioActual?.NombreUsuario ?? "sistema";

    public static void ExigirAdministrador()
    {
        if (!EsAdministrador)
            throw new AccesoDenegadoException("Solo el Administrador puede realizar esta acción.");
    }

    public static void ExigirOperacion()
    {
        if (!PuedeOperar)
            throw new AccesoDenegadoException("Su rol (Consultor) solo permite consultar información.");
    }
}

public class ServicioAutenticacion
{
    private readonly IRepositorio<Usuario> _repositorio;

    public ServicioAutenticacion(IRepositorio<Usuario> repositorio)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
    }

    public IReadOnlyList<Usuario> Usuarios => _repositorio.ObtenerTodos();

    public Usuario IniciarSesion(string nombreUsuario, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(contrasena))
            throw new AutenticacionException("Ingrese el usuario y la contraseña.");

        string buscado = nombreUsuario.Trim().ToLowerInvariant();
        var usuario = _repositorio.ObtenerTodos().FirstOrDefault(u => u.NombreUsuario == buscado);

        if (usuario == null || usuario.HashContrasena != HashSeguro.Calcular(contrasena))
            throw new AutenticacionException("Usuario o contraseña incorrectos.");

        Sesion.Iniciar(usuario);
        return usuario;
    }

    public Usuario CrearUsuario(string nombreUsuario, string nombreCompleto, string contrasena, Rol rol)
    {
        Sesion.ExigirAdministrador();
        if (string.IsNullOrEmpty(contrasena) || contrasena.Length < 4)
            throw new DatosInvalidosException("La contraseña debe tener al menos 4 caracteres.");

        var usuario = new Usuario
        {
            NombreUsuario = nombreUsuario,
            NombreCompleto = nombreCompleto,
            Rol = rol,
            HashContrasena = HashSeguro.Calcular(contrasena)
        };

        if (_repositorio.ObtenerTodos().Any(u => u.NombreUsuario == usuario.NombreUsuario))
            throw new DatosInvalidosException($"Ya existe el usuario '{usuario.NombreUsuario}'.");

        _repositorio.Agregar(usuario);
        _repositorio.Guardar();
        return usuario;
    }

    public void EliminarUsuario(int id)
    {
        Sesion.ExigirAdministrador();
        var usuario = _repositorio.ObtenerPorId(id) ?? throw new DatosInvalidosException("El usuario no existe.");

        if (Sesion.UsuarioActual != null && usuario.Id == Sesion.UsuarioActual.Id)
            throw new DatosInvalidosException("No puede eliminar el usuario con el que inició sesión.");
        if (usuario.Rol == Rol.Administrador && _repositorio.ObtenerTodos().Count(u => u.Rol == Rol.Administrador) == 1)
            throw new DatosInvalidosException("Debe existir al menos un Administrador.");

        _repositorio.Eliminar(id);
        _repositorio.Guardar();
    }
}
