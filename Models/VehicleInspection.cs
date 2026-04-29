using System.ComponentModel.DataAnnotations;

namespace MyCodexLms.Models;

public enum InspectionStatus { Draft = 0, Shared = 1, Closed = 2 }
public enum ItemSeverity { Pass = 0, Monitor = 1, Fail = 2 }

public class VehicleInspection
{
    public int Id { get; set; }
    public int ShopId { get; set; }
    public Shop? Shop { get; set; }

    [Required, MaxLength(80)] public string CustomerName { get; set; } = string.Empty;
    [Required, MaxLength(120)] public string CustomerEmail { get; set; } = string.Empty;
    [Required, MaxLength(20)] public string CustomerPhone { get; set; } = string.Empty;

    [Required, MaxLength(20)] public string PlateNumber { get; set; } = string.Empty;
    [Required, MaxLength(17)] public string Vin { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string MakeModel { get; set; } = string.Empty;
    public int Year { get; set; }
    public int OdometerKm { get; set; }

    [Required, MaxLength(120)] public string MechanicName { get; set; } = string.Empty;
    public InspectionStatus Status { get; set; } = InspectionStatus.Draft;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SharedAtUtc { get; set; }

    public ICollection<InspectionItemResult> ItemResults { get; set; } = new List<InspectionItemResult>();
    public ICollection<InspectionShareLink> ShareLinks { get; set; } = new List<InspectionShareLink>();
}

public class InspectionItemTemplate
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string NameEn { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string NameId { get; set; } = string.Empty;
}

public class InspectionItemResult
{
    public int Id { get; set; }
    public int VehicleInspectionId { get; set; }
    public VehicleInspection? VehicleInspection { get; set; }
    public int InspectionItemTemplateId { get; set; }
    public InspectionItemTemplate? InspectionItemTemplate { get; set; }
    public ItemSeverity Severity { get; set; } = ItemSeverity.Pass;
    [MaxLength(300)] public string Notes { get; set; } = string.Empty;
    [MaxLength(300)] public string VideoPath { get; set; } = string.Empty;
    public int VideoDurationSeconds { get; set; }
}

public class InspectionShareLink
{
    public int Id { get; set; }
    public int VehicleInspectionId { get; set; }
    public VehicleInspection? VehicleInspection { get; set; }
    [Required, MaxLength(64)] public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? FirstViewedAtUtc { get; set; }
    public int TotalViews { get; set; }
}
