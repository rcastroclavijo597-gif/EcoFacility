using EcoFacility.Controllers;
using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Presentacion
{
    public partial class FrLogin : Form
    {
        private readonly ControladorSesion _controlador = new ControladorSesion();

        public FrLogin()
        {
            InitializeComponent();
        }

        private void FrLogin_Shown(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                _controlador.IniciarSesion(txtUsuario.Text, txtClave.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (AccesoDenegadoException ex)
            {
                lblError.Text = ex.Message;
                txtClave.SelectAll();
                txtUsuario.Focus();
            }
        }
    }
}
