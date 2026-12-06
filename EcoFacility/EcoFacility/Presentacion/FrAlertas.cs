using EcoFacility.Controllers;
using EcoFacility.Domain.Consumo;
using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Presentacion
{
    public partial class FrAlertas : Form
    {
        private readonly ControladorAlertas _alertas;
        private readonly ControladorConsumo _consumo;

        public FrAlertas(ControladorAlertas alertas, ControladorConsumo consumo)
        {
            InitializeComponent();
            _alertas = alertas;
            _consumo = consumo;

            dgvPendientes.Columns.Add("colPrioridad", "N.º");
            dgvPendientes.Columns.Add("colNivel", "Nivel");
            dgvPendientes.Columns.Add("colFecha", "Fecha y hora");
            dgvPendientes.Columns.Add("colZona", "Zona");
            dgvPendientes.Columns.Add("colMensaje", "Mensaje");
            dgvPendientes.Columns["colPrioridad"].FillWeight = 20;
            dgvPendientes.Columns["colNivel"].FillWeight = 30;
            dgvPendientes.Columns["colFecha"].FillWeight = 45;
            dgvPendientes.Columns["colZona"].FillWeight = 60;
            dgvPendientes.Columns["colMensaje"].FillWeight = 180;

            dgvAtendidas.Columns.Add("colFecha", "Fecha y hora");
            dgvAtendidas.Columns.Add("colNivel", "Nivel");
            dgvAtendidas.Columns.Add("colZona", "Zona");
            dgvAtendidas.Columns.Add("colMensaje", "Mensaje");
            dgvAtendidas.Columns.Add("colPor", "Atendida por");
            dgvAtendidas.Columns["colMensaje"].FillWeight = 180;

            bool puedeSimular = ControladorSesion.UsuarioActual?.PuedeSimular() == true;
            btnSimular.Enabled = puedeSimular;
            nudHoras.Enabled = puedeSimular;
            btnAtender.Enabled = ControladorAlertas.PuedeAtender;
            btnAtenderUrgente.Enabled = ControladorAlertas.PuedeAtender;
        }

        private void FrAlertas_Load(object sender, EventArgs e)
        {
            Actualizar();
        }

        private void Actualizar()
        {
            dgvPendientes.Rows.Clear();
            int posicion = 1;
            foreach (Alerta alerta in _alertas.Pendientes())
            {
                int fila = dgvPendientes.Rows.Add(posicion++, alerta.Nivel.ToString().ToUpper(),
                    alerta.FechaHora.ToString("dd/MM/yyyy HH:00"), alerta.NombreZona, alerta.Mensaje);
                dgvPendientes.Rows[fila].Tag = alerta;
                dgvPendientes.Rows[fila].Cells["colNivel"].Style.BackColor = Tema.ColorNivel(alerta.Nivel);
                dgvPendientes.Rows[fila].Cells["colNivel"].Style.ForeColor = Color.White;
            }

            dgvAtendidas.Rows.Clear();
            foreach (Alerta alerta in _alertas.Atendidas(50))
            {
                dgvAtendidas.Rows.Add(alerta.FechaHora.ToString("dd/MM/yyyy HH:00"), alerta.Nivel.ToString(),
                    alerta.NombreZona, alerta.Mensaje, alerta.AtendidaPor);
            }

            string ultima = _consumo.TieneDatos ? _consumo.FechaUltimaLectura.ToString("dd/MM/yyyy HH:00") : "—";
            lblResumen.Text = $"Alertas pendientes: {_alertas.CantidadPendientes}   ·   Lecturas registradas: {_consumo.TotalLecturas:N0}   ·   Última lectura: {ultima}";
        }

        private async void btnSimular_Click(object sender, EventArgs e)
        {
            btnSimular.Enabled = false;
            int alertasAntes = _alertas.CantidadPendientes;
            lblResultado.Text = "Generando lecturas en segundo plano y encolándolas...";
            try
            {
                Progress<int> progreso = new Progress<int>(p => progresoSimulacion.Value = Math.Clamp(p, 0, 100));
                int procesadas = await _consumo.SimularAsync((int)nudHoras.Value, progreso);
                int nuevas = _alertas.CantidadPendientes - alertasAntes;
                lblResultado.Text = $"Se desencolaron y registraron {procesadas:N0} lecturas. Alertas nuevas: {Math.Max(0, nuevas)}.";
                Actualizar();
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Advertencia(ex.Message);
            }
            finally
            {
                btnSimular.Enabled = ControladorSesion.UsuarioActual?.PuedeSimular() == true;
                progresoSimulacion.Value = 0;
            }
        }

        private void btnAtender_Click(object sender, EventArgs e)
        {
            if (dgvPendientes.CurrentRow?.Tag is not Alerta alerta)
            {
                Mensajes.Informacion("Seleccione una alerta de la lista.");
                return;
            }
            try
            {
                _alertas.Atender(alerta);
                lblResultado.Text = "Atendida: " + alerta;
                Actualizar();
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Advertencia(ex.Message);
            }
        }

        private void btnAtenderUrgente_Click(object sender, EventArgs e)
        {
            try
            {
                Alerta alerta = _alertas.AtenderMasUrgente();
                lblResultado.Text = alerta == null ? "No hay alertas pendientes." : "Atendida (la más urgente): " + alerta;
                Actualizar();
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Advertencia(ex.Message);
            }
        }
    }
}
