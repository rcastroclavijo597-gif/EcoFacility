using EcoFacility.Contracts;
using EcoFacility.Domain.Consumo;
using EcoFacility.Domain.Fabricas;
using EcoFacility.Domain.Instalaciones;
using EcoFacility.Domain.Sistema;
using EcoFacility.Domain.Usuarios;
using EcoFacility.Tools;

namespace EcoFacility.Infrastructure
{
    public class ContextoDatos : IUnidOfWork
    {
        #region Singleton
        private static ContextoDatos _instance;

        public static ContextoDatos GetInstance()
        {
            if (_instance == null)
            {
                _instance = new ContextoDatos();
            }
            return _instance;
        }
        #endregion

        public Repository<Instalacion, int> Instalaciones { get; }
        public Repository<Bloque, int> Bloques { get; }
        public Repository<Piso, int> Pisos { get; }
        public Repository<Zona, int> Zonas { get; }
        public Repository<Equipo, int> Equipos { get; }
        public Repository<Usuario, int> Usuarios { get; }
        public Repository<Lectura, int> Lecturas { get; }
        public Repository<Alerta, int> Alertas { get; }
        public Repository<Configuracion, int> Configuraciones { get; }

        public Instalacion Instalacion => Instalaciones.GetById(1);
        public Configuracion Configuracion => Configuraciones.GetById(1);

        private ContextoDatos()
        {
            Instalaciones = new Repository<Instalacion, int>(Rutas.Archivo("instalacion.txt"));
            Bloques = new Repository<Bloque, int>(Rutas.Archivo("bloques.txt"));
            Pisos = new Repository<Piso, int>(Rutas.Archivo("pisos.txt"));
            Zonas = new Repository<Zona, int>(Rutas.Archivo("zonas.txt"));
            Equipos = new Repository<Equipo, int>(Rutas.Archivo("equipos.txt"));
            Usuarios = new Repository<Usuario, int>(Rutas.Archivo("usuarios.txt"));
            Lecturas = new Repository<Lectura, int>(Rutas.Archivo("lecturas.txt"));
            Alertas = new Repository<Alerta, int>(Rutas.Archivo("alertas.txt"));
            Configuraciones = new Repository<Configuracion, int>(Rutas.Archivo("configuracion.txt"));

            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            if (Usuarios.Count == 0)
            {
                Usuarios.AddRange(FabricaUsuarios.CrearIniciales());
                Usuarios.Commit();
            }

            if (!Configuraciones.Exist(1))
            {
                Configuraciones.Add(Configuracion.Create());
                Configuraciones.Commit();
            }

            if (!Instalaciones.Exist(1))
            {
                Instalacion universidad = FabricaInstalacion.CrearUniversidadPopularCesarAguachica();
                Instalaciones.Add(universidad);
                foreach (Bloque bloque in universidad.Bloques)
                {
                    Bloques.Add(bloque);
                    foreach (Piso piso in bloque.Pisos)
                    {
                        Pisos.Add(piso);
                        foreach (Zona zona in piso.Zonas)
                        {
                            Zonas.Add(zona);
                            Equipos.AddRange(zona.Equipos);
                        }
                    }
                }
                CommitInstalacion();
            }
        }

        public void CommitInstalacion()
        {
            Instalaciones.Commit();
            Bloques.Commit();
            Pisos.Commit();
            Zonas.Commit();
            Equipos.Commit();
        }

        public void Commit()
        {
            CommitInstalacion();
            Usuarios.Commit();
            Lecturas.Commit();
            Alertas.Commit();
            Configuraciones.Commit();
        }
    }
}
