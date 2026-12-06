
namespace EcoFacility.Tools.Estructuras
{
    public class NodoInstalacion
    {
        private readonly List<NodoInstalacion> _hijos = new List<NodoInstalacion>();

        public string Nombre { get; }
        public TipoNodo Tipo { get; }
        public object Elemento { get; }
        public NodoInstalacion Padre { get; private set; }
        public IReadOnlyList<NodoInstalacion> Hijos => _hijos;

        public NodoInstalacion(string nombre, TipoNodo tipo, object elemento)
        {
            Nombre = nombre;
            Tipo = tipo;
            Elemento = elemento;
        }

        public NodoInstalacion AgregarHijo(NodoInstalacion hijo)
        {
            hijo.Padre = this;
            _hijos.Add(hijo);
            return hijo;
        }

        public override string ToString() => Nombre;
    }
}
