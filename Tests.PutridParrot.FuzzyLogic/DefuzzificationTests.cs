using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class DefuzzificationTests
{
    [Test]
    public void Centroid_WithSingleTriangularOutput_ReturnsCorrectValue()
    {
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 0, Peak = 50, End = 100, Degree = 1.0 }
        };

        var result = Defuzzification.Centroid(outputs);

        Assert.That(result, Is.EqualTo(50).Within(2));
    }

    [Test]
    public void Centroid_WithOverlappingOutputs_AggregatesCorrectly()
    {
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 0, Peak = 50, End = 100, Degree = 0.6 },
            new() { Start = 50, Peak = 75, End = 100, Degree = 0.3 }
        };

        var result = Defuzzification.Centroid(outputs);

        Assert.That(result, Is.GreaterThan(0));
        Assert.That(result, Is.LessThan(100));
    }

    [Test]
    public void Centroid_WithEmptyList_ThrowsArgumentException()
    {
        var outputs = new List<FuzzyOutput>();

        Assert.Throws<ArgumentException>(() => Defuzzification.Centroid(outputs));
    }

    [Test]
    public void Centroid_WithNullList_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Defuzzification.Centroid(null!));
    }

    [Test]
    public void MeanOfMaximum_ReturnsAverageOfPeakValues()
    {
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 0, Peak = 30, End = 60, Degree = 1.0 },
            new() { Start = 40, Peak = 70, End = 100, Degree = 1.0 }
        };

        var result = Defuzzification.MeanOfMaximum(outputs, resolution: 200);

        Assert.That(result, Is.GreaterThan(30));
        Assert.That(result, Is.LessThan(70));
    }

    [Test]
    public void SmallestOfMaximum_ReturnsSmallestPeak()
    {
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 0, Peak = 30, End = 60, Degree = 1.0 },
            new() { Start = 40, Peak = 70, End = 100, Degree = 1.0 }
        };

        var result = Defuzzification.SmallestOfMaximum(outputs, resolution: 200);

        Assert.That(result, Is.LessThanOrEqualTo(50));
    }

    [Test]
    public void LargestOfMaximum_ReturnsLargestPeak()
    {
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 0, Peak = 30, End = 60, Degree = 1.0 },
            new() { Start = 40, Peak = 70, End = 100, Degree = 1.0 }
        };

        var result = Defuzzification.LargestOfMaximum(outputs, resolution: 200);

        Assert.That(result, Is.GreaterThanOrEqualTo(50));
    }

    [Test]
    public void Bisector_DividesAreaInHalf()
    {
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 0, Peak = 50, End = 100, Degree = 1.0 }
        };

        var result = Defuzzification.Bisector(outputs);

        Assert.That(result, Is.EqualTo(50).Within(5));
    }

    [Test]
    public void FuzzyOutput_IsValid_ReturnsTrueForValidParameters()
    {
        var output = new FuzzyOutput
        {
            Start = 0,
            Peak = 50,
            End = 100,
            Degree = 0.5
        };

        Assert.That(output.IsValid(), Is.True);
    }

    [Test]
    public void FuzzyOutput_IsValid_ReturnsFalseForInvalidParameters()
    {
        var output = new FuzzyOutput
        {
            Start = 50,
            Peak = 0,  // Peak before start
            End = 100,
            Degree = 0.5
        };

        Assert.That(output.IsValid(), Is.False);
    }

    [Test]
    public void FuzzyOutput_GetMembership_ReturnsCorrectValue()
    {
        var output = new FuzzyOutput
        {
            Start = 0,
            Peak = 50,
            End = 100,
            Degree = 0.5
        };

        Assert.That(output.GetMembership(50), Is.EqualTo(0.5));
        Assert.That(output.GetMembership(25), Is.LessThanOrEqualTo(0.5));
        Assert.That(output.GetMembership(-10), Is.EqualTo(0));
        Assert.That(output.GetMembership(110), Is.EqualTo(0));
    }



    [Test]
    public void Centroid_WithSumAggregation_ProducesExpectedResult()
    {
        var outputs = new List<FuzzyOutput>
        {
            new() { Start = 0, Peak = 40, End = 60, Degree = 0.8 },
            new() { Start = 20, Peak = 50, End = 80, Degree = 0.6 }
        };

        var resultMax = Defuzzification.Centroid(outputs, aggregation: Defuzzification.AggregationMethod.Max);
        var resultSum = Defuzzification.Centroid(outputs, aggregation: Defuzzification.AggregationMethod.Sum);

        Assert.That(resultMax, Is.GreaterThan(0));
        Assert.That(resultSum, Is.GreaterThan(0));
        // With overlapping outputs at different strengths, aggregation methods should differ
        // Max takes the larger membership at each point
        // Sum adds them together
        Assert.That(resultMax, Is.Not.EqualTo(resultSum));
    }
}
