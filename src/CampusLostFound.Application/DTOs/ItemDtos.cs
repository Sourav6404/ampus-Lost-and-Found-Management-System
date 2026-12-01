using CampusLostFound.Domain.Enums;

namespace CampusLostFound.Application.DTOs;

public class PublicItemDto
{
    public Guid Id { get; set; }
    public string ReportReference { get; set; } = string.Empty;
    public ReportType ReportType { get; set; }
    public string Title { get; set; } = string.Empty;
    public ItemCategory Category { get; set; }
    public string Location { get; set; } = string.Empty;
    public DateTime ApproximateDate { get; set; }
    public string? Brand { get; set; }
    public string? Colour { get; set; }
    public string PublicDescription { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public ItemStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    
    // Privacy rules
    public bool HideIdentity { get; set; }
    public string ReporterDisplayName => HideIdentity ? "Anonymous Student" : ReporterName;
    public string ReporterName { get; set; } = string.Empty;
    public string ReporterContact => HideIdentity ? "Confidential (Admin Mediated)" : ReporterPhone;
    public string ReporterPhone { get; set; } = string.Empty;
}

public class ItemDetailDto : PublicItemDto
{
    /// <summary>
    /// Balance / Confidential details only populated for Admin / Security roles.
    /// </summary>
    public string? PrivateDetails { get; set; }
    public string ReporterStudentId { get; set; } = string.Empty;
    public bool IsAdminOrStaffView { get; set; }
}

public class CreateItemDto
{
    public ReportType ReportType { get; set; }
    public string Title { get; set; } = string.Empty;
    public ItemCategory Category { get; set; }
    public string Location { get; set; } = string.Empty;
    public DateTime ApproximateDate { get; set; } = DateTime.UtcNow;
    public string? Brand { get; set; }
    public string? Colour { get; set; }
    public string PublicDescription { get; set; } = string.Empty;
    public string? PrivateDetails { get; set; }
    public string? ImagePath { get; set; }
    public bool HideIdentity { get; set; }
}

public class ClaimOrFoundDto
{
    public Guid TargetItemId { get; set; }
    public string TargetReportRef { get; set; } = string.Empty;
    public string TargetTitle { get; set; } = string.Empty;
    public ItemCategory TargetCategory { get; set; }
    public ReportType TargetReportType { get; set; }
    
    /// <summary>
    /// "FoundIt" (I found this lost item) or "LostIt" (This is my found item)
    /// </summary>
    public string ActionType { get; set; } = "FoundIt";
    
    public string Location { get; set; } = string.Empty;
    public DateTime ApproximateDate { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Confidential details proving ownership / verification
    /// </summary>
    public string PrivateDetails { get; set; } = string.Empty;
    
    public string? ImagePath { get; set; }
    public bool HideIdentity { get; set; }
}
