namespace PutridParrot.FuzzyLogic.Functions;

/// <summary>
/// Trapezoidal membership function rising from <c>a</c> to 1 at <c>b</c>, staying at 1 until <c>c</c>
/// and falling to 0 at <c>d</c>. <c>a == b</c> or <c>c == d</c> produce a vertical edge. Membership
/// outside [a, d] is 0 - use <see cref="LeftShoulderFunction"/> or <see cref="RightShoulderFunction"/>
/// when membership should stay at 1 beyond the edge of the domain.
/// </summary>
public class TrapezoidalFunction : IMembershipFunction
{
    private readonly double _a;
    private readonly double _b;
    private readonly double _c;
    private readonly double _d;

    /// <exception cref="ArgumentException">Thrown unless a &lt;= b &lt;= c &lt;= d and all are finite</exception>
    public TrapezoidalFunction(double a, double b, double c, double d)
    {
        Guard.Ordered((a, nameof(a)), (b, nameof(b)), (c, nameof(c)), (d, nameof(d)));
        _a = a;
        _b = b;
        _c = c;
        _d = d;
    }

    /// <inheritdoc />
    public double GetMembership(double x)
    {
        if (x < _a || x > _d)
            return 0;
        if (x >= _b && x <= _c)
            return 1;
        if (x < _b)
            return (x - _a) / (_b - _a);

        return (_d - x) / (_d - _c);
    }

    /// <inheritdoc />
    public (double Min, double Max)? Bounds => (_a, _d);
}
