using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class FuzzyRuleExpressionTests
{
    private FuzzyVariable _temperature = null!;
    private FuzzyVariable _humidity = null!;
    private FuzzyVariable _fanSpeed = null!;
    private Dictionary<string, double> _inputs = null!;

    [SetUp]
    public void SetUp()
    {
        _temperature = new FuzzyVariable("Temperature")
            .Add("Hot", new RightShoulderFunction(25, 40));
        _humidity = new FuzzyVariable("Humidity")
            .Add("High", new RightShoulderFunction(60, 100));
        _fanSpeed = new FuzzyVariable("FanSpeed", 0, 100)
            .Add("High", new RightShoulderFunction(50, 100));

        // Hot = 1/3, High = 0.375
        _inputs = new Dictionary<string, double> { ["Temperature"] = 30, ["Humidity"] = 75 };
    }

    [Test]
    public void Condition_Evaluate_UsesInputForItsVariable()
    {
        Assert.That(_humidity.Is("High").Evaluate(_inputs), Is.EqualTo(0.375).Within(1e-9));
    }

    [Test]
    public void And_UsesMinimumByDefault()
    {
        var expr = _temperature.Is("Hot").And(_humidity.Is("High"));
        Assert.That(expr.Evaluate(_inputs), Is.EqualTo(1.0 / 3).Within(1e-9));
    }

    [Test]
    public void Or_UsesMaximumByDefault()
    {
        var expr = _temperature.Is("Hot").Or(_humidity.Is("High"));
        Assert.That(expr.Evaluate(_inputs), Is.EqualTo(0.375).Within(1e-9));
    }

    [Test]
    public void Not_IsComplement()
    {
        var expr = _temperature.Is("Hot").Not();
        Assert.That(expr.Evaluate(_inputs), Is.EqualTo(2.0 / 3).Within(1e-9));
    }

    [Test]
    public void Operators_AreEquivalentToMethods()
    {
        var methods = _temperature.Is("Hot").And(_humidity.Is("High").Not()).Or(_temperature.Is("Hot"));
        var operators = (_temperature.Is("Hot") & !_humidity.Is("High")) | _temperature.Is("Hot");

        Assert.That(operators.Evaluate(_inputs), Is.EqualTo(methods.Evaluate(_inputs)));
    }

    [Test]
    public void And_CanUseProductOperator()
    {
        var expr = _temperature.Is("Hot") & _humidity.Is("High");
        var result = expr.Evaluate(_inputs, FuzzyOperators.And_Product, FuzzyOperators.Or_Max);
        Assert.That(result, Is.EqualTo(0.125).Within(1e-9));
    }

    [Test]
    public void Condition_WithMissingInput_Throws()
    {
        var inputs = new Dictionary<string, double> { ["Temperature"] = 30 };
        Assert.Throws<ArgumentException>(() => _humidity.Is("High").Evaluate(inputs));
    }

    [Test]
    public void Condition_WithUnknownSet_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => _humidity.Is("Unknown").Evaluate(_inputs));
    }

    [Test]
    public void GetConditions_ReturnsAllLeaves()
    {
        var expr = (_temperature.Is("Hot") & !_humidity.Is("High")) | _temperature.Is("Hot");
        Assert.That(expr.GetConditions().Count(), Is.EqualTo(3));
    }

    [Test]
    public void Rule_Builder_CreatesRule()
    {
        var rule = FuzzyRule
            .If(_temperature.Is("Hot") & _humidity.Is("High"))
            .Then(_fanSpeed.Is("High"));

        Assert.That(rule.OutputVariable, Is.SameAs(_fanSpeed));
        Assert.That(rule.OutputSetName, Is.EqualTo("High"));
        Assert.That(rule.Weight, Is.EqualTo(1.0));
        Assert.That(rule.Evaluate(_inputs), Is.EqualTo(1.0 / 3).Within(1e-9));
        Assert.That(rule.ToString(), Is.EqualTo("IF (Temperature IS Hot AND Humidity IS High) THEN FanSpeed IS High"));
    }

    [Test]
    public void Rule_Weight_ScalesFiringStrength()
    {
        var rule = FuzzyRule.If(_humidity.Is("High")).Then(_fanSpeed.Is("High")).WithWeight(0.5);
        Assert.That(rule.Evaluate(_inputs), Is.EqualTo(0.1875).Within(1e-9));
    }

    [TestCase(-0.1)]
    [TestCase(1.1)]
    [TestCase(double.NaN)]
    public void Rule_WithInvalidWeight_Throws(double weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            FuzzyRule.If(_humidity.Is("High")).Then(_fanSpeed, "High", weight));
    }

    [Test]
    public void Rule_Apply_OnConditionRule_Throws()
    {
        var rule = FuzzyRule.If(_humidity.Is("High")).Then(_fanSpeed.Is("High"));
        Assert.Throws<InvalidOperationException>(() => rule.Apply(75, _humidity));
    }

    [Test]
    public void Rule_Evaluate_OnSimpleRule_Throws()
    {
        var rule = new FuzzyRule("High", "High");
        Assert.Throws<InvalidOperationException>(() => rule.Evaluate(_inputs));
    }
}
