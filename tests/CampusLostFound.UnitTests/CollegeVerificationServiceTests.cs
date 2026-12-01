using CampusLostFound.Application.Interfaces;
using CampusLostFound.Application.Services;
using CampusLostFound.Domain.Entities;

namespace CampusLostFound.UnitTests;

public class CollegeVerificationServiceTests
{
    private class FakeCollegeDirectoryRepository : ICollegeDirectoryRepository
    {
        private readonly List<CollegeStudentDirectory> _records;

        public FakeCollegeDirectoryRepository(List<CollegeStudentDirectory> records)
        {
            _records = records;
        }

        public Task<CollegeStudentDirectory?> FindByStudentIdAsync(string studentId) =>
            Task.FromResult(_records.FirstOrDefault(r => r.StudentId == studentId));

        public Task<bool> IsRegisteredAsync(string studentId) =>
            Task.FromResult(_records.Any(r => r.StudentId == studentId && r.IsRegistered));

        public Task MarkAsRegisteredAsync(string studentId)
        {
            var student = _records.FirstOrDefault(r => r.StudentId == studentId);
            if (student != null) student.IsRegistered = true;
            return Task.CompletedTask;
        }

        public Task<List<CollegeStudentDirectory>> GetAllAsync() =>
            Task.FromResult(_records);
    }

    private static CollegeVerificationService CreateService(List<CollegeStudentDirectory>? seed = null)
    {
        var data = seed ?? new List<CollegeStudentDirectory>
        {
            new()
            {
                StudentId = "34567890",
                FullName = "Vikramaditya Singh",
                FatherName = "Devendra Singh",
                PhoneNumber = "9834567890",
                Department = "Civil Engineering",
                IsRegistered = false
            },
            new()
            {
                StudentId = "12345678",
                FullName = "Rahul Sharma",
                FatherName = "Rajesh Sharma",
                PhoneNumber = "9812345678",
                Department = "Mechanical Engineering",
                IsRegistered = true
            }
        };

        return new CollegeVerificationService(new FakeCollegeDirectoryRepository(data));
    }

    [Theory]
    [InlineData("1234567")]     // 7 digits
    [InlineData("123456789")]   // 9 digits
    [InlineData("1234567A")]    // contains alphabet
    [InlineData("")]            // empty
    public async Task VerifyStudentAsync_InvalidStudentIdFormat_ReturnsFailure(string badId)
    {
        var service = CreateService();

        var result = await service.VerifyStudentAsync(badId, "Vikramaditya Singh", "Devendra Singh", "9834567890");

        Assert.False(result.IsValid);
        Assert.Contains("exactly 8 digits", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task VerifyStudentAsync_UnknownStudentId_ReturnsFailure()
    {
        var service = CreateService();

        var result = await service.VerifyStudentAsync("99999999", "Unknown Student", "Father", "9999999999");

        Assert.False(result.IsValid);
        Assert.Contains("does not exist", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task VerifyStudentAsync_AlreadyRegistered_ReturnsFailure()
    {
        var service = CreateService();

        var result = await service.VerifyStudentAsync("12345678", "Rahul Sharma", "Rajesh Sharma", "9812345678");

        Assert.False(result.IsValid);
        Assert.Contains("already been registered", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task VerifyStudentAsync_MismatchedFatherName_ReturnsFailure()
    {
        var service = CreateService();

        var result = await service.VerifyStudentAsync("34567890", "Vikramaditya Singh", "Wrong Father", "9834567890");

        Assert.False(result.IsValid);
        Assert.Contains("Father's Name", result.ErrorMessage);
    }

    [Fact]
    public async Task VerifyStudentAsync_MismatchedPhone_ReturnsFailure()
    {
        var service = CreateService();

        var result = await service.VerifyStudentAsync("34567890", "Vikramaditya Singh", "Devendra Singh", "9000000000");

        Assert.False(result.IsValid);
        Assert.Contains("Phone Number", result.ErrorMessage);
    }

    [Fact]
    public async Task VerifyStudentAsync_AllFourFactorsMatch_ReturnsSuccessAndDepartment()
    {
        var service = CreateService();

        var result = await service.VerifyStudentAsync("34567890", "  vikramaditya   singh ", "DEVENDRA SINGH", "+91-9834567890");

        Assert.True(result.IsValid);
        Assert.Equal("Civil Engineering", result.Department);
    }
}
