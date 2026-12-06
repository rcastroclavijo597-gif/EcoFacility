using System.Globalization;
using System.Text;
using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Infrastructure;

/// <summary>
/// Exporta tablas a CSV separado por punto y coma (formato que Excel en español abre directamente).
/// Se escribe con BOM UTF-8 para que las tildes se vean bien.
/// </summary>
public class ExportadorCsv
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-CO");

    public async Task ExportarAsync(string ruta, IReadOnlyList<string> encabezados, IEnumerable<object[]> filas)
    {
        if (string.IsNullOrWhiteSpace(ruta)) throw new DatosInvalidosException("Seleccione una ruta para el archivo CSV.");
        if (encabezados == null || filas == null) throw new ArgumentNullException(encabezados == null ? nameof(encabezados) : nameof(filas));

        var texto = new StringBuilder();
        texto.AppendLine(string.Join(";", encabezados.Select(Escapar)));
        foreach (var fila in filas)
            texto.AppendLine(string.Join(";", fila.Select(valor => Escapar(Formatear(valor)))));

        try
        {
            await File.WriteAllTextAsync(ruta, texto.ToString(), new UTF8Encoding(true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PersistenciaException("No se pudo escribir el archivo CSV: " + ex.Message, ex);
        }
    }

    private static string Formatear(object valor) => valor switch
    {
        null => "",
        DateTime fecha => fecha.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        double numero => numero.ToString("0.###", Cultura),
        IFormattable formateable => formateable.ToString(null, Cultura),
        _ => valor.ToString()
    };

    private static string Escapar(string texto)
    {
        if (string.IsNullOrEmpty(texto)) return "";
        if (texto.Contains(';') || texto.Contains('"') || texto.Contains('\n'))
            return "\"" + texto.Replace("\"", "\"\"") + "\"";
        return texto;
    }
}
