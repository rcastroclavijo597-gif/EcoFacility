using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Tools.Estructuras;

public class AristaRed
{
    public string Destino { get; }
    public double LongitudM { get; }

    public AristaRed(string destino, double longitudM)
    {
        Destino = destino;
        LongitudM = longitudM;
    }
}

/// <summary>
/// ESTRUCTURA IMPLEMENTADA POR EL EQUIPO.
/// Grafo no dirigido y ponderado de la red eléctrica (subestación → tableros → zonas),
/// representado con LISTAS DE ADYACENCIA (Dictionary de listas).
/// El peso de cada arista es la longitud del cable en metros.
///
/// - Dijkstra (usa PriorityQueue de .NET, ESTRUCTURA SELECCIONADA): ruta de menor longitud. O((V + E) log V)
/// - DFS RECURSIVO: nodos que siguen con energía si falla un tablero. O(V + E)
/// </summary>
public class GrafoRedElectrica
{
    private readonly Dictionary<string, List<AristaRed>> _adyacencia = new Dictionary<string, List<AristaRed>>();

    public IEnumerable<string> Nodos => _adyacencia.Keys;
    public int CantidadNodos => _adyacencia.Count;
    public int CantidadAristas => _adyacencia.Values.Sum(l => l.Count) / 2;

    public bool Existe(string nodo) => nodo != null && _adyacencia.ContainsKey(nodo);

    public void AgregarNodo(string nodo)
    {
        if (string.IsNullOrWhiteSpace(nodo)) throw new DatosInvalidosException("El nombre del nodo no puede estar vacío.");
        if (!_adyacencia.ContainsKey(nodo))
            _adyacencia[nodo] = new List<AristaRed>();
    }

    public void AgregarArista(string origen, string destino, double longitudM)
    {
        if (longitudM <= 0) throw new DatosInvalidosException("La longitud del cable debe ser positiva.");
        if (origen == destino) throw new DatosInvalidosException("Una arista no puede conectar un nodo consigo mismo.");

        AgregarNodo(origen);
        AgregarNodo(destino);
        _adyacencia[origen].Add(new AristaRed(destino, longitudM));
        _adyacencia[destino].Add(new AristaRed(origen, longitudM));
    }

    public IReadOnlyList<AristaRed> Vecinos(string nodo)
    {
        if (!Existe(nodo)) throw new DatosInvalidosException($"El nodo '{nodo}' no existe en la red.");
        return _adyacencia[nodo];
    }

    /// <summary>
    /// Nodos alcanzables desde el origen sin pasar por el nodo excluido (simula una falla).
    /// </summary>
    public HashSet<string> Alcanzables(string origen, string nodoExcluido = null)
    {
        if (!Existe(origen)) throw new DatosInvalidosException($"El nodo '{origen}' no existe en la red.");
        var visitados = new HashSet<string>();
        if (origen != nodoExcluido)
            DfsRecursivo(origen, nodoExcluido, visitados);
        return visitados;
    }

    /// <summary>
    /// RECURSIVO. Búsqueda en profundidad.
    /// Caso base: todos los vecinos ya fueron visitados (o están excluidos).
    /// </summary>
    private void DfsRecursivo(string actual, string excluido, HashSet<string> visitados)
    {
        visitados.Add(actual);
        foreach (var arista in _adyacencia[actual])
        {
            if (arista.Destino != excluido && !visitados.Contains(arista.Destino))
                DfsRecursivo(arista.Destino, excluido, visitados);
        }
    }

    /// <summary>Algoritmo de Dijkstra: ruta de menor longitud entre dos nodos.</summary>
    public (List<string> Ruta, double Distancia) RutaMasCorta(string origen, string destino)
    {
        if (!Existe(origen)) throw new DatosInvalidosException($"El nodo '{origen}' no existe en la red.");
        if (!Existe(destino)) throw new DatosInvalidosException($"El nodo '{destino}' no existe en la red.");

        var distancia = new Dictionary<string, double>();
        var previo = new Dictionary<string, string>();
        foreach (var nodo in _adyacencia.Keys)
            distancia[nodo] = double.PositiveInfinity;

        distancia[origen] = 0;
        var cola = new PriorityQueue<string, double>();
        cola.Enqueue(origen, 0);

        while (cola.TryDequeue(out string actual, out double distanciaActual))
        {
            if (distanciaActual > distancia[actual]) continue; // entrada obsoleta
            if (actual == destino) break;

            foreach (var arista in _adyacencia[actual])
            {
                double nueva = distanciaActual + arista.LongitudM;
                if (nueva < distancia[arista.Destino])
                {
                    distancia[arista.Destino] = nueva;
                    previo[arista.Destino] = actual;
                    cola.Enqueue(arista.Destino, nueva);
                }
            }
        }

        if (double.IsPositiveInfinity(distancia[destino]))
            return (new List<string>(), double.PositiveInfinity);

        var ruta = new List<string>();
        string paso = destino;
        while (paso != null)
        {
            ruta.Add(paso);
            paso = previo.TryGetValue(paso, out string anterior) ? anterior : null;
        }
        ruta.Reverse();
        return (ruta, distancia[destino]);
    }
}
