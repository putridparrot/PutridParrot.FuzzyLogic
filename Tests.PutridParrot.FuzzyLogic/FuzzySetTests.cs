using PutridParrot.FuzzyLogic;
using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;
public class FuzzySetTests
{
    [Test]
    public void GetMembership_DelegatesToMembershipFunction()
    {
        // Create a triangular function from 0 to 10 with a peak at 5
        var membershipFunction = new TriangularFunction(0, 5, 10);
        var fuzzySet = new FuzzySet("Warm", membershipFunction);

        var input = 7.5;
        var result = fuzzySet.MembershipFunction.GetMembership(input);

        // triangular shape, expected is (10 - 7.5) / (10 - 5) = 0.5
        Assert.That(result, Is.EqualTo(0.5).Within(0.01));
    }
}
