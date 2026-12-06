namespace EcoFacility.Domain.Excepciones
{
    public class PersistenciaException : EcoFacilityException
    {
        public PersistenciaException(string mensaje) : base(mensaje) { }
        public PersistenciaException(string mensaje, Exception interna) : base(mensaje, interna) { }
    }
}
