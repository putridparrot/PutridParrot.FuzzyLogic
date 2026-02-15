using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class GaussianFunctionTests
{
    [TestCase(5, 1.0)]       // Peak at center
    [TestCase(3, 0.6065)]    // One sigma left
    [TestCase(7, 0.6065)]    // One sigma right
    [TestCase(1, 0.1353)]    // Two sigmas left
    [TestCase(9, 0.1353)]    // Two sigmas right
    public void GaussianFunction_Membership(double input, double expected)
    {
        var gaussian = new GaussianFunction(sigma: 2, center: 5);
        var result = gaussian.GetMembership(input);
        Assert.That(result, Is.EqualTo(expected).Within(0.01));
    }
}