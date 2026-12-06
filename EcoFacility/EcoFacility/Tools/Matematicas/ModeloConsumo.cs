using EcoFacility.Domain.Instalaciones;

namespace EcoFacility.Tools.Matematicas
{
    public static class ModeloConsumo
    {
        public const double TemperaturaMinima = 22;
        public const double TemperaturaMaxima = 34;
        public const double FraccionEspera = 0.03;

        public static ParametrosConsumo ObtenerParametros(Zona zona)
        {
            double refrigeracion = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Refrigeracion);
            double iluminacion = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Iluminacion);
            double electronica = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Electronica);
            double climatizacion = zona.PotenciaPorCategoriaKW(CategoriaEquipo.Climatizacion);
            double baseKw = refrigeracion + FraccionEspera * (iluminacion + electronica + climatizacion);

            return new ParametrosConsumo(baseKw, iluminacion, electronica, climatizacion);
        }

        public static double FactorClima(double temperatura)
        {
            double g = (temperatura - TemperaturaMinima) / (TemperaturaMaxima - TemperaturaMinima);
            return Math.Clamp(g, 0, 1);
        }

        public static double Evaluar(ParametrosConsumo p, double ocupacion, double temperatura)
        {
            return p.BaseKW
                 + (p.IluminacionKW + p.ElectronicaKW) * ocupacion
                 + p.ClimatizacionKW * ocupacion * FactorClima(temperatura);
        }
    }
}
