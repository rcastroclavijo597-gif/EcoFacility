namespace EcoFacility.Domain.Excepciones
{
    public class DatosInvalidosException : EcoFacilityException
    {
        public DatosInvalidosException(string mensaje) : base(mensaje) { }
    }
}
