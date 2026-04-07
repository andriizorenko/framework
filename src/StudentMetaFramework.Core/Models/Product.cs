namespace StudentMetaFramework.Core.Models;

using StudentMetaFramework.Core.Mapping;
using StudentMetaFramework.Core.Validation;

public class Product
{
    [MapColumn("name")]
    [RequiredValue]
    [StringLengthValue(2, 50)]
    public string? Name { get; set; }

    [MapColumn("price")]
    [RangeValue(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [MapColumn("stock")]
    [RangeValue(0, 100000)]
    public int Stock { get; set; }

    [IgnoreMap]
    public bool IsAvailable => Stock > 0;

    public override string ToString() => $"Product: {Name}, Price={Price}, Stock={Stock}, IsAvailable={IsAvailable}";
}
