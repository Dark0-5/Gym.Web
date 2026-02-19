using Gym.Web.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Gym.Web.Controllers.Api;

[ApiController]
[Route("api/subscriptions")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class SubscriptionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SubscriptionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("me/active")]
    public async Task<ActionResult<object>> GetMyActive()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        if (member == null) return NotFound("Member not found.");

        var today = DateTime.UtcNow.Date;

        var sub = await _context.Subscriptions
            .Include(s => s.Plan)
            .Where(s => s.MemberId == member.MemberId
                        && s.StartDate.Date <= today
                        && s.EndDate.Date >= today)
            .OrderByDescending(s => s.EndDate)
            .FirstOrDefaultAsync();

        if (sub == null) return NotFound("No active subscription.");

        return Ok(new
        {
            member.FullName,
            member.Email,
            sub.SubscriptionId,
            sub.StartDate,
            sub.EndDate,
            Plan = new
            {
                sub.Plan.PlanId,
                sub.Plan.Name,
                sub.Plan.DurationDays,
                sub.Plan.Price
            }
        });
    }
}
