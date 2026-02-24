using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exam_demo.Models;

public class Ticket
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [MinLength(10)]
    public string Description { get; set; } = string.Empty;
    [Required]
    public TicketStatus Status { get; set; } = TicketStatus.OPEN;
    [Required]
    public TicketPriority Priority { get; set; }
    [Required]
    public int CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public int? AssignedToId { get; set; }
    public User? AssignedTo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    public ICollection<TicketStatusLog> StatusLogs { get; set; } = new List<TicketStatusLog>();
}
