using CampusLostFound.Application.Interfaces;
using CampusLostFound.Domain.Entities;
using CampusLostFound.Domain.Enums;
using CampusLostFound.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusLostFound.Infrastructure.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly ApplicationDbContext _db;

    public ItemRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Item?> GetByIdAsync(Guid id)
    {
        return await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<Item>> GetAllPublicActiveAsync(ReportType? type = null, ItemCategory? category = null, string? query = null)
    {
        var q = _db.Items.AsNoTracking().Where(i => i.Status != ItemStatus.Closed && i.Status != ItemStatus.HandedOver);

        if (type.HasValue)
        {
            q = q.Where(i => i.ReportType == type.Value);
        }

        if (category.HasValue)
        {
            q = q.Where(i => i.Category == category.Value);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var cleanQuery = query.Trim().ToLower();
            q = q.Where(i => i.Title.ToLower().Contains(cleanQuery) ||
                             i.PublicDescription.ToLower().Contains(cleanQuery) ||
                             i.Location.ToLower().Contains(cleanQuery) ||
                             (i.Brand != null && i.Brand.ToLower().Contains(cleanQuery)) ||
                             (i.Colour != null && i.Colour.ToLower().Contains(cleanQuery)));
        }

        return await q.OrderByDescending(i => i.CreatedAtUtc).ToListAsync();
    }

    public async Task<List<Item>> GetUserReportsAsync(string userId)
    {
        return await _db.Items.AsNoTracking()
            .Where(i => i.ReporterUserId == userId)
            .OrderByDescending(i => i.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<List<Item>> GetOppositeTypeActiveItemsAsync(ReportType type)
    {
        return await _db.Items
            .Where(i => i.ReportType == type && (i.Status == ItemStatus.Active || i.Status == ItemStatus.PotentialMatchFound))
            .OrderByDescending(i => i.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task AddAsync(Item item)
    {
        await _db.Items.AddAsync(item);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Item item)
    {
        _db.Items.Update(item);
        await _db.SaveChangesAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _db.Items.CountAsync();
    }
}

public class MatchRepository : IMatchRepository
{
    private readonly ApplicationDbContext _db;

    public MatchRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<MatchRecord?> GetByIdAsync(Guid id)
    {
        return await _db.Matches
            .Include(m => m.LostItem)
            .Include(m => m.FoundItem)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<MatchRecord>> GetPendingMatchesAsync()
    {
        return await _db.Matches.AsNoTracking()
            .Include(m => m.LostItem)
            .Include(m => m.FoundItem)
            .Where(m => m.Status == MatchStatus.PendingAdminReview)
            .OrderByDescending(m => m.MatchScore)
            .ThenByDescending(m => m.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<List<MatchRecord>> GetAllMatchesAsync()
    {
        return await _db.Matches.AsNoTracking()
            .Include(m => m.LostItem)
            .Include(m => m.FoundItem)
            .OrderByDescending(m => m.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<List<MatchRecord>> GetUserMatchesAsync(string userId)
    {
        return await _db.Matches.AsNoTracking()
            .Include(m => m.LostItem)
            .Include(m => m.FoundItem)
            .Where(m => (m.LostItem != null && m.LostItem.ReporterUserId == userId) ||
                        (m.FoundItem != null && m.FoundItem.ReporterUserId == userId))
            .OrderByDescending(m => m.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<bool> MatchExistsAsync(Guid lostId, Guid foundId)
    {
        return await _db.Matches.AnyAsync(m => m.LostItemId == lostId && m.FoundItemId == foundId);
    }

    public async Task AddAsync(MatchRecord match)
    {
        await _db.Matches.AddAsync(match);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(MatchRecord match)
    {
        _db.Matches.Update(match);
        await _db.SaveChangesAsync();
    }
}

public class CollegeDirectoryRepository : ICollegeDirectoryRepository
{
    private readonly ApplicationDbContext _db;

    public CollegeDirectoryRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<CollegeStudentDirectory?> FindByStudentIdAsync(string studentId)
    {
        return await _db.CollegeStudents.FirstOrDefaultAsync(s => s.StudentId == studentId);
    }

    public async Task<bool> IsRegisteredAsync(string studentId)
    {
        return await _db.CollegeStudents.AnyAsync(s => s.StudentId == studentId && s.IsRegistered);
    }

    public async Task MarkAsRegisteredAsync(string studentId)
    {
        var student = await _db.CollegeStudents.FirstOrDefaultAsync(s => s.StudentId == studentId);
        if (student != null)
        {
            student.IsRegistered = true;
            await _db.SaveChangesAsync();
        }
    }

    public async Task<List<CollegeStudentDirectory>> GetAllAsync()
    {
        return await _db.CollegeStudents.AsNoTracking().OrderBy(s => s.StudentId).ToListAsync();
    }
}

public class NotificationRepository : INotificationRepository
{
    private readonly ApplicationDbContext _db;

    public NotificationRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Notification notification)
    {
        await _db.Notifications.AddAsync(notification);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Notification>> GetUserNotificationsAsync(string userId)
    {
        return await _db.Notifications.AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        return await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAllReadAsync(string userId)
    {
        var unread = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var n in unread)
        {
            n.IsRead = true;
        }
        await _db.SaveChangesAsync();
    }
}
