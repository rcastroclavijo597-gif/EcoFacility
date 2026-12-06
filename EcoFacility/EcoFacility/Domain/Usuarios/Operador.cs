namespace EcoFacility.Domain.Usuarios
{
    public class Operador : Usuario
    {
        public override string Rol => RolOperador;
        public override bool PuedeEditarInstalaciones() => false;
        public override bool PuedeSimular() => true;
        public override bool PuedeAtenderAlertas() => true;
        public override bool PuedeConfigurar() => false;
        public override string DescripcionPermisos => "Simulación y atención de alertas";
    }
}
