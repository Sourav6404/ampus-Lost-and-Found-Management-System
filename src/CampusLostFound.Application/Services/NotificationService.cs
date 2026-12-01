using CampusLostFound.Application.Interfaces;
using CampusLostFound.Domain.Entities;

namespace CampusLostFound.Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepo;

    public NotificationService(INotificationRepository notificationRepo)
    {
        _notificationRepo = notificationRepo;
    }

    public async Task SendNotificationAsync(string userId, string studentId, string title, string message, string type, Guid? itemId = null, Guid? matchId = null)
    {
        var notification = new Notification
        {
            UserId = userId,
            UserStudentId = studentId,
            Title = title,
            Message = message,
            NotificationType = type,
            RelatedItemId = itemId,
            RelatedMatchId = matchId,
            IsRead = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _notificationRepo.AddAsync(notification);
    }

    public async Task<List<Notification>> GetUserNotificationsAsync(string userId)
    {
        return await _notificationRepo.GetUserNotificationsAsync(userId);
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        return await _notificationRepo.GetUnreadCountAsync(userId);
    }

    public async Task MarkAllReadAsync(string userId)
    {
        await _notificationRepo.MarkAllReadAsync(userId);
    }
}
