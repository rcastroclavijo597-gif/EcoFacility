namespace EcoFacility.Domain.Consumo
{
    public class ComparadorAlertas : IComparer<Alerta>
    {
        public int Compare(Alerta a, Alerta b)
        {
            if (ReferenceEquals(a, b)) return 0;
            if (a == null) return -1;
            if (b == null) return 1;

            int comparacion = a.Nivel.CompareTo(b.Nivel);
            if (comparacion != 0) return comparacion;

            comparacion = a.FechaHora.CompareTo(b.FechaHora);
            if (comparacion != 0) return comparacion;

            return a.Id.CompareTo(b.Id);
        }
    }
}
