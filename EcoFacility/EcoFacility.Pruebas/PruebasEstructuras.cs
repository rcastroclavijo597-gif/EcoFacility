using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Fabricas;
using EcoFacility.Tools.Algoritmos;
using EcoFacility.Tools.Estructuras;
using Xunit;

// Las pruebas usan la sesión estática: se ejecutan una por una.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace EcoFacility.Pruebas;

public class PruebasOrdenamiento
{
    [Fact]
    public void QuickSort_OrdenaNumerosAleatorios()
    {
        var azar = new Random(1);
        var lista = Enumerable.Range(0, 2000).Select(_ => azar.Next(10000)).ToList();
        var esperado = lista.OrderBy(x => x).ToList();

        Ordenamiento.QuickSort(lista, (a, b) => a.CompareTo(b));

        Assert.Equal(esperado, lista);
    }

    [Fact]
    public void QuickSort_ListaYaOrdenadaGrande_NoDesbordaLaPila()
    {
        var lista = Enumerable.Range(0, 200000).ToList();
        Ordenamiento.QuickSort(lista, (a, b) => b.CompareTo(a)); // la invierte

        Assert.Equal(199999, lista[0]);
        Assert.Equal(0, lista[^1]);
    }

    [Fact]
    public void MergeSort_EsEstable()
    {
        var lista = new List<(int Clave, string Orden)> { (2, "a"), (1, "b"), (2, "c"), (1, "d") };

        var resultado = Ordenamiento.MergeSort(lista, (x, y) => x.Clave.CompareTo(y.Clave));

        Assert.Equal(new[] { "b", "d", "a", "c" }, resultado.Select(r => r.Orden));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    public void Ordenamientos_CasosBorde(int cantidad)
    {
        var lista = Enumerable.Range(0, cantidad).Reverse().ToList();
        var copia = Ordenamiento.MergeSort(lista, (a, b) => a.CompareTo(b));
        Ordenamiento.QuickSort(lista, (a, b) => a.CompareTo(b));

        Assert.Equal(Enumerable.Range(0, cantidad), lista);
        Assert.Equal(Enumerable.Range(0, cantidad), copia);
    }
}

public class PruebasBusqueda
{
    [Fact]
    public void BinariaRecursiva_EncuentraElementoExistente()
    {
        var lista = new List<int> { 1, 3, 5, 7, 9, 11 };
        Assert.Equal(3, Busqueda.BinariaRecursiva(lista, 7, x => x));
    }

    [Fact]
    public void BinariaRecursiva_DevuelveMenosUnoSiNoExiste()
    {
        var lista = new List<int> { 1, 3, 5, 7 };
        Assert.Equal(-1, Busqueda.BinariaRecursiva(lista, 4, x => x));
    }

    [Fact]
    public void LimiteInferior_UsaPocasComparaciones()
    {
        var lista = Enumerable.Range(0, 1_000_000).ToList();

        int indice = Busqueda.LimiteInferior(lista, 765_432, x => x, out int comparaciones);

        Assert.Equal(765_432, indice);
        Assert.True(comparaciones <= 21, $"Se esperaban ≤ 21 comparaciones (log₂ n) y hubo {comparaciones}.");
    }

    [Fact]
    public void Lineal_FiltraPorCriterio()
    {
        var pares = Busqueda.Lineal(Enumerable.Range(1, 10), x => x % 2 == 0);
        Assert.Equal(new[] { 2, 4, 6, 8, 10 }, pares);
    }
}

public class PruebasMonticuloYCola
{
    [Fact]
    public void Monticulo_ExtraeDeMayorAMenor()
    {
        var monticulo = new MonticuloMaximo<int>();
        foreach (int valor in new[] { 5, 1, 9, 3, 7, 9, 2 }) monticulo.Insertar(valor);

        var extraidos = new List<int>();
        while (!monticulo.EstaVacio) extraidos.Add(monticulo.ExtraerMaximo());

        Assert.Equal(new[] { 9, 9, 7, 5, 3, 2, 1 }, extraidos);
    }

    [Fact]
    public void Monticulo_EliminarMantieneLaPropiedad()
    {
        var monticulo = new MonticuloMaximo<int>();
        for (int i = 1; i <= 20; i++) monticulo.Insertar(i);

        Assert.True(monticulo.Eliminar(x => x == 20));
        Assert.True(monticulo.Eliminar(x => x == 7));
        Assert.False(monticulo.Eliminar(x => x == 99));

        var ordenados = monticulo.ObtenerOrdenados();
        Assert.Equal(18, ordenados.Count);
        Assert.Equal(19, ordenados[0]);
        Assert.DoesNotContain(7, ordenados);
        Assert.Equal(ordenados.OrderByDescending(x => x), ordenados);
        Assert.Equal(18, monticulo.Cantidad); // ObtenerOrdenados no modifica el original
    }

    [Fact]
    public void Monticulo_VacioLanzaExcepcion()
    {
        Assert.Throws<InvalidOperationException>(() => new MonticuloMaximo<int>().ExtraerMaximo());
    }

    [Fact]
    public void Cola_RespetaOrdenFifo()
    {
        var cola = new ColaEnlazada<string>();
        cola.Encolar("a");
        cola.Encolar("b");
        cola.Encolar("c");

        Assert.Equal("a", cola.Desencolar());
        Assert.Equal("b", cola.VerFrente());
        Assert.Equal(2, cola.Cantidad);
        Assert.True(cola.IntentarDesencolar(out var b));
        Assert.Equal("b", b);
        Assert.Equal("c", cola.Desencolar());
        Assert.False(cola.IntentarDesencolar(out _));
        Assert.Throws<InvalidOperationException>(() => cola.Desencolar());
    }

    [Fact]
    public void Cola_EsSeguraConVariosHilos()
    {
        var cola = new ColaEnlazada<int>();
        Parallel.For(0, 10000, i => cola.Encolar(i));
        Assert.Equal(10000, cola.Cantidad);
    }
}

public class PruebasArbolYGrafo
{
    private static ArbolInstalacion CrearArbol() =>
        ArbolInstalacion.Construir(FabricaInstalacion.CrearUniversidadPopularCesarAguachica());

    [Fact]
    public void Arbol_CuentaZonasRecursivamente()
    {
        var arbol = CrearArbol();
        // Bloque 1: 17 + 3 + 7 = 27 · Bloque 2: 5 + 5 + 5 = 15 · Áreas comunes: 3
        Assert.Equal(45, ArbolInstalacion.Contar(arbol.Raiz, TipoNodo.Zona));
        Assert.Equal(3, ArbolInstalacion.Contar(arbol.Raiz, TipoNodo.Bloque));
        Assert.Equal(5, ArbolInstalacion.Altura(arbol.Raiz)); // Universidad → Bloque → Piso → Zona → Equipo
    }

    [Fact]
    public void Arbol_SumaRecursivaIgualALaSumaDirecta()
    {
        var arbol = CrearArbol();
        double recursiva = ArbolInstalacion.SumarRecursivo(arbol.Raiz, z => z.Area);
        double directa = ArbolInstalacion.ObtenerZonas(arbol.Raiz).Sum(z => z.Area);
        Assert.Equal(directa, recursiva, 6);
    }

    [Fact]
    public void Arbol_RutaCompletaYBusqueda()
    {
        var arbol = CrearArbol();
        var nodo = ArbolInstalacion.Buscar(arbol.Raiz, n => n.Elemento is Zona z && z.Codigo == "B1-BIB");

        Assert.NotNull(nodo);
        Assert.Equal("Universidad Popular del Cesar - Seccional Aguachica > Bloque 1 > Piso 2 > B1-BIB - Biblioteca",
            ArbolInstalacion.RutaCompleta(nodo));
    }

    [Fact]
    public void Grafo_DijkstraEncuentraLaRutaMasCorta()
    {
        var grafo = new GrafoRedElectrica();
        grafo.AgregarArista("A", "B", 10);
        grafo.AgregarArista("B", "C", 10);
        grafo.AgregarArista("A", "C", 50);
        grafo.AgregarArista("C", "D", 5);

        var (ruta, distancia) = grafo.RutaMasCorta("A", "D");

        Assert.Equal(new[] { "A", "B", "C", "D" }, ruta);
        Assert.Equal(25, distancia);
    }

    [Fact]
    public void Grafo_DfsDetectaNodosAisladosPorUnaFalla()
    {
        var grafo = new GrafoRedElectrica();
        grafo.AgregarArista("S", "T1", 10);
        grafo.AgregarArista("T1", "Z1", 5);
        grafo.AgregarArista("T1", "Z2", 5);
        grafo.AgregarArista("S", "T2", 10);
        grafo.AgregarArista("T2", "Z3", 5);

        var conEnergia = grafo.Alcanzables("S", "T1");

        Assert.Contains("Z3", conEnergia);
        Assert.DoesNotContain("Z1", conEnergia);
        Assert.DoesNotContain("Z2", conEnergia);
    }

    [Fact]
    public void Grafo_RechazaLongitudesInvalidas()
    {
        var grafo = new GrafoRedElectrica();
        Assert.Throws<DatosInvalidosException>(() => grafo.AgregarArista("A", "B", 0));
    }
}

public class PruebasDominio
{
    [Fact]
    public void Equipo_RechazaPotenciaNegativa()
    {
        var equipo = new Equipo();
        Assert.Throws<DatosInvalidosException>(() => equipo.PotenciaW = -5);
    }

    [Fact]
    public void Zona_CalculaAreaVolumenYPotencia()
    {
        int id = 1;
        var zona = FabricaInstalacion.CrearZona(ref id, "T-1", "Aula de prueba", TipoZona.Aula);

        Assert.Equal(48, zona.Area);
        Assert.Equal(144, zona.Volumen);
        // 12×18 + 2×1200 + 300 + 150 = 3066 W
        Assert.Equal(3.066, zona.PotenciaInstaladaKW, 3);
        Assert.Equal(2, id);
    }

    [Fact]
    public void Configuracion_ValidaHorario()
    {
        var configuracion = new Configuracion { HoraApertura = 10, HoraCierre = 8 };
        Assert.Throws<DatosInvalidosException>(() => configuracion.Validar());
    }
}
