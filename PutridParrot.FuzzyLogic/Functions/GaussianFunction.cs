namespace PutridParrot.FuzzyLogic.Functions;

/// <summary>
/// Gaussian (bell shaped) membership function with a peak of 1 at <c>center</c>.
/// Note the parameter order is (sigma, center), consider using named arguments.
/// </summary>
public class GaussianFunction : IMembershipFunction
{
    private readonly double _sigma;
    private readonly double _center;

    /// <param name="sigma">The standard deviation (width) of the curve, must be &gt; 0</param>
    /// <param name="center">The x value of the peak</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when sigma &lt;= 0 or a value is not finite</exception>
    public GaussianFunction(double sigma, double center)
    {
        Guard.Finite(sigma, nameof(sigma));
        Guard.Finite(center, nameof(center));
        if (sigma <= 0)
            throw new ArgumentOutOfRangeException(nameof(sigma), sigma, "Sigma must be greater than zero.");

        _sigma = sigma;
        _center = center;
    }

    /// <inheritdoc />
    public double GetMembership(double x)
    {
        var d = x - _center;
        return Math.Exp(-(d * d) / (2 * _sigma * _sigma));
    }

    /// <summary>
    /// center ± 4 sigma, beyond which membership is below 0.0004
    /// </summary>
    public (double Min, double Max)? Bounds => (_center - 4 * _sigma, _center + 4 * _sigma);
}
