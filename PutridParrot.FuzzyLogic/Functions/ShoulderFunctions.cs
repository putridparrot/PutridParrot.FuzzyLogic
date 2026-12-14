namespace PutridParrot.FuzzyLogic.Functions;

/// <summary>
/// Left shoulder: membership is 1 for x &lt;= a, falls linearly to 0 at b and is 0 beyond.
/// Use for the lowest set of a variable, e.g. "Cold", so that values below the
/// expected domain are still fully members.
/// </summary>
public class LeftShoulderFunction : IMembershipFunction
{
    private readonly double _a;
    private readonly double _b;

    /// <exception cref="ArgumentException">Thrown unless a &lt;= b and both are finite</exception>
    public LeftShoulderFunction(double a, double b)
    {
        Guard.Ordered((a, nameof(a)), (b, nameof(b)));
        _a = a;
        _b = b;
    }

    /// <inheritdoc />
    public double GetMembership(double x)
    {
        if (x <= _a)
            return 1;
        if (x >= _b)
            return 0;
        return (_b - x) / (_b - _a);
    }

    /// <inheritdoc />
    public (double Min, double Max)? Bounds => (_a, _b);
}

/// <summary>
/// Right shoulder: membership is 0 for x &lt;= a, rises linearly to 1 at b and is 1 beyond.
/// Use for the highest set of a variable, e.g. "Hot", so that values above the
/// expected domain are still fully members.
/// </summary>
public class RightShoulderFunction : IMembershipFunction
{
    private readonly double _a;
    private readonly double _b;

    /// <exception cref="ArgumentException">Thrown unless a &lt;= b and both are finite</exception>
    public RightShoulderFunction(double a, double b)
    {
        Guard.Ordered((a, nameof(a)), (b, nameof(b)));
        _a = a;
        _b = b;
    }

    /// <inheritdoc />
    public double GetMembership(double x)
    {
        if (x >= _b)
            return 1;
        if (x <= _a)
            return 0;
        return (x - _a) / (_b - _a);
    }

    /// <inheritdoc />
    public (double Min, double Max)? Bounds => (_a, _b);
}
