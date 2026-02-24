using System.ComponentModel.DataAnnotations;
using Exam_demo.Models;

namespace Exam_demo.DTOs;

public class CreateUserDTO
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
    [Required]
    public RoleName Role { get; set; }
}

public class UserResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public RoleName Role { get; set; }
    public DateTime CreatedAt { get; set; }
}
