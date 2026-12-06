using EcoFacility.Domain.Instalaciones;
using EcoFacility.Tools.Matematicas;

namespace EcoFacility.Tools.Simulacion
{
    public class ZonaSimulada
    {
        public int ZonaId { get; }
        public TipoZona Tipo { get; }
        public ParametrosConsumo Parametros { get; }

        public ZonaSimulada(Zona zona)
        {
            ZonaId = zona.Id;
            Tipo = zona.Tipo;
            Parametros = ModeloConsumo.ObtenerParametros(zona);
        }
    }
}
