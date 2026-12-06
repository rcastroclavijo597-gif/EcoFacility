using EcoFacility.Domain.Instalaciones;
using EcoFacility.Domain.Sistema;
using EcoFacility.Infrastructure;

namespace EcoFacility.Controllers
{
    public class ControladorDashboard
    {
        private readonly ContextoDatos _datos = ContextoDatos.GetInstance();
        private readonly ControladorConsumo _consumo;
        private readonly ControladorInstalaciones _instalaciones;

        public ControladorDashboard(ControladorConsumo consumo, ControladorInstalaciones instalaciones)
        {
            _consumo = consumo;
            _instalaciones = instalaciones;
        }

        public ResumenDashboard ObtenerResumen()
        {
            Configuracion configuracion = _datos.Configuracion;
            ResumenDashboard resumen = new ResumenDashboard();
            if (!_consumo.TieneDatos) return resumen;

            DateTime dia = _consumo.FechaUltimaLectura.Date;
            DateTime manana = dia.AddDays(1);

            resumen.Dia = dia;
            resumen.UltimaLectura = _consumo.FechaUltimaLectura;
            resumen.Tarifa = configuracion.TarifaKWh;
            resumen.ConsumoDiaKWh = _consumo.ConsumoTotal(dia, manana);
            resumen.CostoDia = resumen.ConsumoDiaKWh * configuracion.TarifaKWh;
            resumen.Consumo30DiasKWh = _consumo.ConsumoTotal(manana.AddDays(-30), manana);
            resumen.Costo30Dias = resumen.Consumo30DiasKWh * configuracion.TarifaKWh;

            foreach (Zona zona in _instalaciones.ListaZonas())
            {
                double consumoZona = _consumo.ConsumoZona(zona.Id, dia, manana);
                if (consumoZona > resumen.ZonaMayorKWh)
                {
                    resumen.ZonaMayorKWh = consumoZona;
                    resumen.ZonaMayorConsumo = zona.ToString();
                }
                resumen.AreaTotalM2 += zona.Area;
            }
            if (resumen.AreaTotalM2 > 0)
                resumen.KWhPorM2 = resumen.ConsumoDiaKWh / resumen.AreaTotalM2;

            resumen.SemanaActualKWh = _consumo.ConsumoTotal(manana.AddDays(-7), manana);
            resumen.SemanaAnteriorKWh = _consumo.ConsumoTotal(manana.AddDays(-14), manana.AddDays(-7));
            resumen.MetaPorcentaje = configuracion.MetaAhorroPorcentaje;
            resumen.ObjetivoKWh = resumen.SemanaAnteriorKWh * (1 - configuracion.MetaAhorroPorcentaje / 100);
            if (resumen.SemanaAnteriorKWh > 0)
                resumen.ReduccionPorcentaje = (1 - resumen.SemanaActualKWh / resumen.SemanaAnteriorKWh) * 100;
            resumen.CumpleMeta = resumen.SemanaAnteriorKWh > 0 && resumen.SemanaActualKWh <= resumen.ObjetivoKWh;

            for (int i = 13; i >= 0; i--)
            {
                DateTime d = dia.AddDays(-i);
                resumen.ConsumoPorDia.Add((d.ToString("dd/MM"), _consumo.ConsumoTotal(d, d.AddDays(1))));
            }
            return resumen;
        }
    }
}
