using EcoFacility.Contracts;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Tools;

namespace EcoFacility.Domain.Instalaciones
{
    public class Piso : IEntity<int>, IFactory<Piso>, ISerialize<Piso>
    {
        private int _numero = 1;
        private string _nombre = string.Empty;

        public int Id { get; set; }
        public int BloqueId { get; set; }
        public int Numero { get => _numero; set => _numero = Validacion.Rango(value, 0, 20, "Número de piso"); }

        public string Nombre
        {
            get => string.IsNullOrWhiteSpace(_nombre) ? $"Piso {Numero}" : _nombre;
            set
            {
                string texto = value?.Trim() ?? string.Empty;
                if (texto.Length > 40)
                    throw new DatosInvalidosException("El nombre del piso admite máximo 40 caracteres.");
                _nombre = texto == $"Piso {Numero}" ? string.Empty : texto;
            }
        }

        public List<Zona> Zonas { get; } = new List<Zona>();

        private Piso() { }

        public static Piso Create() => new Piso();

        public static Piso Create(string textCsv) => Deserialize(textCsv);

        public static Piso Crear(int id, int bloqueId, int numero)
        {
            return new Piso { Id = id, BloqueId = bloqueId, Numero = numero };
        }

        public static Piso Deserialize(string textCsv)
        {
            string[] campos = Csv.Partir(textCsv, 3);
            Piso piso = new Piso
            {
                Id = Csv.LeerInt(campos[0]),
                BloqueId = Csv.LeerInt(campos[1]),
                Numero = Csv.LeerInt(campos[2])
            };
            if (campos.Length > 3) piso.Nombre = campos[3];
            return piso;
        }

        public static string Serialize(Piso obj) => $"{obj.Id};{obj.BloqueId};{obj.Numero};{Csv.Texto(obj._nombre)}";

        public override string ToString() => Nombre;
    }
}
