namespace PutridParrot.FuzzyLogic;

/// <summary>
/// A fuzzy rule: IF condition THEN outputVariable IS outputSet.
/// </summary>
/// <example>
/// var rule = FuzzyRule
///     .If(temperature.Is("Hot") &amp; humidity.Is("High"))
///     .Then(fanSpeed.Is("Fast"));
/// </example>
public class FuzzyRule
{
    /// <summary>
    /// Creates a simple single input rule "IF input IS inputSet THEN output IS outputSet" where the
    /// input and output variables are resolved by set name when the rule is used by
    /// <see cref="FuzzyInferenceEngine"/>. The engine throws if the set name belongs to more than one
    /// variable; for multi-input systems prefer <see cref="If"/> which refers to variables directly.
    /// </summary>
    public FuzzyRule(string inputSet, string outputSet)
    {
        InputSetName = inputSet ?? throw new ArgumentNullException(nameof(inputSet));
        OutputSetName = outputSet ?? throw new ArgumentNullException(nameof(outputSet));
    }

    /// <summary>
    /// Creates a rule "IF condition THEN outputVariable IS outputSet"
    /// </summary>
    /// <param name="condition">The antecedent</param>
    /// <param name="outputVariable">The variable the consequent applies to</param>
    /// <param name="outputSet">The name of the output set within outputVariable</param>
    /// <param name="weight">The rule weight [0, 1], the firing strength is multiplied by it</param>
    public FuzzyRule(FuzzyExpression condition, FuzzyVariable outputVariable, string outputSet, double weight = 1.0)
    {
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        OutputVariable = outputVariable ?? throw new ArgumentNullException(nameof(outputVariable));
        OutputSetName = outputSet ?? throw new ArgumentNullException(nameof(outputSet));
        if (!(weight >= 0 && weight <= 1))
            throw new ArgumentOutOfRangeException(nameof(weight), weight, "Rule weight must be in the range [0, 1].");
        Weight = weight;
    }

    /// <summary>
    /// Starts building a rule from its condition (antecedent)
    /// </summary>
    public static FuzzyRuleBuilder If(FuzzyExpression condition) => new(condition);

    /// <summary>
    /// The antecedent, null for the simple set name based rules
    /// </summary>
    public FuzzyExpression? Condition { get; }

    /// <summary>
    /// The input set name for simple set name based rules, otherwise null
    /// </summary>
    public string? InputSetName { get; }

    /// <summary>
    /// The output variable, null for the simple set name based rules
    /// </summary>
    public FuzzyVariable? OutputVariable { get; }

    /// <summary>
    /// The name of the output set the consequent refers to
    /// </summary>
    public string OutputSetName { get; }

    /// <summary>
    /// The rule weight [0, 1], the firing strength is multiplied by it
    /// </summary>
    public double Weight { get; } = 1.0;

    /// <summary>
    /// Returns a copy of this rule with the given weight
    /// </summary>
    public FuzzyRule WithWeight(double weight)
    {
        if (Condition == null || OutputVariable == null)
            throw new InvalidOperationException("Weights are only supported on rules created with a condition.");
        return new FuzzyRule(Condition, OutputVariable, OutputSetName, weight);
    }

    /// <summary>
    /// Applies a simple single input rule to get the firing strength (degree of truth)
    /// </summary>
    /// <param name="inputValue">The crisp input value</param>
    /// <param name="inputVar">The input fuzzy variable</param>
    /// <returns>The membership degree (firing strength)</returns>
    /// <exception cref="ArgumentNullException">Thrown when inputVar is null</exception>
    /// <exception cref="InvalidOperationException">Thrown when input set is not found or this is not a simple rule</exception>
    public double Apply(double inputValue, FuzzyVariable inputVar)
    {
        if (inputVar == null)
            throw new ArgumentNullException(nameof(inputVar));
        if (InputSetName == null)
            throw new InvalidOperationException("Apply is only supported for simple set name based rules, use Evaluate instead.");
        if (!inputVar.TryGetSet(InputSetName, out var inputSet))
            throw new InvalidOperationException($"Input set '{InputSetName}' not found in variable '{inputVar.Name}'.");

        return inputSet.GetMembership(inputValue);
    }

    /// <summary>
    /// Evaluates the firing strength (weight * condition) of a rule created with a condition
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when this is a simple set name based rule</exception>
    public double Evaluate(IReadOnlyDictionary<string, double> inputs, FuzzyOperator andOperator, FuzzyOperator orOperator)
    {
        if (Condition == null)
            throw new InvalidOperationException("Evaluate is only supported on rules created with a condition, use Apply instead.");
        return Weight * Condition.Evaluate(inputs, andOperator, orOperator);
    }

    /// <summary>
    /// Evaluates the firing strength using min for AND and max for OR
    /// </summary>
    public double Evaluate(IReadOnlyDictionary<string, double> inputs) =>
        Evaluate(inputs, FuzzyOperators.And_Min, FuzzyOperators.Or_Max);

    /// <inheritdoc />
    public override string ToString()
    {
        var text = Condition != null
            ? $"IF {Condition} THEN {OutputVariable!.Name} IS {OutputSetName}"
            : $"IF {InputSetName} THEN {OutputSetName}";
        return Weight < 1 ? $"{text} (weight {Weight})" : text;
    }
}

/// <summary>
/// Fluent builder returned by <see cref="FuzzyRule.If"/>
/// </summary>
public sealed class FuzzyRuleBuilder
{
    private readonly FuzzyExpression _condition;

    internal FuzzyRuleBuilder(FuzzyExpression condition) =>
        _condition = condition ?? throw new ArgumentNullException(nameof(condition));

    /// <summary>
    /// Completes the rule with its consequent, e.g. <c>.Then(fanSpeed.Is("Fast"))</c>
    /// </summary>
    public FuzzyRule Then(FuzzyCondition consequent, double weight = 1.0)
    {
        if (consequent == null)
            throw new ArgumentNullException(nameof(consequent));
        return new FuzzyRule(_condition, consequent.Variable, consequent.SetName, weight);
    }

    /// <summary>
    /// Completes the rule with its consequent
    /// </summary>
    public FuzzyRule Then(FuzzyVariable outputVariable, string outputSet, double weight = 1.0) =>
        new(_condition, outputVariable, outputSet, weight);
}

/// <summary>
/// Represents a complex fuzzy rule with multiple conditions (multi-input)
/// </summary>
[Obsolete("Use FuzzyRule.If(...).Then(...) which supports AND/OR/NOT and works with FuzzyInferenceEngine.")]
public class FuzzyRule1(List<(FuzzyCondition, double)> conditions, string outputSetName, FuzzyOperator op)
{
    /// <summary>The conditions, each paired with the crisp input value to test</summary>
    public List<(FuzzyCondition Condition, double InputValue)> Conditions { get; } =
        conditions ?? throw new ArgumentNullException(nameof(conditions));

    /// <summary>The name of the output set</summary>
    public string OutputSetName { get; } =
        outputSetName ?? throw new ArgumentNullException(nameof(outputSetName));

    /// <summary>The operator used to combine the conditions</summary>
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

        return Conditions
            .Select(c => c.Condition.Evaluate(c.InputValue))
            .Aggregate((a, b) => Operator(a, b));
    }
}
