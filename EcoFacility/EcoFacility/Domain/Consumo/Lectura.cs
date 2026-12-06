using EcoFacility.Contracts;
using EcoFacility.Tools;

namespace EcoFacility.Domain.Consumo
{
    public class Lectura : IEntity<int>, IFactory<Lectura>, ISerialize<Lectura>
    {
        public int Id { get; set; }
        public int ZonaId { get; set; }
        public DateTime FechaHora { get; set; }
        public double ConsumoKWh { get; set; }
        public double Ocupacion { get; set; }
        public double TemperaturaC { get; set; }

        private Lectura() { }

        public static Lectura Create() => new Lectura();

        public static Lectura Create(string textCsv) => Deserialize(textCsv);

        public static Lectura Crear(int zonaId, DateTime fechaHora, double consumoKWh, double ocupacion, double temperaturaC)
        {
            return new Lectura
            {
                ZonaId = zonaId,
                FechaHora = fechaHora,
                ConsumoKWh = consumoKWh,
                Ocupacion = ocupacion,
                TemperaturaC = temperaturaC
            };
        }

        public static Lectura Deserialize(string textCsv)
        {
            string[] c = Csv.Partir(textCsv, 6);
            return new Lectura
            {
                Id = Csv.LeerInt(c[0]),
                ZonaId = Csv.LeerInt(c[1]),
                FechaHora = Csv.LeerFecha(c[2]),
                ConsumoKWh = Csv.LeerDouble(c[3]),
                Ocupacion = Csv.LeerDouble(c[4]),
                TemperaturaC = Csv.LeerDouble(c[5])
            };
        }

        public static string Serialize(Lectura obj)
        {
            return $"{obj.Id};{obj.ZonaId};{Csv.Fecha(obj.FechaHora)};{Csv.Numero(obj.ConsumoKWh)};" +
                   $"{Csv.Numero(obj.Ocupacion)};{Csv.Numero(obj.TemperaturaC)}";
        }

        public override string ToString() => $"[{FechaHora:yyyy-MM-dd HH:mm}] Zona {ZonaId}: {ConsumoKWh:F3} kWh";
    }
}
