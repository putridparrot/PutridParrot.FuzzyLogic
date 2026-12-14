using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class MembershipFunctionValidationTests
{
    [Test]
    public void Triangular_LeftShoulderShape_IsOneAtPeak()
    {
        var cold = new TriangularFunction(0, 0, 15);
        Assert.That(cold.GetMembership(0), Is.EqualTo(1));
        Assert.That(cold.GetMembership(7.5), Is.EqualTo(0.5).Within(1e-9));
    }

    [Test]
    public void Triangular_RightShoulderShape_IsOneAtPeak()
    {
        var hot = new TriangularFunction(25, 40, 40);
        Assert.That(hot.GetMembership(40), Is.EqualTo(1));
    }

    [Test]
    public void Triangular_HasNoDiscontinuityNearPeak_OnSmallDomains()
    {
        var small = new TriangularFunction(0, 0.05, 0.1);
        Assert.That(small.GetMembership(0.045), Is.EqualTo(0.9).Within(1e-9));
    }

    [Test]
    public void Trapezoidal_ShoulderShape_IsOneAtEdge()
    {
        var poor = new TrapezoidalFunction(0, 0, 2, 5);
        Assert.That(poor.GetMembership(0), Is.EqualTo(1));
        var excellent = new TrapezoidalFunction(7, 9, 10, 10);
        Assert.That(excellent.GetMembership(10), Is.EqualTo(1));
    }

    [Test]
    public void Triangular_WithUnorderedParameters_Throws()
    {
        Assert.Throws<ArgumentException>(() => new TriangularFunction(5, 0, 10));
        Assert.Throws<ArgumentException>(() => new TriangularFunction(0, 10, 5));
    }

    [Test]
    public void Trapezoidal_WithUnorderedParameters_Throws()
    {
        Assert.Throws<ArgumentException>(() => new TrapezoidalFunction(0, 5, 4, 10));
    }

    [Test]
    public void Functions_WithNonFiniteParameters_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TriangularFunction(double.NaN, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GaussianFunction(1, double.PositiveInfinity));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Gaussian_WithNonPositiveSigma_Throws(double sigma)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GaussianFunction(sigma, 0));
    }

    [TestCase(-100, 1)]
    [TestCase(0, 1)]
    [TestCase(5, 0.5)]
    [TestCase(10, 0)]
    [TestCase(100, 0)]
    public void LeftShoulder_SaturatesBelowA(double x, double expected)
    {
        Assert.That(new LeftShoulderFunction(0, 10).GetMembership(x), Is.EqualTo(expected).Within(1e-9));
    }

    [TestCase(-100, 0)]
    [TestCase(0, 0)]
    [TestCase(5, 0.5)]
    [TestCase(10, 1)]
    [TestCase(100, 1)]
    public void RightShoulder_SaturatesAboveB(double x, double expected)
    {
        Assert.That(new RightShoulderFunction(0, 10).GetMembership(x), Is.EqualTo(expected).Within(1e-9));
    }

    [Test]
    public void Bounds_AreReported()
    {
        IMembershipFunction tri = new TriangularFunction(1, 2, 3);
        IMembershipFunction trap = new TrapezoidalFunction(1, 2, 3, 4);
        IMembershipFunction gauss = new GaussianFunction(sigma: 2, center: 10);

        Assert.That(tri.Bounds, Is.EqualTo((1.0, 3.0)));
        Assert.That(trap.Bounds, Is.EqualTo((1.0, 4.0)));
        Assert.That(gauss.Bounds, Is.EqualTo((2.0, 18.0)));
    }

    [Test]
    public void FuzzyOutput_ShoulderShape_IsDegreeAtPeak()
    {
        var output = new FuzzyOutput { Start = 0, Peak = 0, End = 50, Degree = 0.5 };
        Assert.That(output.GetMembership(0), Is.EqualTo(0.5));
    }
}
