using EcoFacility.Domain.Instalaciones;

namespace EcoFacility.Domain.Fabricas
{
    public static class FabricaInstalacion
    {
        private static int _siguientePiso;
        private static int _siguienteZona;
        private static int _siguienteEquipo;

        public static Instalacion CrearUniversidadPopularCesarAguachica()
        {
            _siguientePiso = 1;
            _siguienteZona = 1;
            _siguienteEquipo = 1;

            Instalacion universidad = Instalacion.Crear("Universidad Popular del Cesar", "Seccional Aguachica", "Aguachica, Cesar");

            Bloque bloque1 = Bloque.Crear(1, "Bloque 1", "Aulas, oficinas y biblioteca");
            Piso b1p1 = NuevoPiso(bloque1, 1);
            for (int i = 1; i <= 8; i++)
                NuevaZona(b1p1, $"B1-1{i:00}", $"Aula 1{i:00}", TipoZona.Aula);
            for (int i = 1; i <= 3; i++)
                NuevaZona(b1p1, $"B1-OF{i}", $"Oficina {i}", TipoZona.Oficina);

            Piso b1p2 = NuevoPiso(bloque1, 2);
            NuevaZona(b1p2, "B1-BIB", "Biblioteca", TipoZona.Biblioteca);
            for (int i = 1; i <= 2; i++)
                NuevaZona(b1p2, $"B1-2{i:00}", $"Aula 2{i:00}", TipoZona.Aula);

            Piso b1p3 = NuevoPiso(bloque1, 3);
            for (int i = 1; i <= 6; i++)
                NuevaZona(b1p3, $"B1-3{i:00}", $"Aula 3{i:00}", TipoZona.Aula);

            Bloque bloque2 = Bloque.Crear(2, "Bloque 2", "Oficinas, salón de grados y aulas amplias");
            Piso b2p1 = NuevoPiso(bloque2, 1);
            for (int i = 1; i <= 3; i++)
                NuevaZona(b2p1, $"B2-OF{i}", $"Oficina {i}", TipoZona.Oficina);
            NuevaZona(b2p1, "B2-SG", "Salón de grados", TipoZona.SalonGrados);

            Piso b2p2 = NuevoPiso(bloque2, 2);
            for (int i = 1; i <= 4; i++)
                NuevaZona(b2p2, $"B2-2{i:00}", $"Aula amplia 2{i:00}", TipoZona.AulaAmplia);

            Bloque comunes = Bloque.Crear(3, "Áreas comunes", "Cafeterías y gimnasio");
            Piso comunesP1 = NuevoPiso(comunes, 1);
            NuevaZona(comunesP1, "AC-CAF1", "Cafetería 1", TipoZona.Cafeteria);
            NuevaZona(comunesP1, "AC-CAF2", "Cafetería 2", TipoZona.Cafeteria);
            NuevaZona(comunesP1, "AC-GIM", "Gimnasio", TipoZona.Gimnasio);

            universidad.Bloques.Add(bloque1);
            universidad.Bloques.Add(bloque2);
            universidad.Bloques.Add(comunes);

            foreach (Bloque bloque in universidad.Bloques)
                foreach (Piso piso in bloque.Pisos)
                    UbicarEnPlano(piso.Zonas);

            return universidad;
        }

        private static Piso NuevoPiso(Bloque bloque, int numero)
        {
            Piso piso = Piso.Crear(_siguientePiso++, bloque.Id, numero);
            bloque.Pisos.Add(piso);
            return piso;
        }

        private static void NuevaZona(Piso piso, string codigo, string nombre, TipoZona tipo)
        {
            (double largo, double ancho, int capacidad) = DimensionesPorTipo(tipo);
            Zona zona = Zona.Crear(_siguienteZona++, piso.Id, codigo, nombre, tipo, largo, ancho, 0, 0, capacidad, AltoPorTipo(tipo));
            zona.Equipos.AddRange(FabricaEquipos.CrearPara(tipo, zona.Id, ref _siguienteEquipo));
            piso.Zonas.Add(zona);
        }

        public static (double Largo, double Ancho, int Capacidad) DimensionesPorTipo(TipoZona tipo)
        {
            switch (tipo)
            {
                case TipoZona.Aula: return (8, 6, 35);
                case TipoZona.AulaAmplia: return (10, 8, 50);
                case TipoZona.Oficina: return (4, 4, 3);
                case TipoZona.Biblioteca: return (20, 12, 60);
                case TipoZona.SalonGrados: return (18, 12, 150);
                case TipoZona.Cafeteria: return (12, 8, 60);
                case TipoZona.Gimnasio: return (15, 10, 25);
                default: return (6, 5, 20);
            }
        }

        public static double AltoPorTipo(TipoZona tipo)
        {
            switch (tipo)
            {
                case TipoZona.Biblioteca: return 4;
                case TipoZona.SalonGrados: return 5;
                case TipoZona.Gimnasio: return 6;
                case TipoZona.Oficina: return 2.7;
                default: return 3;
            }
        }

        public static void UbicarEnPlano(List<Zona> zonas)
        {
            if (zonas == null || zonas.Count == 0) return;

            int mitad = (zonas.Count + 1) / 2;
            double anchoFila1 = zonas.Take(mitad).Max(z => z.Ancho);
            double x = 0;

            for (int i = 0; i < zonas.Count; i++)
            {
                if (i == mitad) x = 0;
                Zona zona = zonas[i];
                zona.X = x;
                zona.Y = i < mitad ? 0 : anchoFila1 + 3;
                x += zona.Largo + 0.5;
            }
        }

        public static void UbicarNuevaZona(Piso piso, Zona zona)
        {
            List<Zona> primeraFila = piso.Zonas.Where(z => z.Y == 0 && z != zona).ToList();
            zona.X = primeraFila.Count == 0 ? 0 : Math.Min(500 - zona.Largo, primeraFila.Max(z => z.X + z.Largo) + 0.5);
            zona.Y = 0;
        }
    }
}
