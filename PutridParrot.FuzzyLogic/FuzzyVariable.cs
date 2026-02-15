namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Fuzzy variables are the inputs and outputs of our fuzzy system, they're ways
/// to put human-readable names to a collections of sets
/// </summary>
/// <param name="name"></param>
public class FuzzyVariable(string name)
{
    public string Name { get; } = name;
    public List<FuzzySet> Sets { get; } = new();

    public FuzzyVariable Add(FuzzySet set)
    {
        Sets.Add(set);
        return this;
    }

    /// <summary>
    /// Fizzify's the crisp value 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public Dictionary<string, double> Fuzzify(double value) =>
        Sets.ToDictionary(s => s.Name, s => s.MembershipFunction.GetMembership(value));
}


public class FuzzyOutput
{
    public double Start { get; set; }     // Left base of triangle
    public double Peak { get; set; }      // Peak of triangle
    public double End { get; set; }       // Right base of triangle
    public double Degree { get; set; }    // Firing strength (clipped height)
}

/// <summary>
/// var outputs = new List<FuzzyOutput>
/// {
///    new FuzzyOutput { Start = 0, Peak = 50, End = 100, Degree = 0.6 },
///    new FuzzyOutput { Start = 50, Peak = 75, End = 100, Degree = 0.3 }
///  };
///  double crispValue = DefuzzifyCentroid(outputs);
///  Console.WriteLine($"Defuzzified output: {crispValue:F2}");
///</summary>
public static class Defuzzification
{
    public static double DefuzzifyCentroid(List<FuzzyOutput> outputs, int resolution = 100)
    {
        var numerator = 0.0;
        var denominator = 0.0;

        foreach (var output in outputs)
        {
            var step = (output.End - output.Start) / resolution;

            for (int i = 0; i <= resolution; i++)
            {
                var x = output.Start + i * step;
                double mu;

                if (x <= output.Peak)
                    mu = (x - output.Start) / (output.Peak - output.Start);
                else
                    mu = (output.End - x) / (output.End - output.Peak);

                mu = Math.Max(0, Math.Min(mu, output.Degree)); // Clip to firing strength

                numerator += x * mu;
                denominator += mu;
            }
        }

        return denominator == 0 ? 0 : numerator / denominator;
    }
}