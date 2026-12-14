namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Represents a fuzzy condition "variable IS set", it evaluates the set's membership for the variable's input.
/// Usually created via <see cref="FuzzyVariable.Is"/>.
/// </summary>
public class FuzzyCondition : FuzzyExpression
{
    /// <summary>
    /// Creates the condition "variable IS setName"
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when variable or setName is null</exception>
    public FuzzyCondition(FuzzyVariable variable, string setName)
    {
        Variable = variable ?? throw new ArgumentNullException(nameof(variable));
        SetName = setName ?? throw new ArgumentNullException(nameof(setName));
    }

    /// <summary>The variable whose input value is tested</summary>
    public FuzzyVariable Variable { get; }

    /// <summary>The name of the set within <see cref="Variable"/> the input is tested against</summary>
    public string SetName { get; }

    /// <summary>
    /// Evaluates the condition by computing the membership degree
    /// </summary>
    /// <param name="input">The crisp input value</param>
    /// <returns>The membership degree [0, 1]</returns>
    /// <exception cref="InvalidOperationException">Thrown when the set is not found</exception>
    public double Evaluate(double input) => GetSet().GetMembership(input);

    /// <summary>
    /// Evaluates the condition using the input value keyed by the variable's name
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when inputs has no value for the variable</exception>
    /// <exception cref="InvalidOperationException">Thrown when the set is not found</exception>
    public override double Evaluate(IReadOnlyDictionary<string, double> inputs, FuzzyOperator andOperator, FuzzyOperator orOperator)
    {
        if (inputs == null)
            throw new ArgumentNullException(nameof(inputs));
        if (!inputs.TryGetValue(Variable.Name, out var value))
            throw new ArgumentException($"No input value supplied for variable '{Variable.Name}'.", nameof(inputs));

        return Evaluate(value);
    }

    /// <inheritdoc />
    public override IEnumerable<FuzzyCondition> GetConditions()
    {
        yield return this;
    }

    /// <summary>
    /// Gets the fuzzy set this condition refers to
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the set is not found</exception>
    public FuzzySet GetSet()
    {
        if (!Variable.TryGetSet(SetName, out var set))
            throw new InvalidOperationException($"Fuzzy set '{SetName}' not found in variable '{Variable.Name}'.");
        return set;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Variable.Name} IS {SetName}";
}
