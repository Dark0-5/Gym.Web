using System.ComponentModel.DataAnnotations;

namespace Gym.Web.Models;

public class Member
{
    public int MemberId { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = "";

    [Required, RegularExpression(@"^\d{10}$", ErrorMessage = "Phone must be exactly 10 digits.")]
    public string Phone { get; set; } = "";

    public DateTime? BirthDate { get; set; }

    public DateTime JoinDate { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    [Required]
    public string UserId { get; set; } = "";
}
