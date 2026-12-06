namespace EcoFacility.Controllers
{
    public class ResumenDashboard
    {
        public DateTime Dia { get; set; }
        public DateTime UltimaLectura { get; set; }
        public double Tarifa { get; set; }
        public double ConsumoDiaKWh { get; set; }
        public double CostoDia { get; set; }
        public double Costo30Dias { get; set; }
        public double Consumo30DiasKWh { get; set; }

        public string ZonaMayorConsumo { get; set; } = "—";
        public double ZonaMayorKWh { get; set; }
        public double AreaTotalM2 { get; set; }
        public double KWhPorM2 { get; set; }

        public double SemanaActualKWh { get; set; }
        public double SemanaAnteriorKWh { get; set; }
        public double MetaPorcentaje { get; set; }
        public double ObjetivoKWh { get; set; }
        public double ReduccionPorcentaje { get; set; }
        public bool CumpleMeta { get; set; }

        public List<(string Etiqueta, double Valor)> ConsumoPorDia { get; set; } = new List<(string Etiqueta, double Valor)>();
    }
}
