using EcoFacility.Controllers;

namespace EcoFacility.Presentacion
{
    public partial class FrDashboard : Form
    {
        private readonly ControladorDashboard _controlador;

        public FrDashboard(ControladorDashboard controlador)
        {
            InitializeComponent();
            _controlador = controlador;
        }

        private void FrDashboard_Load(object sender, EventArgs e)
        {
            Actualizar();
        }

        private void Actualizar()
        {
            ResumenDashboard r = _controlador.ObtenerResumen();

            lblFecha.Text = r.ConsumoPorDia.Count == 0
                ? "Sin lecturas registradas"
                : $"Día mostrado: {r.Dia:dddd dd 'de' MMMM} · última lectura {r.UltimaLectura:HH:00} · " +
                  "los valores cambian al simular lecturas (pestaña Alertas)";

            Mostrar(lblConsumoValor, lblConsumoDetalle, Tema.Kwh(r.ConsumoDiaKWh),
                $"Energía que gastaron todas las zonas el {r.Dia:dd/MM/yyyy} (desde las 0:00 hasta la última lectura).",
                Tema.Primario);

            Mostrar(lblCostoValor, lblCostoDetalle, Tema.Pesos(r.CostoDia),
                $"{Tema.Kwh(r.ConsumoDiaKWh)} × {Tema.Pesos(r.Tarifa)} por kWh (tarifa de Configuración).",
                Tema.Primario);

            string detalleMeta = $"Meta: reducir {r.MetaPorcentaje:N1} % → máximo {Tema.Kwh(r.ObjetivoKWh)} esta semana.\r\n" +
                                 $"Esta semana: {Tema.Kwh(r.SemanaActualKWh)} · anterior: {Tema.Kwh(r.SemanaAnteriorKWh)}";
            Mostrar(lblMetaValor, lblMetaDetalle,
                r.CumpleMeta ? $"Cumple ({r.ReduccionPorcentaje:N1} %)" : $"No cumple ({r.ReduccionPorcentaje:N1} %)",
                detalleMeta,
                r.CumpleMeta ? Tema.Exito : Tema.Critica);

            Mostrar(lblMesValor, lblMesDetalle, Tema.Pesos(r.Costo30Dias),
                $"{Tema.Kwh(r.Consumo30DiasKWh)} consumidos en los últimos 30 días con datos.",
                Tema.Primario);

            Mostrar(lblZonaValor, lblZonaDetalle, Tema.Kwh(r.ZonaMayorKWh),
                $"{r.ZonaMayorConsumo} es la zona que más energía gastó el {r.Dia:dd/MM}.",
                Tema.Alta);

            Mostrar(lblM2Valor, lblM2Detalle, $"{r.KWhPorM2:N3} kWh/m²",
                $"Consumo del día dividido entre el área total ({r.AreaTotalM2:N0} m²). Sirve para comparar edificios de distinto tamaño.",
                Tema.Primario);

            graficoDias.EstablecerDatos(r.ConsumoPorDia);
        }

        private static void Mostrar(Label valor, Label detalle, string textoValor, string textoDetalle, Color color)
        {
            valor.Text = textoValor;
            valor.ForeColor = color;
            detalle.Text = textoDetalle;
        }
    }
}
