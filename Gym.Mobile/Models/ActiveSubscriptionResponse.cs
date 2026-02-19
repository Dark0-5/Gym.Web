using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym.Mobile.Models;

public class ActiveSubscriptionResponse
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public int SubscriptionId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public PlanDto Plan { get; set; } = new();
}

public class PlanDto
{
    public int PlanId { get; set; }
    public string Name { get; set; } = "";
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
}
