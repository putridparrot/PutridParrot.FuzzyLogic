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
}
