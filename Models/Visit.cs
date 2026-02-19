using System.ComponentModel.DataAnnotations;

namespace Gym.Web.Models;

public class Visit
{
    public int VisitId { get; set; }

    [Required]
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    public DateTime CheckInTime { get; set; } = DateTime.UtcNow;
}
