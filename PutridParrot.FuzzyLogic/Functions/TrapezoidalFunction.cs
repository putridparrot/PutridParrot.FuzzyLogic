namespace PutridParrot.FuzzyLogic.Functions;

public class TrapezoidalFunction(double a, double b, double c, double d)
    : IMembershipFunction
{
    public double GetMembership(double x)
    {
        if (x <= a || x >= d) 
            return 0;
        if (x >= b && x <= c) 
            return 1;
        if (x > a && x < b) 
            return (x - a) / (b - a);
        
        return (d - x) / (d - c);
    }
}