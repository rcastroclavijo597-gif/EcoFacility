using System.ComponentModel;
using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Tools.Estructuras;

namespace EcoFacility.Services;

public class ResultadoRuta
{
    public List<string> Ruta { get; set; } = new List<string>();
    public double DistanciaM { get; set; }
    public double PerdidasPorcentaje { get; set; }
}

public class ResultadoFalla
{
    public string NodoFalla { get; set; }
    public List<Zona> ZonasAfectadas { get; set; } = new List<Zona>();
    public double PotenciaAfectadaKW { get; set; }
    public int NodosConEnergia { get; set; }
}

public class FlujoNodo
{
    [DisplayName("Nodo de la red")] public string Nodo { get; set; }
    [DisplayName("Energía 24 h (kWh)")] public double EnergiaKWh { get; set; }
    [DisplayName("Potencia media (kW)")] public double PotenciaMediaKW { get; set; }
    [DisplayName("Costo 24 h ($)")] public double Costo { get; set; }
}

/// <summary>
/// Red de distribución eléctrica modelada como GRAFO:
///   Subestación → Tablero de bloque → Tablero de piso → Zona
/// más un enlace de respaldo entre los tableros de los bloques 1 y 2.
/// </summary>
public class ServicioRedElectrica
{
    public const string Subestacion = "Subestación principal";
    /// <summary>Pérdida estimada en el cable: 1,5 % por cada 100 m.</summary>
    public const double PerdidaPorMetro = 0.015;

    private readonly ServicioInstalacion _instalacion;
    private readonly ServicioConsumo _consumo;
    private readonly Func<Configuracion> _configuracion;
    private Dictionary<int, string> _nodoPorZona = new Dictionary<int, string>();

    public GrafoRedElectrica Grafo { get; private set; }
    public List<string> Tableros { get; private set; } = new List<string>();

    public ServicioRedElectrica(ServicioInstalacion instalacion, ServicioConsumo consumo, Func<Configuracion> configuracion)
    {
        _instalacion = instalacion;
        _consumo = consumo;
        _configuracion = configuracion;
        _instalacion.EstructuraCambiada += (s, e) => Reconstruir();
        Reconstruir();
    }

    public void Reconstruir()
    {
        var grafo = new GrafoRedElectrica();
        var tableros = new List<string>();
        var tablerosBloque = new List<string>();
        var nodoPorZona = new Dictionary<int, string>();
        grafo.AgregarNodo(Subestacion);

        int indiceBloque = 0;
        foreach (var bloque in _instalacion.Datos.Bloques)
        {
            indiceBloque++;
            string tableroBloque = $"Tablero {bloque.Nombre}";
            if (grafo.Existe(tableroBloque)) tableroBloque += $" (#{bloque.Id})";
            grafo.AgregarArista(Subestacion, tableroBloque, 40 + 25 * indiceBloque);
            tableros.Add(tableroBloque);
            tablerosBloque.Add(tableroBloque);

            foreach (var piso in bloque.Pisos.OrderBy(p => p.Numero))
            {
                string tableroPiso = $"{tableroBloque} - P{piso.Numero}";
                if (grafo.Existe(tableroPiso)) tableroPiso += " (bis)";
                grafo.AgregarArista(tableroBloque, tableroPiso, 5 + piso.AlturaEntrepiso * piso.Numero);
                tableros.Add(tableroPiso);

                foreach (var zona in piso.Zonas)
                {
                    string nodoZona = grafo.Existe(zona.Codigo) ? $"{zona.Codigo} (#{zona.Id})" : zona.Codigo;
                    grafo.AgregarArista(tableroPiso, nodoZona, 3 + zona.X + zona.Largo / 2 + zona.Y);
                    nodoPorZona[zona.Id] = nodoZona;
                }
            }
        }

        // Enlace de respaldo: permite que Dijkstra encuentre rutas alternas.
        if (tablerosBloque.Count >= 2)
            grafo.AgregarArista(tablerosBloque[0], tablerosBloque[1], 60);

        Grafo = grafo;
        Tableros = tableros;
        _nodoPorZona = nodoPorZona;
    }

    /// <summary>Ruta de menor longitud de cable desde la subestación hasta una zona (Dijkstra).</summary>
    public ResultadoRuta RutaHaciaZona(int zonaId)
    {
        if (!_nodoPorZona.TryGetValue(zonaId, out string nodo))
            throw new DatosInvalidosException("La zona no está conectada a la red.");

        var (ruta, distancia) = Grafo.RutaMasCorta(Subestacion, nodo);
        return new ResultadoRuta
        {
            Ruta = ruta,
            DistanciaM = distancia,
            PerdidasPorcentaje = distancia * PerdidaPorMetro
        };
    }

    /// <summary>Simula la falla de un nodo y encuentra las zonas que quedan sin energía (DFS recursivo).</summary>
    public ResultadoFalla SimularFalla(string nodoFalla)
    {
        if (!Grafo.Existe(nodoFalla))
            throw new DatosInvalidosException("Seleccione un nodo válido de la red.");

        var conEnergia = Grafo.Alcanzables(Subestacion, nodoFalla);
        var afectadas = _nodoPorZona
            .Where(par => !conEnergia.Contains(par.Value))
            .Select(par => _instalacion.ObtenerZona(par.Key))
            .Where(z => z != null)
            .ToList();

        return new ResultadoFalla
        {
            NodoFalla = nodoFalla,
            ZonasAfectadas = afectadas,
            PotenciaAfectadaKW = afectadas.Sum(z => z.PotenciaInstaladaKW),
            NodosConEnergia = conEnergia.Count
        };
    }

    /// <summary>
    /// Flujo de energía que pasa por cada tablero en las últimas 24 h.
    /// Se calcula con un recorrido RECURSIVO del árbol de la instalación.
    /// </summary>
    public List<FlujoNodo> FlujoPorNodo(int horas = 24)
    {
        var lista = new List<FlujoNodo>();
        if (!_consumo.TieneDatos) return lista;

        DateTime fin = _consumo.FechaReferencia.AddHours(1);
        DateTime desde = fin.AddHours(-horas);
        double tarifa = _configuracion().TarifaKWh;
        RecorrerFlujo(_instalacion.Arbol.Raiz, 0, lista, desde, fin, horas, tarifa);
        return lista;
    }

    private void RecorrerFlujo(NodoInstalacion nodo, int nivel, List<FlujoNodo> lista,
        DateTime desde, DateTime hasta, int horas, double tarifa)
    {
        if (nodo.Tipo == TipoNodo.Zona || nodo.Tipo == TipoNodo.Equipo) return; // caso base

        double energia = ArbolInstalacion.SumarRecursivo(nodo, z => _consumo.ConsumoZona(z.Id, desde, hasta));
        string nombre = nodo.Tipo == TipoNodo.Universidad ? Subestacion : "Tablero " + nodo.Nombre;
        lista.Add(new FlujoNodo
        {
            Nodo = new string(' ', nivel * 4) + nombre,
            EnergiaKWh = Math.Round(energia, 2),
            PotenciaMediaKW = Math.Round(energia / horas, 2),
            Costo = Math.Round(energia * tarifa, 0)
        });

        foreach (var hijo in nodo.Hijos)
            RecorrerFlujo(hijo, nivel + 1, lista, desde, hasta, horas, tarifa); // caso recursivo
    }
}
