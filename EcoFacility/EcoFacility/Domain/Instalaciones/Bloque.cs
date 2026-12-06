using EcoFacility.Contracts;
using EcoFacility.Tools;

namespace EcoFacility.Domain.Instalaciones
{
    public class Bloque : IEntity<int>, IFactory<Bloque>, ISerialize<Bloque>
    {
        private string _nombre = "Bloque";
        private string _descripcion = string.Empty;

        public int Id { get; set; }
        public string Nombre { get => _nombre; set => _nombre = Validacion.Texto(value, "Nombre del bloque", 60); }
        public string Descripcion { get => _descripcion; set => _descripcion = value?.Trim() ?? string.Empty; }

        public List<Piso> Pisos { get; } = new List<Piso>();

        private Bloque() { }

        public static Bloque Create() => new Bloque();

        public static Bloque Create(string textCsv) => Deserialize(textCsv);

        public static Bloque Crear(int id, string nombre, string descripcion)
        {
            return new Bloque { Id = id, Nombre = nombre, Descripcion = descripcion };
        }

        public static Bloque Deserialize(string textCsv)
        {
            string[] campos = Csv.Partir(textCsv, 3);
            return new Bloque
            {
                Id = Csv.LeerInt(campos[0]),
                Nombre = campos[1],
                Descripcion = campos[2]
            };
        }

        public static string Serialize(Bloque obj)
        {
            return $"{obj.Id};{Csv.Texto(obj.Nombre)};{Csv.Texto(obj.Descripcion)}";
        }

        public override string ToString() => Nombre;
    }
}
