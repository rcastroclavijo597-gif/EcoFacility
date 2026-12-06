using System.Text;
using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Resources;
using EcoFacility.Services;
using EcoFacility.Tools.Estructuras;

namespace EcoFacility.Presentation.Vistas;

/// <summary>
/// Registro de instalaciones: árbol jerárquico (llenado de forma RECURSIVA) y edición de propiedades.
/// Solo el Administrador puede modificar.
/// </summary>
public class VistaInstalaciones : UserControl, IActualizable
{
    private readonly AplicacionEcoFacility _app;
    private readonly TreeView _arbol = new TreeView { Dock = DockStyle.Fill, HideSelection = false, Font = Tema.Normal, Margin = new Padding(4) };
    private readonly PropertyGrid _propiedades = new PropertyGrid { Dock = DockStyle.Fill, ToolbarVisible = false, HelpVisible = true, PropertySort = PropertySort.Categorized, Margin = new Padding(4) };
    private readonly TextBox _info = Ui.AreaTexto();
    private readonly Button _botonBloque, _botonPiso, _botonZona, _botonEquipo, _botonEliminar, _botonGuardar;
    private readonly bool _esAdministrador;

    public bool ActualizarEnTiempoReal => false;

    public VistaInstalaciones(AplicacionEcoFacility app)
    {
        _app = app;
        _esAdministrador = Sesion.EsAdministrador;
        Dock = DockStyle.Fill;
        BackColor = Tema.Fondo;

        var raiz = Ui.Filas(48, -1);
        raiz.Padding = new Padding(8);

        var barra = Ui.Barra();
        barra.Controls.Add(Ui.Titulo("Instalaciones"));
        _botonBloque = Ui.Boton("+ Bloque", false);
        _botonPiso = Ui.Boton("+ Piso", false);
        _botonZona = Ui.Boton("+ Zona", false);
        _botonEquipo = Ui.Boton("+ Equipo", false);
        _botonEliminar = Ui.Boton("Eliminar", false);
        _botonGuardar = Ui.Boton("Guardar cambios");
        barra.Controls.AddRange(new Control[] { _botonBloque, _botonPiso, _botonZona, _botonEquipo, _botonEliminar, _botonGuardar });
        if (!_esAdministrador)
            barra.Controls.Add(Ui.Nota("Modo consulta: solo el Administrador puede editar."));

        var cuerpo = Ui.Columnas(40, 60);
        var derecha = Ui.Filas(-1, 190);
        derecha.Controls.Add(_propiedades, 0, 0);
        derecha.Controls.Add(_info, 0, 1);
        cuerpo.Controls.Add(_arbol, 0, 0);
        cuerpo.Controls.Add(derecha, 1, 0);

        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(cuerpo, 0, 1);
        Controls.Add(raiz);

        _propiedades.Enabled = _esAdministrador;
        _arbol.AfterSelect += (s, e) => MostrarSeleccion();
        _propiedades.PropertyValueChanged += (s, e) => BeginInvoke(new Action(AlCambiarPropiedad));

        _botonBloque.Click += (s, e) => Ui.Ejecutar(() => Refrescar(_app.Instalaciones.AgregarBloque()));
        _botonPiso.Click += (s, e) => Ui.Ejecutar(() =>
        {
            if (NodoSeleccionado?.Elemento is Bloque bloque) Refrescar(_app.Instalaciones.AgregarPiso(bloque));
        });
        _botonZona.Click += (s, e) => Ui.Ejecutar(() =>
        {
            if (NodoSeleccionado?.Elemento is Piso piso) Refrescar(_app.Instalaciones.AgregarZona(piso, TipoZona.Aula));
        });
        _botonEquipo.Click += (s, e) => Ui.Ejecutar(() =>
        {
            if (NodoSeleccionado?.Elemento is Zona zona) Refrescar(_app.Instalaciones.AgregarEquipo(zona));
        });
        _botonEliminar.Click += (s, e) => Ui.Ejecutar(Eliminar);
        _botonGuardar.Click += async (s, e) => await GuardarAsync();

        LlenarArbol();
        ActualizarBotones(null);
    }

    private NodoInstalacion NodoSeleccionado => _arbol.SelectedNode?.Tag as NodoInstalacion;

    public void Actualizar()
    {
        var seleccionado = NodoSeleccionado?.Elemento;
        LlenarArbol();
        Seleccionar(seleccionado);
    }

    private void LlenarArbol()
    {
        _arbol.BeginUpdate();
        _arbol.Nodes.Clear();
        var raiz = CrearNodoVisual(_app.Instalaciones.Arbol.Raiz);
        _arbol.Nodes.Add(raiz);
        raiz.Expand();
        foreach (TreeNode bloque in raiz.Nodes) bloque.Expand();
        _arbol.EndUpdate();
    }

    /// <summary>RECURSIVO: convierte cada NodoInstalacion en un TreeNode con todos sus hijos.</summary>
    private static TreeNode CrearNodoVisual(NodoInstalacion nodo)
    {
        var visual = new TreeNode(nodo.Nombre) { Tag = nodo };
        if (nodo.Tipo == TipoNodo.Equipo) visual.ForeColor = Tema.TextoSecundario;
        if (nodo.Tipo == TipoNodo.Bloque || nodo.Tipo == TipoNodo.Universidad) visual.ForeColor = Tema.Primario;
        foreach (var hijo in nodo.Hijos)
            visual.Nodes.Add(CrearNodoVisual(hijo));
        return visual;
    }

    /// <summary>RECURSIVO: busca el TreeNode que representa un objeto del dominio.</summary>
    private static TreeNode BuscarNodoVisual(TreeNodeCollection nodos, object elemento)
    {
        foreach (TreeNode nodo in nodos)
        {
            if (nodo.Tag is NodoInstalacion n && ReferenceEquals(n.Elemento, elemento)) return nodo;
            var encontrado = BuscarNodoVisual(nodo.Nodes, elemento);
            if (encontrado != null) return encontrado;
        }
        return null;
    }

    private void Seleccionar(object elemento)
    {
        if (elemento == null) return;
        var nodo = BuscarNodoVisual(_arbol.Nodes, elemento);
        if (nodo != null)
        {
            _arbol.SelectedNode = nodo;
            nodo.EnsureVisible();
        }
    }

    private void Refrescar(object elementoNuevo)
    {
        LlenarArbol();
        Seleccionar(elementoNuevo);
    }

    private void MostrarSeleccion()
    {
        var nodo = NodoSeleccionado;
        ActualizarBotones(nodo);
        if (nodo == null) return;

        _propiedades.SelectedObject = nodo.Elemento;

        var texto = new StringBuilder();
        texto.AppendLine("Ruta: " + ArbolInstalacion.RutaCompleta(nodo));
        texto.AppendLine("Tipo de nodo: " + nodo.Tipo);

        if (nodo.Elemento is Equipo equipo)
        {
            texto.AppendLine($"Potencia total: {equipo.PotenciaTotalW:N0} W");
            texto.AppendLine($"Consumo a plena carga: {equipo.PotenciaTotalW / 1000:N3} kWh por hora");
        }
        else
        {
            DateTime fin = _app.Consumo.TieneDatos ? _app.Consumo.FechaReferencia.AddHours(1) : DateTime.Now;
            DateTime desde = fin.AddHours(-24);
            double consumo = ArbolInstalacion.SumarRecursivo(nodo, z => _app.Consumo.ConsumoZona(z.Id, desde, fin));

            texto.AppendLine("--- Cálculos recursivos sobre el subárbol ---");
            texto.AppendLine($"Zonas contenidas: {ArbolInstalacion.Contar(nodo, TipoNodo.Zona)}");
            texto.AppendLine($"Equipos (registros): {ArbolInstalacion.Contar(nodo, TipoNodo.Equipo)}");
            texto.AppendLine($"Área total: {ArbolInstalacion.SumarRecursivo(nodo, z => z.Area):N1} m²");
            texto.AppendLine($"Potencia instalada: {ArbolInstalacion.SumarRecursivo(nodo, z => z.PotenciaInstaladaKW):N2} kW");
            texto.AppendLine($"Consumo últimas 24 h: {Formato.Kwh(consumo)}  ({Formato.Pesos(consumo * _app.Configuracion.TarifaKWh)})");
            texto.AppendLine($"Altura del subárbol: {ArbolInstalacion.Altura(nodo)} niveles");
        }
        _info.Text = texto.ToString();
    }

    private void ActualizarBotones(NodoInstalacion nodo)
    {
        _botonBloque.Enabled = _esAdministrador;
        _botonPiso.Enabled = _esAdministrador && nodo?.Tipo == TipoNodo.Bloque;
        _botonZona.Enabled = _esAdministrador && nodo?.Tipo == TipoNodo.Piso;
        _botonEquipo.Enabled = _esAdministrador && nodo?.Tipo == TipoNodo.Zona;
        _botonEliminar.Enabled = _esAdministrador && nodo != null && nodo.Tipo != TipoNodo.Universidad;
        _botonGuardar.Enabled = _esAdministrador;
    }

    private void AlCambiarPropiedad()
    {
        var elemento = _propiedades.SelectedObject;
        _app.Instalaciones.NotificarCambio();
        LlenarArbol();
        Seleccionar(elemento);
    }

    private void Eliminar()
    {
        var nodo = NodoSeleccionado;
        if (nodo == null) return;
        if (!Mensajes.Confirmar($"¿Desea eliminar \"{nodo.Nombre}\"?")) return;

        object padre = nodo.Padre?.Elemento;
        switch (nodo.Elemento)
        {
            case Bloque bloque:
                _app.Instalaciones.EliminarBloque(bloque);
                break;
            case Piso piso:
                _app.Instalaciones.EliminarPiso((Bloque)nodo.Padre.Elemento, piso);
                break;
            case Zona zona:
                _app.Instalaciones.EliminarZona(zona);
                break;
            case Equipo equipo:
                _app.Instalaciones.EliminarEquipo((Zona)nodo.Padre.Elemento, equipo);
                break;
            default:
                throw new DatosInvalidosException("La universidad (raíz del árbol) no se puede eliminar.");
        }
        Refrescar(padre);
    }

    private async Task GuardarAsync()
    {
        try
        {
            await _app.Instalaciones.GuardarAsync();
            Mensajes.Informacion("La estructura de la instalación se guardó correctamente.");
        }
        catch (EcoFacilityException ex)
        {
            Mensajes.Error(ex.Message);
        }
    }
}
