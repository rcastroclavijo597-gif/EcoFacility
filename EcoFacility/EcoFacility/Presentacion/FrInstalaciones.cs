using System.Text;
using EcoFacility.Controllers;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Instalaciones;
using EcoFacility.Tools.Estructuras;

namespace EcoFacility.Presentacion
{
    public partial class FrInstalaciones : Form
    {
        private readonly ControladorInstalaciones _controlador;
        private readonly ControladorConsumo _consumo;
        private readonly bool _puedeEditar;

        public FrInstalaciones(ControladorInstalaciones controlador, ControladorConsumo consumo)
        {
            InitializeComponent();
            _controlador = controlador;
            _consumo = consumo;
            _puedeEditar = ControladorInstalaciones.PuedeEditar;

            cmbTipo.DataSource = Enum.GetValues(typeof(TipoZona));
            cmbCategoria.DataSource = Enum.GetValues(typeof(CategoriaEquipo));
            lblModo.Visible = !_puedeEditar;
        }

        private void FrInstalaciones_Load(object sender, EventArgs e)
        {
            LlenarArbol(null);
            ActualizarBotones();
        }

        private NodoInstalacion NodoSeleccionado => arbolInstalacion.SelectedNode?.Tag as NodoInstalacion;

        private Zona ZonaSeleccionada
        {
            get
            {
                NodoInstalacion nodo = NodoSeleccionado;
                if (nodo?.Elemento is Zona zona) return zona;
                if (nodo?.Elemento is Equipo) return nodo.Padre?.Elemento as Zona;
                return null;
            }
        }

        private void LlenarArbol(object elementoASeleccionar)
        {
            arbolInstalacion.BeginUpdate();
            arbolInstalacion.Nodes.Clear();

            ArbolInstalacion arbol = _controlador.ConstruirArbol();
            TreeNode raiz = CrearNodoVisual(arbol.Raiz);
            arbolInstalacion.Nodes.Add(raiz);
            raiz.Expand();
            foreach (TreeNode bloque in raiz.Nodes)
                bloque.Expand();

            arbolInstalacion.EndUpdate();

            if (elementoASeleccionar != null)
            {
                TreeNode nodo = BuscarNodoVisual(arbolInstalacion.Nodes, elementoASeleccionar);
                if (nodo != null)
                {
                    arbolInstalacion.SelectedNode = nodo;
                    nodo.EnsureVisible();
                }
            }
            MostrarSeleccion();
        }

        private static TreeNode CrearNodoVisual(NodoInstalacion nodo)
        {
            TreeNode visual = new TreeNode(nodo.Nombre) { Tag = nodo };
            if (nodo.Tipo == TipoNodo.Equipo) visual.ForeColor = Tema.TextoSecundario;
            if (nodo.Tipo == TipoNodo.Bloque || nodo.Tipo == TipoNodo.Universidad) visual.ForeColor = Tema.Primario;

            foreach (NodoInstalacion hijo in nodo.Hijos)
                visual.Nodes.Add(CrearNodoVisual(hijo));
            return visual;
        }

        private static TreeNode BuscarNodoVisual(TreeNodeCollection nodos, object elemento)
        {
            foreach (TreeNode nodo in nodos)
            {
                if (nodo.Tag is NodoInstalacion n && ReferenceEquals(n.Elemento, elemento)) return nodo;
                TreeNode encontrado = BuscarNodoVisual(nodo.Nodes, elemento);
                if (encontrado != null) return encontrado;
            }
            return null;
        }

        private void arbolInstalacion_AfterSelect(object sender, TreeViewEventArgs e)
        {
            MostrarSeleccion();
        }

        private void MostrarSeleccion()
        {
            NodoInstalacion nodo = NodoSeleccionado;
            Zona zona = ZonaSeleccionada;

            bool verBloque = nodo?.Elemento is Bloque;
            bool verPiso = nodo?.Elemento is Piso;
            bool verZona = zona != null || verPiso;
            grpBloque.Visible = verBloque;
            grpPiso.Visible = verPiso;
            grpZona.Visible = verZona;
            grpEquipos.Visible = zona != null;
            lblSeleccione.Visible = !verBloque && !verPiso && !verZona;

            if (nodo?.Elemento is Bloque bloque)
            {
                txtBloqueNombre.Text = bloque.Nombre;
                txtBloqueDescripcion.Text = bloque.Descripcion;
                grpBloque.Text = "Datos del bloque " + bloque.Nombre;
            }

            if (nodo?.Elemento is Piso piso)
            {
                nudPisoNumero.Value = piso.Numero;
                txtPisoNombre.Text = piso.Nombre == $"Piso {piso.Numero}" ? string.Empty : piso.Nombre;
                grpPiso.Text = $"Datos del piso ({nodo.Padre?.Nombre} · {piso.Nombre})";
                grpZona.Text = "Nueva zona en " + piso.Nombre;
                LimpiarZona();
            }

            if (zona != null)
            {
                CargarZona(zona);
                grpZona.Text = "Datos de la zona " + zona.Codigo;
            }

            MostrarEquipos(zona);
            if (nodo?.Elemento is Equipo equipoSeleccionado)
                SeleccionarFilaEquipo(equipoSeleccionado);

            txtResumen.Text = CalcularResumen(nodo);
            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            NodoInstalacion nodo = NodoSeleccionado;
            bool esPiso = nodo?.Elemento is Piso;
            bool hayZona = ZonaSeleccionada != null;

            btnAgregarBloque.Enabled = _puedeEditar;
            btnAgregarPiso.Enabled = _puedeEditar && nodo?.Elemento is Bloque;
            btnEliminar.Enabled = _puedeEditar && nodo != null && nodo.Tipo != TipoNodo.Universidad;

            grpBloque.Enabled = _puedeEditar;
            grpPiso.Enabled = _puedeEditar;
            grpZona.Enabled = _puedeEditar;
            panelEquipo.Enabled = _puedeEditar;

            btnAgregarZona.Visible = esPiso;
            btnActualizarZona.Visible = hayZona;
            nudX.Enabled = hayZona;
            nudY.Enabled = hayZona;
        }

        private void CargarZona(Zona zona)
        {
            txtCodigo.Text = zona.Codigo;
            txtNombre.Text = zona.Nombre;
            cmbTipo.SelectedItem = zona.Tipo;
            nudLargo.Value = (decimal)zona.Largo;
            nudAncho.Value = (decimal)zona.Ancho;
            nudAlto.Value = (decimal)zona.Alto;
            nudX.Value = (decimal)zona.X;
            nudY.Value = (decimal)zona.Y;
            nudCapacidad.Value = zona.Capacidad;
        }

        private void LimpiarZona()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            cmbTipo.SelectedItem = TipoZona.Aula;
            nudLargo.Value = 8;
            nudAncho.Value = 6;
            nudAlto.Value = 3;
            nudX.Value = 0;
            nudY.Value = 0;
            nudCapacidad.Value = 35;
        }

        private List<Equipo> _equiposMostrados = new List<Equipo>();

        private Equipo EquipoSeleccionado
        {
            get
            {
                int fila = dgvEquipos.CurrentRow?.Index ?? -1;
                return fila >= 0 && fila < _equiposMostrados.Count ? _equiposMostrados[fila] : null;
            }
        }

        private void MostrarEquipos(Zona zona)
        {
            _equiposMostrados = zona == null ? new List<Equipo>() : zona.Equipos.ToList();
            if (zona == null)
            {
                dgvEquipos.DataSource = null;
                return;
            }

            dgvEquipos.DataSource = _equiposMostrados
                .Select(eq => new { eq.Nombre, Categoria = eq.Categoria.ToString(), eq.PotenciaW, eq.Cantidad, eq.PotenciaTotalW })
                .ToList();
            CambiarEncabezado("Nombre", "Equipo");
            CambiarEncabezado("Categoria", "Categoría");
            CambiarEncabezado("PotenciaW", "Potencia (W)");
            CambiarEncabezado("PotenciaTotalW", "Total (W)");
            grpEquipos.Text = $"Equipos de {zona.Codigo} · potencia instalada {zona.PotenciaInstaladaKW:N2} kW";
            CargarEquipo(EquipoSeleccionado);
        }

        private void SeleccionarFilaEquipo(Equipo equipo)
        {
            int indice = _equiposMostrados.IndexOf(equipo);
            if (indice >= 0 && indice < dgvEquipos.Rows.Count)
                dgvEquipos.CurrentCell = dgvEquipos.Rows[indice].Cells[0];
        }

        private void dgvEquipos_SelectionChanged(object sender, EventArgs e)
        {
            CargarEquipo(EquipoSeleccionado);
        }

        private void CargarEquipo(Equipo equipo)
        {
            if (equipo == null)
            {
                txtEquipo.Clear();
                nudPotencia.Value = 100;
                nudCantidad.Value = 1;
                return;
            }
            txtEquipo.Text = equipo.Nombre;
            cmbCategoria.SelectedItem = equipo.Categoria;
            nudPotencia.Value = (decimal)equipo.PotenciaW;
            nudCantidad.Value = equipo.Cantidad;
        }

        private void CambiarEncabezado(string columna, string encabezado)
        {
            if (dgvEquipos.Columns.Contains(columna))
                dgvEquipos.Columns[columna].HeaderText = encabezado;
        }

        private string CalcularResumen(NodoInstalacion nodo)
        {
            if (nodo == null) return "Seleccione un elemento del árbol.";

            StringBuilder texto = new StringBuilder();
            texto.AppendLine("Ruta: " + ArbolInstalacion.RutaCompleta(nodo));

            if (nodo.Elemento is Equipo equipo)
            {
                texto.AppendLine($"Potencia total: {equipo.PotenciaTotalW:N0} W");
                texto.AppendLine($"Consumo a plena carga: {equipo.PotenciaTotalW / 1000:N3} kWh por hora");
                return texto.ToString();
            }

            if (nodo.Elemento is Zona zona)
            {
                texto.AppendLine($"Medidor: {zona.CodigoMedidor} · Área: {zona.Area:N1} m² · Volumen: {zona.Volumen:N1} m³ · Ubicación (X, Y): ({zona.X:N1}; {zona.Y:N1}) m");
            }

            DateTime fin = _consumo.TieneDatos ? _consumo.FechaUltimaLectura.AddHours(1) : DateTime.Now;
            DateTime desde = fin.AddHours(-24);
            double consumo = ArbolInstalacion.SumarRecursivo(nodo, z => _consumo.ConsumoZona(z.Id, desde, fin));

            texto.AppendLine($"Zonas: {ArbolInstalacion.Contar(nodo, TipoNodo.Zona)} · Equipos: {ArbolInstalacion.Contar(nodo, TipoNodo.Equipo)}");
            texto.AppendLine($"Área total: {ArbolInstalacion.SumarRecursivo(nodo, z => z.Area):N1} m² · Volumen total: {ArbolInstalacion.SumarRecursivo(nodo, z => z.Volumen):N1} m³");
            texto.AppendLine($"Potencia instalada: {ArbolInstalacion.SumarRecursivo(nodo, z => z.PotenciaInstaladaKW):N2} kW");
            texto.AppendLine($"Consumo últimas 24 h: {Tema.Kwh(consumo)} ({Tema.Pesos(consumo * _consumo.Tarifa)})");
            return texto.ToString();
        }

        private void Ejecutar(Action accion)
        {
            try
            {
                accion();
                _controlador.Guardar();
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Advertencia(ex.Message);
            }
        }

        private void btnAgregarBloque_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                Bloque bloque = _controlador.AgregarBloque(string.Empty, string.Empty);
                LlenarArbol(bloque);
                txtBloqueNombre.Focus();
                txtBloqueNombre.SelectAll();
            });
        }

        private void btnActualizarBloque_Click(object sender, EventArgs e)
        {
            if (!(NodoSeleccionado?.Elemento is Bloque bloque)) return;
            Ejecutar(() =>
            {
                _controlador.ActualizarBloque(bloque, txtBloqueNombre.Text, txtBloqueDescripcion.Text);
                LlenarArbol(bloque);
            });
        }

        private void btnAgregarPiso_Click(object sender, EventArgs e)
        {
            if (!(NodoSeleccionado?.Elemento is Bloque bloque)) return;
            Ejecutar(() => LlenarArbol(_controlador.AgregarPiso(bloque)));
        }

        private void btnActualizarPiso_Click(object sender, EventArgs e)
        {
            if (!(NodoSeleccionado?.Elemento is Piso piso)) return;
            Ejecutar(() =>
            {
                _controlador.ActualizarPiso(piso, (int)nudPisoNumero.Value, txtPisoNombre.Text);
                LlenarArbol(piso);
            });
        }

        private void btnAgregarZona_Click(object sender, EventArgs e)
        {
            if (!(NodoSeleccionado?.Elemento is Piso piso)) return;
            Ejecutar(() =>
            {
                Zona zona = _controlador.AgregarZona(piso, txtCodigo.Text, txtNombre.Text, (TipoZona)cmbTipo.SelectedItem,
                                                     (double)nudLargo.Value, (double)nudAncho.Value, (double)nudAlto.Value,
                                                     (int)nudCapacidad.Value);
                LlenarArbol(zona);
            });
        }

        private void btnActualizarZona_Click(object sender, EventArgs e)
        {
            Zona zona = ZonaSeleccionada;
            if (zona == null) return;
            Ejecutar(() =>
            {
                _controlador.ActualizarZona(zona, txtCodigo.Text, txtNombre.Text, (TipoZona)cmbTipo.SelectedItem,
                                            (double)nudLargo.Value, (double)nudAncho.Value, (double)nudAlto.Value,
                                            (double)nudX.Value, (double)nudY.Value, (int)nudCapacidad.Value);
                LlenarArbol(zona);
            });
        }

        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            Zona zona = ZonaSeleccionada;
            if (zona == null) return;
            Ejecutar(() =>
            {
                Equipo equipo = _controlador.AgregarEquipo(zona, txtEquipo.Text, (CategoriaEquipo)cmbCategoria.SelectedItem,
                                                           (double)nudPotencia.Value, (int)nudCantidad.Value);
                LlenarArbol(zona);
                SeleccionarFilaEquipo(equipo);
            });
        }

        private void btnActualizarEquipo_Click(object sender, EventArgs e)
        {
            Zona zona = ZonaSeleccionada;
            Equipo equipo = EquipoSeleccionado;
            if (zona == null || equipo == null)
            {
                Mensajes.Informacion("Seleccione un equipo de la tabla.");
                return;
            }
            Ejecutar(() =>
            {
                _controlador.ActualizarEquipo(equipo, txtEquipo.Text, (CategoriaEquipo)cmbCategoria.SelectedItem,
                                              (double)nudPotencia.Value, (int)nudCantidad.Value);
                LlenarArbol(zona);
                SeleccionarFilaEquipo(equipo);
            });
        }

        private void btnEliminarEquipo_Click(object sender, EventArgs e)
        {
            Zona zona = ZonaSeleccionada;
            Equipo equipo = EquipoSeleccionado;
            if (zona == null || equipo == null)
            {
                Mensajes.Informacion("Seleccione un equipo de la tabla.");
                return;
            }
            if (!Mensajes.Confirmar($"¿Desea eliminar \"{equipo.Nombre}\" de {zona.Codigo}?")) return;
            Ejecutar(() =>
            {
                _controlador.QuitarEquipo(equipo);
                LlenarArbol(zona);
            });
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            NodoInstalacion nodo = NodoSeleccionado;
            if (nodo == null) return;
            if (!Mensajes.Confirmar($"¿Desea eliminar \"{nodo.Nombre}\" y todo lo que contiene?")) return;

            object padre = nodo.Padre?.Elemento;
            Ejecutar(() =>
            {
                _controlador.Eliminar(nodo);
                LlenarArbol(padre);
            });
        }

    }
}
