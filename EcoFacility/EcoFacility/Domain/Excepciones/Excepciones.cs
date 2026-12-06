namespace EcoFacility.Domain.Excepciones;

/// <summary>Excepción base de la aplicación. Todas las excepciones propias heredan de ella.</summary>
public class EcoFacilityException : Exception
{
    public EcoFacilityException(string mensaje) : base(mensaje) { }
    public EcoFacilityException(string mensaje, Exception interna) : base(mensaje, interna) { }
}

/// <summary>Se lanza cuando un dato ingresado no cumple las reglas del dominio.</summary>
public class DatosInvalidosException : EcoFacilityException
{
    public DatosInvalidosException(string mensaje) : base(mensaje) { }
}

/// <summary>Se lanza cuando el usuario o la contraseña no son correctos.</summary>
public class AutenticacionException : EcoFacilityException
{
    public AutenticacionException(string mensaje) : base(mensaje) { }
}

/// <summary>Se lanza cuando el rol del usuario no permite la acción.</summary>
public class AccesoDenegadoException : EcoFacilityException
{
    public AccesoDenegadoException(string mensaje) : base(mensaje) { }
}

/// <summary>Se lanza cuando falla la lectura o escritura de los archivos de datos.</summary>
public class PersistenciaException : EcoFacilityException
{
    public PersistenciaException(string mensaje) : base(mensaje) { }
    public PersistenciaException(string mensaje, Exception interna) : base(mensaje, interna) { }
}
