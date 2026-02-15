namespace PutridParrot.FuzzyLogic;

public class FuzzyRule(string inputSet, string outputSet)
{
    public string InputSetName { get; } = inputSet;
    public string OutputSetName { get; } = outputSet;

    public double Apply(double inputValue, FuzzyVariable inputVar)
    {
        // Return the membership degree of the input fuzzy set
        var inputSet = inputVar.Sets.First(s => s.Name == InputSetName);
        return inputSet.MembershipFunction.GetMembership(inputValue);
    }
}

public class FuzzyRule1(List<(FuzzyCondition, double)> conditions, string outputSetName, FuzzyOperator op)
{
    public List<(FuzzyCondition Condition, double InputValue)> Conditions { get; } = conditions;
    public string OutputSetName { get; } = outputSetName;
    public FuzzyOperator Operator { get; } = op;

    public double Evaluate()
    {
        return Conditions
            .Select(c => c.Condition.Evaluate(c.InputValue))
            .Aggregate(Operator.Invoke);
    }
}


