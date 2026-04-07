namespace StudentMetaFramework.Core.Mapping;

[AttributeUsage(AttributeTargets.Property)]
public sealed class MapColumnAttribute : Attribute
{
    public MapColumnAttribute(string columnName)
    {
        ColumnName = columnName;
    }

    public string ColumnName { get; }
}
