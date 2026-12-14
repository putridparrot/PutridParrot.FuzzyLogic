using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class FuzzyVariableRangeTests
{
    private sealed class NoBoundsFunction : IMembershipFunction
    {
        public double GetMembership(double x) => 0.5;
    }

    [Test]
    public void Add_DuplicateSetName_Throws()
    {
        var variable = new FuzzyVariable("Temperature").Add("Cold", new LeftShoulderFunction(0, 10));
        Assert.Throws<ArgumentException>(() => variable.Add("Cold", new TriangularFunction(0, 5, 10)));
    }

    [Test]
    public void Add_NullSet_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new FuzzyVariable("Temperature").Add(null!));
    }

    [TestCase(10, 10)]
    [TestCase(10, 0)]
    [TestCase(double.NaN, 10)]
    public void Constructor_InvalidRange_Throws(double min, double max)
    {
        Assert.Throws<ArgumentException>(() => new FuzzyVariable("X", min, max));
    }

    [Test]
    public void GetEffectiveRange_UsesExplicitRange()
    {
        var variable = new FuzzyVariable("X", -5, 5).Add("A", new TriangularFunction(0, 1, 2));
        Assert.That(variable.GetEffectiveRange(), Is.EqualTo((-5.0, 5.0)));
    }

    [Test]
    public void GetEffectiveRange_InfersFromSetBounds()
    {
        var variable = new FuzzyVariable("X")
            .Add("A", new LeftShoulderFunction(10, 20))
            .Add("B", new TrapezoidalFunction(15, 20, 30, 40))
            .Add("C", new RightShoulderFunction(35, 50));

        Assert.That(variable.GetEffectiveRange(), Is.EqualTo((10.0, 50.0)));
    }

    [Test]
    public void GetEffectiveRange_CannotInfer_Throws()
    {
        var variable = new FuzzyVariable("X").Add("A", new NoBoundsFunction());
        Assert.Throws<InvalidOperationException>(() => variable.GetEffectiveRange());
    }

    [Test]
    public void Sets_IsReadOnly()
    {
        var variable = new FuzzyVariable("X");
        Assert.That(variable.Sets, Is.Not.InstanceOf<List<FuzzySet>>());
    }
}
