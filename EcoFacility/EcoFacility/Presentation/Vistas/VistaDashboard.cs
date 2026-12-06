using EcoFacility.Domain.Excepciones;
using EcoFacility.Presentation.Controles;
using EcoFacility.Resources;
using EcoFacility.Services;
using EcoFacility.Tools.Algoritmos;
using EcoFacility.Tools.Estructuras;

namespace EcoFacility.Presentation.Vistas;

/// <summary>Dashboard de consumo, costo, eficiencia y metas de ahorro.</summary>
public class VistaDashboard : UserControl, IActualizable
{
    private readonly AplicacionEcoFacility _app;

    private readonly TarjetaIndicador _tarjetaHoy = new TarjetaIndicador("Consumo del día");
    private readonly TarjetaIndicador _tarjeta30 = new TarjetaIndicador("Consumo 30 días");
    private readonly TarjetaIndicador _tarjetaCosto = new TarjetaIndicador("Costo 30 días");
    private readonly TarjetaIndicador _tarjetaM2 = new TarjetaIndicador("Intensidad energética");
    private readonly TarjetaIndicador _tarjetaEstudiante = new TarjetaIndicador("Consumo por estudiante");
    private readonly TarjetaIndicador _tarjetaCo2 = new TarjetaIndicador("Emisiones CO₂ (30 días)");
    private readonly TarjetaIndicador _tarjetaMeta = new TarjetaIndicador("Meta de ahorro semanal");
    private readonly TarjetaIndicador _tarjetaCarga = new TarjetaIndicador("Factor de carga");

    private readonly GraficoLineas _graficoHoras = new GraficoLineas { Titulo = "Consumo total por hora (últimas 48 h)", Unidad = "kWh", Dock = DockStyle.Fill };
    private readonly GraficoBarras _graficoBloques = new GraficoBarras { Titulo = "Consumo por bloque (7 días)", Unidad = "kWh", Dock = DockStyle.Fill };
    private readonly GraficoBarras _graficoDias = new GraficoBarras { Titulo = "Consumo diario (14 días)", Unidad = "kWh", ColorBarra = Tema.Series[1], Dock = DockStyle.Fill };
    private readonly GraficoBarras _graficoTop = new GraficoBarras { Titulo = "Las 10 zonas de mayor consumo (7 días)", Unidad = "kWh", ColorBarra = Tema.Series[2], Dock = DockStyle.Fill };

    private readonly Button _botonSimulador;
    private readonly Label _etiquetaFecha;

    public bool ActualizarEnTiempoReal => true;

    public VistaDashboard(AplicacionEcoFacility app)
    {
        _app = app;
        Dock = DockStyle.Fill;
        BackColor = Tema.Fondo;

        var raiz = Ui.Filas(48, 240, -1, -1);
        raiz.Padding = new Padding(8);

        var barra = Ui.Barra();
        barra.Controls.Add(Ui.Titulo("Panel de consumo energético"));
        _botonSimulador = Ui.Boton("Iniciar simulación");
        _botonSimulador.Click += async (s, e) => await AlternarSimuladorAsync();
        var botonGuardar = Ui.Boton("Guardar datos", false);
        botonGuardar.Click += async (s, e) => await GuardarAsync();
        _etiquetaFecha = new Label { AutoSize = true, ForeColor = Tema.TextoSecundario, Font = Tema.Normal, Margin = new Padding(12, 14, 0, 0) };
        barra.Controls.Add(_botonSimulador);
        barra.Controls.Add(botonGuardar);
        barra.Controls.Add(_etiquetaFecha);

        var tarjetas = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, Margin = new Padding(0) };
        for (int i = 0; i < 4; i++) tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        tarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        tarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        var lista = new[] { _tarjetaHoy, _tarjeta30, _tarjetaCosto, _tarjetaM2, _tarjetaEstudiante, _tarjetaCo2, _tarjetaMeta, _tarjetaCarga };
        for (int i = 0; i < lista.Length; i++)
            tarjetas.Controls.Add(lista[i], i % 4, i / 4);

        var fila1 = Ui.Columnas(62, 38);
        fila1.Controls.Add(_graficoHoras, 0, 0);
        fila1.Controls.Add(_graficoBloques, 1, 0);

        var fila2 = Ui.Columnas(45, 55);
        fila2.Controls.Add(_graficoDias, 0, 0);
        fila2.Controls.Add(_graficoTop, 1, 0);

        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(tarjetas, 0, 1);
        raiz.Controls.Add(fila1, 0, 2);
        raiz.Controls.Add(fila2, 0, 3);
        Controls.Add(raiz);

        ActualizarBoton();
    }

    public void Actualizar()
    {
        ActualizarBoton();
        if (!_app.Consumo.TieneDatos)
        {
            _etiquetaFecha.Text = "Aún no hay lecturas registradas.";
            return;
        }

        var cfg = _app.Configuracion;
        var r = _app.Indicadores.Calcular();
        _etiquetaFecha.Text = $"Última lectura: {r.FechaReferencia:dddd dd/MM/yyyy HH':00'}";

        _tarjetaHoy.Establecer(Formato.Kwh(r.ConsumoHoyKWh), $"Última hora: {Formato.Kwh(r.ConsumoUltimaHoraKWh)}");
        _tarjeta30.Establecer(Formato.Kwh(r.Consumo30DiasKWh), $"Potencia instalada: {r.PotenciaInstaladaKW:N1} kW");
        _tarjetaCosto.Establecer(Formato.Pesos(r.Costo30Dias), $"Tarifa: {Formato.Pesos(cfg.TarifaKWh)} por kWh");
        _tarjetaM2.Establecer($"{r.KWhPorM2:N2} kWh/m²", $"Área total: {r.AreaTotalM2:N0} m² (30 días)");
        _tarjetaEstudiante.Establecer($"{r.KWhPorEstudiante:N2} kWh", $"{cfg.EstudiantesMatriculados:N0} estudiantes matriculados");
        _tarjetaCo2.Establecer($"{r.EmisionesKgCO2:N0} kg", $"Factor: {cfg.FactorEmisionKgCO2:N3} kg CO₂/kWh");

        bool cumpleMeta = r.AvanceMetaPorcentaje >= 100;
        _tarjetaMeta.Establecer($"{r.AvanceMetaPorcentaje:N0} %",
            $"Meta {cfg.MetaAhorroPorcentaje:N0} %: ahorrar {Formato.Kwh(r.AhorroMetaKWh)} · Logrado: {Formato.Kwh(r.AhorroKWh)} · CO₂ evitado: {r.Co2EvitadoKg:N1} kg",
            cumpleMeta ? Tema.Exito : Tema.Alta);
        _tarjetaCarga.Establecer($"{r.FactorCargaPorcentaje:N1} %",
            $"Energía usada / máxima posible · Alertas pendientes: {r.AlertasPendientes}",
            r.AlertasPendientes > 0 ? Tema.Alta : Tema.Primario);

        DateTime fin = r.FechaReferencia.AddHours(1);
        _graficoHoras.EstablecerDatos(_app.Consumo.SerieHorariaTotal(fin.AddHours(-48), fin)
            .Select(p => (p.Hora.ToString("HH':00'"), p.Consumo)));

        // Consumo por bloque calculado con la suma RECURSIVA del árbol.
        _graficoBloques.EstablecerDatos(_app.Instalaciones.Arbol.Raiz.Hijos
            .Select(bloque => (bloque.Nombre, ArbolInstalacion.SumarRecursivo(bloque, z => _app.Consumo.ConsumoZona(z.Id, fin.AddDays(-7), fin)))));

        _graficoDias.EstablecerDatos(_app.Consumo.SerieDiariaTotal(fin.AddDays(-14), fin)
            .Select(p => (p.Dia.ToString("dd/MM"), p.Consumo)));

        // Top 10 ordenado con QuickSort propio.
        var ranking = _app.Instalaciones.Zonas
            .Select(z => (z.Codigo, Valor: _app.Consumo.ConsumoZona(z.Id, fin.AddDays(-7), fin)))
            .ToList();
        Ordenamiento.QuickSort(ranking, (a, b) => b.Valor.CompareTo(a.Valor));
        _graficoTop.EstablecerDatos(ranking.Take(10));
    }

    private void ActualizarBoton()
    {
        bool activo = _app.Simulador.EnEjecucion;
        _botonSimulador.Text = activo ? "Detener simulación" : "Iniciar simulación";
        _botonSimulador.BackColor = activo ? Tema.Critica : Tema.Primario;
        _botonSimulador.FlatAppearance.BorderColor = _botonSimulador.BackColor;
        _botonSimulador.Enabled = Sesion.PuedeOperar;
    }

    private async Task AlternarSimuladorAsync()
    {
        try
        {
            _botonSimulador.Enabled = false;
            if (_app.Simulador.EnEjecucion)
                await _app.DetenerSimulacionAsync();
            else
                _app.IniciarSimulacion();
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Advertencia(ex.Message);
        }
        finally
        {
            ActualizarBoton();
        }
    }

    private async Task GuardarAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            await _app.GuardarTodoAsync();
            Mensajes.Informacion("Los datos se guardaron correctamente en la carpeta:\n" + _app.Datos.Carpeta);
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Error(ex.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}
