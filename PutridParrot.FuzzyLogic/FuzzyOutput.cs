namespace PutridParrot.FuzzyLogic;

/// <summary>
/// Represents a fuzzy output with a triangular membership function and firing strength
/// </summary>
public class FuzzyOutput
{
    /// <summary>The left base of the triangle</summary>
    public double Start { get; set; }

    /// <summary>The x value of the triangle's peak</summary>
    public double Peak { get; set; }

    /// <summary>The right base of the triangle</summary>
    public double End { get; set; }

    /// <summary>The firing strength [0, 1], i.e. the height the triangle is clipped at</summary>
    public double Degree { get; set; }

    /// <summary>
    /// Gets the membership value at a given x coordinate (clipped by degree)
    /// </summary>
    public double GetMembership(double x)
    {
        if (x < Start || x > End)
            return 0;

        double mu;
        if (x == Peak)
            mu = 1;
        else if (x < Peak)
            mu = (x - Start) / (Peak - Start);
        else
            mu = (End - x) / (End - Peak);

        return Math.Max(0, Math.Min(mu, Degree));
    }

    /// <summary>
    /// Validates the fuzzy output parameters
    /// </summary>
    public bool IsValid() =>
        double.IsFinite(Start) && double.IsFinite(Peak) && double.IsFinite(End) &&
        Start <= Peak && Peak <= End && Degree >= 0 && Degree <= 1;
}
