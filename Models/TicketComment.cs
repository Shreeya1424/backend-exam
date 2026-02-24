using System.ComponentModel.DataAnnotations;

namespace Exam_demo.Models;

public class TicketComment
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    [Required]
    public int UserId { get; set; }
    public User? User { get; set; }
    [Required]
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
