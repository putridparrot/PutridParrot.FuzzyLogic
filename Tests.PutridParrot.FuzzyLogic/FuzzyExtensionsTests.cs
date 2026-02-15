using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class FuzzyExtensionsTests
{
    [Test]
    public void ToFuzzyOutputs_ConvertsVariableWithFiringStrengths()
    {
        var variable = new FuzzyVariable("Test")
            .Add(new FuzzySet("Low", new TriangularFunction(0, 0, 50)))
            .Add(new FuzzySet("High", new TriangularFunction(50, 100, 100)));

        var firingStrengths = new Dictionary<string, double>
        {
            { "Low", 0.6 },
            { "High", 0.3 }
        };

        var outputs = variable.ToFuzzyOutputs(firingStrengths);

        Assert.That(outputs.Count, Is.EqualTo(2));
        Assert.That(outputs[0].Degree, Is.EqualTo(0.6));
        Assert.That(outputs[1].Degree, Is.EqualTo(0.3));
    }

    [Test]
    public void ToFuzzyOutputs_IgnoresZeroStrengths()
    {
        var variable = new FuzzyVariable("Test")
            .Add(new FuzzySet("Low", new TriangularFunction(0, 0, 50)))
            .Add(new FuzzySet("High", new TriangularFunction(50, 100, 100)));

        var firingStrengths = new Dictionary<string, double>
        {
            { "Low", 0.6 },
            { "High", 0.0 }
        };

        var outputs = variable.ToFuzzyOutputs(firingStrengths);

        Assert.That(outputs.Count, Is.EqualTo(1));
    }

    [Test]
    public void FuzzyAnd_ReturnsMinimum()
    {
        var result = 0.7.FuzzyAnd(0.4);
        Assert.That(result, Is.EqualTo(0.4));
    }

    [Test]
    public void FuzzyOr_ReturnsMaximum()
    {
        var result = 0.7.FuzzyOr(0.4);
        Assert.That(result, Is.EqualTo(0.7));
    }

    [Test]
    public void FuzzyNot_ReturnsComplement()
    {
        var result = 0.3.FuzzyNot();
        Assert.That(result, Is.EqualTo(0.7));
    }

    [Test]
    public void ClampMembership_ClampsToValidRange()
    {
        Assert.That(1.5.ClampMembership(), Is.EqualTo(1.0));
        Assert.That((-0.5).ClampMembership(), Is.EqualTo(0.0));
        Assert.That(0.5.ClampMembership(), Is.EqualTo(0.5));
    }

    [Test]
    public void IsValidMembership_ValidatesCorrectly()
    {
        Assert.That(0.5.IsValidMembership(), Is.True);
        Assert.That(0.0.IsValidMembership(), Is.True);
        Assert.That(1.0.IsValidMembership(), Is.True);
        Assert.That(1.5.IsValidMembership(), Is.False);
        Assert.That((-0.1).IsValidMembership(), Is.False);
    }
}
