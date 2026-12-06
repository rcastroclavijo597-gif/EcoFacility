using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Domain;

/// <summary>
/// Reglas de validación reutilizables. Si un valor no es válido se lanza
/// <see cref="DatosInvalidosException"/> con un mensaje claro para el usuario.
/// </summary>
public static class Validacion
{
    public static string Texto(string valor, string campo, int maximo = 80)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DatosInvalidosException($"El campo '{campo}' no puede estar vacío.");

        valor = valor.Trim();
        if (valor.Length > maximo)
            throw new DatosInvalidosException($"El campo '{campo}' admite máximo {maximo} caracteres.");

        return valor;
    }

    public static double Rango(double valor, double minimo, double maximo, string campo)
    {
        if (double.IsNaN(valor) || double.IsInfinity(valor) || valor < minimo || valor > maximo)
            throw new DatosInvalidosException($"El campo '{campo}' debe estar entre {minimo} y {maximo}.");
        return valor;
    }

    public static int Rango(int valor, int minimo, int maximo, string campo)
    {
        if (valor < minimo || valor > maximo)
            throw new DatosInvalidosException($"El campo '{campo}' debe estar entre {minimo} y {maximo}.");
        return valor;
    }
}
