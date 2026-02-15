namespace PutridParrot.FuzzyLogic.Functions;

public class GaussianFunction(double sigma, double center) : IMembershipFunction
{
    public double GetMembership(double x)
    {
        var exponent = -Math.Pow(x - center, 2) / (2 * Math.Pow(sigma, 2));
        return Math.Exp(exponent);
    }
}