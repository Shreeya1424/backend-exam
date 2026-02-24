using System.ComponentModel.DataAnnotations;

namespace Exam_demo.Models;

public class TicketStatusLog
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    [Required]
    public TicketStatus OldStatus { get; set; }
    [Required]
    public TicketStatus NewStatus { get; set; }
    [Required]
    public int ChangedById { get; set; }
    public User? ChangedBy { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
