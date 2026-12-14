namespace PutridParrot.FuzzyLogic;

/// <summary>
/// How a rule's firing strength shapes its output set
/// </summary>
public enum ImplicationMethod
{
    /// <summary>Clips the output set at the firing strength, min(strength, μ(x))</summary>
    Minimum,
    /// <summary>Scales the output set by the firing strength, strength * μ(x)</summary>
    Product
}

/// <summary>
/// A complete fuzzy inference engine that handles fuzzification, rule evaluation, and defuzzification
/// Implements the Mamdani inference method
/// </summary>
/// <example>
/// var engine = new FuzzyInferenceEngine()
///     .AddInputVariable(temperature)
///     .AddInputVariable(humidity)
///     .AddOutputVariable(fanSpeed)
///     .AddRule(FuzzyRule.If(temperature.Is("Hot") &amp; humidity.Is("High")).Then(fanSpeed.Is("Fast")))
///     .AddRule(FuzzyRule.If(temperature.Is("Cold")).Then(fanSpeed.Is("Slow")));
///
/// var result = engine.Infer(new Dictionary&lt;string, double&gt; { ["Temperature"] = 30, ["Humidity"] = 75 });
/// </example>
public class FuzzyInferenceEngine
{
    private readonly Dictionary<string, FuzzyVariable> _inputVariables = new();
    private readonly Dictionary<string, FuzzyVariable> _outputVariables = new();
    private readonly List<FuzzyRule> _rules = new();

    /// <summary>The t-norm used for AND in rule conditions, defaults to minimum</summary>
    public FuzzyOperator AndOperator { get; set; } = FuzzyOperators.And_Min;

    /// <summary>The t-conorm used for OR in rule conditions, defaults to maximum</summary>
    public FuzzyOperator OrOperator { get; set; } = FuzzyOperators.Or_Max;

    /// <summary>How a rule's firing strength shapes its output set, defaults to <see cref="ImplicationMethod.Minimum"/></summary>
    public ImplicationMethod Implication { get; set; } = ImplicationMethod.Minimum;

    /// <summary>How the outputs of rules for the same variable are combined, defaults to Max</summary>
    public Defuzzification.AggregationMethod Aggregation { get; set; } = Defuzzification.AggregationMethod.Max;

    /// <summary>The defuzzification method, defaults to <see cref="PutridParrot.FuzzyLogic.DefuzzificationMethod.Centroid"/></summary>
    public DefuzzificationMethod DefuzzificationMethod { get; set; } = DefuzzificationMethod.Centroid;

    /// <summary>Number of sample intervals across an output variable's range when defuzzifying, defaults to 100</summary>
    public int Resolution { get; set; } = 100;

    /// <summary>
    /// Adds an input variable to the inference engine
    /// </summary>
    public FuzzyInferenceEngine AddInputVariable(FuzzyVariable variable)
    {
        if (variable == null)
            throw new ArgumentNullException(nameof(variable));

        _inputVariables[variable.Name] = variable;
        return this;
    }

    /// <summary>
    /// Adds an output variable to the inference engine
    /// </summary>
    public FuzzyInferenceEngine AddOutputVariable(FuzzyVariable variable)
    {
        if (variable == null)
            throw new ArgumentNullException(nameof(variable));

        _outputVariables[variable.Name] = variable;
        return this;
    }

    /// <summary>
    /// Adds a rule to the inference engine
    /// </summary>
    public FuzzyInferenceEngine AddRule(FuzzyRule rule)
    {
        if (rule == null)
            throw new ArgumentNullException(nameof(rule));

        _rules.Add(rule);
        return this;
    }

    /// <summary>
    /// Adds multiple rules to the inference engine
    /// </summary>
    public FuzzyInferenceEngine AddRules(IEnumerable<FuzzyRule> rules)
    {
        if (rules == null)
            throw new ArgumentNullException(nameof(rules));

        foreach (var rule in rules)
            AddRule(rule);
        return this;
    }

    /// <summary>
    /// Infers output values from input values using the Mamdani method
    /// </summary>
    /// <param name="inputs">Crisp values for every registered input variable, keyed by variable name</param>
    /// <param name="resolution">Overrides <see cref="Resolution"/> for this call</param>
    /// <param name="aggregation">Overrides <see cref="Aggregation"/> for this call</param>
    /// <returns>Dictionary of output variable names to defuzzified crisp values. An output for which no
    /// rule fires gets its <see cref="FuzzyVariable.DefaultValue"/>, or the midpoint of its range.</returns>
    /// <exception cref="ArgumentException">Thrown when inputs are empty, unknown or missing</exception>
    /// <exception cref="InvalidOperationException">Thrown when a rule cannot be bound to the registered variables,
    /// or an output variable's range cannot be determined</exception>
    public Dictionary<string, double> Infer(
        IReadOnlyDictionary<string, double> inputs,
        int? resolution = null,
        Defuzzification.AggregationMethod? aggregation = null)
    {
        ValidateInputs(inputs);

        var samples = resolution ?? Resolution;
        if (samples <= 0)
            throw new ArgumentOutOfRangeException(nameof(resolution), samples, "Resolution must be greater than zero.");
        var aggregationMethod = aggregation ?? Aggregation;

        var boundRules = BindRules();
        var results = new Dictionary<string, double>();

        foreach (var outputVar in _outputVariables.Values)
        {
            var (min, max) = outputVar.GetEffectiveRange();

            var activations = new List<(FuzzySet Set, double Strength)>();
            foreach (var rule in boundRules)
            {
                if (!ReferenceEquals(rule.OutputVariable, outputVar))
                    continue;

                var strength = rule.Weight * rule.Condition.Evaluate(inputs, AndOperator, OrOperator);
                if (strength > 0)
                    activations.Add((rule.OutputSet, strength));
            }

            if (activations.Count == 0)
            {
                results[outputVar.Name] = outputVar.DefaultValue ?? (min + max) / 2;
                continue;
            }

            results[outputVar.Name] = Defuzzification.Defuzzify(
                x => AggregateActivations(activations, x, aggregationMethod),
                min, max, DefuzzificationMethod, samples);
        }

        return results;
    }

    /// <summary>
    /// Infers a single output variable from input values
    /// </summary>
    public double InferSingle(
        IReadOnlyDictionary<string, double> inputs,
        string outputVariableName,
        int? resolution = null,
        Defuzzification.AggregationMethod? aggregation = null)
    {
        if (outputVariableName == null || !_outputVariables.ContainsKey(outputVariableName))
            throw new ArgumentException($"Output variable '{outputVariableName}' not found.", nameof(outputVariableName));

        return Infer(inputs, resolution, aggregation)[outputVariableName];
    }

    private double AggregateActivations(List<(FuzzySet Set, double Strength)> activations, double x, Defuzzification.AggregationMethod method)
    {
        var result = 0.0;
        foreach (var (set, strength) in activations)
        {
            var mu = set.GetMembership(x);
            var implied = Implication == ImplicationMethod.Product ? strength * mu : Math.Min(strength, mu);
            result = Defuzzification.Aggregate(result, implied, method);
        }
        return result;
    }

    private sealed record BoundRule(FuzzyExpression Condition, FuzzyVariable OutputVariable, FuzzySet OutputSet, double Weight);

    /// <summary>
    /// Resolves every rule against the registered variables, validating as it goes
    /// </summary>
    private List<BoundRule> BindRules()
    {
        var bound = new List<BoundRule>(_rules.Count);
        foreach (var rule in _rules)
        {
            if (rule.Condition != null)
            {
                foreach (var condition in rule.Condition.GetConditions())
                {
                    if (!_inputVariables.TryGetValue(condition.Variable.Name, out var registered) ||
                        !ReferenceEquals(registered, condition.Variable))
                        throw new InvalidOperationException(
                            $"Rule '{rule}' uses input variable '{condition.Variable.Name}' which is not registered with the engine.");
                    condition.GetSet(); // throws if the set doesn't exist
                }

                var outputVar = rule.OutputVariable!;
                if (!_outputVariables.TryGetValue(outputVar.Name, out var registeredOutput) ||
                    !ReferenceEquals(registeredOutput, outputVar))
                    throw new InvalidOperationException(
                        $"Rule '{rule}' uses output variable '{outputVar.Name}' which is not registered with the engine.");
                if (!outputVar.TryGetSet(rule.OutputSetName, out var outputSet))
                    throw new InvalidOperationException(
                        $"Rule '{rule}' refers to set '{rule.OutputSetName}' which does not exist in output variable '{outputVar.Name}'.");

                bound.Add(new BoundRule(rule.Condition, outputVar, outputSet, rule.Weight));
            }
            else
            {
                var inputVar = ResolveBySetName(_inputVariables.Values, rule.InputSetName!, "input", rule);
                var outputVar = ResolveBySetName(_outputVariables.Values, rule.OutputSetName, "output", rule);
                bound.Add(new BoundRule(inputVar.Is(rule.InputSetName!), outputVar, outputVar.GetSet(rule.OutputSetName), rule.Weight));
            }
        }
        return bound;
    }

    private static FuzzyVariable ResolveBySetName(IEnumerable<FuzzyVariable> variables, string setName, string kind, FuzzyRule rule)
    {
        var matches = variables.Where(v => v.TryGetSet(setName, out _)).ToList();
        return matches.Count switch
        {
            1 => matches[0],
            0 => throw new InvalidOperationException(
                $"Rule '{rule}': no {kind} variable has a set named '{setName}'."),
            _ => throw new InvalidOperationException(
                $"Rule '{rule}': set '{setName}' is ambiguous, it exists in {kind} variables " +
                $"{string.Join(", ", matches.Select(m => $"'{m.Name}'"))}. Use FuzzyRule.If(...).Then(...) to refer to the variable explicitly.")
        };
    }

    private void ValidateInputs(IReadOnlyDictionary<string, double> inputs)
    {
        if (inputs == null)
            throw new ArgumentNullException(nameof(inputs));
        if (inputs.Count == 0)
            throw new ArgumentException("Inputs cannot be empty.", nameof(inputs));

        var unknown = inputs.Keys.Where(k => !_inputVariables.ContainsKey(k)).ToList();
        if (unknown.Count > 0)
            throw new ArgumentException(
                $"Input variable(s) {string.Join(", ", unknown.Select(u => $"'{u}'"))} are not registered in the inference engine.",
                nameof(inputs));

        var missing = _inputVariables.Keys.Where(k => !inputs.ContainsKey(k)).ToList();
        if (missing.Count > 0)
            throw new ArgumentException(
                $"No value supplied for input variable(s) {string.Join(", ", missing.Select(m => $"'{m}'"))}.",
                nameof(inputs));

        var nonFinite = inputs.Where(kv => !double.IsFinite(kv.Value)).Select(kv => kv.Key).ToList();
        if (nonFinite.Count > 0)
            throw new ArgumentException(
                $"Input value(s) for {string.Join(", ", nonFinite.Select(n => $"'{n}'"))} must be finite numbers.",
                nameof(inputs));
    }

    /// <summary>
    /// Gets a read-only view of registered input variables
    /// </summary>
    public IReadOnlyDictionary<string, FuzzyVariable> InputVariables => _inputVariables;

    /// <summary>
    /// Gets a read-only view of registered output variables
    /// </summary>
    public IReadOnlyDictionary<string, FuzzyVariable> OutputVariables => _outputVariables;

    /// <summary>
    /// Gets a read-only view of registered rules
    /// </summary>
    public IReadOnlyList<FuzzyRule> Rules => _rules;
}
