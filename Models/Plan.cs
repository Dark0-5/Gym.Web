using System.ComponentModel.DataAnnotations;

namespace Gym.Web.Models;

public class Plan
{
    public int PlanId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Range(1, 3650)]
    public int DurationDays { get; set; }

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;
}
