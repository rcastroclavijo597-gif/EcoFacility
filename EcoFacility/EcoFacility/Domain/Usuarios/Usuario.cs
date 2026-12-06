using EcoFacility.Contracts;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Tools;
using EcoFacility.Tools.Seguridad;

namespace EcoFacility.Domain.Usuarios
{
    public abstract class Usuario : IEntity<int>, IFactory<Usuario>, ISerialize<Usuario>
    {
        public const string RolAdministrador = "Administrador";
        public const string RolOperador = "Operador";
        public const string RolConsultor = "Consultor";
        public static readonly string[] Roles = { RolAdministrador, RolOperador, RolConsultor };

        private string _nombreUsuario = "usuario";
        private string _nombreCompleto = "Usuario";

        public int Id { get; set; }
        public string NombreUsuario { get => _nombreUsuario; set => _nombreUsuario = Validacion.Texto(value, "Usuario", 30).ToLowerInvariant(); }
        public string NombreCompleto { get => _nombreCompleto; set => _nombreCompleto = Validacion.Texto(value, "Nombre completo", 80); }
        public string HashContrasena { get; private set; } = string.Empty;

        public abstract string Rol { get; }
        public abstract bool PuedeEditarInstalaciones();
        public abstract bool PuedeSimular();
        public abstract bool PuedeAtenderAlertas();
        public abstract bool PuedeConfigurar();

        public virtual string DescripcionPermisos => "Solo consulta";

        public void EstablecerContrasena(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 4)
                throw new DatosInvalidosException("La contraseña debe tener al menos 4 caracteres.");
            HashContrasena = HashSeguro.Calcular(clave);
        }

        public bool VerificarContrasena(string clave)
        {
            return clave != null && HashContrasena == HashSeguro.Calcular(clave);
        }

        public static Usuario CrearPorRol(string rol)
        {
            switch (rol)
            {
                case RolAdministrador: return new Administrador();
                case RolOperador: return new Operador();
                case RolConsultor: return new Consultor();
                default: throw new DatosInvalidosException($"Rol desconocido: {rol}");
            }
        }

        public static Usuario Crear(int id, string nombreUsuario, string nombreCompleto, string clave, string rol)
        {
            Usuario usuario = CrearPorRol(rol);
            usuario.Id = id;
            usuario.NombreUsuario = nombreUsuario;
            usuario.NombreCompleto = nombreCompleto;
            usuario.EstablecerContrasena(clave);
            return usuario;
        }

        public static Usuario Create() => new Consultor();

        public static Usuario Create(string textCsv) => Deserialize(textCsv);

        public static Usuario Deserialize(string textCsv)
        {
            string[] c = Csv.Partir(textCsv, 5);
            Usuario usuario = CrearPorRol(c[4]);
            usuario.Id = Csv.LeerInt(c[0]);
            usuario.NombreUsuario = c[1];
            usuario.NombreCompleto = c[2];
            usuario.HashContrasena = c[3];
            return usuario;
        }

        public static string Serialize(Usuario obj)
        {
            return $"{obj.Id};{Csv.Texto(obj.NombreUsuario)};{Csv.Texto(obj.NombreCompleto)};{obj.HashContrasena};{obj.Rol}";
        }

        public override string ToString() => $"{NombreCompleto} ({Rol})";
    }
}
