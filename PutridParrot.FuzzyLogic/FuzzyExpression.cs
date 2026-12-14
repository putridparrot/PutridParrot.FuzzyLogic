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

    /// <summary>Creates the expression "this AND other"</summary>
    public FuzzyExpression And(FuzzyExpression other) => new FuzzyAndExpression(this, other);

    /// <summary>Creates the expression "this OR other"</summary>
    public FuzzyExpression Or(FuzzyExpression other) => new FuzzyOrExpression(this, other);

    /// <summary>Creates the expression "NOT this"</summary>
    public FuzzyExpression Not() => new FuzzyNotExpression(this);

    /// <summary>Creates the expression "left AND right"</summary>
    public static FuzzyExpression operator &(FuzzyExpression left, FuzzyExpression right) => left.And(right);

    /// <summary>Creates the expression "left OR right"</summary>
    public static FuzzyExpression operator |(FuzzyExpression left, FuzzyExpression right) => left.Or(right);

    /// <summary>Creates the expression "NOT operand"</summary>
    public static FuzzyExpression operator !(FuzzyExpression operand) => operand.Not();
}

/// <summary>
/// left AND right
/// </summary>
public sealed class FuzzyAndExpression(FuzzyExpression left, FuzzyExpression right) : FuzzyExpression
{
    /// <summary>The left operand</summary>
    public FuzzyExpression Left { get; } = left ?? throw new ArgumentNullException(nameof(left));
    /// <summary>The right operand</summary>
    public FuzzyExpression Right { get; } = right ?? throw new ArgumentNullException(nameof(right));

    /// <inheritdoc />
    public override double Evaluate(IReadOnlyDictionary<string, double> inputs, FuzzyOperator andOperator, FuzzyOperator orOperator) =>
        andOperator(Left.Evaluate(inputs, andOperator, orOperator), Right.Evaluate(inputs, andOperator, orOperator));

    /// <inheritdoc />
    public override IEnumerable<FuzzyCondition> GetConditions() => Left.GetConditions().Concat(Right.GetConditions());

    /// <inheritdoc />
    public override string ToString() => $"({Left} AND {Right})";
}

/// <summary>
/// left OR right
/// </summary>
public sealed class FuzzyOrExpression(FuzzyExpression left, FuzzyExpression right) : FuzzyExpression
{
    /// <summary>The left operand</summary>
    public FuzzyExpression Left { get; } = left ?? throw new ArgumentNullException(nameof(left));
    /// <summary>The right operand</summary>
    public FuzzyExpression Right { get; } = right ?? throw new ArgumentNullException(nameof(right));

    /// <inheritdoc />
    public override double Evaluate(IReadOnlyDictionary<string, double> inputs, FuzzyOperator andOperator, FuzzyOperator orOperator) =>
        orOperator(Left.Evaluate(inputs, andOperator, orOperator), Right.Evaluate(inputs, andOperator, orOperator));

    /// <inheritdoc />
    public override IEnumerable<FuzzyCondition> GetConditions() => Left.GetConditions().Concat(Right.GetConditions());

    /// <inheritdoc />
    public override string ToString() => $"({Left} OR {Right})";
}

/// <summary>
/// NOT operand (complement, 1 - x)
/// </summary>
public sealed class FuzzyNotExpression(FuzzyExpression operand) : FuzzyExpression
{
    /// <summary>The expression being negated</summary>
    public FuzzyExpression Operand { get; } = operand ?? throw new ArgumentNullException(nameof(operand));

    /// <inheritdoc />
    public override double Evaluate(IReadOnlyDictionary<string, double> inputs, FuzzyOperator andOperator, FuzzyOperator orOperator) =>
        1.0 - Operand.Evaluate(inputs, andOperator, orOperator);

    /// <inheritdoc />
    public override IEnumerable<FuzzyCondition> GetConditions() => Operand.GetConditions();

    /// <inheritdoc />
    public override string ToString() => $"NOT {Operand}";
}
