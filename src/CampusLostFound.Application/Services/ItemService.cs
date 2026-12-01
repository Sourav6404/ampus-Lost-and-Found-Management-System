using CampusLostFound.Application.DTOs;
using CampusLostFound.Application.Interfaces;
using CampusLostFound.Domain.Entities;
using CampusLostFound.Domain.Enums;

namespace CampusLostFound.Application.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _itemRepo;
    private readonly IMatchingEngine _matchingEngine;

    public ItemService(IItemRepository itemRepo, IMatchingEngine matchingEngine)
    {
        _itemRepo = itemRepo;
        _matchingEngine = matchingEngine;
    }

    public async Task<List<PublicItemDto>> GetPublicFeedAsync(ReportType? type = null, ItemCategory? category = null, string? query = null)
    {
        var items = await _itemRepo.GetAllPublicActiveAsync(type, category, query);
        return items.Select(MapToPublicDto).ToList();
    }

    public async Task<ItemDetailDto?> GetItemDetailsAsync(Guid id, string? currentUserId, bool isAdminOrSecurity)
    {
        var item = await _itemRepo.GetByIdAsync(id);
        if (item == null) return null;

        var isOwner = !string.IsNullOrEmpty(currentUserId) && item.ReporterUserId == currentUserId;
        var canSeePrivate = isAdminOrSecurity || isOwner;

        return new ItemDetailDto
        {
            Id = item.Id,
            ReportReference = item.ReportReference,
            ReportType = item.ReportType,
            Title = item.Title,
            Category = item.Category,
            Location = item.Location,
            ApproximateDate = item.ApproximateDate,
            Brand = item.Brand,
            Colour = item.Colour,
            PublicDescription = item.PublicDescription,
            ImagePath = item.ImagePath,
            Status = item.Status,
            CreatedAtUtc = item.CreatedAtUtc,
            HideIdentity = item.HideIdentity,
            ReporterName = item.ReporterName,
            ReporterPhone = item.ReporterPhone,
            ReporterStudentId = canSeePrivate ? item.ReporterStudentId : (item.HideIdentity ? "REDACTED" : item.ReporterStudentId),
            PrivateDetails = canSeePrivate ? item.PrivateDetails : "[REDACTED - Visible only to Campus Security & Admin]",
            IsAdminOrStaffView = isAdminOrSecurity
        };
    }

    public async Task<Item> CreateReportAsync(CreateItemDto dto, string userId, string userName, string studentId, string phone)
    {
        var count = await _itemRepo.GetCountAsync();
        var prefix = dto.ReportType == ReportType.Lost ? "LST" : "FND";
        var refCode = $"{prefix}-{DateTime.UtcNow.Year}-{(count + 101):D5}";

        var item = new Item
        {
            ReportReference = refCode,
            ReportType = dto.ReportType,
            Title = dto.Title.Trim(),
            Category = dto.Category,
            Location = dto.Location.Trim(),
            ApproximateDate = dto.ApproximateDate,
            Brand = dto.Brand?.Trim(),
            Colour = dto.Colour?.Trim(),
            PublicDescription = dto.PublicDescription.Trim(),
            PrivateDetails = dto.PrivateDetails?.Trim(),
            ImagePath = dto.ImagePath,
            HideIdentity = dto.HideIdentity,
            ReporterUserId = userId,
            ReporterName = userName,
            ReporterStudentId = studentId,
            ReporterPhone = phone,
            Status = ItemStatus.Active,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _itemRepo.AddAsync(item);

        // Automatically trigger matching engine evaluation against opposite reports!
        await _matchingEngine.EvaluateNewItemMatchesAsync(item);

        return item;
    }

    public async Task<List<PublicItemDto>> GetMyReportsAsync(string userId)
    {
        var items = await _itemRepo.GetUserReportsAsync(userId);
        return items.Select(MapToPublicDto).ToList();
    }

    private static PublicItemDto MapToPublicDto(Item item)
    {
        return new PublicItemDto
        {
            Id = item.Id,
            ReportReference = item.ReportReference,
            ReportType = item.ReportType,
            Title = item.Title,
            Category = item.Category,
            Location = item.Location,
            ApproximateDate = item.ApproximateDate,
            Brand = item.Brand,
            Colour = item.Colour,
            PublicDescription = item.PublicDescription,
            ImagePath = item.ImagePath,
            Status = item.Status,
            CreatedAtUtc = item.CreatedAtUtc,
            HideIdentity = item.HideIdentity,
            ReporterName = item.ReporterName,
            ReporterPhone = item.ReporterPhone
        };
    }
}
