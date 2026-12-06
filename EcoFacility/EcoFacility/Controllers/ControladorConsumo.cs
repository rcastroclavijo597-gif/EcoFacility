using EcoFacility.Domain.Consumo;
using EcoFacility.Domain.Instalaciones;
using EcoFacility.Domain.Sistema;
using EcoFacility.Infrastructure;
using EcoFacility.Tools.Estructuras;
using EcoFacility.Tools.Simulacion;
using EcoFacility.Tools;

namespace EcoFacility.Controllers
{
    public class ControladorConsumo
    {
        public const int DiasHistoricoInicial = 14;

        private readonly ContextoDatos _datos = ContextoDatos.GetInstance();
        private readonly ControladorInstalaciones _instalaciones;
        private readonly ControladorAlertas _alertas;

        private readonly Dictionary<int, List<Lectura>> _lecturasPorZona = new Dictionary<int, List<Lectura>>();

        public ColaEnlazada<Lectura> Cola { get; } = new ColaEnlazada<Lectura>();

        private int _siguienteId;

        public DateTime FechaUltimaLectura { get; private set; } = DateTime.MinValue;
        public DateTime FechaPrimeraLectura { get; private set; } = DateTime.MaxValue;
        public bool TieneDatos => _datos.Lecturas.Count > 0;
        public int TotalLecturas => _datos.Lecturas.Count;
        public bool Ocupado { get; private set; }
        public double Tarifa => _datos.Configuracion.TarifaKWh;

        public ControladorConsumo(ControladorInstalaciones instalaciones, ControladorAlertas alertas)
        {
            _instalaciones = instalaciones;
            _alertas = alertas;
            foreach (Lectura lectura in _datos.Lecturas.GetAll())
                Indexar(lectura);
            _siguienteId = Ids.Siguiente(_datos.Lecturas.GetAll());
        }

        private void Indexar(Lectura lectura)
        {
            if (!_lecturasPorZona.TryGetValue(lectura.ZonaId, out List<Lectura> lista))
            {
                lista = new List<Lectura>();
                _lecturasPorZona[lectura.ZonaId] = lista;
            }
            lista.Add(lectura);
            if (lectura.FechaHora > FechaUltimaLectura)
                FechaUltimaLectura = lectura.FechaHora;
            if (lectura.FechaHora < FechaPrimeraLectura)
                FechaPrimeraLectura = lectura.FechaHora;
        }

        private async Task GenerarEnColaAsync(DateTime desde, int horas, IProgress<int> progreso)
        {
            Configuracion configuracion = _datos.Configuracion;
            List<ZonaSimulada> zonas = _instalaciones.ListaZonas().Select(z => new ZonaSimulada(z)).ToList();

            List<Lectura> generadas = await Task.Run(() =>
            {
                GeneradorLecturas generador = new GeneradorLecturas();
                List<Lectura> lista = new List<Lectura>();
                for (int h = 0; h < horas; h++)
                {
                    DateTime fecha = desde.AddHours(h);
                    foreach (ZonaSimulada zona in zonas)
                        lista.Add(generador.Generar(zona, fecha, configuracion));

                    progreso?.Report((h + 1) * 100 / horas);
                }
                return lista;
            });

            foreach (Lectura lectura in generadas)
                Cola.Encolar(lectura);
        }

        public int ProcesarCola()
        {
            Configuracion configuracion = _datos.Configuracion;
            int procesadas = 0;
            while (Cola.IntentarDesencolar(out Lectura lectura))
            {
                lectura.Id = _siguienteId++;
                _datos.Lecturas.Add(lectura);
                Indexar(lectura);
                _alertas.Evaluar(lectura, _instalaciones.BuscarZona(lectura.ZonaId), configuracion);
                procesadas++;
            }
            return procesadas;
        }

        public async Task GenerarHistoricoAsync(IProgress<int> progreso)
        {
            Ocupado = true;
            try
            {
                DateTime ahora = DateTime.Now;
                DateTime fin = new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, 0, 0);
                DateTime inicio = fin.AddDays(-DiasHistoricoInicial);

                await GenerarEnColaAsync(inicio, DiasHistoricoInicial * 24, progreso);
                ProcesarCola();
                _alertas.MarcarAtendidasAntesDe(fin.AddDays(-2));
                await GuardarAsync();
            }
            finally
            {
                Ocupado = false;
            }
        }

        public async Task<int> SimularAsync(int horas, IProgress<int> progreso)
        {
            ControladorSesion.Exigir(ControladorSesion.UsuarioActual?.PuedeSimular() == true, "simular lecturas");
            Ocupado = true;
            try
            {
                DateTime desde = TieneDatos
                    ? FechaUltimaLectura.AddHours(1)
                    : new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, 0, 0);

                await GenerarEnColaAsync(desde, horas, progreso);
                int procesadas = ProcesarCola();
                await GuardarAsync();
                return procesadas;
            }
            finally
            {
                Ocupado = false;
            }
        }

        public Task GuardarAsync()
        {
            return Task.Run(() =>
            {
                _datos.Lecturas.Commit();
                _datos.Alertas.Commit();
            });
        }

        public double ConsumoZona(int zonaId, DateTime desde, DateTime hasta)
        {
            if (!_lecturasPorZona.TryGetValue(zonaId, out List<Lectura> lista)) return 0;

            double suma = 0;
            foreach (Lectura lectura in lista)
            {
                if (lectura.FechaHora >= desde && lectura.FechaHora < hasta)
                    suma += lectura.ConsumoKWh;
            }
            return suma;
        }

        public double ConsumoTotal(DateTime desde, DateTime hasta)
        {
            double suma = 0;
            foreach (Zona zona in _instalaciones.ListaZonas())
                suma += ConsumoZona(zona.Id, desde, hasta);
            return suma;
        }

        public List<Lectura> CopiarLecturas()
        {
            return _datos.Lecturas.GetAll().ToList();
        }
    }
}
