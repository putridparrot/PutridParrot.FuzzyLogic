using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class TriangleFunctionTests
{

    [TestCase(0, 0)]
    [TestCase(5, 1)]
    [TestCase(2.5, 0.5)]
    [TestCase(7.5, 0.5)]
    [TestCase(10, 0)]
    public void TriangleFunction_Membership(double input, double expected)
    {
        var triangle = new TriangularFunction(0, 5, 10);
        var result = triangle.GetMembership(input);
        Assert.That(result, Is.EqualTo(expected).Within(0.01));
    }
}