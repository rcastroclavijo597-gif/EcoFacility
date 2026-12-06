using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Sistema;
using EcoFacility.Domain.Usuarios;
using EcoFacility.Infrastructure;
using EcoFacility.Tools;

namespace EcoFacility.Controllers
{
    public class ControladorConfiguracion
    {
        private readonly ContextoDatos _datos = ContextoDatos.GetInstance();

        public Configuracion Configuracion => _datos.Configuracion;

        public static bool PuedeConfigurar => ControladorSesion.UsuarioActual?.PuedeConfigurar() == true;

        public void GuardarParametros(double tarifa, double meta, int apertura, int cierre, double factorLimite)
        {
            ControladorSesion.Exigir(PuedeConfigurar, "cambiar la configuración");

            Configuracion nueva = Configuracion.Create();
            nueva.TarifaKWh = tarifa;
            nueva.MetaAhorroPorcentaje = meta;
            nueva.HoraApertura = apertura;
            nueva.HoraCierre = cierre;
            nueva.FactorLimite = factorLimite;
            nueva.Validar();

            _datos.Configuraciones.Update(nueva);
            _datos.Configuraciones.Commit();
        }

        public List<Usuario> Usuarios() => _datos.Usuarios.GetAll().OrderBy(u => u.Id).ToList();

        public Usuario AgregarUsuario(string nombreUsuario, string nombreCompleto, string clave, string rol)
        {
            ControladorSesion.Exigir(PuedeConfigurar, "administrar usuarios");

            string nombre = (nombreUsuario ?? string.Empty).Trim().ToLowerInvariant();
            if (_datos.Usuarios.GetAll().Any(u => u.NombreUsuario == nombre))
                throw new DatosInvalidosException($"Ya existe el usuario '{nombre}'.");

            Usuario usuario = Usuario.Crear(Ids.Siguiente(_datos.Usuarios.GetAll()), nombre, nombreCompleto, clave, rol);
            _datos.Usuarios.Add(usuario);
            _datos.Usuarios.Commit();
            return usuario;
        }

        public void EliminarUsuario(Usuario usuario)
        {
            ControladorSesion.Exigir(PuedeConfigurar, "administrar usuarios");

            if (usuario.Id == ControladorSesion.UsuarioActual.Id)
                throw new DatosInvalidosException("No puede eliminar su propio usuario.");
            if (usuario is Administrador && _datos.Usuarios.GetAll().Count(u => u is Administrador) == 1)
                throw new DatosInvalidosException("Debe quedar al menos un Administrador.");

            _datos.Usuarios.Delete(usuario.Id);
            _datos.Usuarios.Commit();
        }
    }
}
