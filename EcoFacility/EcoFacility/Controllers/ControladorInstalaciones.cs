using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Fabricas;
using EcoFacility.Domain.Instalaciones;
using EcoFacility.Infrastructure;
using EcoFacility.Tools.Estructuras;
using EcoFacility.Tools;

namespace EcoFacility.Controllers
{
    public class ControladorInstalaciones
    {
        private readonly ContextoDatos _datos = ContextoDatos.GetInstance();

        private readonly Dictionary<int, Zona> _zonasPorId = new Dictionary<int, Zona>();

        public Instalacion Instalacion => _datos.Instalacion;

        public bool HayCambiosSinGuardar { get; private set; }

        public static bool PuedeEditar => ControladorSesion.UsuarioActual?.PuedeEditarInstalaciones() == true;

        public ControladorInstalaciones()
        {
            Enlazar();
        }

        private void Enlazar()
        {
            Instalacion instalacion = Instalacion;
            instalacion.Bloques.Clear();
            _zonasPorId.Clear();

            Dictionary<int, Bloque> bloques = new Dictionary<int, Bloque>();
            foreach (Bloque bloque in _datos.Bloques.GetAll())
            {
                bloque.Pisos.Clear();
                instalacion.Bloques.Add(bloque);
                bloques[bloque.Id] = bloque;
            }

            Dictionary<int, Piso> pisos = new Dictionary<int, Piso>();
            foreach (Piso piso in _datos.Pisos.GetAll())
            {
                piso.Zonas.Clear();
                pisos[piso.Id] = piso;
                if (bloques.TryGetValue(piso.BloqueId, out Bloque bloque))
                    bloque.Pisos.Add(piso);
            }

            foreach (Zona zona in _datos.Zonas.GetAll())
            {
                zona.Equipos.Clear();
                if (pisos.TryGetValue(zona.PisoId, out Piso piso))
                {
                    piso.Zonas.Add(zona);
                    _zonasPorId[zona.Id] = zona;
                }
            }

            foreach (Equipo equipo in _datos.Equipos.GetAll())
            {
                if (_zonasPorId.TryGetValue(equipo.ZonaId, out Zona zona))
                    zona.Equipos.Add(equipo);
            }

            foreach (Bloque bloque in instalacion.Bloques)
                bloque.Pisos.Sort((a, b) => a.Numero.CompareTo(b.Numero));
        }

        public List<Zona> ListaZonas()
        {
            return _zonasPorId.Values.OrderBy(z => z.Codigo).ToList();
        }

        public Zona BuscarZona(int id)
        {
            return _zonasPorId.TryGetValue(id, out Zona zona) ? zona : null;
        }

        public Piso PisoDe(Zona zona) => _datos.Pisos.GetById(zona.PisoId);

        public Bloque BloqueDe(Piso piso) => _datos.Bloques.GetById(piso.BloqueId);

        public ArbolInstalacion ConstruirArbol()
        {
            return ArbolInstalacion.Construir(Instalacion);
        }

        public Bloque AgregarBloque(string nombre, string descripcion)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            HayCambiosSinGuardar = true;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                int numero = Instalacion.Bloques.Count + 1;
                while (Instalacion.Bloques.Any(b => b.Nombre == "Bloque " + numero)) numero++;
                nombre = "Bloque " + numero;
            }

            Bloque bloque = Bloque.Crear(Ids.Siguiente(_datos.Bloques.GetAll()), nombre, descripcion);
            _datos.Bloques.Add(bloque);
            Instalacion.Bloques.Add(bloque);
            return bloque;
        }

        public void ActualizarBloque(Bloque bloque, string nombre, string descripcion)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            string nuevo = (nombre ?? string.Empty).Trim();
            if (Instalacion.Bloques.Any(b => b != bloque && b.Nombre.Equals(nuevo, StringComparison.OrdinalIgnoreCase)))
                throw new DatosInvalidosException($"Ya existe un bloque llamado {nuevo}.");
            bloque.Nombre = nuevo;
            bloque.Descripcion = descripcion;
            HayCambiosSinGuardar = true;
        }

        public void ActualizarPiso(Piso piso, int numero, string nombre)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            Bloque bloque = BloqueDe(piso);
            if (bloque != null && bloque.Pisos.Any(p => p != piso && p.Numero == numero))
                throw new DatosInvalidosException($"El {bloque.Nombre} ya tiene un piso con el número {numero}.");
            piso.Numero = numero;
            piso.Nombre = nombre;
            bloque?.Pisos.Sort((a, b) => a.Numero.CompareTo(b.Numero));
            HayCambiosSinGuardar = true;
        }

        public Piso AgregarPiso(Bloque bloque)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            HayCambiosSinGuardar = true;

            int numero = bloque.Pisos.Count == 0 ? 1 : bloque.Pisos.Max(p => p.Numero) + 1;
            Piso piso = Piso.Crear(Ids.Siguiente(_datos.Pisos.GetAll()), bloque.Id, numero);
            _datos.Pisos.Add(piso);
            bloque.Pisos.Add(piso);
            return piso;
        }

        public Zona AgregarZona(Piso piso, string codigo, string nombre, TipoZona tipo, double largo, double ancho, double alto, int capacidad)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            HayCambiosSinGuardar = true;
            ValidarCodigoUnico(codigo, null);

            Zona zona = Zona.Crear(Ids.Siguiente(_datos.Zonas.GetAll()), piso.Id, codigo, nombre, tipo, largo, ancho, 0, 0, capacidad, alto);
            FabricaInstalacion.UbicarNuevaZona(piso, zona);

            int siguienteEquipo = Ids.Siguiente(_datos.Equipos.GetAll());
            List<Equipo> equipos = FabricaEquipos.CrearPara(tipo, zona.Id, ref siguienteEquipo);
            zona.Equipos.AddRange(equipos);
            _datos.Equipos.AddRange(equipos);

            _datos.Zonas.Add(zona);
            piso.Zonas.Add(zona);
            _zonasPorId[zona.Id] = zona;
            return zona;
        }

        public void ActualizarZona(Zona zona, string codigo, string nombre, TipoZona tipo,
                                   double largo, double ancho, double alto, double x, double y, int capacidad)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            HayCambiosSinGuardar = true;
            ValidarCodigoUnico(codigo, zona);

            Zona validada = Zona.Crear(zona.Id, zona.PisoId, codigo, nombre, tipo, largo, ancho, x, y, capacidad, alto);

            zona.Codigo = validada.Codigo;
            zona.Nombre = validada.Nombre;
            zona.Tipo = validada.Tipo;
            zona.Largo = validada.Largo;
            zona.Ancho = validada.Ancho;
            zona.Alto = validada.Alto;
            zona.X = validada.X;
            zona.Y = validada.Y;
            zona.Capacidad = validada.Capacidad;
        }

        private void ValidarCodigoUnico(string codigo, Zona excepto)
        {
            string normalizado = (codigo ?? string.Empty).Trim().ToUpperInvariant();
            if (_zonasPorId.Values.Any(z => z.Codigo == normalizado && z != excepto))
                throw new DatosInvalidosException($"Ya existe una zona con el código {normalizado}.");
        }

        public Equipo AgregarEquipo(Zona zona, string nombre, CategoriaEquipo categoria, double potenciaW, int cantidad)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            HayCambiosSinGuardar = true;

            Equipo equipo = Equipo.Crear(Ids.Siguiente(_datos.Equipos.GetAll()), zona.Id, nombre, categoria, potenciaW, cantidad);
            _datos.Equipos.Add(equipo);
            zona.Equipos.Add(equipo);
            return equipo;
        }

        public void ActualizarEquipo(Equipo equipo, string nombre, CategoriaEquipo categoria, double potenciaW, int cantidad)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            Equipo validado = Equipo.Crear(equipo.Id, equipo.ZonaId, nombre, categoria, potenciaW, cantidad);
            equipo.Nombre = validado.Nombre;
            equipo.Categoria = validado.Categoria;
            equipo.PotenciaW = validado.PotenciaW;
            equipo.Cantidad = validado.Cantidad;
            HayCambiosSinGuardar = true;
        }

        public void QuitarEquipo(Equipo equipo)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            EliminarEquipo(equipo);
            HayCambiosSinGuardar = true;
        }

        public void Eliminar(NodoInstalacion nodo)
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            HayCambiosSinGuardar = true;

            switch (nodo.Elemento)
            {
                case Bloque bloque:
                    EliminarBloque(bloque);
                    break;
                case Piso piso:
                    EliminarPiso(piso);
                    break;
                case Zona zona:
                    EliminarZona(zona);
                    break;
                case Equipo equipo:
                    EliminarEquipo(equipo);
                    break;
                default:
                    throw new DatosInvalidosException("La universidad (raíz del árbol) no se puede eliminar.");
            }
        }

        private void EliminarBloque(Bloque bloque)
        {
            foreach (Piso piso in bloque.Pisos.ToList())
                EliminarPiso(piso);
            _datos.Bloques.Delete(bloque.Id);
            Instalacion.Bloques.Remove(bloque);
        }

        private void EliminarPiso(Piso piso)
        {
            foreach (Zona zona in piso.Zonas.ToList())
                EliminarZona(zona);
            _datos.Pisos.Delete(piso.Id);
            Bloque bloque = Instalacion.Bloques.FirstOrDefault(b => b.Id == piso.BloqueId);
            bloque?.Pisos.Remove(piso);
        }

        private void EliminarZona(Zona zona)
        {
            foreach (Equipo equipo in zona.Equipos.ToList())
                EliminarEquipo(equipo);
            _datos.Zonas.Delete(zona.Id);
            _zonasPorId.Remove(zona.Id);
            Piso piso = _datos.Pisos.GetById(zona.PisoId);
            piso?.Zonas.Remove(zona);
        }

        private void EliminarEquipo(Equipo equipo)
        {
            _datos.Equipos.Delete(equipo.Id);
            if (_zonasPorId.TryGetValue(equipo.ZonaId, out Zona zona))
                zona.Equipos.Remove(equipo);
        }

        public void Guardar()
        {
            ControladorSesion.Exigir(PuedeEditar, "editar instalaciones");
            _datos.CommitInstalacion();
            HayCambiosSinGuardar = false;
        }
    }
}
