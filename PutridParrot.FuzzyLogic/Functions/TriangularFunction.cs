namespace PutridParrot.FuzzyLogic.Functions;

/// <summary>
/// Triangular membership function rising from <c>a</c> to a peak of 1 at <c>b</c> and falling to 0 at <c>c</c>.
/// <c>a == b</c> or <c>b == c</c> produce a vertical edge (the peak is still 1). Membership outside
/// [a, c] is 0 - use <see cref="LeftShoulderFunction"/> or <see cref="RightShoulderFunction"/> when
/// membership should stay at 1 beyond the edge of the domain.
/// </summary>
public class TriangularFunction : IMembershipFunction
{
    private readonly double _a;
    private readonly double _b;
    private readonly double _c;

    /// <exception cref="ArgumentException">Thrown unless a &lt;= b &lt;= c and all are finite</exception>
    public TriangularFunction(double a, double b, double c)
    {
        Guard.Ordered((a, nameof(a)), (b, nameof(b)), (c, nameof(c)));
        _a = a;
        _b = b;
        _c = c;
    }

    /// <inheritdoc />
    public double GetMembership(double x)
    {
        if (x < _a || x > _c)
            return 0;
        if (x == _b)
            return 1;
        if (x < _b)
            return (x - _a) / (_b - _a);

        return (_c - x) / (_c - _b);
    }

    /// <inheritdoc />
    public (double Min, double Max)? Bounds => (_a, _c);
}
