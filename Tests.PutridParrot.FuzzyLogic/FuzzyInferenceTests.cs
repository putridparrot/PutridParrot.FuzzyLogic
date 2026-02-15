using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class FuzzyInferenceTests
{
    // Centre of Gravity style defuzzifier
    public static double Defuzzify(
        double inputValue,
        FuzzyVariable inputVar,
        FuzzyVariable outputVar,
        List<FuzzyRule> rules)
    {
        double numerator = 0;
        double denominator = 0;

        for (var x = 0; x <= 100; x++) // sample across fan speed domain
        {
            double aggregated = 0;
            foreach (var rule in rules)
            {
                var inputStrength = rule.Apply(inputValue, inputVar);
                var outputSet = outputVar.Sets.First(s => s.Name == rule.OutputSetName);
                var outputStrength = outputSet.MembershipFunction.GetMembership(x);
                aggregated = Math.Max(aggregated, Math.Min(inputStrength, outputStrength));
            }

            numerator += x * aggregated;
            denominator += aggregated;
        }

        return denominator == 0 ? 0 : numerator / denominator;
    }

    [Test]
    public void Test1()
    {
        var temperature = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)))
            .Add(new FuzzySet("Warm", new TriangularFunction(10, 20, 30)))
            .Add(new FuzzySet("Hot", new TriangularFunction(25, 40, 40)));

        var fanSpeed = new FuzzyVariable("FanSpeed")
            .Add(new FuzzySet("Low", new TriangularFunction(0, 0, 50)))
            .Add(new FuzzySet("Medium", new TriangularFunction(30, 50, 70)))
            .Add(new FuzzySet("High", new TriangularFunction(60, 100, 100)));

        var rules = new List<FuzzyRule>
        {
            new("Cold", "Low"),
            new("Warm", "Medium"),
            new("Hot", "High")
        };

        var inputTemp = 22.0; // Real-world input
        var result = Defuzzify(inputTemp, temperature, fanSpeed, rules);
        Console.WriteLine($"Fan speed (crisp output) for temperature {inputTemp}°C: {result:F2}");
    }

    //double fuzzyAnd = Math.Min(membershipA, membershipB);
    //double fuzzyOr = Math.Max(membershipA, membershipB);


    //double tempMembership = temperatureVar.Sets.First(s => s.Name == "Hot").GetMembership(tempInput);
    //double humidityMembership = humidityVar.Sets.First(s => s.Name == "High").GetMembership(humidityInput);
    //double ruleStrength = Math.Min(tempMembership, humidityMembership); // AND logic


    [Test]
    public void Test2()
    {
        var temperature = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)))
            .Add(new FuzzySet("Warm", new TriangularFunction(10, 20, 30)))
            .Add(new FuzzySet("Hot", new TriangularFunction(25, 40, 40)));

        var humidity = new FuzzyVariable("Humidity")
            .Add(new FuzzySet("Low", new TriangularFunction(0, 0, 40)))
            .Add(new FuzzySet("Medium", new TriangularFunction(30, 50, 70)))
            .Add(new FuzzySet("High", new TriangularFunction(60, 100, 100)));
        
        double tempInput = 30;
        double humidityInput = 75;

        // Define your rule: IF Temperature IS Hot AND Humidity IS High THEN FanSpeed IS High
        var conditions = new List<(FuzzyCondition, double)>
        {
            (new FuzzyCondition(temperature, "Hot"), tempInput),
            (new FuzzyCondition(humidity, "High"), humidityInput)
        };

        var rule = new FuzzyRule1(conditions, "High", FuzzyOperators.And_Min);

        // Evaluate the rule strength
        double ruleStrength = rule.Evaluate();
        Console.WriteLine(ruleStrength);
    }
}