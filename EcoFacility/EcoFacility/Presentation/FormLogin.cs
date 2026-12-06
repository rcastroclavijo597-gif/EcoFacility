using EcoFacility.Domain.Excepciones;
using EcoFacility.Resources;
using EcoFacility.Services;

namespace EcoFacility.Presentation;

/// <summary>Inicio de sesión con roles.</summary>
public class FormLogin : Form
{
    private readonly ServicioAutenticacion _autenticacion;
    private readonly TextBox _usuario = new TextBox { Width = 270, Font = new Font("Segoe UI", 11f) };
    private readonly TextBox _clave = new TextBox { Width = 270, Font = new Font("Segoe UI", 11f), UseSystemPasswordChar = true };
    private readonly Label _error = new Label { AutoSize = true, ForeColor = Tema.Critica, Font = Tema.Normal, Margin = new Padding(3, 6, 3, 6) };

    public FormLogin(ServicioAutenticacion autenticacion)
    {
        _autenticacion = autenticacion;

        Text = "EcoFacility · Iniciar sesión";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(380, 470);
        BackColor = Color.White;
        Font = Tema.Normal;

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(50, 28, 30, 20)
        };

        panel.Controls.Add(new Label { Text = "EcoFacility", Font = new Font("Segoe UI", 24f, FontStyle.Bold), ForeColor = Tema.Primario, AutoSize = true });
        panel.Controls.Add(new Label
        {
            Text = "Consumo energético en bloques académicos\nUniversidad Popular del Cesar · Seccional Aguachica",
            AutoSize = true,
            ForeColor = Tema.TextoSecundario,
            Margin = new Padding(3, 0, 3, 22)
        });
        panel.Controls.Add(new Label { Text = "Usuario", AutoSize = true, Font = Tema.Subtitulo });
        panel.Controls.Add(_usuario);
        panel.Controls.Add(new Label { Text = "Contraseña", AutoSize = true, Font = Tema.Subtitulo, Margin = new Padding(3, 12, 3, 3) });
        panel.Controls.Add(_clave);
        panel.Controls.Add(_error);

        var boton = Ui.Boton("Ingresar");
        boton.AutoSize = false;
        boton.Size = new Size(270, 38);
        boton.Click += (s, e) => Ingresar();
        panel.Controls.Add(boton);

        panel.Controls.Add(new Label
        {
            Text = "Usuarios de prueba (usuario / contraseña):\n" +
                   "  admin / admin          → Administrador\n" +
                   "  operador / operador    → Operador\n" +
                   "  consultor / consultor  → Consultor",
            AutoSize = true,
            ForeColor = Tema.TextoSecundario,
            Font = Tema.Pequena,
            Margin = new Padding(3, 20, 3, 3)
        });

        Controls.Add(panel);
        AcceptButton = boton;
        _usuario.Text = "admin";
        Shown += (s, e) => _clave.Focus();
    }

    private void Ingresar()
    {
        try
        {
            _autenticacion.IniciarSesion(_usuario.Text, _clave.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (AutenticacionException ex)
        {
            _error.Text = ex.Message;
            _clave.SelectAll();
            _clave.Focus();
        }
    }
}
