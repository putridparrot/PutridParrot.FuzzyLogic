using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

/// <summary>
/// Comprehensive examples demonstrating various fuzzy logic scenarios
/// </summary>
public class FuzzyLogicExamples
{
    [Test]
    public void Example_SimpleTemperatureFanControl()
    {
        // Define input: Temperature
        var temperature = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 20)))
            .Add(new FuzzySet("Warm", new TriangularFunction(15, 25, 35)))
            .Add(new FuzzySet("Hot", new TriangularFunction(30, 40, 40)));

        // Define output: Fan Speed
        var fanSpeed = new FuzzyVariable("FanSpeed")
            .Add(new FuzzySet("Low", new TriangularFunction(0, 0, 50)))
            .Add(new FuzzySet("Medium", new TriangularFunction(25, 50, 75)))
            .Add(new FuzzySet("High", new TriangularFunction(50, 100, 100)));

        // Create inference engine with rules
        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(temperature)
            .AddOutputVariable(fanSpeed)
            .AddRule(new FuzzyRule("Cold", "Low"))
            .AddRule(new FuzzyRule("Warm", "Medium"))
            .AddRule(new FuzzyRule("Hot", "High"));

        // Infer fan speed for a given temperature
        var inputs = new Dictionary<string, double> { { "Temperature", 27.0 } };
        var outputs = engine.Infer(inputs);

        Console.WriteLine($"Temperature: 27°C ? Fan Speed: {outputs["FanSpeed"]:F2}%");
        Assert.That(outputs["FanSpeed"], Is.GreaterThan(0));
    }

    [Test]
    public void Example_ManualDefuzzification()
    {
        // Create fuzzy outputs manually
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 0, Peak = 30, End = 60, Degree = 0.7 },
            new() { Start = 40, Peak = 70, End = 100, Degree = 0.4 }
        };

        // Try different defuzzification methods
        var centroid = Defuzzification.Centroid(outputs);
        var meanOfMax = Defuzzification.MeanOfMaximum(outputs);
        var bisector = Defuzzification.Bisector(outputs);

        Console.WriteLine($"Centroid: {centroid:F2}");
        Console.WriteLine($"Mean of Maximum: {meanOfMax:F2}");
        Console.WriteLine($"Bisector: {bisector:F2}");

        Assert.That(centroid, Is.GreaterThan(0));
    }

    [Test]
    public void Example_TrapezoidalMembershipFunctions()
    {
        // Using trapezoidal functions for more realistic modeling
        var service = new FuzzyVariable("ServiceQuality")
            .Add(new FuzzySet("Poor", new TrapezoidalFunction(0, 0, 2, 5)))
            .Add(new FuzzySet("Good", new TrapezoidalFunction(3, 5, 7, 9)))
            .Add(new FuzzySet("Excellent", new TrapezoidalFunction(7, 9, 10, 10)));

        var tip = new FuzzyVariable("Tip")
            .Add(new FuzzySet("Low", new TrapezoidalFunction(0, 0, 5, 10)))
            .Add(new FuzzySet("Medium", new TrapezoidalFunction(5, 10, 15, 20)))
            .Add(new FuzzySet("High", new TrapezoidalFunction(15, 20, 25, 25)));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(service)
            .AddOutputVariable(tip)
            .AddRule(new FuzzyRule("Poor", "Low"))
            .AddRule(new FuzzyRule("Good", "Medium"))
            .AddRule(new FuzzyRule("Excellent", "High"));

        var inputs = new Dictionary<string, double> { { "ServiceQuality", 8.0 } };
        var result = engine.InferSingle(inputs, "Tip");

        Console.WriteLine($"Service Quality: 8/10 ? Tip: {result:F2}%");
        Assert.That(result, Is.GreaterThan(10));
    }

    [Test]
    public void Example_GaussianMembershipFunctions()
    {
        // Using Gaussian functions for smooth transitions
        var distance = new FuzzyVariable("Distance")
            .Add(new FuzzySet("Near", new GaussianFunction(sigma: 10, center: 0)))
            .Add(new FuzzySet("Medium", new GaussianFunction(sigma: 15, center: 50)))
            .Add(new FuzzySet("Far", new GaussianFunction(sigma: 20, center: 100)));

        var power = new FuzzyVariable("Power")
            .Add(new FuzzySet("Low", new GaussianFunction(sigma: 10, center: 20)))
            .Add(new FuzzySet("Medium", new GaussianFunction(sigma: 15, center: 50)))
            .Add(new FuzzySet("High", new GaussianFunction(sigma: 10, center: 80)));

        var engine = new FuzzyInferenceEngine()
            .AddInputVariable(distance)
            .AddOutputVariable(power)
            .AddRule(new FuzzyRule("Near", "Low"))
            .AddRule(new FuzzyRule("Medium", "Medium"))
            .AddRule(new FuzzyRule("Far", "High"));

        var inputs = new Dictionary<string, double> { { "Distance", 60.0 } };
        var result = engine.InferSingle(inputs, "Power");

        Console.WriteLine($"Distance: 60m ? Power: {result:F2}%");
        Assert.That(result, Is.GreaterThan(0));
    }

    [Test]
    public void Example_MultiInputFuzzyRule()
    {
        // Complex rule with multiple inputs
        var temperature = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Hot", new TriangularFunction(25, 40, 40)));

        var humidity = new FuzzyVariable("Humidity")
            .Add(new FuzzySet("High", new TriangularFunction(60, 100, 100)));

        double tempInput = 30;
        double humidityInput = 75;

        var fanSpeed = new FuzzyVariable("FanSpeed", 0, 100)
            .Add("High", new RightShoulderFunction(50, 100));

        var rule = FuzzyRule
            .If(temperature.Is("Hot") & humidity.Is("High"))
            .Then(fanSpeed.Is("High"));

        var inputs = new Dictionary<string, double>
        {
            ["Temperature"] = tempInput,
            ["Humidity"] = humidityInput
        };
        double ruleStrength = rule.Evaluate(inputs);

        Console.WriteLine($"Rule Strength (Hot AND High): {ruleStrength:F2}");
        Assert.That(ruleStrength, Is.GreaterThan(0));
    }

    [Test]
    public void Example_FuzzyExtensions()
    {
        // Using extension methods for fuzzy operations
        double membershipA = 0.7;
        double membershipB = 0.4;

        var andResult = membershipA.FuzzyAnd(membershipB);
        var orResult = membershipA.FuzzyOr(membershipB);
        var notResult = membershipA.FuzzyNot();

        Console.WriteLine($"Fuzzy AND: {andResult}");
        Console.WriteLine($"Fuzzy OR: {orResult}");
        Console.WriteLine($"Fuzzy NOT: {notResult}");

        Assert.That(andResult, Is.EqualTo(0.4));
        Assert.That(orResult, Is.EqualTo(0.7));
        Assert.That(notResult, Is.EqualTo(0.3).Within(0.0001));
    }


    [Test]
    public void Example_DifferentAggregationMethods()
    {
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 20, Peak = 40, End = 60, Degree = 0.8 },
            new() { Start = 50, Peak = 70, End = 90, Degree = 0.6 }
        };

        var maxAgg = Defuzzification.Centroid(outputs, 
            aggregation: Defuzzification.AggregationMethod.Max);
        var sumAgg = Defuzzification.Centroid(outputs, 
            aggregation: Defuzzification.AggregationMethod.Sum);
        var probAgg = Defuzzification.Centroid(outputs, 
            aggregation: Defuzzification.AggregationMethod.ProbabilisticSum);

        Console.WriteLine($"Max Aggregation: {maxAgg:F2}");
        Console.WriteLine($"Sum Aggregation: {sumAgg:F2}");
        Console.WriteLine($"Probabilistic Sum: {probAgg:F2}");

        Assert.That(maxAgg, Is.GreaterThan(0));
        Assert.That(sumAgg, Is.GreaterThan(0));
        Assert.That(probAgg, Is.GreaterThan(0));
    }

    [Test]
    public void Example_ConvertFuzzyVariableToOutputs()
    {
        var variable = new FuzzyVariable("Speed")
            .Add(new FuzzySet("Slow", new TriangularFunction(0, 0, 50)))
            .Add(new FuzzySet("Fast", new TriangularFunction(50, 100, 100)));

        // Simulate firing strengths from rule evaluation
        var firingStrengths = new Dictionary<string, double>
        {
            { "Slow", 0.3 },
            { "Fast", 0.7 }
        };

        // Convert to fuzzy outputs for defuzzification
        var outputs = variable.ToFuzzyOutputs(firingStrengths);
        var crispValue = Defuzzification.Centroid(outputs);

        Console.WriteLine($"Defuzzified Speed: {crispValue:F2}");
        Assert.That(crispValue, Is.GreaterThan(0));
        Assert.That(outputs.Count, Is.EqualTo(2));
    }
}
