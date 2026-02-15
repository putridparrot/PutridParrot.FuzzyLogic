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
    /// Fuzzifies the crisp value by computing membership degrees across all fuzzy sets
    /// </summary>
    /// <param name="value">The crisp input value to fuzzify</param>
    /// <returns>A dictionary mapping set names to their membership degrees</returns>
    /// <exception cref="InvalidOperationException">Thrown when the variable has no fuzzy sets</exception>
    public Dictionary<string, double> Fuzzify(double value)
    {
        if (Sets.Count == 0)
            throw new InvalidOperationException($"Cannot fuzzify variable '{Name}' with no fuzzy sets.");
        
        return Sets.ToDictionary(s => s.Name, s => s.MembershipFunction.GetMembership(value));
    }

    /// <summary>
    /// Gets a fuzzy set by name
    /// </summary>
    /// <param name="setName">The name of the fuzzy set to retrieve</param>
    /// <returns>The fuzzy set with the specified name</returns>
    /// <exception cref="ArgumentException">Thrown when no set with the given name exists</exception>
    public FuzzySet GetSet(string setName)
    {
        var set = Sets.FirstOrDefault(s => s.Name == setName);
        if (set == null)
            throw new ArgumentException($"Fuzzy set '{setName}' not found in variable '{Name}'.", nameof(setName));
        return set;
    }
}


/// <summary>
/// Represents a fuzzy output with a triangular membership function and firing strength
/// </summary>
public class FuzzyOutput
{
    public double Start { get; set; }     // Left base of triangle
    public double Peak { get; set; }      // Peak of triangle
    public double End { get; set; }       // Right base of triangle
    public double Degree { get; set; }    // Firing strength (clipped height)

    /// <summary>
    /// Gets the membership value at a given x coordinate (clipped by degree)
    /// </summary>
    public double GetMembership(double x)
    {
        if (x <= Start || x >= End) return 0;
        
        double mu;
        if (x <= Peak)
            mu = (Peak - Start) == 0 ? 0 : (x - Start) / (Peak - Start);
        else
            mu = (End - Peak) == 0 ? 0 : (End - x) / (End - Peak);

        return Math.Max(0, Math.Min(mu, Degree));
    }

    /// <summary>
    /// Validates the fuzzy output parameters
    /// </summary>
    public bool IsValid() => Start <= Peak && Peak <= End && Degree >= 0 && Degree <= 1;
}

/// <summary>
/// Provides defuzzification methods to convert fuzzy outputs to crisp values
/// </summary>
/// <example>
/// var outputs = new List&lt;FuzzyOutput&gt;
/// {
///    new FuzzyOutput { Start = 0, Peak = 50, End = 100, Degree = 0.6 },
///    new FuzzyOutput { Start = 50, Peak = 75, End = 100, Degree = 0.3 }
/// };
/// double crispValue = Defuzzification.Centroid(outputs);
/// Console.WriteLine($"Defuzzified output: {crispValue:F2}");
/// </example>
public static class Defuzzification
{
    /// <summary>
    /// Defuzzification aggregation method
    /// </summary>
    public enum AggregationMethod
    {
        /// <summary>Takes the maximum membership value at each point</summary>
        Max,
        /// <summary>Sums membership values at each point</summary>
        Sum,
        /// <summary>Takes the probabilistic sum (a + b - a*b)</summary>
        ProbabilisticSum
    }

    /// <summary>
    /// Centroid (Center of Gravity/Center of Area) defuzzification method with proper aggregation
    /// </summary>
    /// <param name="outputs">List of fuzzy outputs to defuzzify</param>
    /// <param name="resolution">Number of sample points (higher = more accurate but slower)</param>
    /// <param name="aggregation">Method to combine overlapping membership functions</param>
    /// <returns>The crisp defuzzified value</returns>
    /// <exception cref="ArgumentException">Thrown when outputs list is null or empty</exception>
    public static double Centroid(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max)
    {
        if (outputs == null || outputs.Count == 0)
            throw new ArgumentException("Outputs list cannot be null or empty.", nameof(outputs));

        if (outputs.Any(o => !o.IsValid()))
            throw new ArgumentException("One or more fuzzy outputs have invalid parameters.", nameof(outputs));

        var min = outputs.Min(o => o.Start);
        var max = outputs.Max(o => o.End);
        var step = (max - min) / resolution;

        var numerator = 0.0;
        var denominator = 0.0;

        for (int i = 0; i <= resolution; i++)
        {
            var x = min + i * step;
            var aggregatedMu = AggregateOutputs(outputs, x, aggregation);

            numerator += x * aggregatedMu;
            denominator += aggregatedMu;
        }

        return denominator == 0 ? (min + max) / 2 : numerator / denominator;
    }

    /// <summary>
    /// Bisector defuzzification method - finds the x value that divides the area under the curve in half
    /// </summary>
    public static double Bisector(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max)
    {
        if (outputs == null || outputs.Count == 0)
            throw new ArgumentException("Outputs list cannot be null or empty.", nameof(outputs));

        var min = outputs.Min(o => o.Start);
        var max = outputs.Max(o => o.End);
        var step = (max - min) / resolution;

        var totalArea = 0.0;
        var areas = new double[resolution + 1];

        for (int i = 0; i <= resolution; i++)
        {
            var x = min + i * step;
            areas[i] = AggregateOutputs(outputs, x, aggregation);
            totalArea += areas[i];
        }

        if (totalArea == 0) return (min + max) / 2;

        var halfArea = totalArea / 2;
        var accumulatedArea = 0.0;

        for (int i = 0; i <= resolution; i++)
        {
            accumulatedArea += areas[i];
            if (accumulatedArea >= halfArea)
                return min + i * step;
        }

        return max;
    }

    /// <summary>
    /// Mean of Maximum (MOM) defuzzification - returns the average of x values where membership is maximum
    /// </summary>
    public static double MeanOfMaximum(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max)
    {
        if (outputs == null || outputs.Count == 0)
            throw new ArgumentException("Outputs list cannot be null or empty.", nameof(outputs));

        var min = outputs.Min(o => o.Start);
        var max = outputs.Max(o => o.End);
        var step = (max - min) / resolution;

        var maxMu = 0.0;
        var maxValues = new List<double>();

        for (int i = 0; i <= resolution; i++)
        {
            var x = min + i * step;
            var mu = AggregateOutputs(outputs, x, aggregation);

            if (mu > maxMu)
            {
                maxMu = mu;
                maxValues.Clear();
                maxValues.Add(x);
            }
            else if (Math.Abs(mu - maxMu) < 0.0001 && mu > 0)
            {
                maxValues.Add(x);
            }
        }

        return maxValues.Count > 0 ? maxValues.Average() : (min + max) / 2;
    }

    /// <summary>
    /// Smallest of Maximum (SOM) defuzzification - returns the smallest x value where membership is maximum
    /// </summary>
    public static double SmallestOfMaximum(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max)
    {
        if (outputs == null || outputs.Count == 0)
            throw new ArgumentException("Outputs list cannot be null or empty.", nameof(outputs));

        var min = outputs.Min(o => o.Start);
        var max = outputs.Max(o => o.End);
        var step = (max - min) / resolution;

        var maxMu = 0.0;
        var smallestMax = max;

        for (int i = 0; i <= resolution; i++)
        {
            var x = min + i * step;
            var mu = AggregateOutputs(outputs, x, aggregation);

            if (mu > maxMu)
            {
                maxMu = mu;
                smallestMax = x;
            }
        }

        return maxMu > 0 ? smallestMax : (min + max) / 2;
    }

    /// <summary>
    /// Largest of Maximum (LOM) defuzzification - returns the largest x value where membership is maximum
    /// </summary>
    public static double LargestOfMaximum(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max)
    {
        if (outputs == null || outputs.Count == 0)
            throw new ArgumentException("Outputs list cannot be null or empty.", nameof(outputs));

        var min = outputs.Min(o => o.Start);
        var max = outputs.Max(o => o.End);
        var step = (max - min) / resolution;

        var maxMu = 0.0;
        var largestMax = min;

        for (int i = 0; i <= resolution; i++)
        {
            var x = min + i * step;
            var mu = AggregateOutputs(outputs, x, aggregation);

            if (mu >= maxMu)
            {
                maxMu = mu;
                largestMax = x;
            }
        }

        return maxMu > 0 ? largestMax : (min + max) / 2;
    }

    /// <summary>
    /// Legacy method for backward compatibility
    /// </summary>
    [Obsolete("Use Centroid method instead")]
    public static double DefuzzifyCentroid(List<FuzzyOutput> outputs, int resolution = 100) => 
        Centroid(outputs, resolution);

    private static double AggregateOutputs(List<FuzzyOutput> outputs, double x, AggregationMethod method)
    {
        return method switch
        {
            AggregationMethod.Max => outputs.Max(o => o.GetMembership(x)),
            AggregationMethod.Sum => outputs.Sum(o => o.GetMembership(x)),
            AggregationMethod.ProbabilisticSum => outputs
                .Select(o => o.GetMembership(x))
                .Aggregate(0.0, (acc, mu) => acc + mu - (acc * mu)),
            _ => throw new ArgumentException($"Unknown aggregation method: {method}")
        };
    }
}