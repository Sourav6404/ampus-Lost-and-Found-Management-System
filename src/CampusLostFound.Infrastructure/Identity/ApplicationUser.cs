using Microsoft.AspNetCore.Identity;

namespace CampusLostFound.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// Strict 8-digit numeric college student ID.
    /// </summary>
    public string StudentId { get; set; } = string.Empty;
    
    public string FatherName { get; set; } = string.Empty;
    
    public string Department { get; set; } = string.Empty;
    
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
