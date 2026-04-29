using System.ComponentModel.DataAnnotations;

namespace MyCodexLms.Models;

public class Shop
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    public ICollection<VehicleInspection> Inspections { get; set; } = new List<VehicleInspection>();
}
