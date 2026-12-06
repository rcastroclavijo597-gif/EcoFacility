using EcoFacility.Contracts;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Tools;

namespace EcoFacility.Domain.Sistema
{
    public class Configuracion : IEntity<int>, IFactory<Configuracion>, ISerialize<Configuracion>
    {
        private double _tarifa = 850;
        private double _meta = 10;
        private int _apertura = 6;
        private int _cierre = 22;
        private double _factorLimite = 1.05;

        public int Id { get; set; } = 1;
        public double TarifaKWh { get => _tarifa; set => _tarifa = Validacion.Rango(value, 100, 5000, "Tarifa"); }
        public double MetaAhorroPorcentaje { get => _meta; set => _meta = Validacion.Rango(value, 1, 50, "Meta de ahorro"); }
        public int HoraApertura { get => _apertura; set => _apertura = Validacion.Rango(value, 0, 23, "Hora de apertura"); }
        public int HoraCierre { get => _cierre; set => _cierre = Validacion.Rango(value, 1, 24, "Hora de cierre"); }
        public double FactorLimite { get => _factorLimite; set => _factorLimite = Validacion.Rango(value, 0.5, 2, "Factor de límite"); }

        private Configuracion() { }

        public void Validar()
        {
            if (HoraCierre <= HoraApertura)
                throw new DatosInvalidosException("La hora de cierre debe ser mayor que la hora de apertura.");
        }

        public bool EstaAbierto(DateTime fecha)
        {
            if (fecha.DayOfWeek == DayOfWeek.Sunday) return false;
            return fecha.Hour >= HoraApertura && fecha.Hour < HoraCierre;
        }

        public static Configuracion Create() => new Configuracion();

        public static Configuracion Create(string textCsv) => Deserialize(textCsv);

        public static Configuracion Deserialize(string textCsv)
        {
            string[] c = Csv.Partir(textCsv, 6);
            return new Configuracion
            {
                Id = Csv.LeerInt(c[0]),
                TarifaKWh = Csv.LeerDouble(c[1]),
                MetaAhorroPorcentaje = Csv.LeerDouble(c[2]),
                HoraApertura = Csv.LeerInt(c[3]),
                HoraCierre = Csv.LeerInt(c[4]),
                FactorLimite = Csv.LeerDouble(c[5])
            };
        }

        public static string Serialize(Configuracion obj)
        {
            return $"{obj.Id};{Csv.Numero(obj.TarifaKWh)};{Csv.Numero(obj.MetaAhorroPorcentaje)};" +
                   $"{obj.HoraApertura};{obj.HoraCierre};{Csv.Numero(obj.FactorLimite)}";
        }
    }
}
