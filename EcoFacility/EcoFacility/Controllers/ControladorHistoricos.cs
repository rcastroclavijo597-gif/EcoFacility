using System.Diagnostics;
using EcoFacility.Domain.Consumo;
using EcoFacility.Domain.Instalaciones;
using EcoFacility.Tools.Algoritmos;

namespace EcoFacility.Controllers
{
    public class ControladorHistoricos
    {
        public const string OrdenFecha = "Fecha (más antigua primero)";
        public const string OrdenConsumoMayor = "Consumo (mayor a menor)";
        public const string OrdenConsumoMenor = "Consumo (menor a mayor)";
        public static readonly string[] Ordenes = { OrdenFecha, OrdenConsumoMayor, OrdenConsumoMenor };

        private readonly ControladorConsumo _consumo;
        private readonly ControladorInstalaciones _instalaciones;

        public ControladorHistoricos(ControladorConsumo consumo, ControladorInstalaciones instalaciones)
        {
            _consumo = consumo;
            _instalaciones = instalaciones;
        }

        public DateTime PrimerDia => _consumo.TieneDatos ? _consumo.FechaPrimeraLectura.Date : DateTime.Today;
        public DateTime UltimoDia => _consumo.TieneDatos ? _consumo.FechaUltimaLectura.Date : DateTime.Today;

        public Task<List<FilaHistorico>> ConsultarUltimosDiasAsync(int? zonaId, int dias)
        {
            DateTime desde = UltimoDia.AddDays(1 - dias);
            return ConsultarAsync(zonaId, fecha => fecha >= desde);
        }

        public Task<List<FilaHistorico>> ConsultarDiaAsync(int? zonaId, DateTime dia, int? hora)
        {
            return ConsultarAsync(zonaId, fecha => fecha.Date == dia.Date && (hora == null || fecha.Hour == hora.Value));
        }

        private async Task<List<FilaHistorico>> ConsultarAsync(int? zonaId, Func<DateTime, bool> cumpleFecha)
        {
            if (!_consumo.TieneDatos) return new List<FilaHistorico>();

            List<Lectura> lecturas = _consumo.CopiarLecturas();
            Dictionary<int, string> nombres = _instalaciones.ListaZonas().ToDictionary(z => z.Id, z => z.Codigo);

            return await Task.Run(() =>
            {
                List<Lectura> filtradas = Busqueda.Lineal(lecturas, l =>
                    nombres.ContainsKey(l.ZonaId) &&
                    (zonaId == null || l.ZonaId == zonaId.Value) &&
                    cumpleFecha(l.FechaHora));

                List<FilaHistorico> filas = new List<FilaHistorico>(filtradas.Count);
                foreach (Lectura l in filtradas)
                {
                    filas.Add(new FilaHistorico
                    {
                        Id = l.Id,
                        FechaHora = l.FechaHora,
                        Zona = nombres[l.ZonaId],
                        ConsumoKWh = l.ConsumoKWh,
                        OcupacionPorcentaje = Math.Round(l.Ocupacion * 100, 0),
                        TemperaturaC = l.TemperaturaC
                    });
                }
                return filas;
            });
        }

        public long Ordenar(List<FilaHistorico> filas, string criterio)
        {
            Stopwatch reloj = Stopwatch.StartNew();
            Ordenamiento.QuickSort(filas, ObtenerComparacion(criterio));
            reloj.Stop();
            return reloj.ElapsedMilliseconds;
        }

        private static Comparison<FilaHistorico> ObtenerComparacion(string criterio)
        {
            switch (criterio)
            {
                case OrdenConsumoMayor:
                    return (a, b) => a.ConsumoKWh != b.ConsumoKWh ? b.ConsumoKWh.CompareTo(a.ConsumoKWh) : a.Id.CompareTo(b.Id);
                case OrdenConsumoMenor:
                    return (a, b) => a.ConsumoKWh != b.ConsumoKWh ? a.ConsumoKWh.CompareTo(b.ConsumoKWh) : a.Id.CompareTo(b.Id);
                default:
                    return (a, b) => a.FechaHora != b.FechaHora ? a.FechaHora.CompareTo(b.FechaHora) : a.Id.CompareTo(b.Id);
            }
        }
    }
}
