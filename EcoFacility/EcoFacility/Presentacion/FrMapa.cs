using System.Text;
using EcoFacility.Controllers;
using EcoFacility.Domain.Instalaciones;

namespace EcoFacility.Presentacion
{
    public partial class FrMapa : Form
    {
        private class OpcionPiso
        {
            public Bloque Bloque { get; set; }
            public Piso Piso { get; set; }
            public override string ToString() => $"{Bloque.Nombre} · {Piso}";
        }

        private static readonly string[] Periodos = { "Última hora", "Últimas 24 horas", "Últimos 7 días" };

        private readonly ControladorInstalaciones _instalaciones;
        private readonly ControladorConsumo _consumo;
        private Dictionary<int, double> _consumos = new Dictionary<int, double>();

        public FrMapa(ControladorInstalaciones instalaciones, ControladorConsumo consumo)
        {
            InitializeComponent();
            _instalaciones = instalaciones;
            _consumo = consumo;
            planoPiso.ZonaSeleccionada += planoPiso_ZonaSeleccionada;
        }

        private void FrMapa_Load(object sender, EventArgs e)
        {
            foreach (Bloque bloque in _instalaciones.Instalacion.Bloques)
                foreach (Piso piso in bloque.Pisos)
                    cmbPiso.Items.Add(new OpcionPiso { Bloque = bloque, Piso = piso });

            cmbPeriodo.Items.AddRange(Periodos);
            cmbPeriodo.SelectedIndex = 1;
            if (cmbPiso.Items.Count > 0)
                cmbPiso.SelectedIndex = 0;
        }

        private void cmbPiso_SelectedIndexChanged(object sender, EventArgs e)
        {
            Dibujar();
        }

        private void cmbPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Dibujar();
        }

        private void Dibujar()
        {
            if (!(cmbPiso.SelectedItem is OpcionPiso opcion) || cmbPeriodo.SelectedIndex < 0) return;

            int horas = cmbPeriodo.SelectedIndex == 0 ? 1 : cmbPeriodo.SelectedIndex == 1 ? 24 : 24 * 7;
            DateTime fin = _consumo.TieneDatos ? _consumo.FechaUltimaLectura.AddHours(1) : DateTime.Now;
            DateTime desde = fin.AddHours(-horas);

            _consumos = new Dictionary<int, double>();
            foreach (Zona zona in opcion.Piso.Zonas)
                _consumos[zona.Id] = _consumo.ConsumoZona(zona.Id, desde, fin);

            planoPiso.Establecer(opcion.Piso.Zonas.ToList(), _consumos,
                                 $"{opcion} · consumo {Periodos[cmbPeriodo.SelectedIndex].ToLower()}");
            txtDetalle.Text =
                "¿CÓMO FUNCIONA EL PERIODO?\r\n\r\n" +
                $"Se suma el consumo de cada zona en {Periodos[cmbPeriodo.SelectedIndex].ToLower()}, " +
                $"contando hacia atrás desde la última lectura ({_consumo.FechaUltimaLectura:dd/MM HH:00}).\r\n\r\n" +
                "Los colores comparan las zonas del mismo piso: verde = la que menos consume, rojo = la que más.\r\n\r\n" +
                "Cada rectángulo está dibujado a escala en sus coordenadas (X, Y) con su largo y ancho.\r\n\r\n" +
                "Haga clic en una zona para ver su detalle.";
        }

        private void planoPiso_ZonaSeleccionada(object sender, Zona zona)
        {
            _consumos.TryGetValue(zona.Id, out double consumo);
            Piso piso = _instalaciones.PisoDe(zona);

            StringBuilder texto = new StringBuilder();
            texto.AppendLine(zona.ToString());
            texto.AppendLine($"Tipo: {zona.Tipo}");
            texto.AppendLine($"Medidor: {zona.CodigoMedidor}");
            texto.AppendLine();
            texto.AppendLine("Ubicación en el plano:");
            texto.AppendLine($"  X = {zona.X:N1} m   Y = {zona.Y:N1} m");
            texto.AppendLine($"  Piso {piso?.Numero}");
            texto.AppendLine($"  Largo × ancho = {zona.Largo:N1} × {zona.Ancho:N1} m");
            texto.AppendLine($"  Área = {zona.Area:N1} m²");
            texto.AppendLine($"  Alto = {zona.Alto:N1} m → Volumen = {zona.Volumen:N1} m³");
            texto.AppendLine();
            texto.AppendLine($"Potencia instalada: {zona.PotenciaInstaladaKW:N2} kW");
            texto.AppendLine($"Capacidad: {zona.Capacidad} personas");
            texto.AppendLine();
            texto.AppendLine($"Consumo ({Periodos[cmbPeriodo.SelectedIndex].ToLower()}):");
            texto.AppendLine($"  {Tema.Kwh(consumo)}");
            texto.AppendLine($"  {Tema.Pesos(consumo * _consumo.Tarifa)}");
            if (zona.Area > 0)
                texto.AppendLine($"  {consumo / zona.Area:N3} kWh/m²");
            txtDetalle.Text = texto.ToString();
        }
    }
}
