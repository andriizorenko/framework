using System.Reflection;
using StudentMetaFramework.Core.Importing;
using StudentMetaFramework.Core.Models;
using StudentMetaFramework.Core.Validation;
using StudentMetaFramework.Tests.TestFramework;

var baseDir = AppContext.BaseDirectory;
var dataDir = Path.Combine(baseDir, "Data");
Directory.CreateDirectory(dataDir);

var usersPath = Path.Combine(dataDir, "users.csv");
var productsPath = Path.Combine(dataDir, "products.csv");
var logPath = Path.Combine(dataDir, "validation-errors.log");

CreateDemoFileIfMissing(usersPath,
    "username,email,age
" +
    "anna,anna@example.com,22
" +
    "bo,,17
" +
    "veryveryveryverylongname,tom@example.com,30
" +
    "oleg,oleg@example.com,abc
");

CreateDemoFileIfMissing(productsPath,
    "name,price,stock
" +
    "Laptop,15000,5
" +
    "X,-10,2
" +
    "Book,300,0
");

Console.WriteLine("=== MINI TEST RUNNER ===");
var runner = new MiniTestRunner();
var testResults = runner.Run(Assembly.Load("StudentMetaFramework.Tests"));
foreach (var message in testResults.Messages)
{
    Console.WriteLine(message);
}
Console.WriteLine($"Summary: Passed={testResults.Passed}, Failed={testResults.Failed}, Skipped={testResults.Skipped}");
Console.WriteLine();

File.WriteAllText(logPath, string.Empty);

Console.WriteLine("=== USER IMPORT ===");
ProcessFile<User>(usersPath, logPath);
Console.WriteLine();

Console.WriteLine("=== PRODUCT IMPORT ===");
ProcessFile<Product>(productsPath, logPath);
Console.WriteLine();

Console.WriteLine($"Validation log: {logPath}");

static void ProcessFile<T>(string path, string logPath) where T : new()
{
    var importer = new CsvImporter();
    var validator = new ObjectValidator();
    var importResult = importer.Import<T>(path);

    Console.WriteLine($"Imported valid rows by mapper: {importResult.Items.Count}");

    if (importResult.Errors.Count > 0)
    {
        Console.WriteLine("Import errors:");
        foreach (var error in importResult.Errors)
        {
            Console.WriteLine($"  - {error}");
        }
    }

    var validCount = 0;
    var invalidCount = 0;

    foreach (var item in importResult.Items)
    {
        var errors = validator.Validate(item!);
        if (errors.Count == 0)
        {
            validCount++;
            Console.WriteLine($"VALID: {item}");
        }
        else
        {
            invalidCount++;
            Console.WriteLine($"INVALID: {item}");
            foreach (var error in errors)
            {
                Console.WriteLine($"  * {error}");
                File.AppendAllText(logPath, $"{DateTime.UtcNow:O} | {typeof(T).Name} | {error}{Environment.NewLine}");
            }
        }
    }

    Console.WriteLine($"Summary for {typeof(T).Name}: valid={validCount}, invalid={invalidCount}");
}

static void CreateDemoFileIfMissing(string path, string content)
{
    if (!File.Exists(path))
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content, System.Text.Encoding.UTF8);
    }
}
