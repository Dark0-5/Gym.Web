using Gym.Web.Data;
using Gym.Web.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Gym.Web.Controllers.Api;

[ApiController]
[Route("api/visits")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class VisitsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public VisitsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("me/checkin")]
    public async Task<ActionResult<object>> CheckIn()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        if (member == null) return NotFound("Member not found.");

        var today = DateTime.UtcNow.Date;

        var hasActive = await _context.Subscriptions.AnyAsync(s =>
            s.MemberId == member.MemberId &&
            s.StartDate.Date <= today &&
            s.EndDate.Date >= today);

        if (!hasActive)
            return BadRequest("No active subscription.");

        var visit = new Visit
        {
            MemberId = member.MemberId,
            CheckInTime = DateTime.UtcNow
        };

        _context.Visits.Add(visit);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Check-in successful.",
            visit.VisitId,
            visit.CheckInTime
        });
    }
}
