namespace EcoFacility.Domain;

/// <summary>Roles del sistema, alineados con el proceso administrativo.</summary>
public enum Rol
{
    /// <summary>Planeación y organización: edita instalaciones, tarifas, metas y usuarios.</summary>
    Administrador,
    /// <summary>Dirección: opera el simulador y atiende alertas.</summary>
    Operador,
    /// <summary>Control: solo consulta indicadores, históricos y reportes.</summary>
    Consultor
}

public enum TipoZona
{
    Aula,
    AulaAmplia,
    Oficina,
    Biblioteca,
    SalonGrados,
    Cafeteria,
    Gimnasio
}

public enum CategoriaEquipo
{
    Iluminacion,
    Climatizacion,
    Electronica,
    /// <summary>Equipos que permanecen encendidos todo el día (neveras).</summary>
    Refrigeracion
}

/// <summary>Nivel de prioridad de una alerta. Un número mayor significa más prioridad.</summary>
public enum NivelAlerta
{
    Media = 1,
    Alta = 2,
    Critica = 3
}

public enum TipoAlerta
{
    Sobreconsumo,
    FueraDeHorario
}

public enum ClasificacionConsumo
{
    Bajo,
    Normal,
    Alto
}

/// <summary>Tipos de nodo del árbol jerárquico de la instalación.</summary>
public enum TipoNodo
{
    Universidad,
    Bloque,
    Piso,
    Zona,
    Equipo
}
