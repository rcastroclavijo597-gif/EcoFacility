using EcoFacility.Contracts;
using EcoFacility.Domain.Instalaciones;
using EcoFacility.Tools;

namespace EcoFacility.Domain.Consumo
{
    public class Alerta : IEntity<int>, IFactory<Alerta>, ISerialize<Alerta>
    {
        public int Id { get; set; }
        public int ZonaId { get; set; }
        public string NombreZona { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
        public NivelAlerta Nivel { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public double ConsumoKWh { get; set; }
        public double LimiteKWh { get; set; }
        public bool Atendida { get; private set; }
        public string AtendidaPor { get; private set; } = string.Empty;

        private Alerta() { }

        public void Atender(string usuario)
        {
            Atendida = true;
            AtendidaPor = usuario;
        }

        public static Alerta Create() => new Alerta();

        public static Alerta Create(string textCsv) => Deserialize(textCsv);

        public static Alerta Crear(int id, Zona zona, DateTime fechaHora, NivelAlerta nivel, string mensaje,
                                   double consumoKWh, double limiteKWh)
        {
            return new Alerta
            {
                Id = id,
                ZonaId = zona.Id,
                NombreZona = zona.ToString(),
                FechaHora = fechaHora,
                Nivel = nivel,
                Mensaje = mensaje,
                ConsumoKWh = consumoKWh,
                LimiteKWh = limiteKWh
            };
        }

        public static Alerta Deserialize(string textCsv)
        {
            string[] c = Csv.Partir(textCsv, 10);
            return new Alerta
            {
                Id = Csv.LeerInt(c[0]),
                ZonaId = Csv.LeerInt(c[1]),
                NombreZona = c[2],
                FechaHora = Csv.LeerFecha(c[3]),
                Nivel = Enum.Parse<NivelAlerta>(c[4]),
                Mensaje = c[5],
                ConsumoKWh = Csv.LeerDouble(c[6]),
                LimiteKWh = Csv.LeerDouble(c[7]),
                Atendida = bool.Parse(c[8]),
                AtendidaPor = c[9]
            };
        }

        public static string Serialize(Alerta obj)
        {
            return $"{obj.Id};{obj.ZonaId};{Csv.Texto(obj.NombreZona)};{Csv.Fecha(obj.FechaHora)};{obj.Nivel};" +
                   $"{Csv.Texto(obj.Mensaje)};{Csv.Numero(obj.ConsumoKWh)};{Csv.Numero(obj.LimiteKWh)};" +
                   $"{obj.Atendida};{Csv.Texto(obj.AtendidaPor)}";
        }

        public override string ToString() => $"[{Nivel}] {NombreZona}: {Mensaje}";
    }
}
