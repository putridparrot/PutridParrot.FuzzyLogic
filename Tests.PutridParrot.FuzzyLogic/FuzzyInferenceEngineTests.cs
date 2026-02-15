using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class FuzzyInferenceEngineTests
{
    [Test]
    public void InferenceEngine_SimpleTemperatureFanSpeedControl_Works()
    {
        // Setup input variable
        var temperature = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)))
            .Add(new FuzzySet("Warm", new TriangularFunction(10, 20, 30)))
            .Add(new FuzzySet("Hot", new TriangularFunction(25, 40, 40)));

        // Setup output variable
        var fanSpeed = new FuzzyVariable("FanSpeed")
            .Add(new FuzzySet("Low", new TriangularFunction(0, 0, 50)))
            .Add(new FuzzySet("Medium", new TriangularFunction(30, 50, 70)))
            .Add(new FuzzySet("High", new TriangularFunction(60, 100, 100)));

        // Create inference engine
        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(temperature)
            .AddOutputVariable(fanSpeed)
            .AddRule(new FuzzyRule("Cold", "Low"))
            .AddRule(new FuzzyRule("Warm", "Medium"))
            .AddRule(new FuzzyRule("Hot", "High"));

        // Test with warm temperature
        var inputs = new Dictionary<string, double> { { "Temperature", 22.0 } };
        var outputs = engine.Infer(inputs);

        Assert.That(outputs.ContainsKey("FanSpeed"), Is.True);
        Assert.That(outputs["FanSpeed"], Is.GreaterThan(0));
        Assert.That(outputs["FanSpeed"], Is.LessThan(100));
    }

    [Test]
    public void InferenceEngine_WithColdTemperature_ProducesLowFanSpeed()
    {
        var temperature = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)))
            .Add(new FuzzySet("Hot", new TriangularFunction(25, 40, 40)));

        var fanSpeed = new FuzzyVariable("FanSpeed")
            .Add(new FuzzySet("Low", new TriangularFunction(0, 0, 50)))
            .Add(new FuzzySet("High", new TriangularFunction(60, 100, 100)));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(temperature)
            .AddOutputVariable(fanSpeed)
            .AddRule(new FuzzyRule("Cold", "Low"))
            .AddRule(new FuzzyRule("Hot", "High"));

        var inputs = new Dictionary<string, double> { { "Temperature", 5.0 } };
        var result = engine.InferSingle(inputs, "FanSpeed");

        Assert.That(result, Is.LessThan(50));
    }

    [Test]
    public void InferenceEngine_WithHotTemperature_ProducesHighFanSpeed()
    {
        var temperature = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)))
            .Add(new FuzzySet("Hot", new TriangularFunction(25, 40, 40)));

        var fanSpeed = new FuzzyVariable("FanSpeed")
            .Add(new FuzzySet("Low", new TriangularFunction(0, 0, 50)))
            .Add(new FuzzySet("High", new TriangularFunction(60, 100, 100)));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(temperature)
            .AddOutputVariable(fanSpeed)
            .AddRule(new FuzzyRule("Cold", "Low"))
            .AddRule(new FuzzyRule("Hot", "High"));

        var inputs = new Dictionary<string, double> { { "Temperature", 35.0 } };
        var result = engine.InferSingle(inputs, "FanSpeed");

        Assert.That(result, Is.GreaterThan(50));
    }

    [Test]
    public void InferenceEngine_WithNullInputVariable_ThrowsArgumentNullException()
    {
        var engine = new FuzzyInferenceEngine();

        Assert.Throws<ArgumentNullException>(() => engine.AddInputVariable(null!));
    }

    [Test]
    public void InferenceEngine_WithNullOutputVariable_ThrowsArgumentNullException()
    {
        var engine = new FuzzyInferenceEngine();

        Assert.Throws<ArgumentNullException>(() => engine.AddOutputVariable(null!));
    }

    [Test]
    public void InferenceEngine_WithNullRule_ThrowsArgumentNullException()
    {
        var engine = new FuzzyInferenceEngine();

        Assert.Throws<ArgumentNullException>(() => engine.AddRule(null!));
    }

    [Test]
    public void InferenceEngine_WithEmptyInputs_ThrowsArgumentException()
    {
        var engine = new FuzzyInferenceEngine()
            .AddOutputVariable(new FuzzyVariable("Output"));

        var inputs = new Dictionary<string, double>();

        Assert.Throws<ArgumentException>(() => engine.Infer(inputs));
    }

    [Test]
    public void InferenceEngine_WithUnknownOutputVariable_ThrowsArgumentException()
    {
        var temperature = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(temperature);

        var inputs = new Dictionary<string, double> { { "Temperature", 10.0 } };

        Assert.Throws<ArgumentException>(() => engine.InferSingle(inputs, "UnknownVariable"));
    }

    [Test]
    public void InferenceEngine_ReturnsCorrectProperties()
    {
        var temperature = new FuzzyVariable("Temperature");
        var fanSpeed = new FuzzyVariable("FanSpeed");
        var rule = new FuzzyRule("Cold", "Low");

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(temperature)
            .AddOutputVariable(fanSpeed)
            .AddRule(rule);

        Assert.That(engine.InputVariables.Count, Is.EqualTo(1));
        Assert.That(engine.OutputVariables.Count, Is.EqualTo(1));
        Assert.That(engine.Rules.Count, Is.EqualTo(1));
    }

    [Test]
    public void InferenceEngine_AddRules_AddsMultipleRules()
    {
        var rules = new List<FuzzyRule>
        {
            new("Cold", "Low"),
            new("Warm", "Medium"),
            new("Hot", "High")
        };

        var engine = new FuzzyInferenceEngine()
            .AddRules(rules);

        Assert.That(engine.Rules.Count, Is.EqualTo(3));
    }
}
