namespace StudentMetaFramework.Core.Importing;

public class CsvImportResult<T>
{
    public List<T> Items { get; } = new();
    public List<string> Errors { get; } = new();
}
