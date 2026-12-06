namespace EcoFacility.Domain.Excepciones
{
    public class EcoFacilityException : Exception
    {
        public EcoFacilityException(string mensaje) : base(mensaje) { }
        public EcoFacilityException(string mensaje, Exception interna) : base(mensaje, interna) { }
    }
}
