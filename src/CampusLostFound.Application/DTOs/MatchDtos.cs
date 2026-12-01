using CampusLostFound.Domain.Enums;

namespace CampusLostFound.Application.DTOs;

public class AdminMatchAlertDto
{
    public Guid MatchId { get; set; }
    public int MatchScore { get; set; }
    public string MatchReasons { get; set; } = string.Empty;
    public MatchStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    
    // Lost Item Summary
    public Guid LostItemId { get; set; }
    public string LostReportRef { get; set; } = string.Empty;
    public string LostTitle { get; set; } = string.Empty;
    public string LostCategory { get; set; } = string.Empty;
    public string LostLocation { get; set; } = string.Empty;
    public string LostPublicDesc { get; set; } = string.Empty;
    public string? LostPrivateDetails { get; set; }
    public string LostReporterName { get; set; } = string.Empty;
    public string LostReporterPhone { get; set; } = string.Empty;
    public string LostReporterStudentId { get; set; } = string.Empty;
    
    // Found Item Summary
    public Guid FoundItemId { get; set; }
    public string FoundReportRef { get; set; } = string.Empty;
    public string FoundTitle { get; set; } = string.Empty;
    public string FoundCategory { get; set; } = string.Empty;
    public string FoundLocation { get; set; } = string.Empty;
    public string FoundPublicDesc { get; set; } = string.Empty;
    public string? FoundPrivateDetails { get; set; }
    public string FoundReporterName { get; set; } = string.Empty;
    public string FoundReporterPhone { get; set; } = string.Empty;
    public string FoundReporterStudentId { get; set; } = string.Empty;
}

public class MatchReviewActionDto
{
    public Guid MatchId { get; set; }
    public bool Approve { get; set; }
    public string? AdminNotes { get; set; }
}
