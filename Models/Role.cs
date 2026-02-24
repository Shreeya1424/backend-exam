using System.ComponentModel.DataAnnotations;

namespace Exam_demo.Models;

public class Role
{
    [Key]
    public int Id { get; set; }
    [Required]
    public RoleName Name { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
}
