namespace EcoFacility.Tools.Estructuras
{
    public class MonticuloMaximo<T>
    {
        private T[] _datos = new T[16];
        private int _cantidad;
        private readonly IComparer<T> _comparador;

        public MonticuloMaximo(IComparer<T> comparador)
        {
            _comparador = comparador;
        }

        public int Cantidad => _cantidad;
        public bool EstaVacio => _cantidad == 0;

        public void Insertar(T elemento)
        {
            if (_cantidad == _datos.Length)
                Array.Resize(ref _datos, _datos.Length * 2);

            _datos[_cantidad] = elemento;
            Flotar(_cantidad);
            _cantidad++;
        }

        public T VerMaximo()
        {
            if (_cantidad == 0)
                throw new InvalidOperationException("El montículo está vacío.");
            return _datos[0];
        }

        public T ExtraerMaximo()
        {
            T maximo = VerMaximo();
            _cantidad--;
            _datos[0] = _datos[_cantidad];
            _datos[_cantidad] = default;
            if (_cantidad > 0) Hundir(0);
            return maximo;
        }

        public void Limpiar()
        {
            _datos = new T[16];
            _cantidad = 0;
        }

        private void Flotar(int i)
        {
            while (i > 0)
            {
                int padre = (i - 1) / 2;
                if (_comparador.Compare(_datos[i], _datos[padre]) <= 0) break;
                Intercambiar(i, padre);
                i = padre;
            }
        }

        private void Hundir(int i)
        {
            int izquierdo = 2 * i + 1;
            int derecho = 2 * i + 2;
            int mayor = i;

            if (izquierdo < _cantidad && _comparador.Compare(_datos[izquierdo], _datos[mayor]) > 0)
                mayor = izquierdo;
            if (derecho < _cantidad && _comparador.Compare(_datos[derecho], _datos[mayor]) > 0)
                mayor = derecho;

            if (mayor != i)
            {
                Intercambiar(i, mayor);
                Hundir(mayor);
            }
        }

        private void Intercambiar(int a, int b)
        {
            T temporal = _datos[a];
            _datos[a] = _datos[b];
            _datos[b] = temporal;
        }
    }
}
