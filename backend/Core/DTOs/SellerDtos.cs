using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class SellerResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime Birthday { get; set; }
}

public class SellerRequest
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }

    [Required]
    public DateTime? Birthday { get; set; }
}
