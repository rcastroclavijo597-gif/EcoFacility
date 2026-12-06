using EcoFacility.Domain.Consumo;
using EcoFacility.Domain.Sistema;
using EcoFacility.Tools.Matematicas;

namespace EcoFacility.Tools.Simulacion
{
    public class GeneradorLecturas
    {
        private readonly Random _azar = new Random();

        public double Temperatura(DateTime fecha)
        {
            return 28 + 5 * Math.Sin(Math.PI * (fecha.Hour - 8) / 12.0) + (_azar.NextDouble() - 0.5) * 2;
        }

        public Lectura Generar(ZonaSimulada zona, DateTime fechaHora, Configuracion configuracion)
        {
            ParametrosConsumo p = zona.Parametros;
            double temperatura = Temperatura(fechaHora);
            bool abierto = configuracion.EstaAbierto(fechaHora);
            double ocupacion = abierto ? PerfilOcupacion.Ocupacion(zona.Tipo, fechaHora, _azar) : 0;
            double consumo = ModeloConsumo.Evaluar(p, ocupacion, temperatura);

            double evento = _azar.NextDouble();
            if (!abierto && evento < 0.01)
            {
                consumo += (p.IluminacionKW + p.ClimatizacionKW) * (0.2 + _azar.NextDouble() * 0.6);
            }
            else if (abierto && evento < 0.008)
            {
                consumo *= 1.3 + _azar.NextDouble() * 0.5;
            }

            consumo *= 1 + (_azar.NextDouble() - 0.5) * 0.06;

            return Lectura.Crear(zona.ZonaId, fechaHora, Math.Round(consumo, 3),
                                 Math.Round(ocupacion, 2), Math.Round(temperatura, 1));
        }
    }
}
