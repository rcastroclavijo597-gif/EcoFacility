using EcoFacility.Domain.Instalaciones;

namespace EcoFacility.Domain.Fabricas
{
    public static class FabricaEquipos
    {
        public static List<Equipo> CrearPara(TipoZona tipo, int zonaId, ref int siguienteId)
        {
            List<Equipo> lista = new List<Equipo>();
            switch (tipo)
            {
                case TipoZona.Aula:
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Luminaria LED", CategoriaEquipo.Iluminacion, 18, 12));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Aire acondicionado 12.000 BTU", CategoriaEquipo.Climatizacion, 1200, 2));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Videobeam", CategoriaEquipo.Electronica, 300, 1));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Computador docente", CategoriaEquipo.Electronica, 150, 1));
                    break;

                case TipoZona.AulaAmplia:
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Luminaria LED", CategoriaEquipo.Iluminacion, 18, 16));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Aire acondicionado 12.000 BTU", CategoriaEquipo.Climatizacion, 1200, 3));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Videobeam", CategoriaEquipo.Electronica, 300, 1));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Computador docente", CategoriaEquipo.Electronica, 150, 1));
                    break;

                case TipoZona.Oficina:
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Luminaria LED", CategoriaEquipo.Iluminacion, 18, 6));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Aire acondicionado 12.000 BTU", CategoriaEquipo.Climatizacion, 1200, 1));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Computador de escritorio", CategoriaEquipo.Electronica, 150, 3));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Impresora", CategoriaEquipo.Electronica, 350, 1));
                    break;

                case TipoZona.Biblioteca:
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Luminaria LED", CategoriaEquipo.Iluminacion, 18, 40));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Aire acondicionado 24.000 BTU", CategoriaEquipo.Climatizacion, 2400, 4));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Computador de consulta", CategoriaEquipo.Electronica, 150, 15));
                    break;

                case TipoZona.SalonGrados:
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Luminaria LED", CategoriaEquipo.Iluminacion, 18, 50));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Aire acondicionado 24.000 BTU", CategoriaEquipo.Climatizacion, 2400, 6));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Sistema de sonido", CategoriaEquipo.Electronica, 800, 1));
                    break;

                case TipoZona.Cafeteria:
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Luminaria LED", CategoriaEquipo.Iluminacion, 18, 15));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Nevera", CategoriaEquipo.Refrigeracion, 350, 2));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Horno microondas", CategoriaEquipo.Electronica, 1200, 1));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Ventilador de techo", CategoriaEquipo.Climatizacion, 70, 4));
                    break;

                case TipoZona.Gimnasio:
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Luminaria LED", CategoriaEquipo.Iluminacion, 18, 20));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Caminadora", CategoriaEquipo.Electronica, 2000, 3));
                    lista.Add(Equipo.Crear(siguienteId++, zonaId, "Aire acondicionado 24.000 BTU", CategoriaEquipo.Climatizacion, 2400, 2));
                    break;
            }
            return lista;
        }
    }
}
