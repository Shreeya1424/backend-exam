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
[Route("tickets")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TicketsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    [Authorize(Roles = "MANAGER,USER")]
    public async Task<ActionResult<TicketResponse>> Create([FromBody] CreateTicketDTO dto)
    {
        var uid = GetUserIdFromToken();
        var user = await _db.Users.FindAsync(uid);
        if (user == null) return Unauthorized();
        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            CreatedById = uid
        };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();
        ticket = await _db.Tickets.FirstAsync(t => t.Id == ticket.Id);
        return CreatedAtAction(nameof(GetAll), new { }, MapTicket(ticket));
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetAll()
    {
        var uid = GetUserIdFromToken();
        var role = GetRoleFromToken();
        IQueryable<Ticket> query = _db.Tickets.AsQueryable();
        if (role == RoleName.MANAGER)
        {
        }
        else if (role == RoleName.SUPPORT)
        {
            query = query.Where(t => t.AssignedToId == uid);
        }
        else
        {
            query = query.Where(t => t.CreatedById == uid);
        }
        var list = await query.OrderBy(t => t.Id).ToListAsync();
        return Ok(list.Select(MapTicket));
    }

    [HttpPatch("{id:int}/assign")]
    [Authorize(Roles = "MANAGER,SUPPORT")]
    public async Task<ActionResult<TicketResponse>> Assign(int id, [FromBody] AssignDTO dto)
    {
        var uid = GetUserIdFromToken();
        var role = GetRoleFromToken();
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return NotFound();
        if (role == RoleName.SUPPORT && dto.UserId != uid) return Forbid();
        var assignee = await _db.Users.FindAsync(dto.UserId);
        if (assignee == null) return BadRequest();
        ticket.AssignedToId = assignee.Id;
        await _db.SaveChangesAsync();
        ticket = await _db.Tickets.FirstAsync(t => t.Id == id);
        return Ok(MapTicket(ticket));
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "MANAGER,SUPPORT")]
    public async Task<ActionResult<TicketResponse>> UpdateStatus(int id, [FromBody] UpdateStatusDTO dto)
    {
        var uid = GetUserIdFromToken();
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return NotFound();
        var allowed = ticket.Status switch
        {
            TicketStatus.OPEN => dto.Status == TicketStatus.IN_PROGRESS,
            TicketStatus.IN_PROGRESS => dto.Status == TicketStatus.RESOLVED,
            TicketStatus.RESOLVED => dto.Status == TicketStatus.CLOSED,
            TicketStatus.CLOSED => false,
            _ => false
        };
        if (!allowed) return BadRequest();
        var old = ticket.Status;
        ticket.Status = dto.Status;
        _db.TicketStatusLogs.Add(new TicketStatusLog
        {
            TicketId = id,
            OldStatus = old,
            NewStatus = dto.Status,
            ChangedById = uid
        });
        await _db.SaveChangesAsync();
        ticket = await _db.Tickets.FirstAsync(t => t.Id == id);
        return Ok(MapTicket(ticket));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();
        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    int GetUserIdFromToken()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(sub, out var id)) return id;
        return 0;
    }

    RoleName GetRoleFromToken()
    {
        var r = User.FindFirstValue(ClaimTypes.Role);
        return Enum.TryParse<RoleName>(r, out var role) ? role : RoleName.USER;
    }
 
    static TicketResponse MapTicket(Ticket t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        Priority = t.Priority,
        CreatedById = t.CreatedById,
        AssignedToId = t.AssignedToId,
        CreatedAt = t.CreatedAt
    };
}
