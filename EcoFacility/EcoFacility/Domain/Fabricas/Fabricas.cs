using EcoFacility.Domain.Entidades;
using EcoFacility.Tools.Seguridad;

namespace EcoFacility.Domain.Fabricas;

/// <summary>
/// Patrón Factory: crea los equipos típicos de cada tipo de zona con potencias estimadas.
/// </summary>
public static class FabricaEquipos
{
    public static List<Equipo> CrearPara(TipoZona tipo)
    {
        var lista = new List<Equipo>();
        switch (tipo)
        {
            case TipoZona.Aula:
                lista.Add(new Equipo("Luminaria LED", CategoriaEquipo.Iluminacion, 18, 12));
                lista.Add(new Equipo("Aire acondicionado 12.000 BTU", CategoriaEquipo.Climatizacion, 1200, 2));
                lista.Add(new Equipo("Videobeam", CategoriaEquipo.Electronica, 300, 1));
                lista.Add(new Equipo("Computador docente", CategoriaEquipo.Electronica, 150, 1));
                break;

            case TipoZona.AulaAmplia:
                lista.Add(new Equipo("Luminaria LED", CategoriaEquipo.Iluminacion, 18, 16));
                lista.Add(new Equipo("Aire acondicionado 12.000 BTU", CategoriaEquipo.Climatizacion, 1200, 3));
                lista.Add(new Equipo("Videobeam", CategoriaEquipo.Electronica, 300, 1));
                lista.Add(new Equipo("Computador docente", CategoriaEquipo.Electronica, 150, 1));
                lista.Add(new Equipo("Sistema de sonido", CategoriaEquipo.Electronica, 100, 1));
                break;

            case TipoZona.Oficina:
                lista.Add(new Equipo("Luminaria LED", CategoriaEquipo.Iluminacion, 18, 6));
                lista.Add(new Equipo("Aire acondicionado 12.000 BTU", CategoriaEquipo.Climatizacion, 1200, 1));
                lista.Add(new Equipo("Computador de escritorio", CategoriaEquipo.Electronica, 150, 3));
                lista.Add(new Equipo("Impresora", CategoriaEquipo.Electronica, 350, 1));
                break;

            case TipoZona.Biblioteca:
                lista.Add(new Equipo("Luminaria LED", CategoriaEquipo.Iluminacion, 18, 40));
                lista.Add(new Equipo("Aire acondicionado 24.000 BTU", CategoriaEquipo.Climatizacion, 2400, 4));
                lista.Add(new Equipo("Computador de consulta", CategoriaEquipo.Electronica, 150, 15));
                lista.Add(new Equipo("Impresora", CategoriaEquipo.Electronica, 350, 1));
                break;

            case TipoZona.SalonGrados:
                lista.Add(new Equipo("Luminaria LED", CategoriaEquipo.Iluminacion, 18, 50));
                lista.Add(new Equipo("Aire acondicionado 24.000 BTU", CategoriaEquipo.Climatizacion, 2400, 6));
                lista.Add(new Equipo("Sistema de sonido", CategoriaEquipo.Electronica, 800, 1));
                lista.Add(new Equipo("Videobeam", CategoriaEquipo.Electronica, 300, 2));
                break;

            case TipoZona.Cafeteria:
                lista.Add(new Equipo("Luminaria LED", CategoriaEquipo.Iluminacion, 18, 15));
                lista.Add(new Equipo("Nevera", CategoriaEquipo.Refrigeracion, 350, 2));
                lista.Add(new Equipo("Horno microondas", CategoriaEquipo.Electronica, 1200, 1));
                lista.Add(new Equipo("Cafetera", CategoriaEquipo.Electronica, 1000, 1));
                lista.Add(new Equipo("Ventilador de techo", CategoriaEquipo.Climatizacion, 70, 4));
                break;

            case TipoZona.Gimnasio:
                lista.Add(new Equipo("Luminaria LED", CategoriaEquipo.Iluminacion, 18, 20));
                lista.Add(new Equipo("Caminadora", CategoriaEquipo.Electronica, 2000, 3));
                lista.Add(new Equipo("Aire acondicionado 24.000 BTU", CategoriaEquipo.Climatizacion, 2400, 2));
                lista.Add(new Equipo("Sistema de sonido", CategoriaEquipo.Electronica, 300, 1));
                break;
        }
        return lista;
    }

    public static Equipo CrearGenerico() => new Equipo("Nuevo equipo", CategoriaEquipo.Electronica, 100, 1);
}

/// <summary>
/// Patrón Factory: crea la estructura física de la Universidad Popular del Cesar,
/// Seccional Aguachica (2 bloques + áreas comunes).
/// </summary>
public static class FabricaInstalacion
{
    public static Instalacion CrearUniversidadPopularCesarAguachica()
    {
        int id = 1;
        var instalacion = new Instalacion
        {
            Nombre = "Universidad Popular del Cesar",
            Sede = "Seccional Aguachica",
            Ciudad = "Aguachica, Cesar"
        };

        // ---------------- Bloque 1 ----------------
        var bloque1 = new Bloque { Id = 1, Nombre = "Bloque 1", Descripcion = "Aulas, oficinas y biblioteca" };

        var b1p1 = new Piso { Numero = 1 };
        for (int i = 1; i <= 12; i++)
            b1p1.Zonas.Add(CrearZona(ref id, $"B1-1{i:00}", $"Aula 1{i:00}", TipoZona.Aula));
        for (int i = 1; i <= 5; i++)
            b1p1.Zonas.Add(CrearZona(ref id, $"B1-OF{i}", $"Oficina {i}", TipoZona.Oficina));

        var b1p2 = new Piso { Numero = 2 };
        b1p2.Zonas.Add(CrearZona(ref id, "B1-BIB", "Biblioteca", TipoZona.Biblioteca));
        for (int i = 1; i <= 2; i++)
            b1p2.Zonas.Add(CrearZona(ref id, $"B1-2{i:00}", $"Aula 2{i:00}", TipoZona.Aula));

        var b1p3 = new Piso { Numero = 3 };
        for (int i = 1; i <= 7; i++)
            b1p3.Zonas.Add(CrearZona(ref id, $"B1-3{i:00}", $"Aula 3{i:00}", TipoZona.Aula));

        bloque1.Pisos.Add(b1p1);
        bloque1.Pisos.Add(b1p2);
        bloque1.Pisos.Add(b1p3);

        // ---------------- Bloque 2 ----------------
        var bloque2 = new Bloque { Id = 2, Nombre = "Bloque 2", Descripcion = "Oficinas, salón de grados y aulas amplias" };

        var b2p1 = new Piso { Numero = 1 };
        for (int i = 1; i <= 4; i++)
            b2p1.Zonas.Add(CrearZona(ref id, $"B2-OF{i}", $"Oficina {i}", TipoZona.Oficina));
        b2p1.Zonas.Add(CrearZona(ref id, "B2-SG", "Salón de grados", TipoZona.SalonGrados));

        var b2p2 = new Piso { Numero = 2 };
        for (int i = 1; i <= 5; i++)
            b2p2.Zonas.Add(CrearZona(ref id, $"B2-2{i:00}", $"Aula amplia 2{i:00}", TipoZona.AulaAmplia));

        var b2p3 = new Piso { Numero = 3 };
        for (int i = 1; i <= 5; i++)
            b2p3.Zonas.Add(CrearZona(ref id, $"B2-3{i:00}", $"Aula amplia 3{i:00}", TipoZona.AulaAmplia));

        bloque2.Pisos.Add(b2p1);
        bloque2.Pisos.Add(b2p2);
        bloque2.Pisos.Add(b2p3);

        // ---------------- Áreas comunes ----------------
        var comunes = new Bloque { Id = 3, Nombre = "Áreas comunes", Descripcion = "Cafeterías y gimnasio" };
        var comunesP1 = new Piso { Numero = 1 };
        comunesP1.Zonas.Add(CrearZona(ref id, "AC-CAF1", "Cafetería 1", TipoZona.Cafeteria));
        comunesP1.Zonas.Add(CrearZona(ref id, "AC-CAF2", "Cafetería 2", TipoZona.Cafeteria));
        comunesP1.Zonas.Add(CrearZona(ref id, "AC-GIM", "Gimnasio", TipoZona.Gimnasio));
        comunes.Pisos.Add(comunesP1);

        instalacion.Bloques.Add(bloque1);
        instalacion.Bloques.Add(bloque2);
        instalacion.Bloques.Add(comunes);

        foreach (var bloque in instalacion.Bloques)
            foreach (var piso in bloque.Pisos)
                UbicarEnPlano(piso.Zonas);

        return instalacion;
    }

    public static Zona CrearZona(ref int id, string codigo, string nombre, TipoZona tipo)
    {
        var (largo, ancho, alto, capacidad) = DimensionesPorTipo(tipo);
        var zona = new Zona
        {
            Id = id++,
            Codigo = codigo,
            Nombre = nombre,
            Tipo = tipo,
            Largo = largo,
            Ancho = ancho,
            Alto = alto,
            Capacidad = capacidad
        };
        zona.Equipos = FabricaEquipos.CrearPara(tipo);
        return zona;
    }

    /// <summary>Dimensiones estimadas (largo, ancho, alto en metros) y capacidad por tipo de zona.</summary>
    public static (double Largo, double Ancho, double Alto, int Capacidad) DimensionesPorTipo(TipoZona tipo) => tipo switch
    {
        TipoZona.Aula => (8, 6, 3, 35),
        TipoZona.AulaAmplia => (10, 8, 3, 50),
        TipoZona.Oficina => (4, 4, 2.7, 3),
        TipoZona.Biblioteca => (20, 12, 3.5, 60),
        TipoZona.SalonGrados => (18, 12, 4, 150),
        TipoZona.Cafeteria => (12, 8, 3, 60),
        TipoZona.Gimnasio => (15, 10, 4, 25),
        _ => (6, 5, 3, 20)
    };

    /// <summary>
    /// Asigna coordenadas (X, Y) a las zonas de un piso: dos filas separadas por un pasillo de 3 m.
    /// </summary>
    public static void UbicarEnPlano(List<Zona> zonas)
    {
        if (zonas == null || zonas.Count == 0) return;

        int mitad = (zonas.Count + 1) / 2;
        double anchoFila1 = zonas.Take(mitad).Max(z => z.Ancho);
        double x = 0;

        for (int i = 0; i < zonas.Count; i++)
        {
            if (i == mitad) x = 0;
            var zona = zonas[i];
            zona.X = x;
            zona.Y = i < mitad ? 0 : anchoFila1 + 3;
            x += zona.Largo + 0.5;
        }
    }

    /// <summary>Ubica una zona nueva al final de la primera fila del piso.</summary>
    public static void UbicarNuevaZona(Piso piso, Zona zona)
    {
        var primeraFila = piso.Zonas.Where(z => z.Y == 0).ToList();
        zona.X = primeraFila.Count == 0 ? 0 : primeraFila.Max(z => z.X + z.Largo) + 0.5;
        zona.Y = 0;
    }
}

/// <summary>Patrón Factory: usuarios iniciales, uno por rol.</summary>
public static class FabricaUsuarios
{
    public static List<Usuario> CrearIniciales() => new List<Usuario>
    {
        new Usuario { NombreUsuario = "admin", NombreCompleto = "Coordinación de Planta Física", Rol = Rol.Administrador, HashContrasena = HashSeguro.Calcular("admin") },
        new Usuario { NombreUsuario = "operador", NombreCompleto = "Personal de Mantenimiento", Rol = Rol.Operador, HashContrasena = HashSeguro.Calcular("operador") },
        new Usuario { NombreUsuario = "consultor", NombreCompleto = "Rectoría / Docente", Rol = Rol.Consultor, HashContrasena = HashSeguro.Calcular("consultor") }
    };
}
