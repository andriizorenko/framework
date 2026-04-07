namespace StudentMetaFramework.Tests.TestFramework;

public static class AssertEx
{
    public static void IsTrue(bool condition, string message = "Condition is false.")
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    public static void AreEqual<T>(T expected, T actual, string? message = null)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException(message ?? $"Expected: {expected}; Actual: {actual}");
        }
    }
}
