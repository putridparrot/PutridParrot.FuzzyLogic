using PutridParrot.FuzzyLogic.Functions;

namespace Tests.PutridParrot.FuzzyLogic;

public class TrapezoidalFunctionTests
{

    [TestCase(1, 0)]     // Outside on the left
    [TestCase(3, 0.5)]   // Rising edge
    [TestCase(5, 1)]     // Top of the plateau
    [TestCase(7, 0.5)]   // Falling edge
    [TestCase(9, 0)]     // Outside on the right
    public void TrapezoidalFunction_Membership(double input, double expected)
    {
        var trap = new TrapezoidalFunction(2, 4, 6, 8);
        var result = trap.GetMembership(input);
        Assert.That(result, Is.EqualTo(expected).Within(0.01));
    }
}
