namespace CampusLostFound.Domain.Entities;

public class CollegeStudentDirectory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    /// <summary>
    /// Strict 8-digit numeric college registration number (e.g., 12345678, 12308463).
    /// </summary>
    public string StudentId { get; set; } = string.Empty;
    
    public string FullName { get; set; } = string.Empty;
    
    public string FatherName { get; set; } = string.Empty;
    
    public string PhoneNumber { get; set; } = string.Empty;
    
    public string Department { get; set; } = string.Empty;
    
    public bool IsRegistered { get; set; } = false;
    
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
