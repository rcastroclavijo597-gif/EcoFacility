using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Usuarios;
using EcoFacility.Infrastructure;

namespace EcoFacility.Controllers
{
    public class ControladorSesion
    {
        public static Usuario UsuarioActual { get; private set; }

        private readonly ContextoDatos _datos = ContextoDatos.GetInstance();

        public void IniciarSesion(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(clave))
                throw new AccesoDenegadoException("Ingrese el usuario y la contraseña.");

            string nombre = nombreUsuario.Trim().ToLowerInvariant();
            Usuario usuario = _datos.Usuarios.GetAll().FirstOrDefault(u => u.NombreUsuario == nombre);

            if (usuario == null || !usuario.VerificarContrasena(clave))
                throw new AccesoDenegadoException("Usuario o contraseña incorrectos.");

            UsuarioActual = usuario;
        }

        public static void CerrarSesion()
        {
            UsuarioActual = null;
        }

        public static void Exigir(bool permitido, string accion)
        {
            if (UsuarioActual == null)
                throw new AccesoDenegadoException("Debe iniciar sesión.");
            if (!permitido)
                throw new AccesoDenegadoException($"El rol {UsuarioActual.Rol} no tiene permiso para {accion}.");
        }
    }
}
