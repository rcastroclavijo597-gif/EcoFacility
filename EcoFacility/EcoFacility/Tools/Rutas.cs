using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Tools
{
    public static class Rutas
    {
        public static string CarpetaDatos => Path.Combine(AppContext.BaseDirectory, "Datos");

        public static string Archivo(string nombre)
        {
            try
            {
                Directory.CreateDirectory(CarpetaDatos);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new PersistenciaException($"No se pudo crear la carpeta de datos '{CarpetaDatos}'.", ex);
            }
            return Path.Combine(CarpetaDatos, nombre);
        }
    }
}
