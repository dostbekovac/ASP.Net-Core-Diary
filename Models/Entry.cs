using System.ComponentModel.DataAnnotations;

namespace Kundalik.Models;

public class Entry
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";

    public string Category { get; set; } = "shaxsiy";

    public string? ImagePath { get; set; }
    public string? FilePath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public string UserId { get; set; } = "";
} 