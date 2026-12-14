namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Combines two degrees of membership [0, 1] into one, used for AND (t-norm) and OR (t-conorm)
/// </summary>
public delegate double FuzzyOperator(double a, double b);

/// <summary>
/// Common fuzzy AND (t-norm) and OR (t-conorm) operators
/// </summary>
public static class FuzzyOperators
{
    /// <summary>Zadeh AND, the minimum of a and b</summary>
    public static double And_Min(double a, double b) => Math.Min(a, b);

    /// <summary>Zadeh OR, the maximum of a and b</summary>
    public static double Or_Max(double a, double b) => Math.Max(a, b);

    /// <summary>Product AND, a * b</summary>
    public static double And_Product(double a, double b) => a * b;

    /// <summary>Probabilistic OR (algebraic sum), a + b - a * b</summary>
    public static double Or_Probabilistic(double a, double b) => a + b - (a * b);
}