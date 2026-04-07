namespace StudentMetaFramework.Core.Validation;

public abstract class ValidationAttributeBase : Attribute
{
    public abstract string? Validate(object? value, string propertyName);
}
