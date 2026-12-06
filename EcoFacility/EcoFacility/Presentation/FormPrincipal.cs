using EcoFacility.Domain;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Presentation.Vistas;
using EcoFacility.Resources;
using EcoFacility.Services;

namespace EcoFacility.Presentation;

/// <summary>Ventana principal: pestañas por módulo, barra de estado y temporizador de procesamiento.</summary>
public class FormPrincipal : Form
{
    private readonly AplicacionEcoFacility _app;
    private readonly TabControl _pestanas = new TabControl { Dock = DockStyle.Fill, Font = Tema.Normal, Padding = new Point(14, 6) };
    private readonly StatusStrip _barraEstado = new StatusStrip { BackColor = Color.White };
    private readonly ToolStripStatusLabel _etiquetaUsuario = new ToolStripStatusLabel();
    private readonly ToolStripStatusLabel _etiquetaSimulador = new ToolStripStatusLabel();
    private readonly ToolStripStatusLabel _etiquetaLecturas = new ToolStripStatusLabel();
    private readonly ToolStripStatusLabel _etiquetaAlertas = new ToolStripStatusLabel();
    private readonly ToolStripProgressBar _progreso = new ToolStripProgressBar { Visible = false, Width = 220 };
    private readonly System.Windows.Forms.Timer _temporizador = new System.Windows.Forms.Timer { Interval = 1000 };

    public FormPrincipal(AplicacionEcoFacility app)
    {
        _app = app;

        Text = "EcoFacility · Consumo energético en bloques académicos · UPC Seccional Aguachica";
        Size = new Size(1360, 860);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        BackColor = Tema.Fondo;
        Font = Tema.Normal;

        var encabezado = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Tema.Primario };
        encabezado.Controls.Add(new Label
        {
            Text = "EcoFacility",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 18f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 9)
        });
        encabezado.Controls.Add(new Label
        {
            Text = "Sistema de gestión inteligente de energía · Universidad Popular del Cesar, Seccional Aguachica",
            ForeColor = Tema.PrimarioClaro,
            Font = Tema.Normal,
            AutoSize = true,
            Location = new Point(175, 20)
        });

        _barraEstado.Items.AddRange(new ToolStripItem[]
        {
            _etiquetaUsuario, new ToolStripSeparator(), _etiquetaSimulador, new ToolStripSeparator(),
            _etiquetaLecturas, new ToolStripSeparator(), _etiquetaAlertas, _progreso
        });

        // Orden de acoplamiento: Fill primero, luego Top y Bottom.
        Controls.Add(_pestanas);
        Controls.Add(encabezado);
        Controls.Add(_barraEstado);

        AgregarPestana("Dashboard", new VistaDashboard(app));
        AgregarPestana("Instalaciones", new VistaInstalaciones(app));
        AgregarPestana("Mapa de consumo", new VistaMapa(app));
        AgregarPestana("Alertas", new VistaAlertas(app));
        AgregarPestana("Históricos", new VistaHistoricos(app));
        AgregarPestana("Módulo matemático", new VistaMatematico(app));
        AgregarPestana("Red eléctrica", new VistaRedElectrica(app));
        if (Sesion.EsAdministrador)
            AgregarPestana("Configuración", new VistaConfiguracion(app));

        _pestanas.SelectedIndexChanged += (s, e) => ActualizarVistaActual();
        _temporizador.Tick += AlTickTemporizador;
        _app.Simulador.ErrorOcurrido += AlErrorSimulador;
        Load += async (s, e) => await AlCargarAsync();
        FormClosing += AlCerrar;
    }

    private void AgregarPestana(string titulo, UserControl vista)
    {
        var pagina = new TabPage(titulo) { Tag = vista, BackColor = Tema.Fondo };
        vista.Dock = DockStyle.Fill;
        pagina.Controls.Add(vista);
        _pestanas.TabPages.Add(pagina);
    }

    private async Task AlCargarAsync()
    {
        ActualizarBarraEstado();
        if (_app.NecesitaHistorico)
        {
            _pestanas.Enabled = false;
            _progreso.Visible = true;
            _etiquetaSimulador.Text = $"Generando {_app.Configuracion.DiasHistoricoInicial} días de históricos simulados...";
            try
            {
                var progreso = new Progress<int>(p => _progreso.Value = Math.Clamp(p, 0, 100));
                await _app.GenerarHistoricoAsync(progreso);
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Error("No se pudieron generar los históricos: " + ex.Message);
            }
            finally
            {
                _progreso.Visible = false;
                _pestanas.Enabled = true;
            }
        }

        ActualizarVistaActual();
        ActualizarBarraEstado();
        _temporizador.Start();
    }

    private void ActualizarVistaActual()
    {
        if (_pestanas.SelectedTab?.Tag is IActualizable vista)
        {
            try
            {
                vista.Actualizar();
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Advertencia(ex.Message);
            }
        }
    }

    /// <summary>Cada segundo: procesa la cola de lecturas del simulador y refresca la vista visible.</summary>
    private void AlTickTemporizador(object sender, EventArgs e)
    {
        try
        {
            var resultado = _app.ProcesarCola();
            if (resultado.Lecturas > 0 && _pestanas.SelectedTab?.Tag is IActualizable vista && vista.ActualizarEnTiempoReal)
                vista.Actualizar();

            ActualizarBarraEstado();
            if (resultado.NuevasAlertas.Any(a => a.Nivel == NivelAlerta.Critica))
            {
                _etiquetaAlertas.BackColor = Tema.Critica;
                _etiquetaAlertas.ForeColor = Color.White;
            }
        }
        catch (Exception ex)
        {
            _temporizador.Stop();
            Mensajes.Error("Error al procesar las lecturas: " + ex.Message);
            _temporizador.Start();
        }
    }

    private void ActualizarBarraEstado()
    {
        var usuario = Sesion.UsuarioActual;
        _etiquetaUsuario.Text = usuario == null ? "" : $"Usuario: {usuario.NombreCompleto} ({usuario.Rol})";
        _etiquetaSimulador.Text = _app.Simulador.EnEjecucion
            ? $"● Simulación activa · hora simulada: {_app.Simulador.FechaSimulada:dd/MM/yyyy HH':00'}"
            : "Simulación detenida";
        _etiquetaSimulador.ForeColor = _app.Simulador.EnEjecucion ? Tema.Exito : Tema.TextoSecundario;
        _etiquetaLecturas.Text = $"Lecturas: {_app.Consumo.TotalLecturas:N0}";

        int pendientes = _app.Alertas.CantidadPendientes;
        _etiquetaAlertas.Text = $"Alertas pendientes: {pendientes}";
        if (pendientes == 0)
        {
            _etiquetaAlertas.BackColor = Color.Transparent;
            _etiquetaAlertas.ForeColor = Tema.Texto;
        }
    }

    private void AlErrorSimulador(object sender, Exception ex)
    {
        if (IsDisposed || !IsHandleCreated) return;
        BeginInvoke(new Action(() => Mensajes.Error("El simulador se detuvo por un error: " + ex.Message)));
    }

    private void AlCerrar(object sender, FormClosingEventArgs e)
    {
        _temporizador.Stop();
        try
        {
            _app.Simulador.Detener();
            _app.ProcesarCola(int.MaxValue);
            _app.GuardarTodo();
        }
        catch (EcoFacilityException ex)
        {
            if (!Mensajes.Confirmar("No se pudieron guardar los datos: " + ex.Message + "\n\n¿Desea salir de todas formas?"))
            {
                e.Cancel = true;
                _temporizador.Start();
            }
        }
    }
}
