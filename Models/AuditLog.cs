using System.ComponentModel.DataAnnotations;

namespace DabManager.Models;

public class AuditLog
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Action { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Utilisateur { get; set; }

    [Required]
    public DateTime DateAction { get; set; } = DateTime.UtcNow;

    [StringLength(250)]
    public string? Details { get; set; }
}
