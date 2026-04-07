namespace StudentMetaFramework.Core.Validation;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class StringLengthValueAttribute : ValidationAttributeBase
{
    public StringLengthValueAttribute(int minLength, int maxLength)
    {
        MinLength = minLength;
        MaxLength = maxLength;
    }

    public int MinLength { get; }
    public int MaxLength { get; }

    public override string? Validate(object? value, string propertyName)
    {
        if (value is null)
        {
            return null;
        }

        if (value is not string text)
        {
            return $"{propertyName} must be a string.";
        }

        if (text.Length < MinLength || text.Length > MaxLength)
        {
            return $"{propertyName} length must be between {MinLength} and {MaxLength}.";
        }

        return null;
    }
}
