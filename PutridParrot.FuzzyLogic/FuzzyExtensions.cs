namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Extension methods for fuzzy logic operations
/// </summary>
public static class FuzzyExtensions
{
    /// <summary>
    /// Converts a FuzzyVariable's sets to FuzzyOutputs for defuzzification.
    /// Note: each set is approximated as a triangle, so plateaus (trapezoids) and curves (Gaussians)
    /// are not preserved exactly. <see cref="FuzzyInferenceEngine"/> does not use this approximation.
    /// </summary>
    /// <param name="variable">The fuzzy variable</param>
    /// <param name="firingStrengths">Dictionary mapping set names to their firing strengths</param>
    /// <param name="minX">Minimum x value for sampling, defaults to the variable's range</param>
    /// <param name="maxX">Maximum x value for sampling, defaults to the variable's range</param>
    /// <param name="resolution">Number of samples to take</param>
    /// <returns>List of fuzzy outputs ready for defuzzification</returns>
    public static List<FuzzyOutput> ToFuzzyOutputs(
        this FuzzyVariable variable,
        Dictionary<string, double> firingStrengths,
        double? minX = null,
        double? maxX = null,
        int resolution = 100)
    {
        if (variable == null)
            throw new ArgumentNullException(nameof(variable));
        if (firingStrengths == null)
            throw new ArgumentNullException(nameof(firingStrengths));
        if (resolution <= 0)
            throw new ArgumentOutOfRangeException(nameof(resolution), resolution, "Resolution must be greater than zero.");

        if (minX == null || maxX == null)
        {
            var range = variable.GetEffectiveRange();
            minX ??= range.Min;
            maxX ??= range.Max;
        }

        var outputs = new List<FuzzyOutput>();

        foreach (var set in variable.Sets)
        {
            if (firingStrengths.TryGetValue(set.Name, out var strength) && strength > 0)
            {
                var fuzzyOutput = ApproximateAsTriangular(set, strength, minX.Value, maxX.Value, resolution);
                outputs.Add(fuzzyOutput);
            }
        }

        return outputs;
    }

    /// <summary>
    /// Approximates any membership function as a triangular fuzzy output
    /// </summary>
    private static FuzzyOutput ApproximateAsTriangular(
        FuzzySet set, 
        double firingStrength, 
        double minX, 
        double maxX, 
        int resolution)
    {
        var step = (maxX - minX) / resolution;
        var peak = minX;
        var peakValue = 0.0;
        var start = minX;
        var end = maxX;
        var foundStart = false;

        for (int i = 0; i <= resolution; i++)
        {
            var x = minX + i * step;
            var mu = set.GetMembership(x);

            if (mu > peakValue)
            {
                peakValue = mu;
                peak = x;
            }

            if (!foundStart && mu > 0.001)
            {
                start = x;
                foundStart = true;
            }

            if (foundStart && mu > 0.001)
            {
                end = x;
            }
        }

        return new FuzzyOutput
        {
            Start = start,
            Peak = peak,
            End = end,
            Degree = Math.Min(firingStrength, peakValue)
        };
    }

    /// <summary>
    /// Performs fuzzy AND operation (minimum)
    /// </summary>
    public static double FuzzyAnd(this double a, double b) => Math.Min(a, b);

    /// <summary>
    /// Performs fuzzy OR operation (maximum)
    /// </summary>
    public static double FuzzyOr(this double a, double b) => Math.Max(a, b);

    /// <summary>
    /// Performs fuzzy NOT operation (complement)
    /// </summary>
    public static double FuzzyNot(this double a) => 1.0 - a;

    /// <summary>
    /// Clamps a value between 0 and 1
    /// </summary>
    public static double ClampMembership(this double value) => Math.Max(0, Math.Min(1, value));

    /// <summary>
    /// Checks if a value is a valid membership degree
    /// </summary>
    public static bool IsValidMembership(this double value) => value >= 0 && value <= 1;
}
