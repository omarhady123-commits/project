using System.ComponentModel.DataAnnotations;

namespace project.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    // Path to uploaded image / icon (e.g. /uploads/categories/medical.png)
    public string? ImagePath { get; set; }

    // Font Awesome icon class fallback (e.g. fa-solid fa-stethoscope)
    [StringLength(100)]
    public string? IconClass { get; set; }

    // Hex accent colour shown on the card (e.g. #4f46e5)
    [StringLength(20)]
    public string? ColorHex { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public string? AdminId { get; set; }
    public ApplicationUser? Admin { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
