namespace PutridParrot.FuzzyLogic;

public delegate double FuzzyOperator(double a, double b);

public static class FuzzyOperators
{
    public static double And_Min(double a, double b) => Math.Min(a, b);
    public static double Or_Max(double a, double b) => Math.Max(a, b);

    // Optional: more nuanced t-norms/t-conorms
    public static double And_Product(double a, double b) => a * b;
    public static double Or_Probabilistic(double a, double b) => a + b - (a * b);
}