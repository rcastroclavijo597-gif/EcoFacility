namespace EcoFacility.Domain.Excepciones
{
    public class AccesoDenegadoException : EcoFacilityException
    {
        public AccesoDenegadoException(string mensaje) : base(mensaje) { }
    }
}
