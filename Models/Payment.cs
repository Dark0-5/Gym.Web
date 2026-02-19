using System.ComponentModel.DataAnnotations;

namespace Gym.Web.Models;

public enum PaymentMethod
{
    Cash = 1,
    Card = 2,
    Online = 3
}

public class Payment
{
    public int PaymentId { get; set; }

    [Required]
    public int SubscriptionId { get; set; }
    public Subscription? Subscription { get; set; }

    [Range(0.01, 999999)]
    public decimal Amount { get; set; }

    public PaymentMethod Method { get; set; } = PaymentMethod.Cash;

    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
}
