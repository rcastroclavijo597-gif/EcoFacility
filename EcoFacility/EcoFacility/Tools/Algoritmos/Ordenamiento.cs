namespace EcoFacility.Tools.Algoritmos
{
    public static class Ordenamiento
    {
        public static void QuickSort<T>(List<T> lista, Comparison<T> comparar)
        {
            if (lista == null) throw new ArgumentNullException(nameof(lista));
            QuickSortRecursivo(lista, 0, lista.Count - 1, comparar);
        }

        private static void QuickSortRecursivo<T>(List<T> lista, int inicio, int fin, Comparison<T> comparar)
        {
            if (inicio >= fin) return;

            int posicionPivote = Particionar(lista, inicio, fin, comparar);
            QuickSortRecursivo(lista, inicio, posicionPivote - 1, comparar);
            QuickSortRecursivo(lista, posicionPivote + 1, fin, comparar);
        }

        private static int Particionar<T>(List<T> lista, int inicio, int fin, Comparison<T> comparar)
        {
            int medio = inicio + (fin - inicio) / 2;
            Intercambiar(lista, medio, fin);
            T pivote = lista[fin];

            int i = inicio - 1;
            for (int j = inicio; j < fin; j++)
            {
                if (comparar(lista[j], pivote) <= 0)
                {
                    i++;
                    Intercambiar(lista, i, j);
                }
            }
            Intercambiar(lista, i + 1, fin);
            return i + 1;
        }

        private static void Intercambiar<T>(List<T> lista, int a, int b)
        {
            T temporal = lista[a];
            lista[a] = lista[b];
            lista[b] = temporal;
        }
    }
}
