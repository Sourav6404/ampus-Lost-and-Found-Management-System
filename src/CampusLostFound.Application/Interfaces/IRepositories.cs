using CampusLostFound.Domain.Entities;
using CampusLostFound.Domain.Enums;

namespace CampusLostFound.Application.Interfaces;

public interface IItemRepository
{
    Task<Item?> GetByIdAsync(Guid id);
    Task<List<Item>> GetAllPublicActiveAsync(ReportType? type = null, ItemCategory? category = null, string? query = null);
    Task<List<Item>> GetUserReportsAsync(string userId);
    Task<List<Item>> GetOppositeTypeActiveItemsAsync(ReportType type);
    Task AddAsync(Item item);
    Task UpdateAsync(Item item);
    Task<int> GetCountAsync();
}

public interface IMatchRepository
{
    Task<MatchRecord?> GetByIdAsync(Guid id);
    Task<List<MatchRecord>> GetPendingMatchesAsync();
    Task<List<MatchRecord>> GetAllMatchesAsync();
    Task<List<MatchRecord>> GetUserMatchesAsync(string userId);
    Task<bool> MatchExistsAsync(Guid lostId, Guid foundId);
    Task AddAsync(MatchRecord match);
    Task UpdateAsync(MatchRecord match);
}

public interface ICollegeDirectoryRepository
{
    Task<CollegeStudentDirectory?> FindByStudentIdAsync(string studentId);
    Task<bool> IsRegisteredAsync(string studentId);
    Task MarkAsRegisteredAsync(string studentId);
    Task<List<CollegeStudentDirectory>> GetAllAsync();
}

public interface INotificationRepository
{
    Task AddAsync(Notification notification);
    Task<List<Notification>> GetUserNotificationsAsync(string userId);
    Task<int> GetUnreadCountAsync(string userId);
    Task MarkAllReadAsync(string userId);
}
