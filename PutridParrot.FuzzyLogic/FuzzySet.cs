namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Represents a fuzzy set which itself is a mathematical structure for defining the degrees of membership.
/// It's basically a way to associate a name (linguistic term) with a membership function
/// </summary>
public class FuzzySet
{
    /// <summary>
    /// Creates a fuzzy set
    /// </summary>
    /// <param name="name">The linguistic term, e.g. "Hot"</param>
    /// <param name="membershipFunction">The function giving the degree of membership of a crisp value</param>
    /// <exception cref="ArgumentException">Thrown when name is null or empty</exception>
    /// <exception cref="ArgumentNullException">Thrown when membershipFunction is null</exception>
    public FuzzySet(string name, IMembershipFunction membershipFunction)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Fuzzy set name cannot be null or empty.", nameof(name));

        Name = name;
        MembershipFunction = membershipFunction ?? throw new ArgumentNullException(nameof(membershipFunction));
    }

    /// <summary>The linguistic term, e.g. "Hot", unique within its variable</summary>
    public string Name { get; }

    /// <summary>The function giving the degree of membership of a crisp value</summary>
    public IMembershipFunction MembershipFunction { get; }

    /// <summary>
    /// Gets the degree of membership [0, 1] of the crisp value <paramref name="x"/>
    /// </summary>
    public double GetMembership(double x) => MembershipFunction.GetMembership(x);
}
