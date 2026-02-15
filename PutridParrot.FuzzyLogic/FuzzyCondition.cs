namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Represents a fuzzy condition that evaluates a fuzzy set membership for a given input
/// </summary>
public class FuzzyCondition(FuzzyVariable variable, string setName)
{
    public FuzzyVariable Variable { get; } = variable ?? throw new ArgumentNullException(nameof(variable));
    public string SetName { get; } = setName ?? throw new ArgumentNullException(nameof(setName));

    /// <summary>
    /// Evaluates the condition by computing the membership degree
    /// </summary>
    /// <param name="input">The crisp input value</param>
    /// <returns>The membership degree [0, 1]</returns>
    /// <exception cref="InvalidOperationException">Thrown when the set is not found</exception>
    public double Evaluate(double input)
    {
        var set = Variable.Sets.FirstOrDefault(s => s.Name == SetName);
        if (set == null)
            throw new InvalidOperationException($"Fuzzy set '{SetName}' not found in variable '{Variable.Name}'.");
        
        return set.MembershipFunction.GetMembership(input);
    }
}
