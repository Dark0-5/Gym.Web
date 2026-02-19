using System.ComponentModel.DataAnnotations;

namespace Gym.Web.Models;

public class Trainer
{
    public int TrainerId { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, RegularExpression(@"^\d{10}$")]
    public string Phone { get; set; } = "";

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = "";

    public bool IsActive { get; set; } = true;
}
