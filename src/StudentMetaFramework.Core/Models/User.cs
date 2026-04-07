namespace StudentMetaFramework.Core.Models;

using StudentMetaFramework.Core.Mapping;
using StudentMetaFramework.Core.Validation;

public class User
{
    [MapColumn("username")]
    [RequiredValue]
    [StringLengthValue(3, 20)]
    public string? Username { get; set; }

    [MapColumn("email")]
    [RequiredValue]
    [StringLengthValue(5, 100)]
    public string? Email { get; set; }

    [MapColumn("age")]
    [RangeValue(0, 120)]
    public int Age { get; set; }

    [IgnoreMap]
    public bool IsAdult => Age >= 18;

    public override string ToString() => $"User: {Username}, {Email}, Age={Age}, IsAdult={IsAdult}";
}
