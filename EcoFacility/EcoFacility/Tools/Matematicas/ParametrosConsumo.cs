namespace EcoFacility.Tools.Matematicas
{
    public class ParametrosConsumo
    {
        public double BaseKW { get; }
        public double IluminacionKW { get; }
        public double ElectronicaKW { get; }
        public double ClimatizacionKW { get; }

        public ParametrosConsumo(double baseKW, double iluminacionKW, double electronicaKW, double climatizacionKW)
        {
            BaseKW = baseKW;
            IluminacionKW = iluminacionKW;
            ElectronicaKW = electronicaKW;
            ClimatizacionKW = climatizacionKW;
        }

        public double MaximoKW => BaseKW + IluminacionKW + ElectronicaKW + ClimatizacionKW;
    }
}
