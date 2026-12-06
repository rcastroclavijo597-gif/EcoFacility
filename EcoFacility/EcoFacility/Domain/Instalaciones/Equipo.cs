using EcoFacility.Contracts;
using EcoFacility.Tools;

namespace EcoFacility.Domain.Instalaciones
{
    public class Equipo : IEntity<int>, IFactory<Equipo>, ISerialize<Equipo>
    {
        private string _nombre = "Equipo";
        private double _potenciaW = 100;
        private int _cantidad = 1;

        public int Id { get; set; }
        public int ZonaId { get; set; }
        public string Nombre { get => _nombre; set => _nombre = Validacion.Texto(value, "Nombre del equipo", 60); }
        public CategoriaEquipo Categoria { get; set; }
        public double PotenciaW { get => _potenciaW; set => _potenciaW = Validacion.Rango(value, 1, 20000, "Potencia"); }
        public int Cantidad { get => _cantidad; set => _cantidad = Validacion.Rango(value, 1, 500, "Cantidad"); }

        public double PotenciaTotalW => PotenciaW * Cantidad;

        private Equipo() { }

        public static Equipo Create() => new Equipo();

        public static Equipo Create(string textCsv) => Deserialize(textCsv);

        public static Equipo Crear(int id, int zonaId, string nombre, CategoriaEquipo categoria, double potenciaW, int cantidad)
        {
            return new Equipo
            {
                Id = id,
                ZonaId = zonaId,
                Nombre = nombre,
                Categoria = categoria,
                PotenciaW = potenciaW,
                Cantidad = cantidad
            };
        }

        public static Equipo Deserialize(string textCsv)
        {
            string[] c = Csv.Partir(textCsv, 6);
            return Crear(Csv.LeerInt(c[0]), Csv.LeerInt(c[1]), c[2], Enum.Parse<CategoriaEquipo>(c[3]),
                         Csv.LeerDouble(c[4]), Csv.LeerInt(c[5]));
        }

        public static string Serialize(Equipo obj)
        {
            return $"{obj.Id};{obj.ZonaId};{Csv.Texto(obj.Nombre)};{obj.Categoria};{Csv.Numero(obj.PotenciaW)};{obj.Cantidad}";
        }

        public override string ToString() => $"{Cantidad} x {Nombre} ({PotenciaW:N0} W)";
    }
}
