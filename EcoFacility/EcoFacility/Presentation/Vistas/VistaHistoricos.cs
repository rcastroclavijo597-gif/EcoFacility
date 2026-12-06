using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Resources;
using EcoFacility.Services;
using EcoFacility.Tools.Algoritmos;

namespace EcoFacility.Presentation.Vistas;

/// <summary>Búsqueda, ordenamiento, clasificación y exportación de históricos.</summary>
public class VistaHistoricos : UserControl, IActualizable
{
    private static readonly string[] NombresCriterio = { "Fecha", "Consumo", "Zona", "Temperatura", "Ocupación" };

    private readonly AplicacionEcoFacility _app;
    private readonly ComboBox _comboZona = Ui.Combo(230);
    private readonly DateTimePicker _desde = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 115, Margin = new Padding(3, 8, 8, 3) };
    private readonly DateTimePicker _hasta = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 115, Margin = new Padding(3, 8, 8, 3) };
    private readonly ComboBox _comboCriterio = Ui.Combo(120);
    private readonly ComboBox _comboAlgoritmo = Ui.Combo(110);
    private readonly CheckBox _descendente = new CheckBox { Text = "Descendente", AutoSize = true, Margin = new Padding(3, 11, 8, 3), Font = Tema.Normal };
    private readonly DateTimePicker _fechaBuscar = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH':00'", Width = 145, Margin = new Padding(3, 8, 8, 3) };
    private readonly DataGridView _tabla = Ui.Tabla();
    private readonly Label _estado = new Label { Dock = DockStyle.Fill, Font = Tema.Normal, ForeColor = Tema.Texto, TextAlign = ContentAlignment.MiddleLeft };
    private List<FilaHistorico> _filas = new List<FilaHistorico>();
    private bool _ordenAscendentePorFecha = true;
    private bool _inicializado;

    public bool ActualizarEnTiempoReal => false;

    public VistaHistoricos(AplicacionEcoFacility app)
    {
        _app = app;
        Dock = DockStyle.Fill;
        BackColor = Tema.Fondo;

        var raiz = Ui.Filas(46, 42, 42, -1, 30);
        raiz.Padding = new Padding(8);

        var botonConsultar = Ui.Boton("Consultar");
        var fila1 = Ui.Barra();
        fila1.Controls.AddRange(new Control[]
        {
            Ui.Titulo("Históricos"), Ui.Etiqueta("Zona:"), _comboZona,
            Ui.Etiqueta("Desde:"), _desde, Ui.Etiqueta("Hasta:"), _hasta, botonConsultar
        });

        var botonOrdenar = Ui.Boton("Ordenar", false);
        _comboCriterio.Items.AddRange(NombresCriterio);
        _comboCriterio.SelectedIndex = 1;
        _comboAlgoritmo.Items.AddRange(new object[] { "QuickSort", "MergeSort" });
        _comboAlgoritmo.SelectedIndex = 0;
        var fila2 = Ui.Barra();
        fila2.Controls.AddRange(new Control[]
        {
            Ui.Etiqueta("Ordenar por:"), _comboCriterio, Ui.Etiqueta("Algoritmo:"), _comboAlgoritmo,
            _descendente, botonOrdenar, Ui.Nota("QuickSort y MergeSort implementados de forma recursiva; se mide el tiempo.")
        });

        var botonBuscar = Ui.Boton("Búsqueda binaria", false);
        var botonExportar = Ui.Boton("Exportar CSV", false);
        var fila3 = Ui.Barra();
        fila3.Controls.AddRange(new Control[]
        {
            Ui.Etiqueta("Buscar fecha y hora:"), _fechaBuscar, botonBuscar, botonExportar
        });

        raiz.Controls.Add(fila1, 0, 0);
        raiz.Controls.Add(fila2, 0, 1);
        raiz.Controls.Add(fila3, 0, 2);
        raiz.Controls.Add(_tabla, 0, 3);
        raiz.Controls.Add(_estado, 0, 4);
        Controls.Add(raiz);

        botonConsultar.Click += async (s, e) => await ConsultarAsync();
        botonOrdenar.Click += async (s, e) => await OrdenarAsync();
        botonBuscar.Click += (s, e) => BuscarFecha();
        botonExportar.Click += async (s, e) => await ExportarAsync();
        _tabla.CellFormatting += ColorearClasificacion;
        _tabla.DataBindingComplete += (s, e) => FormatearColumnas();
    }

    public void Actualizar()
    {
        if (!_inicializado)
        {
            DateTime referencia = _app.Consumo.TieneDatos ? _app.Consumo.FechaReferencia : DateTime.Now;
            _hasta.Value = referencia.Date;
            _desde.Value = referencia.Date.AddDays(-6);
            _fechaBuscar.Value = referencia.Date.AddDays(-3).AddHours(10);
            _inicializado = true;
        }

        var anterior = _comboZona.SelectedItem;
        _comboZona.Items.Clear();
        _comboZona.Items.Add("Todas las zonas");
        foreach (var zona in _app.Instalaciones.Zonas)
            _comboZona.Items.Add(zona);
        if (anterior != null && _comboZona.Items.Contains(anterior)) _comboZona.SelectedItem = anterior;
        else _comboZona.SelectedIndex = 0;
    }

    private async Task ConsultarAsync()
    {
        try
        {
            int? zonaId = (_comboZona.SelectedItem as Zona)?.Id;
            DateTime desde = _desde.Value.Date;
            DateTime hasta = _hasta.Value.Date.AddDays(1);
            _estado.Text = "Consultando históricos en segundo plano...";
            UseWaitCursor = true;

            _filas = await _app.Historicos.ConsultarAsync(zonaId, desde, hasta);
            _ordenAscendentePorFecha = true;
            Mostrar();

            var resumen = ServicioHistoricos.ResumenClasificacion(_filas);
            _estado.Text = $"{_filas.Count:N0} lecturas · Total {Formato.Kwh(_filas.Sum(f => f.ConsumoKWh))} · " +
                           $"Costo {Formato.Pesos(_filas.Sum(f => f.Costo))} · Clasificación → Bajo: {resumen[ClasificacionConsumo.Bajo]:N0}, " +
                           $"Normal: {resumen[ClasificacionConsumo.Normal]:N0}, Alto: {resumen[ClasificacionConsumo.Alto]:N0}";
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Advertencia(ex.Message);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private async Task OrdenarAsync()
    {
        if (_filas.Count == 0)
        {
            Mensajes.Informacion("Primero consulte los históricos.");
            return;
        }

        var criterio = (CriterioOrden)Math.Max(0, _comboCriterio.SelectedIndex);
        var algoritmo = (AlgoritmoOrden)Math.Max(0, _comboAlgoritmo.SelectedIndex);
        bool descendente = _descendente.Checked;
        var filas = _filas;

        UseWaitCursor = true;
        try
        {
            var (resultado, milisegundos) = await Task.Run(() => _app.Historicos.Ordenar(filas, criterio, algoritmo, descendente));
            _filas = resultado;
            _ordenAscendentePorFecha = criterio == CriterioOrden.Fecha && !descendente;
            Mostrar();
            _estado.Text = $"{algoritmo} ordenó {_filas.Count:N0} registros por {NombresCriterio[(int)criterio]} " +
                           $"({(descendente ? "descendente" : "ascendente")}) en {milisegundos:N2} ms.";
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void BuscarFecha()
    {
        if (_filas.Count == 0)
        {
            Mensajes.Informacion("Primero consulte los históricos.");
            return;
        }

        // La búsqueda binaria exige la lista ordenada por la clave de búsqueda.
        if (!_ordenAscendentePorFecha)
        {
            _filas = Ordenamiento.MergeSort(_filas, (a, b) => a.Fecha.CompareTo(b.Fecha));
            _ordenAscendentePorFecha = true;
            Mostrar();
        }

        DateTime v = _fechaBuscar.Value;
        var objetivo = new DateTime(v.Year, v.Month, v.Day, v.Hour, 0, 0);
        int indice = ServicioHistoricos.BuscarPorFecha(_filas, objetivo, out int comparaciones);
        int maximoTeorico = (int)Math.Ceiling(Math.Log2(Math.Max(2, _filas.Count))) + 1;

        if (indice >= _filas.Count)
        {
            _estado.Text = $"No hay registros desde {objetivo:yyyy-MM-dd HH:mm} ({comparaciones} comparaciones).";
            return;
        }

        _tabla.ClearSelection();
        _tabla.Rows[indice].Selected = true;
        _tabla.CurrentCell = _tabla.Rows[indice].Cells[0];
        _tabla.FirstDisplayedScrollingRowIndex = indice;

        bool exacta = _filas[indice].Fecha == objetivo;
        _estado.Text = $"Búsqueda binaria recursiva: {(exacta ? "fecha encontrada" : "no hay registro exacto, se muestra el siguiente")} " +
                       $"en la posición {indice:N0} de {_filas.Count:N0} con {comparaciones} comparaciones " +
                       $"(máximo teórico ⌈log₂ n⌉ + 1 = {maximoTeorico}). Una búsqueda lineal habría revisado hasta {indice + 1:N0} registros.";
    }

    private async Task ExportarAsync()
    {
        if (_filas.Count == 0)
        {
            Mensajes.Informacion("Primero consulte los históricos.");
            return;
        }

        using var dialogo = new SaveFileDialog
        {
            Filter = "Archivo CSV (*.csv)|*.csv",
            FileName = $"historico_consumo_{DateTime.Now:yyyyMMdd_HHmm}.csv",
            Title = "Exportar históricos"
        };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var encabezados = new[] { "Fecha", "Zona", "Ubicación", "Tipo", "Consumo (kWh)", "Ocupación (%)", "Temperatura (°C)", "Costo ($)", "Clasificación" };
            var filas = _filas.Select(f => new object[] { f.Fecha, f.Zona, f.Ubicacion, f.Tipo, f.ConsumoKWh, f.OcupacionPct, f.TemperaturaC, f.Costo, f.Clasificacion });
            await _app.Exportador.ExportarAsync(dialogo.FileName, encabezados, filas);
            Mensajes.Informacion($"Se exportaron {_filas.Count:N0} registros a:\n{dialogo.FileName}");
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Error(ex.Message);
        }
    }

    private void Mostrar()
    {
        _tabla.DataSource = null;
        _tabla.DataSource = _filas;
    }

    private void FormatearColumnas()
    {
        foreach (DataGridViewColumn columna in _tabla.Columns)
        {
            switch (columna.DataPropertyName)
            {
                case nameof(FilaHistorico.Fecha): columna.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm"; break;
                case nameof(FilaHistorico.ConsumoKWh): columna.DefaultCellStyle.Format = "N3"; break;
                case nameof(FilaHistorico.OcupacionPct): columna.DefaultCellStyle.Format = "N0"; break;
                case nameof(FilaHistorico.TemperaturaC): columna.DefaultCellStyle.Format = "N1"; break;
                case nameof(FilaHistorico.Costo): columna.DefaultCellStyle.Format = "N0"; break;
            }
        }
    }

    private void ColorearClasificacion(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (_tabla.Columns[e.ColumnIndex].DataPropertyName != nameof(FilaHistorico.Clasificacion)) return;
        if (!(e.Value is ClasificacionConsumo clasificacion)) return;

        e.CellStyle.ForeColor = Color.White;
        e.CellStyle.BackColor = clasificacion switch
        {
            ClasificacionConsumo.Alto => Tema.Critica,
            ClasificacionConsumo.Normal => Tema.Media,
            _ => Tema.Exito
        };
    }
}
