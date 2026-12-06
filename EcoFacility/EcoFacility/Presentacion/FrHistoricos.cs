using EcoFacility.Controllers;
using EcoFacility.Domain.Instalaciones;

namespace EcoFacility.Presentacion
{
    public partial class FrHistoricos : Form
    {
        private const string TodasLasZonas = "Todas las zonas";

        private readonly ControladorHistoricos _controlador;
        private readonly ControladorInstalaciones _instalaciones;
        private List<FilaHistorico> _filas = new List<FilaHistorico>();

        public FrHistoricos(ControladorHistoricos controlador, ControladorInstalaciones instalaciones)
        {
            InitializeComponent();
            _controlador = controlador;
            _instalaciones = instalaciones;
        }

        private async void FrHistoricos_Load(object sender, EventArgs e)
        {
            cmbZona.Items.Add(TodasLasZonas);
            foreach (Zona zona in _instalaciones.ListaZonas())
                cmbZona.Items.Add(zona);
            cmbZona.SelectedIndex = 0;

            cmbOrden.Items.AddRange(ControladorHistoricos.Ordenes);
            cmbOrden.SelectedIndex = 1;

            for (int h = 0; h <= 23; h++)
                cmbHora.Items.Add(FormatoHora(h));
            cmbHora.SelectedIndex = 8;

            dtpDia.MinDate = _controlador.PrimerDia;
            dtpDia.MaxDate = _controlador.UltimoDia;
            dtpDia.Value = _controlador.UltimoDia;

            ActivarCampos();
            await ConsultarAsync();
        }

        private static string FormatoHora(int hora)
        {
            if (hora == 0) return "12:00 a. m.";
            if (hora == 12) return "12:00 p. m.";
            return hora < 12 ? $"{hora}:00 a. m." : $"{hora - 12}:00 p. m.";
        }

        private void ActivarCampos()
        {
            nudDias.Enabled = rbUltimosDias.Checked;
            dtpDia.Enabled = rbDia.Checked;
            chkHora.Enabled = rbDia.Checked;
            cmbHora.Enabled = rbDia.Checked && chkHora.Checked;
        }

        private void Opcion_CheckedChanged(object sender, EventArgs e)
        {
            ActivarCampos();
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            await ConsultarAsync();
        }

        private async Task ConsultarAsync()
        {
            btnConsultar.Enabled = false;
            lblResultado.Text = "Consultando en segundo plano...";
            try
            {
                int? zonaId = cmbZona.SelectedItem is Zona zona ? zona.Id : (int?)null;
                string descripcion;

                if (rbUltimosDias.Checked)
                {
                    _filas = await _controlador.ConsultarUltimosDiasAsync(zonaId, (int)nudDias.Value);
                    descripcion = $"últimos {nudDias.Value} días";
                }
                else
                {
                    int? hora = chkHora.Checked ? cmbHora.SelectedIndex : (int?)null;
                    _filas = await _controlador.ConsultarDiaAsync(zonaId, dtpDia.Value, hora);
                    descripcion = hora == null
                        ? $"el {dtpDia.Value:dd/MM/yyyy} (todo el día)"
                        : $"el {dtpDia.Value:dd/MM/yyyy} a las {cmbHora.SelectedItem}";
                }

                MostrarFilas();
                lblResultado.Text = $"{_filas.Count:N0} lecturas de {descripcion} (búsqueda lineal) · " +
                                    $"total {Tema.Kwh(_filas.Sum(f => f.ConsumoKWh))}";
            }
            finally
            {
                btnConsultar.Enabled = true;
            }
        }

        private void MostrarFilas()
        {
            dgvLecturas.DataSource = null;
            dgvLecturas.DataSource = _filas;
            if (dgvLecturas.Columns.Contains("FechaHora"))
                dgvLecturas.Columns["FechaHora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:00";
            if (dgvLecturas.Columns.Contains("ConsumoKWh"))
                dgvLecturas.Columns["ConsumoKWh"].DefaultCellStyle.Format = "N3";
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (_filas.Count == 0) return;

            string criterio = cmbOrden.SelectedItem.ToString();
            long milisegundos = _controlador.Ordenar(_filas, criterio);
            MostrarFilas();
            lblResultado.Text = $"{_filas.Count:N0} lecturas ordenadas por \"{criterio}\" con QuickSort en {milisegundos} ms.";
        }
    }
}
