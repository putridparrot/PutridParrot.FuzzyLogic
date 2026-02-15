namespace PutridParrot.FuzzyLogic.Functions;

public class TriangularFunction(double a, double b, double c) : IMembershipFunction
{
    private const double Tolerance = 0.01;

    public double GetMembership(double x)
    {
        if (x <= a || x >= c) 
            return 0;
        if (Math.Abs(x - b) < Tolerance) 
            return 1;
        if (x < b) 
            return (x - a) / (b - a);
        
        return (c - x) / (c - b);
    }
}