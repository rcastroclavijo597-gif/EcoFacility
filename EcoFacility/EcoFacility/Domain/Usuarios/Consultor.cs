namespace EcoFacility.Domain.Usuarios
{
    public class Consultor : Usuario
    {
        public override string Rol => RolConsultor;
        public override bool PuedeEditarInstalaciones() => false;
        public override bool PuedeSimular() => false;
        public override bool PuedeAtenderAlertas() => false;
        public override bool PuedeConfigurar() => false;
    }
}
