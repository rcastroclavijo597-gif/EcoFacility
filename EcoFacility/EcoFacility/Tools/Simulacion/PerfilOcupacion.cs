using EcoFacility.Domain.Instalaciones;

namespace EcoFacility.Tools.Simulacion
{
    public static class PerfilOcupacion
    {
        private static readonly double[] Aula =
            { 0, 0, 0, 0, 0, 0, .30, .85, .90, .85, .80, .75, .30, .20, .80, .85, .80, .70, .65, .70, .65, .50, 0, 0 };
        private static readonly double[] Oficina =
            { 0, 0, 0, 0, 0, 0, .10, .60, .90, .90, .90, .80, .30, .40, .90, .90, .85, .60, .20, .05, 0, 0, 0, 0 };
        private static readonly double[] Biblioteca =
            { 0, 0, 0, 0, 0, 0, .10, .30, .50, .60, .60, .50, .40, .40, .60, .70, .70, .60, .50, .40, .30, .10, 0, 0 };
        private static readonly double[] SalonGrados =
            { 0, 0, 0, 0, 0, 0, 0, .05, .10, .10, .10, .05, 0, 0, .10, .10, .10, .05, .05, 0, 0, 0, 0, 0 };
        private static readonly double[] Cafeteria =
            { 0, 0, 0, 0, 0, 0, .50, .70, .50, .40, .50, .90, 1.0, .80, .40, .40, .50, .60, .60, .50, .30, .10, 0, 0 };
        private static readonly double[] Gimnasio =
            { 0, 0, 0, 0, 0, 0, .60, .50, .30, .20, .20, .20, .30, .20, .20, .30, .50, .80, .90, .80, .60, .30, 0, 0 };

        public static double Ocupacion(TipoZona tipo, DateTime fecha, Random azar)
        {
            double[] perfil;
            switch (tipo)
            {
                case TipoZona.Oficina: perfil = Oficina; break;
                case TipoZona.Biblioteca: perfil = Biblioteca; break;
                case TipoZona.SalonGrados: perfil = SalonGrados; break;
                case TipoZona.Cafeteria: perfil = Cafeteria; break;
                case TipoZona.Gimnasio: perfil = Gimnasio; break;
                default: perfil = Aula; break;
            }

            double ocupacion = perfil[fecha.Hour];
            if (fecha.DayOfWeek == DayOfWeek.Saturday) ocupacion *= 0.5;
            if (ocupacion <= 0) return 0;

            double ruido = (azar.NextDouble() - 0.5) * 0.3;
            return Math.Clamp(ocupacion + ruido, 0, 1);
        }
    }
}
