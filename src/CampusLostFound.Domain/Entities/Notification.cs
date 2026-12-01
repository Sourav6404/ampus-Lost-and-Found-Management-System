namespace CampusLostFound.Domain.Entities;

public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public string UserId { get; set; } = string.Empty;
    
    public string UserStudentId { get; set; } = string.Empty;
    
    public string Title { get; set; } = string.Empty;
    
    public string Message { get; set; } = string.Empty;
    
    public string NotificationType { get; set; } = "MatchAlert";
    
    public Guid? RelatedItemId { get; set; }
    
    public Guid? RelatedMatchId { get; set; }
    
    public bool IsRead { get; set; } = false;
    
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
