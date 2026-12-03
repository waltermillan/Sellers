using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class UserResponse
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string Role { get; set; }
}

public class CreateUserRequest
{
    [Required]
    public string UserName { get; set; }

    [Required]
    [MinLength(8)]
    public string Password { get; set; }
}

public class UpdateUserRequest
{
    [Required]
    public string UserName { get; set; }

    // Optional: if null or empty, the current password is kept
    [MinLength(8)]
    public string Password { get; set; }
}