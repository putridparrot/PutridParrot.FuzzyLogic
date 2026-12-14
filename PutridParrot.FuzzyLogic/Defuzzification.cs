namespace PutridParrot.FuzzyLogic;

/// <summary>
/// The defuzzification methods available for converting a fuzzy output to a crisp value
/// </summary>
public enum DefuzzificationMethod
{
    /// <summary>Centre of gravity/area of the aggregated output</summary>
    Centroid,
    /// <summary>The x value that divides the area under the aggregated output in half</summary>
    Bisector,
    /// <summary>The average of the x values where the aggregated output is maximum</summary>
    MeanOfMaximum,
    /// <summary>The smallest x value where the aggregated output is maximum</summary>
    SmallestOfMaximum,
    /// <summary>The largest x value where the aggregated output is maximum</summary>
    LargestOfMaximum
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
    private const double TieTolerance = 1e-9;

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
    /// <param name="resolution">Number of sample intervals (higher = more accurate but slower)</param>
    /// <param name="aggregation">Method to combine overlapping membership functions</param>
    /// <returns>The crisp defuzzified value</returns>
    /// <exception cref="ArgumentException">Thrown when outputs list is null, empty or contains invalid outputs</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when resolution &lt;= 0</exception>
    public static double Centroid(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max) =>
        Defuzzify(outputs, DefuzzificationMethod.Centroid, resolution, aggregation);

    /// <summary>
    /// Bisector defuzzification method - finds the x value that divides the area under the curve in half
    /// </summary>
    public static double Bisector(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max) =>
        Defuzzify(outputs, DefuzzificationMethod.Bisector, resolution, aggregation);

    /// <summary>
    /// Mean of Maximum (MOM) defuzzification - returns the average of x values where membership is maximum
    /// </summary>
    public static double MeanOfMaximum(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max) =>
        Defuzzify(outputs, DefuzzificationMethod.MeanOfMaximum, resolution, aggregation);

    /// <summary>
    /// Smallest of Maximum (SOM) defuzzification - returns the smallest x value where membership is maximum
    /// </summary>
    public static double SmallestOfMaximum(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max) =>
        Defuzzify(outputs, DefuzzificationMethod.SmallestOfMaximum, resolution, aggregation);

    /// <summary>
    /// Largest of Maximum (LOM) defuzzification - returns the largest x value where membership is maximum
    /// </summary>
    public static double LargestOfMaximum(List<FuzzyOutput> outputs, int resolution = 100, AggregationMethod aggregation = AggregationMethod.Max) =>
        Defuzzify(outputs, DefuzzificationMethod.LargestOfMaximum, resolution, aggregation);

    /// <summary>
    /// Legacy method for backward compatibility
    /// </summary>
    [Obsolete("Use Centroid method instead")]
    public static double DefuzzifyCentroid(List<FuzzyOutput> outputs, int resolution = 100) =>
        Centroid(outputs, resolution);

    /// <summary>
    /// Aggregates the fuzzy outputs and defuzzifies them using the given method
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when outputs list is null, empty or contains invalid outputs</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when resolution &lt;= 0</exception>
    public static double Defuzzify(
        List<FuzzyOutput> outputs,
        DefuzzificationMethod method,
        int resolution = 100,
        AggregationMethod aggregation = AggregationMethod.Max)
    {
        if (outputs == null || outputs.Count == 0)
            throw new ArgumentException("Outputs list cannot be null or empty.", nameof(outputs));
        if (outputs.Any(o => o == null || !o.IsValid()))
            throw new ArgumentException("One or more fuzzy outputs have invalid parameters.", nameof(outputs));

        var min = outputs.Min(o => o.Start);
        var max = outputs.Max(o => o.End);

        return Defuzzify(x => AggregateOutputs(outputs, x, aggregation), min, max, method, resolution);
    }

    /// <summary>
    /// Defuzzifies an arbitrary (aggregated) membership curve by sampling it across [min, max].
    /// If the curve is zero everywhere the midpoint of [min, max] is returned.
    /// </summary>
    /// <param name="membership">The aggregated membership curve</param>
    /// <param name="min">Start of the domain to sample</param>
    /// <param name="max">End of the domain to sample</param>
    /// <param name="method">The defuzzification method</param>
    /// <param name="resolution">Number of sample intervals, resolution + 1 points are sampled</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when resolution &lt;= 0</exception>
    /// <exception cref="ArgumentException">Thrown when min/max are not finite or min &gt; max</exception>
    public static double Defuzzify(
        Func<double, double> membership,
        double min,
        double max,
        DefuzzificationMethod method,
        int resolution = 100)
    {
        if (membership == null)
            throw new ArgumentNullException(nameof(membership));
        if (resolution <= 0)
            throw new ArgumentOutOfRangeException(nameof(resolution), resolution, "Resolution must be greater than zero.");
        if (!double.IsFinite(min) || !double.IsFinite(max) || min > max)
            throw new ArgumentException($"Invalid domain [{min}, {max}].");

        var step = (max - min) / resolution;
        var xs = new double[resolution + 1];
        var mus = new double[resolution + 1];
        for (var i = 0; i <= resolution; i++)
        {
            xs[i] = min + i * step;
            mus[i] = membership(xs[i]);
        }

        var midpoint = (min + max) / 2;
        return method switch
        {
            DefuzzificationMethod.Centroid => Centroid(xs, mus, midpoint),
            DefuzzificationMethod.Bisector => Bisector(xs, mus, midpoint),
            DefuzzificationMethod.MeanOfMaximum => OfMaximum(xs, mus, midpoint, m => m.Average()),
            DefuzzificationMethod.SmallestOfMaximum => OfMaximum(xs, mus, midpoint, m => m.First()),
            DefuzzificationMethod.LargestOfMaximum => OfMaximum(xs, mus, midpoint, m => m.Last()),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unknown defuzzification method.")
        };
    }

    /// <summary>
    /// Combines an accumulated membership value with another using the aggregation method
    /// </summary>
    public static double Aggregate(double accumulated, double mu, AggregationMethod method) =>
        method switch
        {
            AggregationMethod.Max => Math.Max(accumulated, mu),
            AggregationMethod.Sum => accumulated + mu,
            AggregationMethod.ProbabilisticSum => accumulated + mu - accumulated * mu,
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unknown aggregation method.")
        };

    private static double AggregateOutputs(List<FuzzyOutput> outputs, double x, AggregationMethod method)
    {
        var result = 0.0;
        foreach (var output in outputs)
            result = Aggregate(result, output.GetMembership(x), method);
        return result;
    }

    private static double Centroid(double[] xs, double[] mus, double fallback)
    {
        var numerator = 0.0;
        var denominator = 0.0;
        for (var i = 0; i < xs.Length; i++)
        {
            numerator += xs[i] * mus[i];
            denominator += mus[i];
        }

        return denominator == 0 ? fallback : numerator / denominator;
    }

    private static double Bisector(double[] xs, double[] mus, double fallback)
    {
        var totalArea = mus.Sum();
        if (totalArea == 0)
            return fallback;

        var halfArea = totalArea / 2;
        var accumulatedArea = 0.0;
        for (var i = 0; i < xs.Length; i++)
        {
            accumulatedArea += mus[i];
            if (accumulatedArea >= halfArea)
                return xs[i];
        }

        return xs[^1];
    }

    private static double OfMaximum(double[] xs, double[] mus, double fallback, Func<List<double>, double> select)
    {
        var maxMu = mus.Max();
        if (maxMu <= 0)
            return fallback;

        var maxima = new List<double>();
        for (var i = 0; i < xs.Length; i++)
        {
            if (mus[i] >= maxMu - TieTolerance)
                maxima.Add(xs[i]);
        }

        return select(maxima);
    }
}
