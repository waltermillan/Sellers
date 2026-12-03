using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class BuyerResponse
{
    public int Id { get; set; }
    public string Name { get; set; }

    // Only the last 4 digits, e.g. "*****6789". The full number never leaves the server.
    public string SocialSecurityNumber { get; set; }
}

public class CreateBuyerRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(20)]
    public string SocialSecurityNumber { get; set; }
}

public class UpdateBuyerRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    // Optional: if null or empty, the current number is kept
    [MaxLength(20)]
    public string SocialSecurityNumber { get; set; }
}