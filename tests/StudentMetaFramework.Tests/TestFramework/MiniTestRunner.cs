namespace StudentMetaFramework.Tests.TestFramework;

using System.Reflection;

public class MiniTestRunner
{
    public TestRunResult Run(Assembly assembly)
    {
        var result = new TestRunResult();

        var testClasses = assembly.GetTypes()
            .Where(t => t.GetCustomAttribute<TestClassAttribute>() is not null)
            .ToList();

        foreach (var testClass in testClasses)
        {
            var instance = Activator.CreateInstance(testClass);
            if (instance is null)
            {
                result.Failed++;
                result.Messages.Add($"Cannot create instance of {testClass.Name}");
                continue;
            }

            var methods = testClass.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.GetCustomAttribute<TestMethodAttribute>() is not null);

            foreach (var method in methods)
            {
                var ignore = method.GetCustomAttribute<IgnoreTestAttribute>();
                if (ignore is not null)
                {
                    result.Skipped++;
                    result.Messages.Add($"SKIP {testClass.Name}.{method.Name}: {ignore.Reason}");
                    continue;
                }

                try
                {
                    method.Invoke(instance, null);
                    result.Passed++;
                    result.Messages.Add($"PASS {testClass.Name}.{method.Name}");
                }
                catch (TargetInvocationException ex)
                {
                    result.Failed++;
                    result.Messages.Add($"FAIL {testClass.Name}.{method.Name}: {ex.InnerException?.Message}");
                }
                catch (Exception ex)
                {
                    result.Failed++;
                    result.Messages.Add($"FAIL {testClass.Name}.{method.Name}: {ex.Message}");
                }
            }
        }

        return result;
    }
}
