using EcoFacility.Contracts;

namespace EcoFacility.Tools
{
    public static class Ids
    {
        public static int Siguiente<T>(IEnumerable<T> lista) where T : IEntity<int>
        {
            int maximo = 0;
            foreach (T elemento in lista)
            {
                if (elemento.Id > maximo)
                    maximo = elemento.Id;
            }
            return maximo + 1;
        }
    }
}
