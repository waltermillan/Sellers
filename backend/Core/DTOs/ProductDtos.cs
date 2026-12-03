using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime PackagingDate { get; set; }
    public int Stock { get; set; }
    public decimal Price { get; set; }
}

public class ProductRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    public DateTime? PackagingDate { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int? Stock { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "9999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? Price { get; set; }
}
