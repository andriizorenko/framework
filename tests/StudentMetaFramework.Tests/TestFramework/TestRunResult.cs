namespace StudentMetaFramework.Tests.TestFramework;

public class TestRunResult
{
    public int Passed { get; set; }
    public int Failed { get; set; }
    public int Skipped { get; set; }
    public List<string> Messages { get; } = new();
}
