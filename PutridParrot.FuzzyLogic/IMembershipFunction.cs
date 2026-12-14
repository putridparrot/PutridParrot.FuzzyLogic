namespace PutridParrot.FuzzyLogic;

/// <summary>
/// A membership function maps a crisp value to a degree of membership in the range [0, 1]
/// </summary>
public interface IMembershipFunction
{
    /// <summary>
    /// Gets the degree of membership [0, 1] of the crisp value <paramref name="x"/>
    /// </summary>
    public double GetMembership(double x);

    /// <summary>
    /// The interval that contains the "interesting" part of the function, i.e. outside of it the
    /// membership is zero, effectively zero or constant. Used to infer a <see cref="FuzzyVariable"/>'s
    /// range when one is not given explicitly. Return null if the function cannot provide bounds.
    /// </summary>
    public (double Min, double Max)? Bounds => null;
}
