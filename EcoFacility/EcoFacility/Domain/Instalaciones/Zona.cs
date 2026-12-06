using EcoFacility.Contracts;
using EcoFacility.Tools;

namespace EcoFacility.Domain.Instalaciones
{
    public class Zona : IEntity<int>, IFactory<Zona>, ISerialize<Zona>
    {
        private string _codigo = "ZONA";
        private string _nombre = "Zona";
        private double _largo = 8;
        private double _ancho = 6;
        private double _alto = 3;
        private double _x;
        private double _y;
        private int _capacidad = 30;

        public int Id { get; set; }
        public int PisoId { get; set; }
        public string Codigo { get => _codigo; set => _codigo = Validacion.Texto(value, "Código", 20).ToUpperInvariant(); }
        public string Nombre { get => _nombre; set => _nombre = Validacion.Texto(value, "Nombre", 60); }
        public TipoZona Tipo { get; set; }
        public double Largo { get => _largo; set => _largo = Validacion.Rango(value, 1, 100, "Largo"); }
        public double Ancho { get => _ancho; set => _ancho = Validacion.Rango(value, 1, 100, "Ancho"); }
        public double Alto { get => _alto; set => _alto = Validacion.Rango(value, 2, 15, "Alto"); }
        public double X { get => _x; set => _x = Validacion.Rango(value, 0, 500, "Coordenada X"); }
        public double Y { get => _y; set => _y = Validacion.Rango(value, 0, 500, "Coordenada Y"); }
        public int Capacidad { get => _capacidad; set => _capacidad = Validacion.Rango(value, 0, 1000, "Capacidad"); }

        public List<Equipo> Equipos { get; } = new List<Equipo>();

        public string CodigoMedidor => "MED-" + Codigo;
        public double Area => Math.Round(Largo * Ancho, 2);
        public double Volumen => Math.Round(Largo * Ancho * Alto, 2);
        public double PotenciaInstaladaKW => Math.Round(Equipos.Sum(e => e.PotenciaTotalW) / 1000.0, 3);

        public double PotenciaPorCategoriaKW(CategoriaEquipo categoria)
        {
            return Equipos.Where(e => e.Categoria == categoria).Sum(e => e.PotenciaTotalW) / 1000.0;
        }

        private Zona() { }

        public static Zona Create() => new Zona();

        public static Zona Create(string textCsv) => Deserialize(textCsv);

        public static Zona Crear(int id, int pisoId, string codigo, string nombre, TipoZona tipo,
                                 double largo, double ancho, double x, double y, int capacidad, double alto = 3)
        {
            return new Zona
            {
                Id = id,
                PisoId = pisoId,
                Codigo = codigo,
                Nombre = nombre,
                Tipo = tipo,
                Largo = largo,
                Ancho = ancho,
                X = x,
                Y = y,
                Capacidad = capacidad,
                Alto = alto
            };
        }

        public static Zona Deserialize(string textCsv)
        {
            string[] c = Csv.Partir(textCsv, 10);
            double alto = c.Length > 10 ? Csv.LeerDouble(c[10]) : 3;
            return Crear(Csv.LeerInt(c[0]), Csv.LeerInt(c[1]), c[2], c[3], Enum.Parse<TipoZona>(c[4]),
                         Csv.LeerDouble(c[5]), Csv.LeerDouble(c[6]), Csv.LeerDouble(c[7]), Csv.LeerDouble(c[8]),
                         Csv.LeerInt(c[9]), alto);
        }

        public static string Serialize(Zona obj)
        {
            return $"{obj.Id};{obj.PisoId};{Csv.Texto(obj.Codigo)};{Csv.Texto(obj.Nombre)};{obj.Tipo};" +
                   $"{Csv.Numero(obj.Largo)};{Csv.Numero(obj.Ancho)};{Csv.Numero(obj.X)};{Csv.Numero(obj.Y)};{obj.Capacidad};{Csv.Numero(obj.Alto)}";
        }

        public override string ToString() => $"{Codigo} - {Nombre}";
    }
}
