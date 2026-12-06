using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Resources;
using EcoFacility.Services;

namespace EcoFacility.Presentation.Vistas;

/// <summary>Configuración del sistema y gestión de usuarios (solo Administrador).</summary>
public class VistaConfiguracion : UserControl, IActualizable
{
    private readonly AplicacionEcoFacility _app;
    private readonly PropertyGrid _propiedades = new PropertyGrid { Dock = DockStyle.Fill, ToolbarVisible = false, PropertySort = PropertySort.Categorized, Margin = new Padding(4) };
    private readonly DataGridView _tablaUsuarios = Ui.Tabla();
    private readonly TextBox _usuario = new TextBox { Width = 110, Margin = new Padding(3, 8, 6, 3), Font = Tema.Normal };
    private readonly TextBox _nombre = new TextBox { Width = 170, Margin = new Padding(3, 8, 6, 3), Font = Tema.Normal };
    private readonly TextBox _clave = new TextBox { Width = 100, Margin = new Padding(3, 8, 6, 3), Font = Tema.Normal, UseSystemPasswordChar = true };
    private readonly ComboBox _rol = Ui.Combo(120);
    private readonly Label _estado = new Label { Dock = DockStyle.Fill, Font = Tema.Normal, ForeColor = Tema.TextoSecundario, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Button _botonRegenerar;

    public bool ActualizarEnTiempoReal => false;

    public VistaConfiguracion(AplicacionEcoFacility app)
    {
        _app = app;
        Dock = DockStyle.Fill;
        BackColor = Tema.Fondo;

        var raiz = Ui.Filas(48, -1, 30);
        raiz.Padding = new Padding(8);

        var barra = Ui.Barra();
        var botonGuardar = Ui.Boton("Guardar configuración");
        _botonRegenerar = Ui.Boton("Regenerar datos simulados", false);
        barra.Controls.AddRange(new Control[] { Ui.Titulo("Configuración"), botonGuardar, _botonRegenerar });

        var izquierda = Ui.Filas(-1);
        izquierda.Controls.Add(_propiedades, 0, 0);

        var derecha = Ui.Filas(30, -1, 44, 44);
        derecha.Controls.Add(new Label { Text = "Usuarios del sistema", Font = Tema.Subtitulo, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        derecha.Controls.Add(_tablaUsuarios, 0, 1);

        _rol.Items.AddRange(new object[] { Rol.Administrador, Rol.Operador, Rol.Consultor });
        _rol.SelectedIndex = 2;
        var botonAgregar = Ui.Boton("Agregar usuario");
        var botonEliminar = Ui.Boton("Eliminar seleccionado", false);
        var barraUsuario1 = Ui.Barra();
        barraUsuario1.Controls.AddRange(new Control[] { Ui.Etiqueta("Usuario:"), _usuario, Ui.Etiqueta("Nombre:"), _nombre });
        var barraUsuario2 = Ui.Barra();
        barraUsuario2.Controls.AddRange(new Control[] { Ui.Etiqueta("Contraseña:"), _clave, Ui.Etiqueta("Rol:"), _rol, botonAgregar, botonEliminar });
        derecha.Controls.Add(barraUsuario1, 0, 2);
        derecha.Controls.Add(barraUsuario2, 0, 3);

        var cuerpo = Ui.Columnas(50, 50);
        cuerpo.Controls.Add(izquierda, 0, 0);
        cuerpo.Controls.Add(derecha, 1, 0);

        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(cuerpo, 0, 1);
        raiz.Controls.Add(_estado, 0, 2);
        Controls.Add(raiz);

        _tablaUsuarios.Columns.Add("usuario", "Usuario");
        _tablaUsuarios.Columns.Add("nombre", "Nombre completo");
        _tablaUsuarios.Columns.Add("rol", "Rol");
        _tablaUsuarios.Columns.Add("funcion", "Función administrativa");

        botonGuardar.Click += async (s, e) => await GuardarAsync();
        _botonRegenerar.Click += async (s, e) => await RegenerarAsync();
        botonAgregar.Click += (s, e) => Ui.Ejecutar(AgregarUsuario);
        botonEliminar.Click += (s, e) => Ui.Ejecutar(EliminarUsuario);
        _propiedades.PropertyValueChanged += (s, e) => _estado.Text = "Hay cambios sin guardar en la configuración.";
    }

    public void Actualizar()
    {
        _propiedades.SelectedObject = _app.Configuracion;
        LlenarUsuarios();
    }

    private void LlenarUsuarios()
    {
        _tablaUsuarios.Rows.Clear();
        foreach (var usuario in _app.Autenticacion.Usuarios)
        {
            string funcion = usuario.Rol switch
            {
                Rol.Administrador => "Planeación y organización",
                Rol.Operador => "Dirección (operación)",
                _ => "Control (consulta)"
            };
            int indice = _tablaUsuarios.Rows.Add(usuario.NombreUsuario, usuario.NombreCompleto, usuario.Rol.ToString(), funcion);
            _tablaUsuarios.Rows[indice].Tag = usuario;
        }
    }

    private async Task GuardarAsync()
    {
        try
        {
            Sesion.ExigirAdministrador();
            _app.Configuracion.Validar();
            await _app.Datos.RepoConfiguracion.GuardarAsync();
            _estado.Text = "Configuración guardada correctamente.";
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Advertencia(ex.Message);
        }
    }

    private async Task RegenerarAsync()
    {
        if (!Mensajes.Confirmar("Se borrarán todas las lecturas y alertas y se generarán nuevos datos simulados con la configuración actual.\n\n¿Desea continuar?"))
            return;

        try
        {
            _botonRegenerar.Enabled = false;
            var progreso = new Progress<int>(p => _estado.Text = $"Generando históricos simulados en segundo plano... {p} %");
            await _app.RegenerarHistoricoAsync(progreso);
            _estado.Text = $"Datos regenerados: {_app.Consumo.TotalLecturas:N0} lecturas.";
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Error(ex.Message);
        }
        finally
        {
            _botonRegenerar.Enabled = true;
        }
    }

    private void AgregarUsuario()
    {
        if (!(_rol.SelectedItem is Rol rol)) throw new DatosInvalidosException("Seleccione un rol.");
        var usuario = _app.Autenticacion.CrearUsuario(_usuario.Text, _nombre.Text, _clave.Text, rol);
        _usuario.Clear();
        _nombre.Clear();
        _clave.Clear();
        LlenarUsuarios();
        _estado.Text = $"Usuario '{usuario.NombreUsuario}' creado.";
    }

    private void EliminarUsuario()
    {
        if (!(_tablaUsuarios.CurrentRow?.Tag is Usuario usuario)) throw new DatosInvalidosException("Seleccione un usuario de la tabla.");
        if (!Mensajes.Confirmar($"¿Eliminar el usuario '{usuario.NombreUsuario}'?")) return;
        _app.Autenticacion.EliminarUsuario(usuario.Id);
        LlenarUsuarios();
        _estado.Text = $"Usuario '{usuario.NombreUsuario}' eliminado.";
    }
}
