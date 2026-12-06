using System.Text;
using EcoFacility.Domain.Entidades;
using EcoFacility.Presentation.Controles;
using EcoFacility.Resources;
using EcoFacility.Services;

namespace EcoFacility.Presentation.Vistas;

/// <summary>Visualización espacial de las zonas de consumo por bloque y piso.</summary>
public class VistaMapa : UserControl, IActualizable
{
    private readonly AplicacionEcoFacility _app;
    private readonly ComboBox _comboBloque = Ui.Combo(170);
    private readonly ComboBox _comboPiso = Ui.Combo(100);
    private readonly ComboBox _comboMetrica = Ui.Combo(250);
    private readonly PlanoPiso _plano = new PlanoPiso { Dock = DockStyle.Fill, Margin = new Padding(4) };
    private readonly TextBox _detalle = Ui.AreaTexto();
    private bool _cargando;

    public bool ActualizarEnTiempoReal => true;

    public VistaMapa(AplicacionEcoFacility app)
    {
        _app = app;
        Dock = DockStyle.Fill;
        BackColor = Tema.Fondo;

        var raiz = Ui.Filas(48, -1);
        raiz.Padding = new Padding(8);

        var barra = Ui.Barra();
        barra.Controls.Add(Ui.Titulo("Mapa de consumo"));
        barra.Controls.Add(Ui.Etiqueta("Bloque:"));
        barra.Controls.Add(_comboBloque);
        barra.Controls.Add(Ui.Etiqueta("Piso:"));
        barra.Controls.Add(_comboPiso);
        barra.Controls.Add(Ui.Etiqueta("Métrica:"));
        barra.Controls.Add(_comboMetrica);
        barra.Controls.Add(Ui.Nota("Haga clic en una zona para ver su detalle."));

        _comboMetrica.Items.AddRange(new object[]
        {
            "Consumo última hora (kWh)",
            "Consumo últimas 24 h (kWh)",
            "Intensidad 24 h (kWh/m²)",
            "Ocupación última hora (%)"
        });
        _comboMetrica.SelectedIndex = 1;

        var cuerpo = Ui.Columnas(72, 28);
        cuerpo.Controls.Add(_plano, 0, 0);
        cuerpo.Controls.Add(_detalle, 1, 0);

        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(cuerpo, 0, 1);
        Controls.Add(raiz);

        _comboBloque.SelectedIndexChanged += (s, e) => { if (!_cargando) { LlenarPisos(); Dibujar(); } };
        _comboPiso.SelectedIndexChanged += (s, e) => { if (!_cargando) Dibujar(); };
        _comboMetrica.SelectedIndexChanged += (s, e) => { if (!_cargando) Dibujar(); };
        _plano.ZonaSeleccionada += (s, zona) => MostrarDetalle(zona);
    }

    public void Actualizar()
    {
        LlenarBloques();
        Dibujar();
    }

    private void LlenarBloques()
    {
        _cargando = true;
        var anterior = _comboBloque.SelectedItem as Bloque;
        _comboBloque.Items.Clear();
        foreach (var bloque in _app.Instalaciones.Datos.Bloques)
            _comboBloque.Items.Add(bloque);

        if (anterior != null && _comboBloque.Items.Contains(anterior)) _comboBloque.SelectedItem = anterior;
        else if (_comboBloque.Items.Count > 0) _comboBloque.SelectedIndex = 0;

        LlenarPisos();
        _cargando = false;
    }

    private void LlenarPisos()
    {
        bool estabaCargando = _cargando;
        _cargando = true;
        var anterior = _comboPiso.SelectedItem as Piso;
        _comboPiso.Items.Clear();
        if (_comboBloque.SelectedItem is Bloque bloque)
            foreach (var piso in bloque.Pisos.OrderBy(p => p.Numero))
                _comboPiso.Items.Add(piso);

        if (anterior != null && _comboPiso.Items.Contains(anterior)) _comboPiso.SelectedItem = anterior;
        else if (_comboPiso.Items.Count > 0) _comboPiso.SelectedIndex = 0;
        _cargando = estabaCargando;
    }

    private double CalcularValor(Zona zona, int metrica, DateTime fin)
    {
        switch (metrica)
        {
            case 0:
                return _app.Consumo.ConsumoZona(zona.Id, fin.AddHours(-1), fin);
            case 2:
                return zona.Area > 0 ? _app.Consumo.ConsumoZona(zona.Id, fin.AddHours(-24), fin) / zona.Area : 0;
            case 3:
                return (_app.Consumo.UltimaLectura(zona.Id)?.Ocupacion ?? 0) * 100;
            default:
                return _app.Consumo.ConsumoZona(zona.Id, fin.AddHours(-24), fin);
        }
    }

    private void Dibujar()
    {
        if (!(_comboBloque.SelectedItem is Bloque bloque) || !(_comboPiso.SelectedItem is Piso piso))
        {
            _plano.Establecer(null, null, 1, "", "Seleccione un bloque y un piso.");
            return;
        }

        int metrica = Math.Max(0, _comboMetrica.SelectedIndex);
        DateTime fin = _app.Consumo.TieneDatos ? _app.Consumo.FechaReferencia.AddHours(1) : DateTime.Now;
        var valores = piso.Zonas.ToDictionary(z => z.Id, z => CalcularValor(z, metrica, fin));

        double maximo = metrica == 3 ? 100 : Math.Max(0.001, valores.Count == 0 ? 0 : valores.Values.Max());
        string unidad = metrica switch { 2 => "kWh/m²", 3 => "%", _ => "kWh" };
        _plano.Establecer(piso.Zonas, valores, maximo, unidad,
            $"{bloque.Nombre} · Piso {piso.Numero} · Z = {piso.CoordenadaZ:N1} m · {_comboMetrica.SelectedItem}");

        if (_plano.Seleccionada != null) MostrarDetalle(_plano.Seleccionada);
    }

    private void MostrarDetalle(Zona zona)
    {
        if (zona == null) return;
        var piso = _app.Instalaciones.PisoDe(zona.Id);
        double z = piso?.CoordenadaZ ?? 0;
        DateTime fin = _app.Consumo.TieneDatos ? _app.Consumo.FechaReferencia.AddHours(1) : DateTime.Now;
        double consumo24 = _app.Consumo.ConsumoZona(zona.Id, fin.AddHours(-24), fin);
        var ultima = _app.Consumo.UltimaLectura(zona.Id);

        var texto = new StringBuilder();
        texto.AppendLine($"{zona.Codigo} - {zona.Nombre}");
        texto.AppendLine($"Tipo: {zona.Tipo}   Medidor: {zona.CodigoMedidor}");
        texto.AppendLine(_app.Instalaciones.Ubicacion(zona.Id));
        texto.AppendLine();
        texto.AppendLine("Coordenadas en ℝ³ (m):");
        texto.AppendLine($"  x ∈ [{zona.X:N1}, {zona.X + zona.Largo:N1}]");
        texto.AppendLine($"  y ∈ [{zona.Y:N1}, {zona.Y + zona.Ancho:N1}]");
        texto.AppendLine($"  z ∈ [{z:N1}, {z + zona.Alto:N1}]");
        texto.AppendLine($"  Centroide: ({zona.X + zona.Largo / 2:N1}; {zona.Y + zona.Ancho / 2:N1}; {z + zona.Alto / 2:N1})");
        texto.AppendLine($"Área: {zona.Area:N1} m²   Volumen: {zona.Volumen:N1} m³");
        texto.AppendLine($"Capacidad: {zona.Capacidad} personas");
        texto.AppendLine($"Potencia instalada: {zona.PotenciaInstaladaKW:N2} kW");
        texto.AppendLine();
        if (ultima != null)
        {
            texto.AppendLine($"Última lectura: {ultima.FechaHora:dd/MM/yyyy HH:mm}");
            texto.AppendLine($"  Consumo: {ultima.ConsumoKWh:N3} kWh");
            texto.AppendLine($"  Ocupación: {ultima.Ocupacion * 100:N0} %");
            texto.AppendLine($"  Temperatura: {ultima.TemperaturaC:N1} °C");
        }
        texto.AppendLine($"Consumo 24 h: {Formato.Kwh(consumo24)}");
        texto.AppendLine($"Costo 24 h: {Formato.Pesos(consumo24 * _app.Configuracion.TarifaKWh)}");
        texto.AppendLine($"Intensidad: {(zona.Area > 0 ? consumo24 / zona.Area : 0):N3} kWh/m²");
        _detalle.Text = texto.ToString();
    }
}
