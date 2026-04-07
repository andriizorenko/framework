namespace StudentMetaFramework.Core.Validation;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class RangeValueAttribute : ValidationAttributeBase
{
    public RangeValueAttribute(double min, double max)
    {
        Min = min;
        Max = max;
    }

    public double Min { get; }
    public double Max { get; }

    public override string? Validate(object? value, string propertyName)
    {
        if (value is null)
        {
            return null;
        }

        var number = Convert.ToDouble(value);
        if (number < Min || number > Max)
        {
            return $"{propertyName} must be between {Min} and {Max}.";
        }

        return null;
    }
}
