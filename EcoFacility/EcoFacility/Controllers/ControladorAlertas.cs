using EcoFacility.Domain.Consumo;
using EcoFacility.Domain.Instalaciones;
using EcoFacility.Domain.Sistema;
using EcoFacility.Infrastructure;
using EcoFacility.Tools.Estructuras;
using EcoFacility.Tools.Matematicas;
using EcoFacility.Tools;

namespace EcoFacility.Controllers
{
    public class ControladorAlertas
    {
        private readonly ContextoDatos _datos = ContextoDatos.GetInstance();
        private readonly MonticuloMaximo<Alerta> _pendientes = new MonticuloMaximo<Alerta>(new ComparadorAlertas());
        private int _siguienteId;

        public ControladorAlertas()
        {
            ReconstruirPendientes();
            _siguienteId = Ids.Siguiente(_datos.Alertas.GetAll());
        }

        public int CantidadPendientes => _pendientes.Cantidad;

        public static bool PuedeAtender => ControladorSesion.UsuarioActual?.PuedeAtenderAlertas() == true;

        private void ReconstruirPendientes()
        {
            _pendientes.Limpiar();
            foreach (Alerta alerta in _datos.Alertas.GetAll())
            {
                if (!alerta.Atendida)
                    _pendientes.Insertar(alerta);
            }
        }

        public Alerta Evaluar(Lectura lectura, Zona zona, Configuracion configuracion)
        {
            if (lectura == null || zona == null) return null;

            ParametrosConsumo p = ModeloConsumo.ObtenerParametros(zona);
            double consumo = lectura.ConsumoKWh;
            NivelAlerta? nivel = null;
            double limite;
            string mensaje;

            if (configuracion.EstaAbierto(lectura.FechaHora))
            {
                limite = p.MaximoKW * configuracion.FactorLimite;
                if (consumo > limite * 1.2) nivel = NivelAlerta.Critica;
                else if (consumo > limite) nivel = NivelAlerta.Alta;
                mensaje = $"Sobreconsumo: {consumo:N2} kWh supera el límite de {limite:N2} kWh.";
            }
            else
            {
                limite = p.BaseKW + 0.1 * (p.IluminacionKW + p.ClimatizacionKW);
                if (consumo > limite) nivel = NivelAlerta.Media;
                mensaje = $"Fuera de horario: {consumo:N2} kWh (lo normal es máximo {limite:N2} kWh). ¿Equipos encendidos?";
            }

            if (nivel == null) return null;

            Alerta alerta = Alerta.Crear(_siguienteId++, zona, lectura.FechaHora, nivel.Value, mensaje,
                                         consumo, Math.Round(limite, 3));
            _datos.Alertas.Add(alerta);
            _pendientes.Insertar(alerta);
            return alerta;
        }

        public void MarcarAtendidasAntesDe(DateTime fecha)
        {
            foreach (Alerta alerta in _datos.Alertas.GetAll())
            {
                if (!alerta.Atendida && alerta.FechaHora < fecha)
                    alerta.Atender("sistema");
            }
            ReconstruirPendientes();
        }

        public List<Alerta> Pendientes()
        {
            return _datos.Alertas.GetAll()
                         .Where(a => !a.Atendida)
                         .OrderByDescending(a => a, new ComparadorAlertas())
                         .ToList();
        }

        public List<Alerta> Atendidas(int maximo)
        {
            return _datos.Alertas.GetAll()
                         .Where(a => a.Atendida)
                         .OrderByDescending(a => a.FechaHora)
                         .Take(maximo)
                         .ToList();
        }

        public void Atender(Alerta alerta)
        {
            ControladorSesion.Exigir(PuedeAtender, "atender alertas");
            alerta.Atender(ControladorSesion.UsuarioActual.NombreUsuario);
            ReconstruirPendientes();
            _datos.Alertas.Commit();
        }

        public Alerta AtenderMasUrgente()
        {
            ControladorSesion.Exigir(PuedeAtender, "atender alertas");
            if (_pendientes.EstaVacio) return null;

            Alerta alerta = _pendientes.ExtraerMaximo();
            alerta.Atender(ControladorSesion.UsuarioActual.NombreUsuario);
            _datos.Alertas.Commit();
            return alerta;
        }
    }
}
