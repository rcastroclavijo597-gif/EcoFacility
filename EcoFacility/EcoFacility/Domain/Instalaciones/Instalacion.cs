using EcoFacility.Contracts;
using EcoFacility.Tools;

namespace EcoFacility.Domain.Instalaciones
{
    public class Instalacion : IEntity<int>, IFactory<Instalacion>, ISerialize<Instalacion>
    {
        private string _nombre = "Universidad";
        private string _sede = "Sede";
        private string _ciudad = "Ciudad";

        public int Id { get; set; }
        public string Nombre { get => _nombre; set => _nombre = Validacion.Texto(value, "Nombre", 120); }
        public string Sede { get => _sede; set => _sede = Validacion.Texto(value, "Sede", 80); }
        public string Ciudad { get => _ciudad; set => _ciudad = Validacion.Texto(value, "Ciudad", 80); }

        public List<Bloque> Bloques { get; } = new List<Bloque>();

        private Instalacion() { }

        public static Instalacion Create() => new Instalacion { Id = 1 };

        public static Instalacion Create(string textCsv) => Deserialize(textCsv);

        public static Instalacion Crear(string nombre, string sede, string ciudad)
        {
            return new Instalacion { Id = 1, Nombre = nombre, Sede = sede, Ciudad = ciudad };
        }

        public static Instalacion Deserialize(string textCsv)
        {
            string[] campos = Csv.Partir(textCsv, 4);
            return new Instalacion
            {
                Id = Csv.LeerInt(campos[0]),
                Nombre = campos[1],
                Sede = campos[2],
                Ciudad = campos[3]
            };
        }

        public static string Serialize(Instalacion obj)
        {
            return $"{obj.Id};{Csv.Texto(obj.Nombre)};{Csv.Texto(obj.Sede)};{Csv.Texto(obj.Ciudad)}";
        }

        public override string ToString() => $"{Nombre} - {Sede}";
    }
}
