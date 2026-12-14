using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class FuzzyInferenceEngineRuleTests
{
    // Temperature and Humidity deliberately share set names
    private static (FuzzyVariable Temperature, FuzzyVariable Humidity, FuzzyVariable FanSpeed) CreateVariables()
    {
        var temperature = new FuzzyVariable("Temperature")
            .Add("Low", new LeftShoulderFunction(10, 25))
            .Add("High", new RightShoulderFunction(20, 35));
        var humidity = new FuzzyVariable("Humidity")
            .Add("Low", new LeftShoulderFunction(30, 60))
            .Add("High", new RightShoulderFunction(50, 80));
        var fanSpeed = new FuzzyVariable("FanSpeed", 0, 100)
            .Add("Slow", new LeftShoulderFunction(20, 60))
            .Add("Fast", new RightShoulderFunction(40, 80));
        return (temperature, humidity, fanSpeed);
    }

    private static FuzzyInferenceEngine CreateEngine()
    {
        var (t, h, f) = CreateVariables();
        return new FuzzyInferenceEngine()
            .AddInputVariable(t)
            .AddInputVariable(h)
            .AddOutputVariable(f)
            .AddRule(FuzzyRule.If(t.Is("High") & h.Is("High")).Then(f.Is("Fast")))
            .AddRule(FuzzyRule.If(t.Is("Low") | h.Is("Low")).Then(f.Is("Slow")));
    }

    [Test]
    public void MultiInputRules_HotAndHumid_GivesFastFan()
    {
        var result = CreateEngine().InferSingle(
            new Dictionary<string, double> { ["Temperature"] = 34, ["Humidity"] = 85 }, "FanSpeed");
        Assert.That(result, Is.GreaterThan(60));
    }

    [Test]
    public void MultiInputRules_HotButDry_GivesSlowFan()
    {
        var result = CreateEngine().InferSingle(
            new Dictionary<string, double> { ["Temperature"] = 34, ["Humidity"] = 20 }, "FanSpeed");
        Assert.That(result, Is.LessThan(40));
    }

    [Test]
    public void SimpleRule_WithAmbiguousSetName_Throws()
    {
        var (t, h, f) = CreateVariables();
        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(t)
            .AddInputVariable(h)
            .AddOutputVariable(f)
            .AddRule(new FuzzyRule("High", "Fast"));

        var ex = Assert.Throws<InvalidOperationException>(() =>
            engine.Infer(new Dictionary<string, double> { ["Temperature"] = 30, ["Humidity"] = 70 }));
        Assert.That(ex!.Message, Does.Contain("ambiguous"));
    }

    [Test]
    public void SimpleRule_WithUnknownSetName_Throws()
    {
        var (t, _, f) = CreateVariables();
        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(t)
            .AddOutputVariable(f)
            .AddRule(new FuzzyRule("Freezing", "Fast"));

        Assert.Throws<InvalidOperationException>(() =>
            engine.Infer(new Dictionary<string, double> { ["Temperature"] = 30 }));
    }

    [Test]
    public void MissingInput_Throws()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            CreateEngine().Infer(new Dictionary<string, double> { ["Temperature"] = 30 }));
        Assert.That(ex!.Message, Does.Contain("Humidity"));
    }

    [Test]
    public void NonFiniteInput_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            CreateEngine().Infer(new Dictionary<string, double> { ["Temperature"] = double.NaN, ["Humidity"] = 50 }));
    }

    [Test]
    public void RuleUsingUnregisteredVariable_Throws()
    {
        var (t, h, f) = CreateVariables();
        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(t)
            .AddOutputVariable(f)
            .AddRule(FuzzyRule.If(h.Is("High")).Then(f.Is("Fast")));

        Assert.Throws<InvalidOperationException>(() =>
            engine.Infer(new Dictionary<string, double> { ["Temperature"] = 30 }));
    }

    [Test]
    public void RuleUsingUnknownOutputSet_Throws()
    {
        var (t, _, f) = CreateVariables();
        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(t)
            .AddOutputVariable(f)
            .AddRule(FuzzyRule.If(t.Is("High")).Then(f.Is("Turbo")));

        Assert.Throws<InvalidOperationException>(() =>
            engine.Infer(new Dictionary<string, double> { ["Temperature"] = 30 }));
    }

    [Test]
    public void OutputRange_OutsideZeroToOneHundred_IsHonoured()
    {
        var error = new FuzzyVariable("Error", -10, 10)
            .Add("Negative", new LeftShoulderFunction(-10, 0))
            .Add("Positive", new RightShoulderFunction(0, 10));
        var steering = new FuzzyVariable("Steering", -1, 1)
            .Add("Left", new LeftShoulderFunction(-1, 0))
            .Add("Right", new RightShoulderFunction(0, 1));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(error)
            .AddOutputVariable(steering)
            .AddRule(FuzzyRule.If(error.Is("Negative")).Then(steering.Is("Right")))
            .AddRule(FuzzyRule.If(error.Is("Positive")).Then(steering.Is("Left")));

        var right = engine.InferSingle(new Dictionary<string, double> { ["Error"] = -8 }, "Steering");
        var left = engine.InferSingle(new Dictionary<string, double> { ["Error"] = 8 }, "Steering");

        Assert.That(right, Is.GreaterThan(0).And.LessThanOrEqualTo(1));
        Assert.That(left, Is.LessThan(0).And.GreaterThanOrEqualTo(-1));
        Assert.That(left, Is.EqualTo(-right).Within(1e-9));
    }

    [Test]
    public void TrapezoidalOutput_PlateauIsPreserved()
    {
        var input = new FuzzyVariable("In").Add("On", new RightShoulderFunction(0, 1));
        var price = new FuzzyVariable("Price")
            .Add("Mid", new TrapezoidalFunction(1000, 2000, 4000, 5000));

        var engine = new FuzzyInferenceEngine { Resolution = 400 }
            .AddInputVariable(input)
            .AddOutputVariable(price)
            .AddRule(FuzzyRule.If(input.Is("On")).Then(price.Is("Mid")));
        var inputs = new Dictionary<string, double> { ["In"] = 1 };

        engine.DefuzzificationMethod = DefuzzificationMethod.Centroid;
        Assert.That(engine.InferSingle(inputs, "Price"), Is.EqualTo(3000).Within(1));

        engine.DefuzzificationMethod = DefuzzificationMethod.SmallestOfMaximum;
        Assert.That(engine.InferSingle(inputs, "Price"), Is.EqualTo(2000).Within(1));

        engine.DefuzzificationMethod = DefuzzificationMethod.LargestOfMaximum;
        Assert.That(engine.InferSingle(inputs, "Price"), Is.EqualTo(4000).Within(1));
    }

    [Test]
    public void ShoulderInput_BeyondDomain_StillFires()
    {
        var (t, _, f) = CreateVariables();
        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(t)
            .AddOutputVariable(f)
            .AddRule(FuzzyRule.If(t.Is("Low")).Then(f.Is("Slow")))
            .AddRule(FuzzyRule.If(t.Is("High")).Then(f.Is("Fast")));

        var result = engine.InferSingle(new Dictionary<string, double> { ["Temperature"] = -20 }, "FanSpeed");
        Assert.That(result, Is.LessThan(30));
    }

    [Test]
    public void NoRulesFire_ReturnsMidpointOfRange()
    {
        var input = new FuzzyVariable("In").Add("Mid", new TriangularFunction(0, 5, 10));
        var output = new FuzzyVariable("Out", 20, 40).Add("Any", new TriangularFunction(20, 30, 40));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(input)
            .AddOutputVariable(output)
            .AddRule(FuzzyRule.If(input.Is("Mid")).Then(output.Is("Any")));

        Assert.That(engine.InferSingle(new Dictionary<string, double> { ["In"] = 50 }, "Out"), Is.EqualTo(30));
    }

    [Test]
    public void NoRulesFire_ReturnsDefaultValueWhenSet()
    {
        var input = new FuzzyVariable("In").Add("Mid", new TriangularFunction(0, 5, 10));
        var output = new FuzzyVariable("Out", 20, 40) { DefaultValue = 20 }
            .Add("Any", new TriangularFunction(20, 30, 40));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(input)
            .AddOutputVariable(output)
            .AddRule(FuzzyRule.If(input.Is("Mid")).Then(output.Is("Any")));

        Assert.That(engine.InferSingle(new Dictionary<string, double> { ["In"] = 50 }, "Out"), Is.EqualTo(20));
    }

    [Test]
    public void RuleWeight_ShiftsResult()
    {
        var (t, _, f) = CreateVariables();
        FuzzyInferenceEngine Build(double fastWeight) => new FuzzyInferenceEngine()
            .AddInputVariable(t)
            .AddOutputVariable(f)
            .AddRule(FuzzyRule.If(t.Is("Low")).Then(f.Is("Slow")))
            .AddRule(FuzzyRule.If(t.Is("High")).Then(f.Is("Fast"), fastWeight));

        var inputs = new Dictionary<string, double> { ["Temperature"] = 22.5 };
        var full = Build(1.0).InferSingle(inputs, "FanSpeed");
        var reduced = Build(0.2).InferSingle(inputs, "FanSpeed");

        Assert.That(reduced, Is.LessThan(full));
    }

    [Test]
    public void ProductImplication_DiffersFromMinimum()
    {
        var input = new FuzzyVariable("In").Add("On", new RightShoulderFunction(0, 1));
        var output = new FuzzyVariable("Out").Add("Skewed", new TriangularFunction(0, 10, 100));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(input)
            .AddOutputVariable(output)
            .AddRule(FuzzyRule.If(input.Is("On")).Then(output.Is("Skewed")));
        var inputs = new Dictionary<string, double> { ["In"] = 0.5 };

        var clipped = engine.InferSingle(inputs, "Out");
        engine.Implication = ImplicationMethod.Product;
        var scaled = engine.InferSingle(inputs, "Out");

        // scaling keeps the original triangle's shape so its centroid (a+b+c)/3
        Assert.That(scaled, Is.EqualTo(110.0 / 3).Within(0.5));
        Assert.That(clipped, Is.Not.EqualTo(scaled).Within(0.5));
    }

    [Test]
    public void AndOperator_IsConfigurable()
    {
        var engine = CreateEngine();
        var inputs = new Dictionary<string, double> { ["Temperature"] = 30, ["Humidity"] = 70 };

        var withMin = engine.InferSingle(inputs, "FanSpeed");
        engine.AndOperator = FuzzyOperators.And_Product;
        var withProduct = engine.InferSingle(inputs, "FanSpeed");

        Assert.That(withProduct, Is.Not.EqualTo(withMin));
    }

    [Test]
    public void ReadmeExample_Works()
    {
        var temperature = new FuzzyVariable("Temperature")
            .Add("Cold", new LeftShoulderFunction(5, 15))
            .Add("Warm", new TriangularFunction(10, 20, 30))
            .Add("Hot", new RightShoulderFunction(25, 35));

        var humidity = new FuzzyVariable("Humidity")
            .Add("Low", new LeftShoulderFunction(30, 60))
            .Add("High", new RightShoulderFunction(50, 80));

        var fanSpeed = new FuzzyVariable("FanSpeed", 0, 100)
            .Add("Slow", new LeftShoulderFunction(20, 50))
            .Add("Medium", new TriangularFunction(30, 50, 70))
            .Add("Fast", new RightShoulderFunction(50, 80));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(temperature)
            .AddInputVariable(humidity)
            .AddOutputVariable(fanSpeed)
            .AddRule(FuzzyRule.If(temperature.Is("Cold")).Then(fanSpeed.Is("Slow")))
            .AddRule(FuzzyRule.If(temperature.Is("Warm") & !humidity.Is("High")).Then(fanSpeed.Is("Medium")))
            .AddRule(FuzzyRule.If(temperature.Is("Hot") | humidity.Is("High")).Then(fanSpeed.Is("Fast")))
            .AddRule(FuzzyRule.If(temperature.Is("Warm") & humidity.Is("High")).Then(fanSpeed.Is("Fast"), weight: 0.5));

        var result = engine.Infer(new Dictionary<string, double>
        {
            ["Temperature"] = 28,
            ["Humidity"] = 70
        });

        Assert.That(result["FanSpeed"], Is.GreaterThan(50).And.LessThan(100));
    }

    [Test]
    public void InvalidResolution_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateEngine().Infer(new Dictionary<string, double> { ["Temperature"] = 30, ["Humidity"] = 70 }, resolution: 0));
    }
}
