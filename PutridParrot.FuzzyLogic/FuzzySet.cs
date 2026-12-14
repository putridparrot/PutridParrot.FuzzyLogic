namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Represents a fuzzy set which itself is a mathematical structure for defining the degrees of membership.
/// It's basically a way to associate a name (linguistic term) with a membership function
/// </summary>
public class FuzzySet
{
    public FuzzySet(string name, IMembershipFunction membershipFunction)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Fuzzy set name cannot be null or empty.", nameof(name));

        Name = name;
        MembershipFunction = membershipFunction ?? throw new ArgumentNullException(nameof(membershipFunction));
    }

    public string Name { get; }
    public IMembershipFunction MembershipFunction { get; }

    /// <summary>
    /// Gets the degree of membership [0, 1] of the crisp value <paramref name="x"/>
    /// </summary>
    public double GetMembership(double x) => MembershipFunction.GetMembership(x);
}
