using CampusLostFound.Domain.Enums;

namespace CampusLostFound.Domain.Entities;

public class Item
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public string ReportReference { get; set; } = string.Empty;
    
    public ReportType ReportType { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    public ItemCategory Category { get; set; }
    
    public string Location { get; set; } = string.Empty;
    
    public DateTime ApproximateDate { get; set; } = DateTime.UtcNow;
    
    public string? Brand { get; set; }
    
    public string? Colour { get; set; }
    
    /// <summary>
    /// Basic description visible on the public common board.
    /// </summary>
    public string PublicDescription { get; set; } = string.Empty;
    
    /// <summary>
    /// Confidential balance details (e.g., serial numbers, wallet cash breakdown, internal engravings, PIN/passcode hint).
    /// Strictly HIDDEN from the public and only visible to Admin/Security.
    /// </summary>
    public string? PrivateDetails { get; set; }
    
    public string? ImagePath { get; set; }
    
    public ItemStatus Status { get; set; } = ItemStatus.Active;
    
    // Reporter Information
    public string ReporterUserId { get; set; } = string.Empty;
    public string ReporterName { get; set; } = string.Empty;
    public string ReporterStudentId { get; set; } = string.Empty;
    public string ReporterPhone { get; set; } = string.Empty;
    
    /// <summary>
    /// User choice to hide profile on public listings.
    /// If true, their name and contact information will NOT be visible on public lost/found pages.
    /// </summary>
    public bool HideIdentity { get; set; } = false;
    
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
