namespace EcoFacility.Tools.Estructuras
{
    public class ColaEnlazada<T>
    {
        private class Nodo
        {
            public T Valor;
            public Nodo Siguiente;

            public Nodo(T valor)
            {
                Valor = valor;
            }
        }

        private Nodo _frente;
        private Nodo _final;
        private int _cantidad;

        public int Cantidad => _cantidad;
        public bool EstaVacia => _cantidad == 0;

        public void Encolar(T valor)
        {
            Nodo nuevo = new Nodo(valor);
            if (_final == null)
            {
                _frente = nuevo;
                _final = nuevo;
            }
            else
            {
                _final.Siguiente = nuevo;
                _final = nuevo;
            }
            _cantidad++;
        }

        public bool IntentarDesencolar(out T valor)
        {
            if (_frente == null)
            {
                valor = default;
                return false;
            }

            valor = _frente.Valor;
            _frente = _frente.Siguiente;
            if (_frente == null) _final = null;
            _cantidad--;
            return true;
        }
    }
}
