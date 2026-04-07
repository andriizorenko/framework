namespace StudentMetaFramework.Core.Importing;

using System.Globalization;
using System.Reflection;
using StudentMetaFramework.Core.Mapping;

public class CsvImporter
{
    public CsvImportResult<T> Import<T>(string path) where T : new()
    {
        var result = new CsvImportResult<T>();

        if (!File.Exists(path))
        {
            result.Errors.Add($"File not found: {path}");
            return result;
        }

        var lines = File.ReadAllLines(path);
        if (lines.Length == 0)
        {
            result.Errors.Add($"File is empty: {path}");
            return result;
        }

        var headers = SplitCsvLine(lines[0]);
        var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < headers.Length; i++)
        {
            headerMap[headers[i].Trim()] = i;
        }

        var properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite && p.GetCustomAttribute<IgnoreMapAttribute>() is null)
            .Select(p => new
            {
                Property = p,
                Map = p.GetCustomAttribute<MapColumnAttribute>()
            })
            .Where(x => x.Map is not null)
            .ToList();

        foreach (var p in properties)
        {
            if (!headerMap.ContainsKey(p.Map!.ColumnName))
            {
                result.Errors.Add($"Missing column '{p.Map.ColumnName}' for type {typeof(T).Name}");
            }
        }

        for (var lineNumber = 1; lineNumber < lines.Length; lineNumber++)
        {
            var line = lines[lineNumber];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = SplitCsvLine(line);
            var item = new T();
            var rowHasError = false;

            foreach (var mappedProperty in properties)
            {
                var columnName = mappedProperty.Map!.ColumnName;
                if (!headerMap.TryGetValue(columnName, out var index))
                {
                    rowHasError = true;
                    continue;
                }

                if (index >= parts.Length)
                {
                    result.Errors.Add($"Line {lineNumber + 1}: value for column '{columnName}' is missing.");
                    rowHasError = true;
                    continue;
                }

                var rawValue = parts[index].Trim();
                try
                {
                    var converted = ConvertValue(rawValue, mappedProperty.Property.PropertyType);
                    mappedProperty.Property.SetValue(item, converted);
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Line {lineNumber + 1}, column '{columnName}': {ex.Message}");
                    rowHasError = true;
                }
            }

            if (!rowHasError)
            {
                result.Items.Add(item);
            }
        }

        return result;
    }

    private static object? ConvertValue(string rawValue, Type targetType)
    {
        if (targetType == typeof(string) || targetType == typeof(string?))
        {
            return rawValue;
        }

        var effectiveType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (effectiveType == typeof(int))
        {
            return int.Parse(rawValue, CultureInfo.InvariantCulture);
        }

        if (effectiveType == typeof(decimal))
        {
            return decimal.Parse(rawValue, CultureInfo.InvariantCulture);
        }

        if (effectiveType == typeof(double))
        {
            return double.Parse(rawValue, CultureInfo.InvariantCulture);
        }

        if (effectiveType == typeof(bool))
        {
            return bool.Parse(rawValue);
        }

        throw new InvalidOperationException($"Unsupported property type: {targetType.Name}");
    }

    private static string[] SplitCsvLine(string line)
    {
        return line.Split(',');
    }
}
