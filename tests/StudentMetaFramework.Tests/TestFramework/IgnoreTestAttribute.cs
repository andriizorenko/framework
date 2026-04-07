namespace StudentMetaFramework.Tests.TestFramework;

[AttributeUsage(AttributeTargets.Method)]
public sealed class IgnoreTestAttribute : Attribute
{
    public IgnoreTestAttribute(string reason)
    {
        Reason = reason;
    }

    public string Reason { get; }
}
