namespace PutridParrot.FuzzyLogic.Functions;

internal static class Guard
{
    public static void Finite(double value, string name)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(name, value, "Value must be a finite number.");
    }

    public static void Ordered(params (double Value, string Name)[] values)
    {
        foreach (var (value, name) in values)
            Finite(value, name);

        for (var i = 1; i < values.Length; i++)
        {
            if (values[i].Value < values[i - 1].Value)
                throw new ArgumentException(
                    $"Parameters must be ordered so that {string.Join(" <= ", values.Select(v => v.Name))}, " +
                    $"but {values[i - 1].Name}={values[i - 1].Value} and {values[i].Name}={values[i].Value}.",
                    values[i].Name);
        }
    }
}
