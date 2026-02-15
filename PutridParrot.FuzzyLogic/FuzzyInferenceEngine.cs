namespace PutridParrot.FuzzyLogic;

/// <summary>
/// A complete fuzzy inference engine that handles fuzzification, rule evaluation, and defuzzification
/// Implements the Mamdani inference method
/// </summary>
public class FuzzyInferenceEngine
{
    private readonly Dictionary<string, FuzzyVariable> _inputVariables = new();
    private readonly Dictionary<string, FuzzyVariable> _outputVariables = new();
    private readonly List<FuzzyRule> _rules = new();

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
        foreach (var rule in rules)
            AddRule(rule);
        return this;
    }

    /// <summary>
    /// Infers output values from input values using Mamdani method
    /// </summary>
    /// <param name="inputs">Dictionary of input variable names to crisp values</param>
    /// <param name="resolution">Resolution for defuzzification sampling</param>
    /// <param name="aggregation">Aggregation method for combining fuzzy outputs</param>
    /// <returns>Dictionary of output variable names to defuzzified crisp values</returns>
    public Dictionary<string, double> Infer(
        Dictionary<string, double> inputs, 
        int resolution = 100,
        Defuzzification.AggregationMethod aggregation = Defuzzification.AggregationMethod.Max)
    {
        if (inputs == null || inputs.Count == 0)
            throw new ArgumentException("Inputs cannot be null or empty.", nameof(inputs));

        ValidateInputs(inputs);

        var results = new Dictionary<string, double>();

        foreach (var outputVar in _outputVariables.Values)
        {
            var fuzzyOutputs = EvaluateRulesForOutput(inputs, outputVar);
            
            if (fuzzyOutputs.Count > 0)
            {
                var crispValue = Defuzzification.Centroid(fuzzyOutputs, resolution, aggregation);
                results[outputVar.Name] = crispValue;
            }
            else
            {
                results[outputVar.Name] = 0;
            }
        }

        return results;
    }

    /// <summary>
    /// Infers a single output variable from input values
    /// </summary>
    public double InferSingle(
        Dictionary<string, double> inputs, 
        string outputVariableName,
        int resolution = 100,
        Defuzzification.AggregationMethod aggregation = Defuzzification.AggregationMethod.Max)
    {
        if (!_outputVariables.ContainsKey(outputVariableName))
            throw new ArgumentException($"Output variable '{outputVariableName}' not found.", nameof(outputVariableName));

        var results = Infer(inputs, resolution, aggregation);
        return results[outputVariableName];
    }

    /// <summary>
    /// Evaluates all rules for a specific output variable and generates fuzzy outputs
    /// </summary>
    private List<FuzzyOutput> EvaluateRulesForOutput(Dictionary<string, double> inputs, FuzzyVariable outputVar)
    {
        var fuzzyOutputs = new List<FuzzyOutput>();

        foreach (var rule in _rules)
        {
            // Check if this rule applies to the current output variable
            if (!outputVar.Sets.Any(s => s.Name == rule.OutputSetName))
                continue;

            // Get the input variable for this rule
            var inputVar = _inputVariables.Values.FirstOrDefault(v => 
                v.Sets.Any(s => s.Name == rule.InputSetName));
            
            if (inputVar == null || !inputs.ContainsKey(inputVar.Name))
                continue;

            // Evaluate the rule to get firing strength
            var firingStrength = rule.Apply(inputs[inputVar.Name], inputVar);

            if (firingStrength > 0)
            {
                // Get the output set and create a fuzzy output clipped by firing strength
                var outputSet = outputVar.GetSet(rule.OutputSetName);
                var fuzzyOutput = CreateFuzzyOutput(outputSet, firingStrength);
                fuzzyOutputs.Add(fuzzyOutput);
            }
        }

        return fuzzyOutputs;
    }

    /// <summary>
    /// Creates a FuzzyOutput from a FuzzySet, approximating it as triangular
    /// </summary>
    private FuzzyOutput CreateFuzzyOutput(FuzzySet set, double firingStrength)
    {
        // Sample the membership function to find approximate bounds
        var samples = 100;
        var minX = 0.0;
        var maxX = 100.0;
        var step = (maxX - minX) / samples;

        var peak = 0.0;
        var peakValue = 0.0;
        var start = minX;
        var end = maxX;
        var foundStart = false;

        for (int i = 0; i <= samples; i++)
        {
            var x = minX + i * step;
            var mu = set.MembershipFunction.GetMembership(x);

            if (mu > peakValue)
            {
                peakValue = mu;
                peak = x;
            }

            if (!foundStart && mu > 0.001)
            {
                start = x;
                foundStart = true;
            }

            if (foundStart && mu > 0.001)
            {
                end = x;
            }
        }

        return new FuzzyOutput
        {
            Start = start,
            Peak = peak,
            End = end,
            Degree = Math.Min(firingStrength, peakValue)
        };
    }

    private void ValidateInputs(Dictionary<string, double> inputs)
    {
        foreach (var inputKey in inputs.Keys)
        {
            if (!_inputVariables.ContainsKey(inputKey))
                throw new ArgumentException($"Input variable '{inputKey}' is not registered in the inference engine.");
        }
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
