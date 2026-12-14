using PutridParrot.FuzzyLogic;

namespace Tests.PutridParrot.FuzzyLogic;

public class DefuzzificationValidationTests
{
    private static List<FuzzyOutput> ValidOutputs() => new()
    {
        new() { Start = 0, Peak = 50, End = 100, Degree = 1.0 }
    };

    private static readonly Func<List<FuzzyOutput>, int, double>[] Methods =
    {
        (o, r) => Defuzzification.Centroid(o, r),
        (o, r) => Defuzzification.Bisector(o, r),
        (o, r) => Defuzzification.MeanOfMaximum(o, r),
        (o, r) => Defuzzification.SmallestOfMaximum(o, r),
        (o, r) => Defuzzification.LargestOfMaximum(o, r)
    };

    [TestCaseSource(nameof(Methods))]
    public void AllMethods_WithZeroResolution_Throw(Func<List<FuzzyOutput>, int, double> method)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => method(ValidOutputs(), 0));
    }

    [TestCaseSource(nameof(Methods))]
    public void AllMethods_WithInvalidOutput_Throw(Func<List<FuzzyOutput>, int, double> method)
    {
        var outputs = new List<FuzzyOutput> { new() { Start = 50, Peak = 0, End = 100, Degree = 0.5 } };
        Assert.Throws<ArgumentException>(() => method(outputs, 100));
    }

    [TestCase(DefuzzificationMethod.Centroid, 5)]
    [TestCase(DefuzzificationMethod.Bisector, 5)]
    [TestCase(DefuzzificationMethod.MeanOfMaximum, 5)]
    [TestCase(DefuzzificationMethod.SmallestOfMaximum, 0)]
    [TestCase(DefuzzificationMethod.LargestOfMaximum, 10)]
    public void Defuzzify_Function_FlatCurve(DefuzzificationMethod method, double expected)
    {
        var result = Defuzzification.Defuzzify(_ => 1.0, 0, 10, method);
        Assert.That(result, Is.EqualTo(expected).Within(0.11));
    }

    [Test]
    public void Defuzzify_Function_ZeroCurve_ReturnsMidpoint()
    {
        Assert.That(Defuzzification.Defuzzify(_ => 0.0, 0, 10, DefuzzificationMethod.Centroid), Is.EqualTo(5));
    }
}
