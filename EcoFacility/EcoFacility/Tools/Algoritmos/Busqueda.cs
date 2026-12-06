namespace EcoFacility.Tools.Algoritmos
{
    public static class Busqueda
    {
        public static List<T> Lineal<T>(IEnumerable<T> datos, Predicate<T> criterio)
        {
            List<T> resultado = new List<T>();
            foreach (T dato in datos)
            {
                if (criterio(dato))
                    resultado.Add(dato);
            }
            return resultado;
        }
    }
}
