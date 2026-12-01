using CampusLostFound.Application.DTOs;
using CampusLostFound.Domain.Entities;
using CampusLostFound.Domain.Enums;

namespace CampusLostFound.Application.Interfaces;

public interface ICollegeVerificationService
{
    Task<VerificationResultDto> VerifyStudentAsync(string studentId, string fullName, string fatherName, string phoneNumber);
}

public interface IMatchingEngine
{
    Task EvaluateNewItemMatchesAsync(Item newItem);
    Task<List<AdminMatchAlertDto>> GetPendingAlertsAsync();
    Task<bool> ReviewMatchAsync(Guid matchId, bool approve, string? adminNotes, string adminUserId);
}

public interface IItemService
{
    Task<List<PublicItemDto>> GetPublicFeedAsync(ReportType? type = null, ItemCategory? category = null, string? query = null);
    Task<ItemDetailDto?> GetItemDetailsAsync(Guid id, string? currentUserId, bool isAdminOrSecurity);
    Task<Item> CreateReportAsync(CreateItemDto dto, string userId, string userName, string studentId, string phone);
    Task<List<PublicItemDto>> GetMyReportsAsync(string userId);
}

public interface INotificationService
{
    Task SendNotificationAsync(string userId, string studentId, string title, string message, string type, Guid? itemId = null, Guid? matchId = null);
    Task<List<Notification>> GetUserNotificationsAsync(string userId);
    Task<int> GetUnreadCountAsync(string userId);
    Task MarkAllReadAsync(string userId);
}
