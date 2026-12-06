using System.Globalization;
using EcoFacility.Domain.Excepciones;
using EcoFacility.Infrastructure;
using EcoFacility.Presentacion;

namespace EcoFacility
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            CultureInfo cultura = CultureInfo.GetCultureInfo("es-CO");
            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;
            CultureInfo.CurrentCulture = cultura;
            CultureInfo.CurrentUICulture = cultura;

            ApplicationConfiguration.Initialize();

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => Mensajes.Error("Ocurrió un error inesperado:\n\n" + e.Exception.Message);

            try
            {
                ContextoDatos.GetInstance();
            }
            catch (EcoFacilityException ex)
            {
                Mensajes.Error("No fue posible cargar los datos:\n\n" + ex.Message +
                               "\n\nSi el problema continúa, borre la carpeta 'Datos' que está junto al ejecutable.");
                return;
            }

            while (true)
            {
                using (FrLogin login = new FrLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                FrPrincipal principal = new FrPrincipal();
                Application.Run(principal);
                if (!principal.CerrarSesionSolicitado)
                    return;
            }
        }
    }
}
