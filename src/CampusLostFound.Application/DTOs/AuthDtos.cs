namespace CampusLostFound.Application.DTOs;

public class RegisterStudentDto
{
    /// <summary>
    /// Strict 8-digit numeric college registration ID (digits only, no alphabets).
    /// </summary>
    public string StudentId { get; set; } = string.Empty;
    
    public string FullName { get; set; } = string.Empty;
    
    public string FatherName { get; set; } = string.Empty;
    
    public string PhoneNumber { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginDto
{
    public string StudentIdOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

public class VerificationResultDto
{
    public bool IsValid { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public string? Department { get; set; }
}
