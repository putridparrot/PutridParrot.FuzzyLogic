using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;
public class FuzzyVariableTests
{
    [Test]
    public void Fuzzify_ReturnsCorrectMembershipsForAllSets()
    {
        var variable = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)))
            .Add(new FuzzySet("Warm", new TriangularFunction(10, 20, 30)))
            .Add(new FuzzySet("Hot", new TriangularFunction(25, 40, 40)));

        var memberships = variable.Fuzzify(20.0);

        Assert.That(memberships["Cold"], Is.EqualTo(0).Within(2));
        Assert.That(memberships["Warm"], Is.EqualTo(1).Within(2));
        Assert.That(memberships["Hot"], Is.EqualTo(0).Within(2));
    }

    [Test]
    public void Fuzzify_WithNoSets_ThrowsInvalidOperationException()
    {
        var variable = new FuzzyVariable("Empty");

        Assert.Throws<InvalidOperationException>(() => variable.Fuzzify(10.0));
    }

    [Test]
    public void GetSet_ReturnsCorrectSet()
    {
        var variable = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)))
            .Add(new FuzzySet("Hot", new TriangularFunction(25, 40, 40)));

        var set = variable.GetSet("Cold");

        Assert.That(set.Name, Is.EqualTo("Cold"));
    }

    [Test]
    public void GetSet_WithNonExistentName_ThrowsArgumentException()
    {
        var variable = new FuzzyVariable("Temperature")
            .Add(new FuzzySet("Cold", new TriangularFunction(0, 0, 15)));

        Assert.Throws<ArgumentException>(() => variable.GetSet("NonExistent"));
    }

    [Test]
    public void Add_ReturnsVariableForChaining()
    {
        var variable = new FuzzyVariable("Test");
        var result = variable.Add(new FuzzySet("Set1", new TriangularFunction(0, 50, 100)));

        Assert.That(result, Is.SameAs(variable));
        Assert.That(variable.Sets.Count, Is.EqualTo(1));
    }
}

