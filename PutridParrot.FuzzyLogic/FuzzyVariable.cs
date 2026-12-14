using System.Diagnostics.CodeAnalysis;

namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Fuzzy variables are the inputs and outputs of our fuzzy system, they're ways
/// to put human-readable names to a collections of sets
/// </summary>
public class FuzzyVariable
{
    private readonly List<FuzzySet> _sets = new();

    /// <summary>
    /// Creates a variable without an explicit range. If the variable is used as an output its
    /// range is inferred from the <see cref="IMembershipFunction.Bounds"/> of its sets.
    /// </summary>
    public FuzzyVariable(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Fuzzy variable name cannot be null or empty.", nameof(name));
        Name = name;
    }

    /// <summary>
    /// Creates a variable with an explicit range (universe of discourse). For output variables
    /// this is the domain that is sampled during defuzzification.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when min &gt;= max or either is not finite</exception>
    public FuzzyVariable(string name, double min, double max)
        : this(name)
    {
        if (!double.IsFinite(min) || !double.IsFinite(max))
            throw new ArgumentException("Range values must be finite numbers.");
        if (min >= max)
            throw new ArgumentException($"Range minimum ({min}) must be less than maximum ({max}).", nameof(min));

        Range = (min, max);
    }

    /// <summary>The variable's name, used as the key for its crisp value in inference inputs and outputs</summary>
    public string Name { get; }

    /// <summary>
    /// The explicit range of the variable, or null when the range should be inferred from its sets
    /// </summary>
    public (double Min, double Max)? Range { get; }

    /// <summary>
    /// The crisp value the inference engine returns for this (output) variable when no rule fires.
    /// When null the midpoint of the variable's range is used.
    /// </summary>
    public double? DefaultValue { get; init; }

    /// <summary>The variable's fuzzy sets, in the order they were added</summary>
    public IReadOnlyList<FuzzySet> Sets => _sets.AsReadOnly();

    /// <summary>
    /// Adds a fuzzy set to the variable
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when set is null</exception>
    /// <exception cref="ArgumentException">Thrown when a set with the same name already exists</exception>
    public FuzzyVariable Add(FuzzySet set)
    {
        if (set == null)
            throw new ArgumentNullException(nameof(set));
        if (TryGetSet(set.Name, out _))
            throw new ArgumentException($"Fuzzy set '{set.Name}' already exists in variable '{Name}'.", nameof(set));

        _sets.Add(set);
        return this;
    }

    /// <summary>
    /// Adds a fuzzy set to the variable
    /// </summary>
    public FuzzyVariable Add(string setName, IMembershipFunction membershipFunction) =>
        Add(new FuzzySet(setName, membershipFunction));

    /// <summary>
    /// Creates a condition "variable IS setName" for use in rules, e.g.
    /// <c>FuzzyRule.If(temperature.Is("Hot") &amp; humidity.Is("High")).Then(fanSpeed.Is("Fast"))</c>
    /// </summary>
    public FuzzyCondition Is(string setName) => new(this, setName);

    /// <summary>
    /// Fuzzifies the crisp value by computing membership degrees across all fuzzy sets
    /// </summary>
    /// <param name="value">The crisp input value to fuzzify</param>
    /// <returns>A dictionary mapping set names to their membership degrees</returns>
    /// <exception cref="InvalidOperationException">Thrown when the variable has no fuzzy sets</exception>
    public Dictionary<string, double> Fuzzify(double value)
    {
        if (_sets.Count == 0)
            throw new InvalidOperationException($"Cannot fuzzify variable '{Name}' with no fuzzy sets.");

        return _sets.ToDictionary(s => s.Name, s => s.GetMembership(value));
    }

    /// <summary>
    /// Gets a fuzzy set by name
    /// </summary>
    /// <param name="setName">The name of the fuzzy set to retrieve</param>
    /// <returns>The fuzzy set with the specified name</returns>
    /// <exception cref="ArgumentException">Thrown when no set with the given name exists</exception>
    public FuzzySet GetSet(string setName)
    {
        if (!TryGetSet(setName, out var set))
            throw new ArgumentException($"Fuzzy set '{setName}' not found in variable '{Name}'.", nameof(setName));
        return set;
    }

    /// <summary>
    /// Tries to get a fuzzy set by name
    /// </summary>
    public bool TryGetSet(string setName, [MaybeNullWhen(false)] out FuzzySet set)
    {
        set = _sets.FirstOrDefault(s => s.Name == setName);
        return set != null;
    }

    /// <summary>
    /// Gets the explicit <see cref="Range"/> or, if none was given, the union of the
    /// bounds of all the variable's sets
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when no range was given and it cannot be inferred</exception>
    public (double Min, double Max) GetEffectiveRange()
    {
        if (Range.HasValue)
            return Range.Value;

        if (_sets.Count == 0)
            throw new InvalidOperationException($"Cannot determine the range of variable '{Name}' as it has no fuzzy sets.");

        var min = double.MaxValue;
        var max = double.MinValue;
        foreach (var set in _sets)
        {
            var bounds = set.MembershipFunction.Bounds;
            if (bounds == null)
                throw new InvalidOperationException(
                    $"Cannot infer the range of variable '{Name}' because set '{set.Name}' does not provide bounds. " +
                    "Create the variable with an explicit range.");

            min = Math.Min(min, bounds.Value.Min);
            max = Math.Max(max, bounds.Value.Max);
        }

        return (min, max);
    }
}
