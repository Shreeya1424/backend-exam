using System.Security.Claims;
using Exam_demo.Data;
using Exam_demo.DTOs;
using Exam_demo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam_demo.Controllers;

[ApiController]
[Produces("application/json")]
[Route("")]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public CommentsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("tickets/{id:int}/comments")]
    [Authorize]
    public async Task<ActionResult<TicketCommentResponse>> Add(int id, [FromBody] CommentDTO dto)
    {
        var uid = GetUserId();
        var ticket = await _db.Tickets.Include(t => t.CreatedBy).Include(t => t.AssignedTo).FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return NotFound();
        if (!CanAccessTicket(ticket, uid, GetRole())) return Forbid();
        var comment = new TicketComment
        {
            TicketId = id,
            UserId = uid,
            Comment = dto.Comment
        };
        _db.TicketComments.Add(comment);
        await _db.SaveChangesAsync();
        var resp = MapComment(comment);
        return StatusCode(201, resp);
    }

    [HttpGet("tickets/{id:int}/comments")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<TicketCommentResponse>>> List(int id)
    {
        var uid = GetUserId();
        var role = GetRole();
        var ticket = await _db.Tickets.Include(t => t.CreatedBy).Include(t => t.AssignedTo).FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return NotFound();
        if (!CanAccessTicket(ticket, uid, role)) return Forbid();
        var comments = await _db.TicketComments.Where(c => c.TicketId == id).OrderBy(c => c.Id).ToListAsync();
        var items = comments.Select(c => MapComment(c));
        return Ok(items);
    }

    [HttpPatch("comments/{id:int}")]
    [Authorize]
    public async Task<ActionResult<TicketCommentResponse>> Edit(int id, [FromBody] CommentDTO dto)
    {
        var uid = GetUserId();
        var role = GetRole();
        var comment = await _db.TicketComments.FirstOrDefaultAsync(c => c.Id == id);
        if (comment == null) return NotFound();
        if (!(role == RoleName.MANAGER || comment.UserId == uid)) return Forbid();
        comment.Comment = dto.Comment;
        await _db.SaveChangesAsync();
        var resp = MapComment(comment);
        return Ok(resp);
    }

    [HttpDelete("comments/{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var uid = GetUserId();
        var role = GetRole();
        var comment = await _db.TicketComments.FirstOrDefaultAsync(c => c.Id == id);
        if (comment == null) return NotFound();
        if (!(role == RoleName.MANAGER || comment.UserId == uid)) return Forbid();
        _db.TicketComments.Remove(comment);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    int GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(sub, out var id) ? id : 0;
    }

    RoleName GetRole()
    {
        var r = User.FindFirstValue(ClaimTypes.Role);
        return Enum.TryParse<RoleName>(r, out var role) ? role : RoleName.USER;
    }

    bool CanAccessTicket(Ticket ticket, int uid, RoleName role)
    {
        if (role == RoleName.MANAGER) return true;
        if (role == RoleName.SUPPORT) return ticket.AssignedToId == uid;
        return ticket.CreatedById == uid;
    }

    static TicketCommentResponse MapComment(TicketComment c) => new()
    {
        Id = c.Id,
        Comment = c.Comment,
        UserId = c.UserId,
        CreatedAt = c.CreatedAt
    };
}
