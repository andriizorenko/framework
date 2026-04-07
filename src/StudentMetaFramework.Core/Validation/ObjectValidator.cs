namespace StudentMetaFramework.Core.Validation;

using System.Reflection;

public class ObjectValidator
{
    public List<string> Validate(object obj)
    {
        var errors = new List<string>();
        var properties = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var property in properties)
        {
            var value = property.GetValue(obj);
            var validators = property.GetCustomAttributes<ValidationAttributeBase>(inherit: true);

            foreach (var validator in validators)
            {
                var error = validator.Validate(value, property.Name);
                if (!string.IsNullOrWhiteSpace(error))
                {
                    errors.Add(error);
                }
            }
        }

        return errors;
    }
}
