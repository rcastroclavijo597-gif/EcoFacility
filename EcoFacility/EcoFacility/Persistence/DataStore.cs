using System.Text;
using EcoFacility.Contracts;
using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Persistence
{
    public class DataStore<T> : IDataStore<T> where T : class, IFactory<T>, ISerialize<T>
    {
        private readonly string _path;

        public DataStore(string path)
        {
            _path = path;
            try
            {
                if (!File.Exists(_path))
                    File.Create(_path).Close();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new PersistenciaException($"No se pudo crear el archivo '{Path.GetFileName(_path)}'.", ex);
            }
        }

        public IEnumerable<T> LoadAll()
        {
            List<T> list = new List<T>();
            int numeroLinea = 0;
            try
            {
                using (StreamReader sr = new StreamReader(_path))
                {
                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine() ?? string.Empty;
                        numeroLinea++;

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        list.Add(T.Create(line));
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new PersistenciaException($"No se pudo leer el archivo '{Path.GetFileName(_path)}'.", ex);
            }
            catch (Exception ex) when (ex is FormatException || ex is ArgumentException || ex is DatosInvalidosException)
            {
                throw new PersistenciaException(
                    $"El archivo '{Path.GetFileName(_path)}' tiene un error en la línea {numeroLinea}: {ex.Message}", ex);
            }
            return list;
        }

        public void SaveAll(IEnumerable<T> list)
        {
            StringBuilder sb = new StringBuilder();
            foreach (T item in list)
                sb.AppendLine(T.Serialize(item));

            try
            {
                using (StreamWriter sw = new StreamWriter(_path, false))
                {
                    sw.Write(sb.ToString());
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new PersistenciaException($"No se pudo guardar el archivo '{Path.GetFileName(_path)}'.", ex);
            }
        }
    }
}
