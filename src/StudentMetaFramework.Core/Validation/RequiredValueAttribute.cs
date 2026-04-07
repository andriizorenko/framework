namespace StudentMetaFramework.Core.Validation;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class RequiredValueAttribute : ValidationAttributeBase
{
    public override string? Validate(object? value, string propertyName)
    {
        if (value is null)
        {
            return $"{propertyName} is required.";
        }

        if (value is string text && string.IsNullOrWhiteSpace(text))
        {
            return $"{propertyName} must not be empty.";
        }

        return null;
    }
}
