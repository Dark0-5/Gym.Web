using System.ComponentModel.DataAnnotations;

namespace Gym.Web.Models;

public enum SubscriptionStatus
{
    Active = 1,
    Expired = 2,
    Suspended = 3,
    Cancelled = 4
}

public class Subscription
{
    public int SubscriptionId { get; set; }

    [Required]
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    [Required]
    public int PlanId { get; set; }
    public Plan? Plan { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
