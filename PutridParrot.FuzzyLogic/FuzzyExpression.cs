namespace PutridParrot.FuzzyLogic;

/// <summary>
/// The antecedent (IF part) of a fuzzy rule. Expressions are built from conditions
/// (<see cref="FuzzyVariable.Is"/>) combined with <see cref="And"/>, <see cref="Or"/> and
/// <see cref="Not"/>, or the equivalent <c>&amp;</c>, <c>|</c> and <c>!</c> operators.
/// </summary>
/// <example>
/// var condition = temperature.Is("Hot") &amp; (humidity.Is("High") | !wind.Is("Strong"));
/// </example>
public abstract class FuzzyExpression
{
    /// <summary>
    /// Evaluates the expression using min for AND and max for OR
    /// </summary>
    /// <param name="inputs">Crisp input values keyed by variable name</param>
    public double Evaluate(IReadOnlyDictionary<string, double> inputs) =>
        Evaluate(inputs, FuzzyOperators.And_Min, FuzzyOperators.Or_Max);

    /// <summary>
    /// Evaluates the expression
    /// </summary>
    /// <param name="inputs">Crisp input values keyed by variable name</param>
    /// <param name="andOperator">The t-norm used for AND</param>
    /// <param name="orOperator">The t-conorm (s-norm) used for OR</param>
    /// <returns>The degree of truth [0, 1]</returns>
    public abstract double Evaluate(
        IReadOnlyDictionary<string, double> inputs,
        FuzzyOperator andOperator,
        FuzzyOperator orOperator);

    /// <summary>
    /// All the conditions (leaves) within this expression
    /// </summary>
    public abstract IEnumerable<FuzzyCondition> GetConditions();

    public FuzzyExpression And(FuzzyExpression other) => new FuzzyAndExpression(this, other);
    public FuzzyExpression Or(FuzzyExpression other) => new FuzzyOrExpression(this, other);
    public FuzzyExpression Not() => new FuzzyNotExpression(this);

    public static FuzzyExpression operator &(FuzzyExpression left, FuzzyExpression right) => left.And(right);
    public static FuzzyExpression operator |(FuzzyExpression left, FuzzyExpression right) => left.Or(right);
    public static FuzzyExpression operator !(FuzzyExpression operand) => operand.Not();
}

/// <summary>
/// left AND right
/// </summary>
public sealed class FuzzyAndExpression(FuzzyExpression left, FuzzyExpression right) : FuzzyExpression
{
    public FuzzyExpression Left { get; } = left ?? throw new ArgumentNullException(nameof(left));
    public FuzzyExpression Right { get; } = right ?? throw new ArgumentNullException(nameof(right));

    public override double Evaluate(IReadOnlyDictionary<string, double> inputs, FuzzyOperator andOperator, FuzzyOperator orOperator) =>
        andOperator(Left.Evaluate(inputs, andOperator, orOperator), Right.Evaluate(inputs, andOperator, orOperator));

    public override IEnumerable<FuzzyCondition> GetConditions() => Left.GetConditions().Concat(Right.GetConditions());

    public override string ToString() => $"({Left} AND {Right})";
}

/// <summary>
/// left OR right
/// </summary>
public sealed class FuzzyOrExpression(FuzzyExpression left, FuzzyExpression right) : FuzzyExpression
{
    public FuzzyExpression Left { get; } = left ?? throw new ArgumentNullException(nameof(left));
    public FuzzyExpression Right { get; } = right ?? throw new ArgumentNullException(nameof(right));

    public override double Evaluate(IReadOnlyDictionary<string, double> inputs, FuzzyOperator andOperator, FuzzyOperator orOperator) =>
        orOperator(Left.Evaluate(inputs, andOperator, orOperator), Right.Evaluate(inputs, andOperator, orOperator));

    public override IEnumerable<FuzzyCondition> GetConditions() => Left.GetConditions().Concat(Right.GetConditions());

    public override string ToString() => $"({Left} OR {Right})";
}

/// <summary>
/// NOT operand (complement, 1 - x)
/// </summary>
public sealed class FuzzyNotExpression(FuzzyExpression operand) : FuzzyExpression
{
    public FuzzyExpression Operand { get; } = operand ?? throw new ArgumentNullException(nameof(operand));

    public override double Evaluate(IReadOnlyDictionary<string, double> inputs, FuzzyOperator andOperator, FuzzyOperator orOperator) =>
        1.0 - Operand.Evaluate(inputs, andOperator, orOperator);

    public override IEnumerable<FuzzyCondition> GetConditions() => Operand.GetConditions();

    public override string ToString() => $"NOT {Operand}";
}
