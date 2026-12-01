using CampusLostFound.Domain.Enums;

namespace CampusLostFound.Domain.Entities;

public class MatchRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid LostItemId { get; set; }
    public Item? LostItem { get; set; }
    
    public Guid FoundItemId { get; set; }
    public Item? FoundItem { get; set; }
    
    public int MatchScore { get; set; }
    
    public string MatchReasons { get; set; } = string.Empty;
    
    /// <summary>
    /// Matching items pop up on the admin dashboard as an alert.
    /// Admin cross-checks them before approving or rejecting.
    /// </summary>
    public MatchStatus Status { get; set; } = MatchStatus.PendingAdminReview;
    
    public string? AdminNotes { get; set; }
    
    public DateTime? ApprovedAtUtc { get; set; }
    
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
