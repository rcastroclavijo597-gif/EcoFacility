using EcoFacility.Domain.Instalaciones;

namespace EcoFacility.Tools.Estructuras
{
    public class ArbolInstalacion
    {
        public NodoInstalacion Raiz { get; }

        private ArbolInstalacion(NodoInstalacion raiz)
        {
            Raiz = raiz;
        }

        public static ArbolInstalacion Construir(Instalacion instalacion)
        {
            NodoInstalacion raiz = new NodoInstalacion(instalacion.ToString(), TipoNodo.Universidad, instalacion);
            foreach (Bloque bloque in instalacion.Bloques)
            {
                NodoInstalacion nodoBloque = raiz.AgregarHijo(new NodoInstalacion(bloque.Nombre, TipoNodo.Bloque, bloque));
                foreach (Piso piso in bloque.Pisos)
                {
                    NodoInstalacion nodoPiso = nodoBloque.AgregarHijo(new NodoInstalacion(piso.ToString(), TipoNodo.Piso, piso));
                    foreach (Zona zona in piso.Zonas)
                    {
                        NodoInstalacion nodoZona = nodoPiso.AgregarHijo(new NodoInstalacion(zona.ToString(), TipoNodo.Zona, zona));
                        foreach (Equipo equipo in zona.Equipos)
                            nodoZona.AgregarHijo(new NodoInstalacion(equipo.ToString(), TipoNodo.Equipo, equipo));
                    }
                }
            }
            return new ArbolInstalacion(raiz);
        }

        public static double SumarRecursivo(NodoInstalacion nodo, Func<Zona, double> valorZona)
        {
            if (nodo == null) return 0;
            if (nodo.Tipo == TipoNodo.Zona) return valorZona((Zona)nodo.Elemento);

            double suma = 0;
            foreach (NodoInstalacion hijo in nodo.Hijos)
                suma += SumarRecursivo(hijo, valorZona);
            return suma;
        }

        public static int Contar(NodoInstalacion nodo, TipoNodo tipo)
        {
            if (nodo == null) return 0;
            int cantidad = nodo.Tipo == tipo ? 1 : 0;
            foreach (NodoInstalacion hijo in nodo.Hijos)
                cantidad += Contar(hijo, tipo);
            return cantidad;
        }

        public static string RutaCompleta(NodoInstalacion nodo)
        {
            if (nodo == null) return string.Empty;
            if (nodo.Padre == null) return nodo.Nombre;
            return RutaCompleta(nodo.Padre) + " > " + nodo.Nombre;
        }
    }
}
