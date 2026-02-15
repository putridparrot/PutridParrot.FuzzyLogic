namespace PutridParrot.FuzzyLogic;

public class FuzzyCondition(FuzzyVariable variable, string setName)
{
    public FuzzyVariable Variable { get; } = variable;
    public string SetName { get; } = setName;

    public double Evaluate(double input)
    {
        var set = Variable.Sets.First(s => s.Name == SetName);
        return set.MembershipFunction.GetMembership(input);
    }
}