namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Represents a fuzzy set which itself is a mathematical structure for defining the degrees of membership.
/// It's basically a way to associate a name with a membership function
/// </summary>
/// <param name="name"></param>
/// <param name="membershipFunction"></param>
public class FuzzySet(string name, IMembershipFunction membershipFunction)
{
    public string Name { get; } = name;
    public IMembershipFunction MembershipFunction { get; } = membershipFunction;
}