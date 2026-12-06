using EcoFacility.Domain;
using EcoFacility.Domain.Entidades;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Domain.Fabricas;
using EcoFacility.Infrastructure;
using EcoFacility.Persistence;
using EcoFacility.Services;
using EcoFacility.Tools.Matematicas;
using Xunit;

namespace EcoFacility.Pruebas;

public class PruebasCalculo
{
    [Fact]
    public void IntegralDoble_AreaDeRectangulo()
    {
        double area = CalculoNumerico.IntegralDoble((x, y) => 1, 0, 8, 0, 6, 50);
        Assert.Equal(48, area, 6);
    }

    [Fact]
    public void IntegralDoble_FuncionNoConstante()
    {
        // ∬ (x + y) dA sobre [0,2]×[0,3] = 3·2 + 2·4,5 = 15
        double valor = CalculoNumerico.IntegralDoble((x, y) => x + y, 0, 2, 0, 3, 100);
        Assert.Equal(15, valor, 6);
    }

    [Fact]
    public void IntegralTriple_Volumen()
    {
        double volumen = CalculoNumerico.IntegralTriple((x, y, z) => 1, 0, 10, 0, 8, 0, 3, 20);
        Assert.Equal(240, volumen, 6);
    }

    [Fact]
    public void GradienteNumerico_CoincideConElAnalitico()
    {
        var p = new ParametrosConsumo(0.1, 0.2, 0.45, 2.4);
        var (analiticoO, analiticoT) = ModeloConsumo.GradienteAnalitico(p, 0.7, 30);
        var (numericoO, numericoT) = CalculoNumerico.GradienteNumerico((o, t) => ModeloConsumo.Evaluar(p, o, t), 0.7, 30);

        Assert.Equal(analiticoO, numericoO, 5);
        Assert.Equal(analiticoT, numericoT, 5);
    }

    [Fact]
    public void Modelo_SinOcupacionSoloConsumeLaBase()
    {
        var p = new ParametrosConsumo(0.5, 1, 1, 3);
        Assert.Equal(0.5, ModeloConsumo.Evaluar(p, 0, 33), 9);
    }
}

public class PruebasServicios : IDisposable
{
    private readonly string _carpeta = Path.Combine(Path.GetTempPath(), "EcoFacilityPruebas_" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        Sesion.Cerrar();
        try { Directory.Delete(_carpeta, true); } catch (IOException) { }
    }

    private AplicacionEcoFacility CrearAplicacion()
    {
        var datos = new ContextoDatos(_carpeta, new SerializadorJson());
        datos.RepoConfiguracion.Obtener().DiasHistoricoInicial = 15;
        return new AplicacionEcoFacility(datos);
    }

    [Fact]
    public void Autenticacion_UsuarioCorrectoEIncorrecto()
    {
        var app = CrearAplicacion();

        var usuario = app.Autenticacion.IniciarSesion("ADMIN", "admin");
        Assert.Equal(Rol.Administrador, usuario.Rol);
        Assert.True(Sesion.EsAdministrador);

        Assert.Throws<AutenticacionException>(() => app.Autenticacion.IniciarSesion("admin", "clave-mala"));
    }

    [Fact]
    public void Consultor_NoPuedeModificarInstalaciones()
    {
        var app = CrearAplicacion();
        app.Autenticacion.IniciarSesion("consultor", "consultor");

        Assert.Throws<AccesoDenegadoException>(() => app.Instalaciones.AgregarBloque());
        Assert.Throws<AccesoDenegadoException>(() => app.IniciarSimulacion());
    }

    [Fact]
    public void Repositorio_GuardaYRecuperaDatos()
    {
        var app = CrearAplicacion();
        app.Autenticacion.IniciarSesion("admin", "admin");
        app.Autenticacion.CrearUsuario("docente1", "Docente de prueba", "clave123", Rol.Consultor);

        var datosNuevos = new ContextoDatos(_carpeta, new SerializadorJson());
        Assert.Contains(datosNuevos.RepoUsuarios.ObtenerTodos(), u => u.NombreUsuario == "docente1");
        Assert.Equal(45, datosNuevos.RepoInstalacion.Obtener().Bloques.Sum(b => b.Pisos.Sum(p => p.Zonas.Count)));
    }

    [Fact]
    public async Task Historico_GeneraLecturasYLagrangeCumpleLaRestriccion()
    {
        var app = CrearAplicacion();
        app.Autenticacion.IniciarSesion("admin", "admin");

        await app.GenerarHistoricoAsync(null);

        Assert.Equal(45 * 24 * 15, app.Consumo.TotalLecturas);

        var resultado = app.Matematico.OptimizarReduccion(10, 7);
        Assert.Equal(resultado.ReduccionObjetivoKWh, resultado.SumaReduccionesKWh, 6);
        Assert.All(resultado.Asignaciones, a => Assert.True(a.ReduccionKWh < a.ConsumoKWh));

        var acumulada = app.Matematico.EnergiaAcumulada(null, 7);
        Assert.Equal(acumulada.SumaDirecta, acumulada.Integral, 6);

        var falla = app.Red.SimularFalla("Tablero Bloque 2");
        Assert.Equal(15, falla.ZonasAfectadas.Count);
    }

    [Fact]
    public void Alertas_DetectaConsumoFueraDeHorario()
    {
        int id = 1;
        var zona = FabricaInstalacion.CrearZona(ref id, "T-1", "Aula", TipoZona.Aula);
        var configuracion = new Configuracion();
        var domingo = new DateTime(2026, 11, 8, 3, 0, 0); // domingo de madrugada

        var lecturaNormal = new Lectura { ZonaId = zona.Id, FechaHora = domingo, ConsumoKWh = 0.09 };
        var lecturaAnomala = new Lectura { ZonaId = zona.Id, FechaHora = domingo, ConsumoKWh = 2.0 };

        Assert.Null(ServicioAlertas.Evaluar(lecturaNormal, zona, configuracion));
        var alerta = ServicioAlertas.Evaluar(lecturaAnomala, zona, configuracion);
        Assert.NotNull(alerta);
        Assert.Equal(TipoAlerta.FueraDeHorario, alerta.Tipo);
        Assert.Equal(NivelAlerta.Alta, alerta.Nivel);
    }

    [Fact]
    public void Historicos_ClasificaPorProporcionDelMaximo()
    {
        Assert.Equal(ClasificacionConsumo.Bajo, ServicioHistoricos.Clasificar(0.2, 1));
        Assert.Equal(ClasificacionConsumo.Normal, ServicioHistoricos.Clasificar(0.5, 1));
        Assert.Equal(ClasificacionConsumo.Alto, ServicioHistoricos.Clasificar(0.9, 1));
    }
}
