using System.ComponentModel.DataAnnotations;
using Exam_demo.Models;

namespace Exam_demo.DTOs;

public class CreateTicketDTO
{
    [Required]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [MinLength(10)]
    public string Description { get; set; } = string.Empty;
    [Required]
    public TicketPriority Priority { get; set; }
}

public class AssignDTO
{
    [Required]
    public int UserId { get; set; }
}

public class UpdateStatusDTO
{
    [Required]
    public TicketStatus Status { get; set; }
}

public class CommentDTO
{
    [Required]
    public string Comment { get; set; } = string.Empty;
}

public class TicketCommentResponse
{
    public int Id { get; set; }
    public string Comment { get; set; } = string.Empty;
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class TicketResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public int CreatedById { get; set; }
    public int? AssignedToId { get; set; }
    public DateTime CreatedAt { get; set; }
}
