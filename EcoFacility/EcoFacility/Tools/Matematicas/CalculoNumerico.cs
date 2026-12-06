namespace EcoFacility.Tools.Matematicas;

/// <summary>
/// Métodos numéricos de Cálculo Multivariable usados por el módulo matemático.
/// </summary>
public static class CalculoNumerico
{
    /// <summary>
    /// Integral doble ∬_R f(x, y) dA sobre el rectángulo [ax, bx] × [ay, by]
    /// con la regla del punto medio (suma de Riemann con n × n subrectángulos).
    /// </summary>
    public static double IntegralDoble(Func<double, double, double> f,
        double ax, double bx, double ay, double by, int n = 100)
    {
        if (f == null) throw new ArgumentNullException(nameof(f));
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n debe ser positivo.");

        double hx = (bx - ax) / n;
        double hy = (by - ay) / n;
        double suma = 0;

        for (int i = 0; i < n; i++)
        {
            double x = ax + (i + 0.5) * hx;
            for (int j = 0; j < n; j++)
            {
                double y = ay + (j + 0.5) * hy;
                suma += f(x, y);
            }
        }
        return suma * hx * hy;
    }

    /// <summary>
    /// Integral triple ∭_E f(x, y, z) dV sobre la caja [ax, bx] × [ay, by] × [az, bz]
    /// con la regla del punto medio.
    /// </summary>
    public static double IntegralTriple(Func<double, double, double, double> f,
        double ax, double bx, double ay, double by, double az, double bz, int n = 40)
    {
        if (f == null) throw new ArgumentNullException(nameof(f));
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n debe ser positivo.");

        double hx = (bx - ax) / n;
        double hy = (by - ay) / n;
        double hz = (bz - az) / n;
        double suma = 0;

        for (int i = 0; i < n; i++)
        {
            double x = ax + (i + 0.5) * hx;
            for (int j = 0; j < n; j++)
            {
                double y = ay + (j + 0.5) * hy;
                for (int k = 0; k < n; k++)
                {
                    double z = az + (k + 0.5) * hz;
                    suma += f(x, y, z);
                }
            }
        }
        return suma * hx * hy * hz;
    }

    /// <summary>
    /// Integral doble sobre datos tabulados (matriz de valores en una malla regular)
    /// con la regla del punto medio: cada celda vale f(i, j) · Δx · Δy.
    /// </summary>
    public static double IntegralDobleDatos(double[,] valores, double dx, double dy)
    {
        if (valores == null) throw new ArgumentNullException(nameof(valores));
        double suma = 0;
        for (int i = 0; i < valores.GetLength(0); i++)
            for (int j = 0; j < valores.GetLength(1); j++)
                suma += valores[i, j];
        return suma * dx * dy;
    }

    /// <summary>
    /// Gradiente numérico ∇f(x, y) = (∂f/∂x, ∂f/∂y) con diferencias centrales:
    /// ∂f/∂x ≈ [f(x + h, y) − f(x − h, y)] / 2h
    /// </summary>
    public static (double DfDx, double DfDy) GradienteNumerico(Func<double, double, double> f,
        double x, double y, double h = 1e-4)
    {
        if (f == null) throw new ArgumentNullException(nameof(f));
        double dfdx = (f(x + h, y) - f(x - h, y)) / (2 * h);
        double dfdy = (f(x, y + h) - f(x, y - h)) / (2 * h);
        return (dfdx, dfdy);
    }

    /// <summary>Regla del trapecio para una integral simple de datos igualmente espaciados.</summary>
    public static double Trapecio(IList<double> valores, double paso)
    {
        if (valores == null || valores.Count < 2) return 0;
        double suma = (valores[0] + valores[valores.Count - 1]) / 2.0;
        for (int i = 1; i < valores.Count - 1; i++)
            suma += valores[i];
        return suma * paso;
    }
}
