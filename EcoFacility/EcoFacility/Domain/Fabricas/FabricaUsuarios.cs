using EcoFacility.Domain.Usuarios;

namespace EcoFacility.Domain.Fabricas
{
    public static class FabricaUsuarios
    {
        public static List<Usuario> CrearIniciales()
        {
            return new List<Usuario>
            {
                Usuario.Crear(1, "admin", "Coordinación de Planta Física", "admin", Usuario.RolAdministrador),
                Usuario.Crear(2, "operador", "Personal de Mantenimiento", "operador", Usuario.RolOperador),
                Usuario.Crear(3, "consultor", "Rectoría / Docente", "consultor", Usuario.RolConsultor)
            };
        }
    }
}
