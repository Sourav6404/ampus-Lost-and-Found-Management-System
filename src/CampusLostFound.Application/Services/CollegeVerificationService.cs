using System.Text.RegularExpressions;
using CampusLostFound.Application.DTOs;
using CampusLostFound.Application.Interfaces;

namespace CampusLostFound.Application.Services;

public class CollegeVerificationService : ICollegeVerificationService
{
    private readonly ICollegeDirectoryRepository _directoryRepo;

    public CollegeVerificationService(ICollegeDirectoryRepository directoryRepo)
    {
        _directoryRepo = directoryRepo;
    }

    public async Task<VerificationResultDto> VerifyStudentAsync(string studentId, string fullName, string fatherName, string phoneNumber)
    {
        // 1. Strict 8-digit numeric validation (no alphabets, no symbols)
        if (string.IsNullOrWhiteSpace(studentId) || !Regex.IsMatch(studentId.Trim(), @"^\d{8}$"))
        {
            return new VerificationResultDto
            {
                IsValid = false,
                ErrorMessage = "Invalid College ID: Must be exactly 8 digits with NO alphabets or special characters (e.g. 12308463)."
            };
        }

        // 2. Check if student ID exists in official college database
        var student = await _directoryRepo.FindByStudentIdAsync(studentId.Trim());
        if (student == null)
        {
            return new VerificationResultDto
            {
                IsValid = false,
                ErrorMessage = $"College ID '{studentId}' does not exist in the University Student Database."
            };
        }

        // 3. Check if account was already registered
        if (student.IsRegistered)
        {
            return new VerificationResultDto
            {
                IsValid = false,
                ErrorMessage = $"An account has already been registered for Student ID '{studentId}'. Please login instead."
            };
        }

        // 4. Verify Full Name (case-insensitive substring/normalized comparison)
        if (!Normalize(student.FullName).Equals(Normalize(fullName), StringComparison.OrdinalIgnoreCase))
        {
            return new VerificationResultDto
            {
                IsValid = false,
                ErrorMessage = "Full Name does not match the official college database records for this Student ID."
            };
        }

        // 5. Verify Father's Name
        if (!Normalize(student.FatherName).Equals(Normalize(fatherName), StringComparison.OrdinalIgnoreCase))
        {
            return new VerificationResultDto
            {
                IsValid = false,
                ErrorMessage = "Father's Name does not match the university record for this Student ID."
            };
        }

        // 6. Verify Phone Number (digits only comparison)
        var cleanInputPhone = Regex.Replace(phoneNumber ?? "", @"\D", "");
        var cleanDbPhone = Regex.Replace(student.PhoneNumber ?? "", @"\D", "");
        if (cleanInputPhone.Length < 10 || !cleanDbPhone.EndsWith(cleanInputPhone) && !cleanInputPhone.EndsWith(cleanDbPhone))
        {
            return new VerificationResultDto
            {
                IsValid = false,
                ErrorMessage = "Phone Number does not match the registered contact on file in the college database."
            };
        }

        return new VerificationResultDto
        {
            IsValid = true,
            Department = student.Department
        };
    }

    private static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        return Regex.Replace(input.Trim(), @"\s+", " ");
    }
}
