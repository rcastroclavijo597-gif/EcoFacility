using System.Text;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Resources;
using EcoFacility.Services;

namespace EcoFacility.Presentation.Vistas;

/// <summary>Red de distribución como grafo: Dijkstra, simulación de fallas (DFS) y flujo por tablero.</summary>
public class VistaRedElectrica : UserControl, IActualizable
{
    private readonly AplicacionEcoFacility _app;
    private readonly Label _estadisticas = new Label { AutoSize = true, Font = Tema.Normal, ForeColor = Tema.TextoSecundario, Margin = new Padding(12, 14, 0, 0) };
    private readonly ComboBox _zonaDestino = Ui.Combo(240);
    private readonly ComboBox _nodoFalla = Ui.Combo(260);
    private readonly TextBox _textoRuta = Ui.AreaTexto();
    private readonly TextBox _textoFalla = Ui.AreaTexto();
    private readonly DataGridView _tablaFlujo = Ui.Tabla();

    public bool ActualizarEnTiempoReal => false;

    public VistaRedElectrica(AplicacionEcoFacility app)
    {
        _app = app;
        Dock = DockStyle.Fill;
        BackColor = Tema.Fondo;

        var raiz = Ui.Filas(48, -1);
        raiz.Padding = new Padding(8);

        var barra = Ui.Barra();
        barra.Controls.Add(Ui.Titulo("Red eléctrica (grafo)"));
        barra.Controls.Add(_estadisticas);

        var izquierda = Ui.Filas(44, -1, 44, -1);
        var botonRuta = Ui.Boton("Ruta más corta (Dijkstra)");
        var barraRuta = Ui.Barra();
        barraRuta.Controls.AddRange(new Control[] { Ui.Etiqueta("Zona destino:"), _zonaDestino, botonRuta });
        var botonFalla = Ui.Boton("Simular falla (DFS)", false);
        var barraFalla = Ui.Barra();
        barraFalla.Controls.AddRange(new Control[] { Ui.Etiqueta("Nodo que falla:"), _nodoFalla, botonFalla });
        izquierda.Controls.Add(barraRuta, 0, 0);
        izquierda.Controls.Add(_textoRuta, 0, 1);
        izquierda.Controls.Add(barraFalla, 0, 2);
        izquierda.Controls.Add(_textoFalla, 0, 3);

        var derecha = Ui.Filas(44, -1);
        var botonFlujo = Ui.Boton("Actualizar flujo", false);
        var barraFlujo = Ui.Barra();
        barraFlujo.Controls.Add(Ui.Etiqueta("Flujo de energía por tablero (últimas 24 h, recorrido recursivo):"));
        barraFlujo.Controls.Add(botonFlujo);
        derecha.Controls.Add(barraFlujo, 0, 0);
        derecha.Controls.Add(_tablaFlujo, 0, 1);

        var cuerpo = Ui.Columnas(50, 50);
        cuerpo.Controls.Add(izquierda, 0, 0);
        cuerpo.Controls.Add(derecha, 1, 0);

        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(cuerpo, 0, 1);
        Controls.Add(raiz);

        botonRuta.Click += (s, e) => Ui.Ejecutar(CalcularRuta);
        botonFalla.Click += (s, e) => Ui.Ejecutar(SimularFalla);
        botonFlujo.Click += (s, e) => ActualizarFlujo();

        _textoRuta.Text = "La red se modela como un grafo no dirigido y ponderado (listas de adyacencia).\r\n" +
                          "Nodos: subestación, tableros de bloque, tableros de piso y zonas.\r\n" +
                          "Peso de cada arista: longitud del cable en metros.\r\n" +
                          "Hay un enlace de respaldo entre los tableros del Bloque 1 y del Bloque 2.";
    }

    public void Actualizar()
    {
        var grafo = _app.Red.Grafo;
        _estadisticas.Text = $"{grafo.CantidadNodos} nodos · {grafo.CantidadAristas} aristas · {_app.Red.Tableros.Count} tableros";

        var zonaAnterior = _zonaDestino.SelectedItem;
        _zonaDestino.Items.Clear();
        foreach (var zona in _app.Instalaciones.Zonas) _zonaDestino.Items.Add(zona);
        if (zonaAnterior != null && _zonaDestino.Items.Contains(zonaAnterior)) _zonaDestino.SelectedItem = zonaAnterior;
        else if (_zonaDestino.Items.Count > 0) _zonaDestino.SelectedIndex = 0;

        var nodoAnterior = _nodoFalla.SelectedItem as string;
        _nodoFalla.Items.Clear();
        _nodoFalla.Items.Add(ServicioRedElectrica.Subestacion);
        foreach (var tablero in _app.Red.Tableros) _nodoFalla.Items.Add(tablero);
        if (nodoAnterior != null && _nodoFalla.Items.Contains(nodoAnterior)) _nodoFalla.SelectedItem = nodoAnterior;
        else if (_nodoFalla.Items.Count > 1) _nodoFalla.SelectedIndex = 1;

        ActualizarFlujo();
    }

    private void CalcularRuta()
    {
        if (!(_zonaDestino.SelectedItem is Zona zona)) throw new DatosInvalidosException("Seleccione una zona.");
        var r = _app.Red.RutaHaciaZona(zona.Id);

        var texto = new StringBuilder();
        texto.AppendLine($"ALGORITMO DE DIJKSTRA: {ServicioRedElectrica.Subestacion} → {zona.Codigo}");
        texto.AppendLine("(cola de prioridad PriorityQueue de .NET, complejidad O((V + E) log V))");
        texto.AppendLine();
        for (int i = 0; i < r.Ruta.Count; i++)
            texto.AppendLine($"  {i + 1}. {r.Ruta[i]}");
        texto.AppendLine();
        texto.AppendLine($"Longitud total del cable: {r.DistanciaM:N1} m");
        texto.AppendLine($"Pérdidas estimadas: {r.PerdidasPorcentaje:N2} % (1,5 % cada 100 m)");
        double consumo24 = _app.Consumo.TieneDatos
            ? _app.Consumo.ConsumoZona(zona.Id, _app.Consumo.FechaReferencia.AddHours(-23), _app.Consumo.FechaReferencia.AddHours(1))
            : 0;
        texto.AppendLine($"Energía perdida en 24 h: {consumo24 * r.PerdidasPorcentaje / 100:N3} kWh");
        _textoRuta.Text = texto.ToString();
    }

    private void SimularFalla()
    {
        if (!(_nodoFalla.SelectedItem is string nodo)) throw new DatosInvalidosException("Seleccione un nodo.");
        var r = _app.Red.SimularFalla(nodo);

        var texto = new StringBuilder();
        texto.AppendLine($"FALLA EN: {r.NodoFalla}");
        texto.AppendLine("Búsqueda en profundidad (DFS recursiva) desde la subestación sin pasar por el nodo en falla.");
        texto.AppendLine($"Nodos que siguen con energía: {r.NodosConEnergia}");
        texto.AppendLine($"Zonas sin energía: {r.ZonasAfectadas.Count}  ·  Potencia afectada: {r.PotenciaAfectadaKW:N2} kW");
        texto.AppendLine();
        if (r.ZonasAfectadas.Count == 0)
            texto.AppendLine("Ninguna zona queda sin servicio (existe una ruta alterna).");
        foreach (var zona in r.ZonasAfectadas)
            texto.AppendLine($"  • {zona}  ({_app.Instalaciones.Ubicacion(zona.Id)})");
        _textoFalla.Text = texto.ToString();
    }

    private void ActualizarFlujo()
    {
        _tablaFlujo.DataSource = null;
        _tablaFlujo.DataSource = _app.Red.FlujoPorNodo(24);
    }
}
