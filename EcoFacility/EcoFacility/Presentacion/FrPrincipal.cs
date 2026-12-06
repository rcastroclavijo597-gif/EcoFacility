using EcoFacility.Controllers;
using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Presentacion
{
    public partial class FrPrincipal : Form
    {
        private readonly ControladorInstalaciones _instalaciones;
        private readonly ControladorAlertas _alertas;
        private readonly ControladorConsumo _consumo;
        private readonly ControladorDashboard _dashboard;
        private readonly ControladorHistoricos _historicos;
        private readonly ControladorConfiguracion _configuracion;

        private Form _formularioActual;

        public bool CerrarSesionSolicitado { get; private set; }

        public FrPrincipal()
        {
            InitializeComponent();

            _instalaciones = new ControladorInstalaciones();
            _alertas = new ControladorAlertas();
            _consumo = new ControladorConsumo(_instalaciones, _alertas);
            _dashboard = new ControladorDashboard(_consumo, _instalaciones);
            _historicos = new ControladorHistoricos(_consumo, _instalaciones);
            _configuracion = new ControladorConfiguracion();

            if (!ControladorConfiguracion.PuedeConfigurar)
                tabModulos.TabPages.Remove(tabConfiguracion);
        }

        private async void FrPrincipal_Load(object sender, EventArgs e)
        {
            ActualizarBarraEstado();

            if (!_consumo.TieneDatos)
            {
                tabModulos.Enabled = false;
                progresoCarga.Visible = true;
                lblEstadoLecturas.Text = $"Generando {ControladorConsumo.DiasHistoricoInicial} días de lecturas simuladas...";
                try
                {
                    Progress<int> progreso = new Progress<int>(p => progresoCarga.Value = Math.Clamp(p, 0, 100));
                    await _consumo.GenerarHistoricoAsync(progreso);
                }
                catch (EcoFacilityException ex)
                {
                    Mensajes.Error("No se pudieron generar los históricos: " + ex.Message);
                }
                finally
                {
                    progresoCarga.Visible = false;
                    tabModulos.Enabled = true;
                }
            }

            AbrirModulo(tabModulos.SelectedTab);
            ActualizarBarraEstado();
            timerEstado.Start();
        }

        private void tabModulos_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (_consumo.Ocupado)
            {
                e.Cancel = true;
                Mensajes.Advertencia("Espere a que termine la simulación de lecturas.");
            }
        }

        private void tabModulos_SelectedIndexChanged(object sender, EventArgs e)
        {
            AbrirModulo(tabModulos.SelectedTab);
        }

        private void AbrirModulo(TabPage pestana)
        {
            if (pestana == null) return;

            if (_formularioActual != null)
            {
                _formularioActual.Close();
                _formularioActual = null;
            }

            Form formulario = CrearFormulario(pestana);
            if (formulario == null) return;

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            pestana.Controls.Add(formulario);
            formulario.Show();
            _formularioActual = formulario;
        }

        private Form CrearFormulario(TabPage pestana)
        {
            if (pestana == tabDashboard) return new FrDashboard(_dashboard);
            if (pestana == tabInstalaciones) return new FrInstalaciones(_instalaciones, _consumo);
            if (pestana == tabMapa) return new FrMapa(_instalaciones, _consumo);
            if (pestana == tabAlertas) return new FrAlertas(_alertas, _consumo);
            if (pestana == tabHistoricos) return new FrHistoricos(_historicos, _instalaciones);
            if (pestana == tabConfiguracion) return new FrConfiguracion(_configuracion);
            return null;
        }

        private void ActualizarBarraEstado()
        {
            var usuario = ControladorSesion.UsuarioActual;
            lblEstadoUsuario.Text = usuario == null ? string.Empty : $"Usuario: {usuario.NombreCompleto} ({usuario.Rol})";
            if (!progresoCarga.Visible)
                lblEstadoLecturas.Text = $"Lecturas registradas: {_consumo.TotalLecturas:N0}";

            int pendientes = _alertas.CantidadPendientes;
            lblEstadoAlertas.Text = $"Alertas pendientes: {pendientes}";
            lblEstadoAlertas.ForeColor = pendientes > 0 ? Tema.Critica : Tema.Texto;
        }

        private void timerEstado_Tick(object sender, EventArgs e)
        {
            ActualizarBarraEstado();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            if (!Mensajes.Confirmar("¿Desea cerrar la sesión?")) return;
            CerrarSesionSolicitado = true;
            Close();
        }

        private void FrPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_consumo.Ocupado)
            {
                Mensajes.Advertencia("Espere a que termine la simulación antes de salir.");
                e.Cancel = true;
                CerrarSesionSolicitado = false;
                return;
            }

            if (_instalaciones.HayCambiosSinGuardar &&
                Mensajes.Confirmar("Hay cambios en las instalaciones que no se han guardado. ¿Desea guardarlos?"))
            {
                try
                {
                    _instalaciones.Guardar();
                }
                catch (EcoFacilityException ex)
                {
                    Mensajes.Error(ex.Message);
                }
            }

            timerEstado.Stop();
            if (CerrarSesionSolicitado)
                ControladorSesion.CerrarSesion();
        }
    }
}
