using System.Text;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Presentation.Controles;
using EcoFacility.Resources;
using EcoFacility.Services;

namespace EcoFacility.Presentation.Vistas;

/// <summary>
/// Módulo matemático (Cálculo Multivariable): función E(o, T), gradiente,
/// optimización con Lagrange e integrales dobles y triples.
/// </summary>
public class VistaMatematico : UserControl, IActualizable
{
    private const string TodoElCampus = "Todo el campus";
    private readonly AplicacionEcoFacility _app;

    // Pestaña 1: función y gradiente
    private readonly ComboBox _zonaFuncion = Ui.Combo(240);
    private readonly NumericUpDown _ocupacion = Ui.Numero(0, 1, 0.7m, 2, 0.05m);
    private readonly NumericUpDown _temperatura = Ui.Numero(15, 40, 30, 1, 0.5m);
    private readonly TextBox _textoFuncion = Ui.AreaTexto();
    private readonly SuperficieCalor _superficie = new SuperficieCalor
    {
        Dock = DockStyle.Fill,
        Titulo = "Superficie E(o, T) — mapa de calor",
        EtiquetaX = "Ocupación o (0 a 1)",
        EtiquetaY = "Temperatura T (°C)",
        Unidad = "kWh",
        XMin = 0, XMax = 1, YMin = 18, YMax = 38,
        Margin = new Padding(4)
    };

    // Pestaña 2: Lagrange
    private readonly NumericUpDown _meta = Ui.Numero(1, 30, 10, 1, 0.5m);
    private readonly NumericUpDown _diasLagrange = Ui.Numero(1, 30, 7);
    private readonly TextBox _textoLagrange = Ui.AreaTexto();
    private readonly DataGridView _tablaLagrange = Ui.Tabla();

    // Pestaña 3: integrales
    private readonly ComboBox _zonaIntegral = Ui.Combo(240);
    private readonly NumericUpDown _deltaT = Ui.Numero(1, 20, 8, 1, 0.5m);
    private readonly ComboBox _zonaAcumulada = Ui.Combo(240);
    private readonly NumericUpDown _diasAcumulada = Ui.Numero(1, 30, 7);
    private readonly TextBox _textoIntegrales = Ui.AreaTexto();
    private readonly GraficoBarras _perfilHorario = new GraficoBarras
    {
        Dock = DockStyle.Fill,
        Titulo = "Energía acumulada por hora del día (∫ sobre los días)",
        Unidad = "kWh",
        ColorBarra = Tema.Series[1]
    };

    private bool _metaInicializada;

    public bool ActualizarEnTiempoReal => false;

    public VistaMatematico(AplicacionEcoFacility app)
    {
        _app = app;
        Dock = DockStyle.Fill;
        BackColor = Tema.Fondo;

        var pestanas = new TabControl { Dock = DockStyle.Fill, Font = Tema.Normal };
        pestanas.TabPages.Add(CrearPestanaFuncion());
        pestanas.TabPages.Add(CrearPestanaLagrange());
        pestanas.TabPages.Add(CrearPestanaIntegrales());

        var raiz = Ui.Filas(46, -1);
        raiz.Padding = new Padding(8);
        var barra = Ui.Barra();
        barra.Controls.Add(Ui.Titulo("Módulo matemático"));
        barra.Controls.Add(Ui.Nota("Función multivariable · gradiente · multiplicadores de Lagrange · integrales dobles y triples"));
        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(pestanas, 0, 1);
        Controls.Add(raiz);
    }

    private TabPage CrearPestanaFuncion()
    {
        var pagina = new TabPage("Función de consumo y gradiente") { BackColor = Tema.Fondo };
        var contenido = Ui.Filas(44, -1);
        var barra = Ui.Barra();
        var boton = Ui.Boton("Calcular");
        barra.Controls.AddRange(new Control[]
        {
            Ui.Etiqueta("Zona:"), _zonaFuncion, Ui.Etiqueta("Ocupación o:"), _ocupacion,
            Ui.Etiqueta("Temperatura T (°C):"), _temperatura, boton
        });
        var cuerpo = Ui.Columnas(48, 52);
        cuerpo.Controls.Add(_textoFuncion, 0, 0);
        cuerpo.Controls.Add(_superficie, 1, 0);
        contenido.Controls.Add(barra, 0, 0);
        contenido.Controls.Add(cuerpo, 0, 1);
        pagina.Controls.Add(contenido);

        boton.Click += (s, e) => Ui.Ejecutar(CalcularFuncion);
        return pagina;
    }

    private TabPage CrearPestanaLagrange()
    {
        var pagina = new TabPage("Optimización (Lagrange)") { BackColor = Tema.Fondo };
        var contenido = Ui.Filas(44, 230, -1);
        var barra = Ui.Barra();
        var boton = Ui.Boton("Optimizar reducción");
        barra.Controls.AddRange(new Control[]
        {
            Ui.Etiqueta("Meta de reducción (%):"), _meta, Ui.Etiqueta("Periodo base (días):"), _diasLagrange, boton
        });
        contenido.Controls.Add(barra, 0, 0);
        contenido.Controls.Add(_textoLagrange, 0, 1);
        contenido.Controls.Add(_tablaLagrange, 0, 2);
        pagina.Controls.Add(contenido);

        _textoLagrange.Text = TextoTeoriaLagrange();
        boton.Click += (s, e) => Ui.Ejecutar(CalcularLagrange);
        return pagina;
    }

    private TabPage CrearPestanaIntegrales()
    {
        var pagina = new TabPage("Integrales dobles y triples") { BackColor = Tema.Fondo };
        var contenido = Ui.Filas(44, 44, -1);

        var barra1 = Ui.Barra();
        var botonZona = Ui.Boton("Calcular área, volumen y carga térmica");
        barra1.Controls.AddRange(new Control[] { Ui.Etiqueta("Zona:"), _zonaIntegral, Ui.Etiqueta("ΔT a enfriar (°C):"), _deltaT, botonZona });

        var barra2 = Ui.Barra();
        var botonAcumulada = Ui.Boton("Calcular energía acumulada", false);
        barra2.Controls.AddRange(new Control[] { Ui.Etiqueta("Zona:"), _zonaAcumulada, Ui.Etiqueta("Días:"), _diasAcumulada, botonAcumulada });

        var cuerpo = Ui.Columnas(50, 50);
        cuerpo.Controls.Add(_textoIntegrales, 0, 0);
        cuerpo.Controls.Add(_perfilHorario, 1, 0);

        contenido.Controls.Add(barra1, 0, 0);
        contenido.Controls.Add(barra2, 0, 1);
        contenido.Controls.Add(cuerpo, 0, 2);
        pagina.Controls.Add(contenido);

        botonZona.Click += (s, e) => Ui.Ejecutar(CalcularIntegralesZona);
        botonAcumulada.Click += (s, e) => Ui.Ejecutar(CalcularEnergiaAcumulada);
        return pagina;
    }

    public void Actualizar()
    {
        if (!_metaInicializada)
        {
            _meta.Value = (decimal)Math.Clamp(_app.Configuracion.MetaAhorroPorcentaje, 1, 30);
            _metaInicializada = true;
        }

        LlenarZonas(_zonaFuncion, false);
        LlenarZonas(_zonaIntegral, false);
        LlenarZonas(_zonaAcumulada, true);
    }

    private void LlenarZonas(ComboBox combo, bool incluirCampus)
    {
        var anterior = combo.SelectedItem;
        combo.Items.Clear();
        if (incluirCampus) combo.Items.Add(TodoElCampus);
        foreach (var zona in _app.Instalaciones.Zonas)
            combo.Items.Add(zona);
        if (anterior != null && combo.Items.Contains(anterior)) combo.SelectedItem = anterior;
        else if (combo.Items.Count > 0) combo.SelectedIndex = 0;
    }

    // ===================== Cálculos =====================

    private void CalcularFuncion()
    {
        if (!(_zonaFuncion.SelectedItem is Zona zona)) throw new DatosInvalidosException("Seleccione una zona.");

        double o = (double)_ocupacion.Value;
        double t = (double)_temperatura.Value;
        var r = _app.Matematico.EvaluarFuncion(zona, o, t);
        var p = r.Parametros;

        var texto = new StringBuilder();
        texto.AppendLine("MODELO DE CONSUMO MULTIVARIABLE");
        texto.AppendLine("  E(o, T) = Pb + (Pl + Pe)·o + Pa·o·g(T)");
        texto.AppendLine("  g(T)    = (T − 22) / (34 − 22), limitado a [0, 1]");
        texto.AppendLine();
        texto.AppendLine($"Parámetros de {zona.Codigo} (kW):");
        texto.AppendLine($"  Pb (base)          = {p.BaseKW:N3}");
        texto.AppendLine($"  Pl (iluminación)   = {p.IluminacionKW:N3}");
        texto.AppendLine($"  Pe (electrónica)   = {p.ElectronicaKW:N3}");
        texto.AppendLine($"  Pa (climatización) = {p.ClimatizacionKW:N3}");
        texto.AppendLine();
        texto.AppendLine($"Evaluación en o = {o:N2}, T = {t:N1} °C:");
        texto.AppendLine($"  g(T)    = {ModeloConsumo.FactorClima(t):N4}");
        texto.AppendLine($"  E(o, T) = {r.Valor:N4} kWh en una hora");
        texto.AppendLine($"  Costo   = {Formato.Pesos(r.Valor * _app.Configuracion.TarifaKWh)} por hora");
        texto.AppendLine();
        texto.AppendLine("GRADIENTE ∇E = (∂E/∂o, ∂E/∂T)");
        texto.AppendLine("  ∂E/∂o = Pl + Pe + Pa·g(T)");
        texto.AppendLine("  ∂E/∂T = Pa·o·g'(T)      g'(T) = 1/12 si 22 < T < 34");
        texto.AppendLine($"  Analítico : ({r.GradienteO:N4} ; {r.GradienteT:N4})");
        texto.AppendLine($"  Numérico  : ({r.NumericoO:N4} ; {r.NumericoT:N4})  [diferencias centrales, h = 0,0001]");
        texto.AppendLine($"  |∇E|      = {r.Magnitud:N4}");
        texto.AppendLine();
        texto.AppendLine("INTERPRETACIÓN (tasas de cambio)");
        texto.AppendLine($"  Si la ocupación sube 0,10 → el consumo sube ≈ {r.GradienteO * 0.1:N3} kWh/h.");
        texto.AppendLine($"  Si la temperatura sube 1 °C → el consumo sube ≈ {r.GradienteT:N3} kWh/h.");
        if (r.Magnitud > 0)
            texto.AppendLine($"  Dirección de máximo crecimiento: ({r.GradienteO / r.Magnitud:N3} ; {r.GradienteT / r.Magnitud:N3}).");
        if (r.GradienteT == 0)
            texto.AppendLine("  Fuera del rango 22–34 °C (o sin ocupación) la temperatura no afecta el consumo.");
        _textoFuncion.Text = texto.ToString();

        var parametros = p;
        _superficie.Funcion = (x, y) => ModeloConsumo.Evaluar(parametros, x, y);
        _superficie.Titulo = $"Superficie E(o, T) de {zona.Codigo}";
        _superficie.Marcador = new PointF((float)o, (float)t);
        _superficie.Invalidate();
    }

    private static string TextoTeoriaLagrange()
    {
        var texto = new StringBuilder();
        texto.AppendLine("OPTIMIZACIÓN CON MULTIPLICADORES DE LAGRANGE");
        texto.AppendLine("¿Cómo repartir una meta de reducción R entre las zonas causando la menor incomodidad?");
        texto.AppendLine();
        texto.AppendLine("  Minimizar  C(x) = Σ wᵢ·xᵢ²/Eᵢ        (wᵢ = peso de incomodidad, Eᵢ = consumo actual)");
        texto.AppendLine("  Sujeto a   g(x) = Σ xᵢ − R = 0");
        texto.AppendLine();
        texto.AppendLine("  L(x, λ) = Σ wᵢ·xᵢ²/Eᵢ − λ(Σ xᵢ − R)");
        texto.AppendLine("  ∂L/∂xᵢ = 2·wᵢ·xᵢ/Eᵢ − λ = 0   ⇒   xᵢ = λ·Eᵢ / (2·wᵢ)");
        texto.AppendLine("  Σ xᵢ = R                       ⇒   λ = 2R / Σ(Eᵢ/wᵢ)");
        texto.AppendLine();
        texto.AppendLine("Presione \"Optimizar reducción\" para calcularlo con los datos reales del sistema.");
        return texto.ToString();
    }

    private void CalcularLagrange()
    {
        var r = _app.Matematico.OptimizarReduccion((double)_meta.Value, (int)_diasLagrange.Value);

        var texto = new StringBuilder(TextoTeoriaLagrange().Replace("Presione \"Optimizar reducción\" para calcularlo con los datos reales del sistema.", ""));
        texto.AppendLine("RESULTADO");
        texto.AppendLine($"  Consumo total ({r.Dias} días)   = {Formato.Kwh(r.ConsumoTotalKWh)}");
        texto.AppendLine($"  Meta R ({r.Porcentaje:N1} %)          = {Formato.Kwh(r.ReduccionObjetivoKWh)}");
        texto.AppendLine($"  λ (multiplicador)          = {r.Lambda:N6}");
        texto.AppendLine($"  Σ xᵢ (verificación g = 0)  = {Formato.Kwh(r.SumaReduccionesKWh)}");
        texto.AppendLine($"  Incomodidad mínima C(x*)   = {r.CostoIncomodidad:N3}");
        texto.AppendLine($"  Ahorro estimado            = {Formato.Pesos(r.AhorroTotalPesos)} en {r.Dias} días");
        texto.AppendLine("  Nota: el % de reducción depende solo de w (xᵢ/Eᵢ = λ/2wᵢ): las zonas con menor peso reducen más.");
        _textoLagrange.Text = texto.ToString();

        _tablaLagrange.DataSource = null;
        _tablaLagrange.DataSource = r.Asignaciones;
    }

    private void CalcularIntegralesZona()
    {
        if (!(_zonaIntegral.SelectedItem is Zona zona)) throw new DatosInvalidosException("Seleccione una zona.");
        var r = _app.Matematico.CalcularIntegralesZona(zona, (double)_deltaT.Value);

        var texto = new StringBuilder();
        texto.AppendLine($"INTEGRALES DE LA ZONA {zona.Codigo} ({zona.Largo:N1} × {zona.Ancho:N1} × {zona.Alto:N1} m)");
        texto.AppendLine();
        texto.AppendLine("Integral doble — área del piso:");
        texto.AppendLine($"  A = ∬_R dA,  R = [0, {zona.Largo:N1}] × [0, {zona.Ancho:N1}]");
        texto.AppendLine($"  Numérica (punto medio 60×60) = {r.AreaNumerica:N4} m²   Exacta = {r.AreaExacta:N4} m²");
        texto.AppendLine();
        texto.AppendLine("Integral triple — volumen del salón:");
        texto.AppendLine($"  V = ∭_E dV,  E = R × [0, {zona.Alto:N1}]");
        texto.AppendLine($"  Numérica (30×30×30) = {r.VolumenNumerico:N4} m³   Exacta = {r.VolumenExacto:N4} m³");
        texto.AppendLine();
        texto.AppendLine("Integral triple — masa de aire con densidad variable:");
        texto.AppendLine("  m = ∭_E ρ(z) dV,   ρ(z) = 1,18 − 0,004·z  kg/m³");
        texto.AppendLine($"  m = {r.MasaAireKg:N3} kg");
        texto.AppendLine();
        texto.AppendLine("Carga térmica para climatización:");
        texto.AppendLine($"  Q = m·cp·ΔT = {r.MasaAireKg:N2} × 1,005 × {(double)_deltaT.Value:N1} = {r.EnergiaEnfriarAireKWh * 3600:N1} kJ = {r.EnergiaEnfriarAireKWh:N4} kWh");
        texto.AppendLine($"  Con {ServicioMatematico.RenovacionesPorHora} renovaciones/h y COP {ServicioMatematico.CoeficienteRendimiento}: {r.ConsumoClimaHoraKWh:N4} kWh eléctricos por hora");
        texto.AppendLine($"  Capacidad recomendada (600 BTU/m²): {r.BtuRecomendados:N0} BTU/h");
        texto.AppendLine($"  Capacidad instalada estimada: {r.BtuInstalados:N0} BTU/h → " +
                         (r.BtuInstalados >= r.BtuRecomendados ? "suficiente" : "insuficiente (los aires trabajan forzados)"));
        _textoIntegrales.Text = texto.ToString();
    }

    private void CalcularEnergiaAcumulada()
    {
        int? zonaId = (_zonaAcumulada.SelectedItem as Zona)?.Id;
        string nombre = _zonaAcumulada.SelectedItem?.ToString() ?? TodoElCampus;
        var r = _app.Matematico.EnergiaAcumulada(zonaId, (int)_diasAcumulada.Value);

        var texto = new StringBuilder();
        texto.AppendLine($"ENERGÍA ACUMULADA — {nombre}");
        texto.AppendLine($"Periodo: {r.PrimerDia:dd/MM/yyyy} a {r.PrimerDia.AddDays(r.Dias - 1):dd/MM/yyyy} ({r.Dias} días)");
        texto.AppendLine();
        texto.AppendLine("Integral doble sobre la superficie P(d, h):");
        texto.AppendLine($"  E = ∫₀^{r.Dias} ∫₀^24 P(d, h) dh dd");
        texto.AppendLine("  ≈ Σᵢ Σⱼ P(dᵢ, hⱼ)·Δh·Δd   (punto medio, Δh = 1 h, Δd = 1 día)");
        texto.AppendLine();
        texto.AppendLine($"  Integral numérica = {Formato.Kwh(r.Integral)}");
        texto.AppendLine($"  Suma directa      = {Formato.Kwh(r.SumaDirecta)}  (verificación)");
        texto.AppendLine($"  Promedio diario   = {Formato.Kwh(r.PromedioDiario)}");
        texto.AppendLine($"  Costo del periodo = {Formato.Pesos(r.Costo)}");
        texto.AppendLine($"  Hora pico         = {r.HoraPico:00}:00 ({Formato.Kwh(r.PerfilHorario[r.HoraPico])} acumulados)");
        texto.AppendLine();
        texto.AppendLine("La gráfica muestra ∫ P(d, h) dd para cada hora h:");
        texto.AppendLine("el flujo de energía acumulado según la hora del día.");
        _textoIntegrales.Text = texto.ToString();

        _perfilHorario.Titulo = $"Energía acumulada por hora — {nombre} ({r.Dias} días)";
        _perfilHorario.EstablecerDatos(Enumerable.Range(0, 24).Select(h => (h.ToString("00"), r.PerfilHorario[h])));
    }
}
