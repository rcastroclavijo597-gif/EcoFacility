using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Resources;
using EcoFacility.Services;

namespace EcoFacility.Presentation.Vistas;

/// <summary>Alertas priorizadas con el montículo de máximos.</summary>
public class VistaAlertas : UserControl, IActualizable
{
    private readonly AplicacionEcoFacility _app;
    private readonly DataGridView _tabla = Ui.Tabla();
    private readonly Label _resumen = new Label { Dock = DockStyle.Fill, Font = Tema.Subtitulo, ForeColor = Tema.Texto, TextAlign = ContentAlignment.MiddleLeft };
    private readonly CheckBox _historial = new CheckBox { Text = "Mostrar historial completo", AutoSize = true, Margin = new Padding(12, 12, 3, 3), Font = Tema.Normal };
    private readonly Button _botonSiguiente;
    private readonly Button _botonSeleccionada;

    public bool ActualizarEnTiempoReal => true;

    public VistaAlertas(AplicacionEcoFacility app)
    {
        _app = app;
        Dock = DockStyle.Fill;
        BackColor = Tema.Fondo;

        var raiz = Ui.Filas(48, 32, -1);
        raiz.Padding = new Padding(8);

        var barra = Ui.Barra();
        barra.Controls.Add(Ui.Titulo("Alertas"));
        _botonSiguiente = Ui.Boton("Atender la más prioritaria");
        _botonSeleccionada = Ui.Boton("Atender seleccionada", false);
        barra.Controls.Add(_botonSiguiente);
        barra.Controls.Add(_botonSeleccionada);
        barra.Controls.Add(_historial);
        barra.Controls.Add(Ui.Nota("Las pendientes se ordenan con un montículo de máximos (nivel y fecha)."));

        _tabla.Columns.Add("nivel", "Prioridad");
        _tabla.Columns.Add("fecha", "Fecha y hora");
        _tabla.Columns.Add("zona", "Zona");
        _tabla.Columns.Add("tipo", "Tipo");
        _tabla.Columns.Add("consumo", "Consumo (kWh)");
        _tabla.Columns.Add("referencia", "Referencia (kWh)");
        _tabla.Columns.Add("mensaje", "Mensaje");
        _tabla.Columns.Add("estado", "Estado");
        _tabla.Columns["nivel"].FillWeight = 60;
        _tabla.Columns["fecha"].FillWeight = 85;
        _tabla.Columns["zona"].FillWeight = 110;
        _tabla.Columns["tipo"].FillWeight = 80;
        _tabla.Columns["consumo"].FillWeight = 60;
        _tabla.Columns["referencia"].FillWeight = 60;
        _tabla.Columns["mensaje"].FillWeight = 260;
        _tabla.Columns["estado"].FillWeight = 90;

        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(_resumen, 0, 1);
        raiz.Controls.Add(_tabla, 0, 2);
        Controls.Add(raiz);

        _botonSiguiente.Enabled = Sesion.PuedeOperar;
        _botonSeleccionada.Enabled = Sesion.PuedeOperar;
        _botonSiguiente.Click += (s, e) => AtenderSiguiente();
        _botonSeleccionada.Click += (s, e) => AtenderSeleccionada();
        _historial.CheckedChanged += (s, e) => Actualizar();
    }

    public void Actualizar()
    {
        int? idSeleccionado = (_tabla.CurrentRow?.Tag as Alerta)?.Id;
        int primeraVisible = _tabla.FirstDisplayedScrollingRowIndex;

        var alertas = _historial.Checked
            ? _app.Alertas.Historial().Take(500).ToList()
            : _app.Alertas.PendientesOrdenadas();

        _tabla.SuspendLayout();
        _tabla.Rows.Clear();
        foreach (var alerta in alertas)
        {
            int indice = _tabla.Rows.Add(
                Tema.NombreNivel(alerta.Nivel),
                alerta.FechaHora.ToString("yyyy-MM-dd HH:mm"),
                alerta.NombreZona,
                alerta.Tipo == TipoAlerta.FueraDeHorario ? "Fuera de horario" : "Sobreconsumo",
                alerta.ConsumoKWh.ToString("N2"),
                alerta.LimiteKWh.ToString("N2"),
                alerta.Mensaje,
                alerta.Atendida ? $"Atendida por {alerta.AtendidaPor}" : "Pendiente");

            var fila = _tabla.Rows[indice];
            fila.Tag = alerta;
            fila.Cells[0].Style.BackColor = Tema.ColorNivel(alerta.Nivel);
            fila.Cells[0].Style.ForeColor = Color.White;
            fila.Cells[0].Style.Font = Tema.Subtitulo;
            if (alerta.Atendida) fila.DefaultCellStyle.ForeColor = Tema.TextoSecundario;
        }
        _tabla.ResumeLayout();

        if (primeraVisible >= 0 && primeraVisible < _tabla.Rows.Count)
            _tabla.FirstDisplayedScrollingRowIndex = primeraVisible;

        _tabla.ClearSelection();
        if (idSeleccionado.HasValue)
        {
            foreach (DataGridViewRow fila in _tabla.Rows)
            {
                if ((fila.Tag as Alerta)?.Id == idSeleccionado)
                {
                    fila.Selected = true;
                    break;
                }
            }
        }

        var conteo = _app.Alertas.ConteoPendientesPorNivel();
        var siguiente = _app.Alertas.VerSiguiente();
        _resumen.Text = $"Pendientes: {_app.Alertas.CantidadPendientes}   ·   Críticas: {conteo[NivelAlerta.Critica]}   ·   " +
                        $"Altas: {conteo[NivelAlerta.Alta]}   ·   Medias: {conteo[NivelAlerta.Media]}" +
                        (siguiente != null ? $"   ·   Siguiente (raíz del montículo): {siguiente.NombreZona}" : "");
        _resumen.ForeColor = conteo[NivelAlerta.Critica] > 0 ? Tema.Critica : Tema.Texto;
    }

    private void AtenderSiguiente()
    {
        try
        {
            var alerta = _app.Alertas.AtenderSiguiente();
            if (alerta == null)
                Mensajes.Informacion("No hay alertas pendientes.");
            Actualizar();
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Advertencia(ex.Message);
        }
    }

    private void AtenderSeleccionada()
    {
        try
        {
            if (!(_tabla.CurrentRow?.Tag is Alerta alerta))
            {
                Mensajes.Informacion("Seleccione una alerta de la tabla.");
                return;
            }
            if (!_app.Alertas.Atender(alerta.Id))
                Mensajes.Informacion("La alerta ya estaba atendida.");
            Actualizar();
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Advertencia(ex.Message);
        }
    }
}
