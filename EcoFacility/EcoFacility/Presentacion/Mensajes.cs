namespace EcoFacility.Presentacion
{
    public static class Mensajes
    {
        public static void Error(string mensaje)
        {
            MessageBox.Show(mensaje, "EcoFacility - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Advertencia(string mensaje)
        {
            MessageBox.Show(mensaje, "EcoFacility", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Informacion(string mensaje)
        {
            MessageBox.Show(mensaje, "EcoFacility", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirmar(string mensaje)
        {
            return MessageBox.Show(mensaje, "EcoFacility - Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
