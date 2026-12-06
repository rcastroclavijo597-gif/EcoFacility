using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using EcoFacility.Contracts;
using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Infrastructure;

/// <summary>
/// Serializa y deserializa objetos en formato JSON con System.Text.Json.
/// Los enum se guardan como texto ("Aula", "Critica") para que el archivo sea legible.
/// </summary>
public class SerializadorJson : ISerializador
{
    private readonly JsonSerializerOptions _opciones = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public string Serializar<T>(T objeto)
    {
        try
        {
            return JsonSerializer.Serialize(objeto, _opciones);
        }
        catch (NotSupportedException ex)
        {
            throw new PersistenciaException("No se pudo convertir la información a JSON.", ex);
        }
    }

    public T Deserializar<T>(string texto)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(texto, _opciones);
        }
        catch (JsonException ex)
        {
            throw new PersistenciaException("El archivo de datos no tiene un formato JSON válido.", ex);
        }
        catch (DatosInvalidosException ex)
        {
            throw new PersistenciaException("El archivo de datos contiene valores inválidos: " + ex.Message, ex);
        }
    }
}
