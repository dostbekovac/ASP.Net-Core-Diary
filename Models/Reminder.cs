using System.ComponentModel.DataAnnotations;

namespace Kundalik.Models;

public class Reminder
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required]
    public DateTime Deadline { get; set; }

    public bool IsDone { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string UserId { get; set; } = "";
}