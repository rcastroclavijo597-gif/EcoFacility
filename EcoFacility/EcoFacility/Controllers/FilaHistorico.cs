using System.ComponentModel;

namespace EcoFacility.Controllers
{
    public class FilaHistorico
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Fecha y hora")]
        public DateTime FechaHora { get; set; }

        [DisplayName("Zona")]
        public string Zona { get; set; }

        [DisplayName("Consumo (kWh)")]
        public double ConsumoKWh { get; set; }

        [DisplayName("Ocupación (%)")]
        public double OcupacionPorcentaje { get; set; }

        [DisplayName("Temperatura (°C)")]
        public double TemperaturaC { get; set; }
    }
}
