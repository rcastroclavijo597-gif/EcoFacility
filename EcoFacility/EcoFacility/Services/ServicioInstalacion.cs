using EcoFacility.Contracts;
using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Fabricas;
using EcoFacility.Tools.Estructuras;

namespace EcoFacility.Services;

/// <summary>
/// Gestiona la estructura física (bloques, pisos, zonas y equipos).
/// Mantiene diccionarios para buscar una zona por Id en O(1) y el árbol jerárquico.
/// </summary>
public class ServicioInstalacion
{
    private readonly IRepositorioObjeto<Instalacion> _repositorio;
    private readonly object _candado = new object();
    private Dictionary<int, Zona> _zonasPorId = new Dictionary<int, Zona>();
    private Dictionary<int, (Bloque Bloque, Piso Piso)> _ubicaciones = new Dictionary<int, (Bloque Bloque, Piso Piso)>();
    private IReadOnlyList<DatosSimulacionZona> _instantanea = new List<DatosSimulacionZona>();

    /// <summary>Se dispara cada vez que cambia la estructura (agregar, eliminar o editar).</summary>
    public event EventHandler EstructuraCambiada;

    public ServicioInstalacion(IRepositorioObjeto<Instalacion> repositorio)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        Reconstruir();
    }

    public Instalacion Datos => _repositorio.Obtener();
    public ArbolInstalacion Arbol { get; private set; }

    public IReadOnlyList<Zona> Zonas
    {
        get { lock (_candado) return _zonasPorId.Values.OrderBy(z => z.Id).ToList(); }
    }

    /// <summary>Copia de los parámetros de cada zona para el simulador (otro hilo).</summary>
    public IReadOnlyList<DatosSimulacionZona> InstantaneaSimulacion
    {
        get { lock (_candado) return _instantanea; }
    }

    public Zona ObtenerZona(int id)
    {
        lock (_candado) return _zonasPorId.TryGetValue(id, out var zona) ? zona : null;
    }

    public Bloque BloqueDe(int zonaId)
    {
        lock (_candado) return _ubicaciones.TryGetValue(zonaId, out var u) ? u.Bloque : null;
    }

    public Piso PisoDe(int zonaId)
    {
        lock (_candado) return _ubicaciones.TryGetValue(zonaId, out var u) ? u.Piso : null;
    }

    public string Ubicacion(int zonaId)
    {
        lock (_candado)
            return _ubicaciones.TryGetValue(zonaId, out var u) ? $"{u.Bloque.Nombre} · Piso {u.Piso.Numero}" : "Zona eliminada";
    }

    /// <summary>Recalcula índices, árbol y parámetros del simulador.</summary>
    public void Reconstruir()
    {
        var zonas = new Dictionary<int, Zona>();
        var ubicaciones = new Dictionary<int, (Bloque Bloque, Piso Piso)>();
        var instantanea = new List<DatosSimulacionZona>();

        foreach (var bloque in Datos.Bloques)
            foreach (var piso in bloque.Pisos)
                foreach (var zona in piso.Zonas)
                {
                    zonas[zona.Id] = zona;
                    ubicaciones[zona.Id] = (bloque, piso);
                    instantanea.Add(new DatosSimulacionZona(zona.Id, zona.Tipo, ModeloConsumo.ObtenerParametros(zona)));
                }

        lock (_candado)
        {
            _zonasPorId = zonas;
            _ubicaciones = ubicaciones;
            _instantanea = instantanea;
        }

        Arbol = ArbolInstalacion.Construir(Datos);
        EstructuraCambiada?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Se llama después de editar propiedades desde la interfaz.</summary>
    public void NotificarCambio() => Reconstruir();

    // ----------------------------- Operaciones del Administrador -----------------------------

    public Bloque AgregarBloque()
    {
        Sesion.ExigirAdministrador();
        int id = Datos.Bloques.Count == 0 ? 1 : Datos.Bloques.Max(b => b.Id) + 1;
        var bloque = new Bloque { Id = id, Nombre = $"Bloque {id}", Descripcion = "Nuevo bloque" };
        bloque.Pisos.Add(new Piso { Numero = 1 });
        Datos.Bloques.Add(bloque);
        Reconstruir();
        return bloque;
    }

    public Piso AgregarPiso(Bloque bloque)
    {
        Sesion.ExigirAdministrador();
        if (bloque == null) throw new DatosInvalidosException("Seleccione un bloque.");
        int numero = bloque.Pisos.Count == 0 ? 1 : bloque.Pisos.Max(p => p.Numero) + 1;
        var piso = new Piso { Numero = numero };
        bloque.Pisos.Add(piso);
        Reconstruir();
        return piso;
    }

    public Zona AgregarZona(Piso piso, TipoZona tipo)
    {
        Sesion.ExigirAdministrador();
        if (piso == null) throw new DatosInvalidosException("Seleccione un piso.");

        int id;
        lock (_candado) id = _zonasPorId.Count == 0 ? 1 : _zonasPorId.Keys.Max() + 1;

        var zona = FabricaInstalacion.CrearZona(ref id, $"NUEVA-{id}", "Nueva zona", tipo);
        FabricaInstalacion.UbicarNuevaZona(piso, zona);
        piso.Zonas.Add(zona);
        Reconstruir();
        return zona;
    }

    public Equipo AgregarEquipo(Zona zona)
    {
        Sesion.ExigirAdministrador();
        if (zona == null) throw new DatosInvalidosException("Seleccione una zona.");
        var equipo = FabricaEquipos.CrearGenerico();
        zona.Equipos.Add(equipo);
        Reconstruir();
        return equipo;
    }

    public void EliminarEquipo(Zona zona, Equipo equipo)
    {
        Sesion.ExigirAdministrador();
        if (zona == null || equipo == null || !zona.Equipos.Remove(equipo))
            throw new DatosInvalidosException("No se encontró el equipo seleccionado.");
        Reconstruir();
    }

    public void EliminarZona(Zona zona)
    {
        Sesion.ExigirAdministrador();
        var piso = zona == null ? null : PisoDe(zona.Id);
        if (piso == null || !piso.Zonas.Remove(zona))
            throw new DatosInvalidosException("No se encontró la zona seleccionada.");
        Reconstruir();
    }

    public void EliminarPiso(Bloque bloque, Piso piso)
    {
        Sesion.ExigirAdministrador();
        if (bloque == null || piso == null) throw new DatosInvalidosException("Seleccione un piso.");
        if (piso.Zonas.Count > 0) throw new DatosInvalidosException("Solo se pueden eliminar pisos sin zonas.");
        bloque.Pisos.Remove(piso);
        Reconstruir();
    }

    public void EliminarBloque(Bloque bloque)
    {
        Sesion.ExigirAdministrador();
        if (bloque == null) throw new DatosInvalidosException("Seleccione un bloque.");
        if (bloque.Pisos.Any(p => p.Zonas.Count > 0)) throw new DatosInvalidosException("Solo se pueden eliminar bloques sin zonas.");
        Datos.Bloques.Remove(bloque);
        Reconstruir();
    }

    public Task GuardarAsync()
    {
        Sesion.ExigirAdministrador();
        return _repositorio.GuardarAsync();
    }
}
