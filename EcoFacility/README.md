# EcoFacility · Consumo energético en bloques académicos
Proyecto Integrador · Ingeniería de Sistemas · Universidad Popular del Cesar, Seccional Aguachica
Propuesta 3 (ECOFACILITY) · Equipo 1 · **Entrega de avance (≈ 60 %)**

## Cómo ejecutarlo
1. Abrir `EcoFacility.slnx` en Visual Studio 2026 (.NET 10) y presionar F5.
2. La primera vez se crea la carpeta `Datos` junto al ejecutable (`bin\Debug\net10.0-windows\Datos`)
   con archivos `.txt` y se simulan 14 días de lecturas.
3. Para empezar de cero: cerrar el programa y borrar esa carpeta `Datos`.

Los usuarios de prueba ya no aparecen en la pantalla de inicio; son estos:

| Usuario   | Contraseña | Clase (rol)    | Puede hacer                                   |
|-----------|------------|----------------|-----------------------------------------------|
| admin     | admin      | Administrador  | Todo: instalaciones, simulación, alertas, configuración |
| operador  | operador   | Operador       | Simular lecturas y atender alertas            |
| consultor | consultor  | Consultor      | Solo consultar                                |

## Arquitectura: capas (como en clase) organizadas en MVC

```
Presentacion (VISTA)  →  Controllers (CONTROLADOR)  →  Domain (MODELO)
                                     ↓
                     Infrastructure (Repository, Singleton)
                                     ↓
                     Persistence (DataStore: archivos .txt)
```

| Carpeta          | Papel en MVC | Qué contiene |
|------------------|--------------|--------------|
| `Contracts`      | —            | Interfaces del curso: `IEntity`, `IRepository`, `IUnidOfWork`, `IFactory`, `ISerialize`, `IDataStore` |
| `Domain`         | **Modelo**   | Clases del negocio, separadas en subcarpetas (ver abajo) |
| `Persistence`    | Modelo (datos) | `DataStore<T>`: lee y escribe un `.txt`, una línea por objeto |
| `Infrastructure` | Modelo (datos) | `Repository<T,E>` genérico y `ContextoDatos` (Singleton con todos los repositorios) |
| `Controllers`    | **Controlador** | Un controlador por módulo. Validan permisos y reglas; la vista solo los llama |
| `Presentacion`   | **Vista**    | Formularios hechos con el diseñador (`.cs` + `.Designer.cs`) y controles gráficos propios |
| `Tools`          | Apoyo        | Estructuras de datos, algoritmos, modelo matemático, simulador, validaciones |

### Subcarpetas de `Domain` (el Modelo)

| Subcarpeta       | Clases |
|------------------|--------|
| `Instalaciones`  | `Instalacion`, `Bloque`, `Piso`, `Zona`, `Equipo`, enumeraciones `TipoZona` y `CategoriaEquipo` |
| `Usuarios`       | `Usuario` (abstracta), `Administrador`, `Operador`, `Consultor` |
| `Consumo`        | `Lectura`, `Alerta`, `NivelAlerta`, `ComparadorAlertas` |
| `Sistema`        | `Configuracion` (tarifa, meta, horario) |
| `Fabricas`       | Patrón Factory: datos iniciales de la universidad, equipos y usuarios |
| `Excepciones`    | `EcoFacilityException` y sus hijas |

### Interfaz
`FrPrincipal` tiene los módulos en **pestañas arriba** (Dashboard, Instalaciones, Mapa, Alertas, Históricos,
Módulo matemático y Configuración). Cada pestaña abre su propio formulario (`Fr...cs` + `.Designer.cs` + `.resx`),
que se puede abrir en el diseñador de Visual Studio con doble clic.

Regla para explicar MVC: **la vista nunca toca archivos ni repositorios**; recibe los datos del controlador
y le avisa lo que hizo el usuario. El controlador decide y el modelo guarda.

### Programación orientada a objetos (dónde mostrarla)
- **Clase vs. objeto:** `Bloque` es la clase; "Bloque 1" es un objeto creado en `FabricaInstalacion`.
- **Composición:** `Instalacion` tiene `Bloques`, cada `Bloque` tiene `Pisos`, cada `Piso` tiene `Zonas`, cada `Zona` tiene `Equipos`.
- **Herencia y abstracción:** `Usuario` es abstracta; `Administrador`, `Operador` y `Consultor` heredan de ella.
- **Polimorfismo:** `usuario.PuedeEditarInstalaciones()` responde distinto según la clase hija.
- **Encapsulamiento:** las propiedades validan sus valores (`Validacion`) y la contraseña solo se guarda como hash.
- **Interfaces genéricas:** `Repository<T,E>` sirve para cualquier entidad gracias a `IFactory<T>` e `ISerialize<T>`.

### Patrones
Repository · Unit of Work (`Commit`) · Factory (`Create`, `FabricaEquipos`, `Usuario.CrearPorRol`) · Singleton (`ContextoDatos`) · MVC.

## Dónde está cada requisito

| Requisito | Dónde |
|-----------|-------|
| Registro de instalaciones, zonas, medidores y lecturas | `FrInstalaciones` + `ControladorInstalaciones` |
| Visualización espacial (coordenadas X, Y) | `FrMapa` + `PlanoPiso` |
| Cola de eventos y alertas priorizadas | `ColaEnlazada<T>` (implementada) y `MonticuloMaximo<T>` (implementado) en `ControladorConsumo` / `ControladorAlertas` |
| Búsqueda y ordenamiento de históricos | `FrHistoricos`: búsqueda lineal (últimos días, o un día con hora opcional) y QuickSort recursivo |
| Fórmula de consumo | `Tools/Matematicas/ModeloConsumo.cs`: consumo = base + (luces + electrónica) × ocupación + aire × ocupación × factor de calor. La usa el simulador |
| Dashboard de consumo, costo y meta de ahorro | `FrDashboard` + `ControladorDashboard`: consumo y costo del día, meta semanal, costo del mes, zona de mayor consumo y kWh/m² |
| Procesamiento asíncrono | `ControladorConsumo.SimularAsync` / `GenerarHistoricoAsync` (Task.Run + IProgress), consultas de `ControladorHistoricos` |
| Persistencia | Archivos `.txt` separados por `;` en la carpeta `Datos` |
| Manejo de errores | Excepciones propias en `Domain/Excepciones` + manejo global en `Program.cs` |
| Estructuras | Implementadas: `ArbolInstalacion` (recursivo), `ColaEnlazada`, `MonticuloMaximo`. Seleccionadas de .NET: `Dictionary` (lecturas por zona, zonas por Id) y `List` |

## Recortado
- Módulo matemático (derivadas, integral doble y mapa de calor): la fórmula de consumo se conserva porque la usa el simulador.
- Búsqueda binaria de históricos (se reemplazó por el filtro por día y hora).
- Red eléctrica (grafo + Dijkstra).
- Optimización con multiplicadores de Lagrange e integral triple (volumen de aire).
- Simulador en tiempo real con temporizador (ahora se simula por botón).
- Indicadores extra del dashboard (CO₂, kWh por estudiante, factor de carga) y exportar a CSV.
- Centroide de las zonas (el alto y el volumen sí están: `Zona.Alto`, `Zona.Volumen`).

## Supuestos
- Tarifa de referencia: $1.000/kWh (editable). Potencias de equipos estimadas. Datos de consumo simulados.
- Horario: lunes a sábado de 6:00 a 22:00 (editable).
