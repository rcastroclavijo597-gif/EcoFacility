using System.ComponentModel;
using EcoFacility.Contracts;
using EcoFacility.Domain.Excepciones;

namespace EcoFacility.Domain.Entidades;

/// <summary>Lectura horaria de un medidor (simulado).</summary>
public class Lectura : IEntidad
{
    public int Id { get; set; }
    public int ZonaId { get; set; }
    public DateTime FechaHora { get; set; }
    /// <summary>Energía consumida en la hora (kWh).</summary>
    public double ConsumoKWh { get; set; }
    /// <summary>Ocupación entre 0 (vacía) y 1 (llena).</summary>
    public double Ocupacion { get; set; }
    public double TemperaturaC { get; set; }

    public override string ToString() => $"[{FechaHora:yyyy-MM-dd HH:mm}] Zona {ZonaId}: {ConsumoKWh:F3} kWh";
}

public class Alerta : IEntidad
{
    public int Id { get; set; }
    public int ZonaId { get; set; }
    public string NombreZona { get; set; } = "";
    public DateTime FechaHora { get; set; }
    public NivelAlerta Nivel { get; set; }
    public TipoAlerta Tipo { get; set; }
    public string Mensaje { get; set; } = "";
    public double ConsumoKWh { get; set; }
    public double LimiteKWh { get; set; }
    public bool Atendida { get; set; }
    public string AtendidaPor { get; set; }
    public DateTime? FechaAtencion { get; set; }

    public override string ToString() => $"[{Nivel}] {NombreZona}: {Mensaje}";
}

public class Usuario : IEntidad
{
    private string _nombreUsuario = "usuario";
    private string _nombreCompleto = "Usuario";

    public int Id { get; set; }

    public string NombreUsuario { get => _nombreUsuario; set => _nombreUsuario = Validacion.Texto(value, "Usuario", 30).ToLowerInvariant(); }

    public string NombreCompleto { get => _nombreCompleto; set => _nombreCompleto = Validacion.Texto(value, "Nombre completo", 80); }

    /// <summary>La contraseña nunca se guarda en texto plano, solo su hash SHA-256.</summary>
    public string HashContrasena { get; set; } = "";

    public Rol Rol { get; set; }

    public override string ToString() => $"{NombreUsuario} ({Rol})";
}

/// <summary>Parámetros editables del sistema (solo el Administrador).</summary>
public class Configuracion
{
    private double _tarifa = 1000;
    private double _meta = 10;
    private double _factorCo2 = 0.126;
    private int _estudiantes = 1500;
    private int _apertura = 6;
    private int _cierre = 22;
    private double _factorLimite = 1.05;
    private int _intervalo = 1500;
    private int _diasHistorico = 30;

    [Category("1. Costos y metas"), DisplayName("Tarifa ($/kWh)"),
     Description("Costo unitario (CU) de la energía. Valor de referencia para Aguachica; reemplácelo por el de la factura de la universidad.")]
    public double TarifaKWh { get => _tarifa; set => _tarifa = Validacion.Rango(value, 100, 5000, "Tarifa"); }

    [Category("1. Costos y metas"), DisplayName("Meta de ahorro (%)"),
     Description("Porcentaje de reducción semanal esperado frente a la semana anterior.")]
    public double MetaAhorroPorcentaje { get => _meta; set => _meta = Validacion.Rango(value, 1, 50, "Meta de ahorro"); }

    [Category("1. Costos y metas"), DisplayName("Factor de emisión (kg CO₂/kWh)"),
     Description("Factor de emisión de la red eléctrica. Valor de referencia; verifíquelo con el dato oficial vigente de la UPME.")]
    public double FactorEmisionKgCO2 { get => _factorCo2; set => _factorCo2 = Validacion.Rango(value, 0, 2, "Factor de emisión"); }

    [Category("1. Costos y metas"), DisplayName("Estudiantes matriculados"),
     Description("Se usa para el indicador kWh por estudiante.")]
    public int EstudiantesMatriculados { get => _estudiantes; set => _estudiantes = Validacion.Rango(value, 1, 100000, "Estudiantes"); }

    [Category("2. Horario"), DisplayName("Hora de apertura"), Description("Hora (0-23) en que abre la universidad.")]
    public int HoraApertura { get => _apertura; set => _apertura = Validacion.Rango(value, 0, 23, "Hora de apertura"); }

    [Category("2. Horario"), DisplayName("Hora de cierre"), Description("Hora (1-24) en que cierra la universidad.")]
    public int HoraCierre { get => _cierre; set => _cierre = Validacion.Rango(value, 1, 24, "Hora de cierre"); }

    [Category("2. Horario"), DisplayName("Abre los sábados")]
    public bool AbreSabados { get; set; } = true;

    [Category("3. Alertas"), DisplayName("Factor de límite"),
     Description("Límite de consumo por hora = factor × potencia máxima teórica de la zona.")]
    public double FactorLimite { get => _factorLimite; set => _factorLimite = Validacion.Rango(value, 0.5, 2, "Factor de límite"); }

    [Category("4. Simulación"), DisplayName("Intervalo de simulación (ms)"),
     Description("Cada intervalo el simulador genera las lecturas de una hora para todas las zonas.")]
    public int IntervaloSimulacionMs { get => _intervalo; set => _intervalo = Validacion.Rango(value, 200, 10000, "Intervalo"); }

    [Category("4. Simulación"), DisplayName("Días de histórico inicial")]
    public int DiasHistoricoInicial { get => _diasHistorico; set => _diasHistorico = Validacion.Rango(value, 7, 90, "Días de histórico"); }

    /// <summary>Validaciones que involucran varios campos a la vez.</summary>
    public void Validar()
    {
        if (HoraCierre <= HoraApertura)
            throw new DatosInvalidosException("La hora de cierre debe ser mayor que la hora de apertura.");
    }
}
