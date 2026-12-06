namespace EcoFacility.Domain.Usuarios
{
    public class Administrador : Usuario
    {
        public override string Rol => RolAdministrador;
        public override bool PuedeEditarInstalaciones() => true;
        public override bool PuedeSimular() => true;
        public override bool PuedeAtenderAlertas() => true;
        public override bool PuedeConfigurar() => true;
        public override string DescripcionPermisos => "Instalaciones, simulación, alertas y configuración";
    }
}
