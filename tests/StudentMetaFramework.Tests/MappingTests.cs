namespace StudentMetaFramework.Tests;

using StudentMetaFramework.Core.Importing;
using StudentMetaFramework.Core.Models;
using StudentMetaFramework.Tests.TestFramework;

[TestClass]
public class MappingTests
{
    [TestMethod]
    public void Csv_Importer_Maps_Users()
    {
        var path = Path.Combine(Path.GetTempPath(), "users_test.csv");
        File.WriteAllText(path, "username,email,age
ivan,ivan@example.com,20
", System.Text.Encoding.UTF8);

        var importer = new CsvImporter();
        var result = importer.Import<User>(path);

        AssertEx.AreEqual(1, result.Items.Count);
        AssertEx.AreEqual("ivan", result.Items[0].Username);
    }

    [TestMethod]
    [IgnoreTest("Simple demo of skip support in mini test framework.")]
    public void Skipped_Test_Demo()
    {
    }
}
