namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Represents a simple fuzzy rule mapping an input set to an output set
/// </summary>
public class FuzzyRule(string inputSet, string outputSet)
{
    public string InputSetName { get; } = inputSet ?? throw new ArgumentNullException(nameof(inputSet));
    public string OutputSetName { get; } = outputSet ?? throw new ArgumentNullException(nameof(outputSet));

    /// <summary>
    /// Applies the rule to get the firing strength (degree of truth)
    /// </summary>
    /// <param name="inputValue">The crisp input value</param>
    /// <param name="inputVar">The input fuzzy variable</param>
    /// <returns>The membership degree (firing strength)</returns>
    /// <exception cref="ArgumentNullException">Thrown when inputVar is null</exception>
    /// <exception cref="InvalidOperationException">Thrown when input set is not found</exception>
    public double Apply(double inputValue, FuzzyVariable inputVar)
    {
        if (inputVar == null)
            throw new ArgumentNullException(nameof(inputVar));

        var inputSet = inputVar.Sets.FirstOrDefault(s => s.Name == InputSetName);
        if (inputSet == null)
            throw new InvalidOperationException($"Input set '{InputSetName}' not found in variable '{inputVar.Name}'.");

        return inputSet.MembershipFunction.GetMembership(inputValue);
    }
}


/// <summary>
/// Represents a complex fuzzy rule with multiple conditions (multi-input)
/// </summary>
public class FuzzyRule1(List<(FuzzyCondition, double)> conditions, string outputSetName, FuzzyOperator op)
{
    public List<(FuzzyCondition Condition, double InputValue)> Conditions { get; } = 
        conditions ?? throw new ArgumentNullException(nameof(conditions));
    public string OutputSetName { get; } = 
        outputSetName ?? throw new ArgumentNullException(nameof(outputSetName));
    public FuzzyOperator Operator { get; } = op ?? throw new ArgumentNullException(nameof(op));

    /// <summary>
    /// Evaluates the rule by computing all conditions and aggregating them
    /// </summary>
    /// <returns>The aggregated firing strength</returns>
    /// <exception cref="InvalidOperationException">Thrown when there are no conditions</exception>
    public double Evaluate()
    {
        if (Conditions.Count == 0)
            throw new InvalidOperationException("Cannot evaluate a rule with no conditions.");

        if (Conditions.Count == 1)
            return Conditions[0].Condition.Evaluate(Conditions[0].InputValue);

        return Conditions
            .Select(c => c.Condition.Evaluate(c.InputValue))
            .Aggregate(Operator.Invoke);
    }
}



