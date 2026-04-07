namespace StudentMetaFramework.Tests;

using StudentMetaFramework.Core.Models;
using StudentMetaFramework.Core.Validation;
using StudentMetaFramework.Tests.TestFramework;

[TestClass]
public class ValidationTests
{
    [TestMethod]
    public void Valid_User_Has_No_Errors()
    {
        var user = new User { Username = "anna", Email = "anna@example.com", Age = 21 };
        var validator = new ObjectValidator();

        var errors = validator.Validate(user);

        AssertEx.AreEqual(0, errors.Count);
    }

    [TestMethod]
    public void Invalid_User_Has_Errors()
    {
        var user = new User { Username = "a", Email = "", Age = -5 };
        var validator = new ObjectValidator();

        var errors = validator.Validate(user);

        AssertEx.IsTrue(errors.Count >= 3, "Expected at least 3 validation errors.");
    }
}
