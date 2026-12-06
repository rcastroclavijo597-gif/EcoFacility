using EcoFacility.Controllers;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Sistema;
using EcoFacility.Domain.Usuarios;

namespace EcoFacility.Presentacion
{
    public partial class FrConfiguracion : Form
    {
        private readonly ControladorConfiguracion _controlador;

        public FrConfiguracion(ControladorConfiguracion controlador)
        {
            InitializeComponent();
            _controlador = controlador;

            dgvUsuarios.Columns.Add("colUsuario", "Usuario");
            dgvUsuarios.Columns.Add("colNombre", "Nombre");
            dgvUsuarios.Columns.Add("colRol", "Rol");
            dgvUsuarios.Columns.Add("colPermisos", "Permisos");
            dgvUsuarios.Columns["colPermisos"].FillWeight = 200;
        }

        private void FrConfiguracion_Load(object sender, EventArgs e)
        {
            Configuracion cfg = _controlador.Configuracion;
            nudTarifa.Value = (decimal)cfg.TarifaKWh;
            nudMeta.Value = (decimal)cfg.MetaAhorroPorcentaje;
            for (int h = 0; h <= 23; h++)
                cmbApertura.Items.Add(FormatoHora(h));
            for (int h = 1; h <= 24; h++)
                cmbCierre.Items.Add(FormatoHora(h));
            cmbApertura.SelectedIndex = cfg.HoraApertura;
            cmbCierre.SelectedIndex = cfg.HoraCierre - 1;
            nudFactor.Value = (decimal)cfg.FactorLimite;

            cmbRol.Items.AddRange(Usuario.Roles);
            cmbRol.SelectedIndex = 1;
            MostrarUsuarios();
        }

        private static string FormatoHora(int hora)
        {
            if (hora == 24) return "12:00 a. m. (medianoche)";
            if (hora == 0) return "12:00 a. m.";
            if (hora == 12) return "12:00 p. m.";
            return hora < 12 ? $"{hora}:00 a. m." : $"{hora - 12}:00 p. m.";
        }

        private void MostrarUsuarios()
        {
            dgvUsuarios.Rows.Clear();
            foreach (Usuario usuario in _controlador.Usuarios())
            {
                int fila = dgvUsuarios.Rows.Add(usuario.NombreUsuario, usuario.NombreCompleto, usuario.Rol, usuario.DescripcionPermisos);
                dgvUsuarios.Rows[fila].Tag = usuario;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                _controlador.GuardarParametros((double)nudTarifa.Value, (double)nudMeta.Value,
                                               cmbApertura.SelectedIndex, cmbCierre.SelectedIndex + 1, (double)nudFactor.Value);
                Mensajes.Informacion("La configuración se guardó correctamente.");
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Advertencia(ex.Message);
            }
        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                _controlador.AgregarUsuario(txtNuevoUsuario.Text, txtNuevoNombre.Text, txtNuevaClave.Text, cmbRol.SelectedItem.ToString());
                txtNuevoUsuario.Clear();
                txtNuevoNombre.Clear();
                txtNuevaClave.Clear();
                MostrarUsuarios();
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Advertencia(ex.Message);
            }
        }

        private void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            if (!(dgvUsuarios.CurrentRow?.Tag is Usuario usuario)) return;
            if (!Mensajes.Confirmar($"¿Desea eliminar el usuario {usuario.NombreUsuario}?")) return;

            try
            {
                _controlador.EliminarUsuario(usuario);
                MostrarUsuarios();
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Advertencia(ex.Message);
            }
        }
    }
}
