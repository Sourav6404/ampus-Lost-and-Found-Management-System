using System.Security.Claims;
using CampusLostFound.Application.DTOs;
using CampusLostFound.Application.Interfaces;
using CampusLostFound.Domain.Entities;
using CampusLostFound.Domain.Enums;
using CampusLostFound.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusLostFound.Web.Controllers;

public class ItemsController : Controller
{
    private readonly IItemService _itemService;
    private readonly IItemRepository _itemRepo;
    private readonly IMatchRepository _matchRepo;
    private readonly UserManager<ApplicationUser> _userManager;

    public ItemsController(
        IItemService itemService, 
        IItemRepository itemRepo,
        IMatchRepository matchRepo,
        UserManager<ApplicationUser> userManager)
    {
        _itemService = itemService;
        _itemRepo = itemRepo;
        _matchRepo = matchRepo;
        _userManager = userManager;
    }

    // Common Public Page: Shows both Lost & Found items with less/basic info
    public async Task<IActionResult> Index(ReportType? type, ItemCategory? category, string? query)
    {
        ViewBag.SelectedType = type;
        ViewBag.SelectedCategory = category;
        ViewBag.Query = query;

        var items = await _itemService.GetPublicFeedAsync(type, category, query);
        return View(items);
    }

    // Item Details: Public details visible to all; Private balance details only visible to Admin/Security/Owner
    public async Task<IActionResult> Details(Guid id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdminOrSecurity = User.IsInRole("Admin") || User.IsInRole("Security");

        var item = await _itemService.GetItemDetailsAsync(id, currentUserId, isAdminOrSecurity);
        if (item == null) return NotFound();

        return View(item);
    }

    [Authorize]
    [HttpGet]
    public IActionResult ReportLost()
    {
        return View(new CreateItemDto { ReportType = ReportType.Lost });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReportLost(CreateItemDto model, IFormFile? photo)
    {
        model.ReportType = ReportType.Lost;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // Photo is OPTIONAL for Lost items
        if (photo != null && photo.Length > 0)
        {
            var (savedPath, photoError) = await SaveValidatedPhotoAsync(photo);
            if (photoError != null)
            {
                ModelState.AddModelError("photo", photoError);
                return View(model);
            }
            model.ImagePath = savedPath;
        }

        var created = await _itemService.CreateReportAsync(
            model,
            userId: user.Id,
            userName: user.FullName,
            studentId: user.StudentId,
            phone: user.PhoneNumber ?? ""
        );

        TempData["SuccessMessage"] = $"Your Lost Item Report ({created.ReportReference}) was successfully posted! Our matching engine is scanning found records.";
        return RedirectToAction(nameof(Details), new { id = created.Id });
    }

    [Authorize]
    [HttpGet]
    public IActionResult ReportFound()
    {
        return View(new CreateItemDto { ReportType = ReportType.Found });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReportFound(CreateItemDto model, IFormFile? photo)
    {
        model.ReportType = ReportType.Found;

        // Photo is MANDATORY for Found items
        if (photo == null || photo.Length == 0)
        {
            ModelState.AddModelError("photo", "A photograph is MANDATORY when reporting a found item to allow security verification.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var (savedPath, photoError) = await SaveValidatedPhotoAsync(photo!);
        if (photoError != null)
        {
            ModelState.AddModelError("photo", photoError);
            return View(model);
        }
        model.ImagePath = savedPath;

        var created = await _itemService.CreateReportAsync(
            model,
            userId: user.Id,
            userName: user.FullName,
            studentId: user.StudentId,
            phone: user.PhoneNumber ?? ""
        );

        TempData["SuccessMessage"] = $"Thank you! Your Found Item Report ({created.ReportReference}) has been registered safely with photo proof. Confidential details are encrypted.";
        return RedirectToAction(nameof(Details), new { id = created.Id });
    }

    // Interactive Action: "I Found This!" (for a Lost item) OR "This is Mine!" (for a Found item)
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ClaimOrFound(Guid targetItemId, string actionType)
    {
        var target = await _itemRepo.GetByIdAsync(targetItemId);
        if (target == null) return NotFound();

        var vm = new ClaimOrFoundDto
        {
            TargetItemId = target.Id,
            TargetReportRef = target.ReportReference,
            TargetTitle = target.Title,
            TargetCategory = target.Category,
            TargetReportType = target.ReportType,
            ActionType = string.Equals(actionType, "LostIt", StringComparison.OrdinalIgnoreCase) ? "LostIt" : "FoundIt",
            Location = target.Location
        };

        return View(vm);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClaimOrFound(ClaimOrFoundDto model, IFormFile? photo)
    {
        var target = await _itemRepo.GetByIdAsync(model.TargetItemId);
        if (target == null) return NotFound();

        var isFoundAction = string.Equals(model.ActionType, "FoundIt", StringComparison.OrdinalIgnoreCase);

        // Photo rule: MANDATORY for found object, OPTIONAL for lost object
        if (isFoundAction && (photo == null || photo.Length == 0))
        {
            ModelState.AddModelError("photo", "A photograph is MANDATORY when submitting a found item report to confirm its recovery and condition.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        string? imagePath = null;
        if (photo != null && photo.Length > 0)
        {
            var (savedPath, photoError) = await SaveValidatedPhotoAsync(photo);
            if (photoError != null)
            {
                ModelState.AddModelError("photo", photoError);
                return View(model);
            }
            imagePath = savedPath;
        }

        // Determine new report type:
        // If target was Lost and user says "I Found It" -> create a Found item.
        // If target was Found and user says "This is Mine (I Lost It)" -> create a Lost item.
        var newType = isFoundAction ? ReportType.Found : ReportType.Lost;
        var count = await _itemRepo.GetCountAsync();
        var prefix = newType == ReportType.Lost ? "LST" : "FND";
        var refCode = $"{prefix}-{DateTime.UtcNow.Year}-{(count + 101):D5}";

        var newItem = new Item
        {
            ReportReference = refCode,
            ReportType = newType,
            Title = isFoundAction ? $"Found: {target.Title}" : $"Claimed: {target.Title}",
            Category = target.Category,
            Location = model.Location.Trim(),
            ApproximateDate = model.ApproximateDate,
            Brand = target.Brand,
            Colour = target.Colour,
            PublicDescription = model.Description.Trim(),
            PrivateDetails = model.PrivateDetails.Trim(),
            ImagePath = imagePath,
            HideIdentity = model.HideIdentity,
            ReporterUserId = user.Id,
            ReporterName = user.FullName,
            ReporterStudentId = user.StudentId,
            ReporterPhone = user.PhoneNumber ?? "",
            Status = ItemStatus.Active,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _itemRepo.AddAsync(newItem);

        // Anti-Fraud Verification Protocol:
        // Compare claimant's submitted secrets with target item's confidential non-public records
        var (score, reason, isPotentialFraud) = MatchingEngine.EvaluateAntiFraudClaim(target, model.PrivateDetails);

        var lostId = target.ReportType == ReportType.Lost ? target.Id : newItem.Id;
        var foundId = target.ReportType == ReportType.Found ? target.Id : newItem.Id;

        var directMatch = new MatchRecord
        {
            LostItemId = lostId,
            FoundItemId = foundId,
            MatchScore = score,
            MatchReasons = $"{reason} | Submitter: {user.FullName} ({user.StudentId})",
            Status = MatchStatus.PendingAdminReview,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _matchRepo.AddAsync(directMatch);

        if (!isPotentialFraud)
        {
            // Authentic match: update status and alert admin dashboard
            target.Status = ItemStatus.PotentialMatchFound;
            newItem.Status = ItemStatus.PotentialMatchFound;
            await _itemRepo.UpdateAsync(target);
            await _itemRepo.UpdateAsync(newItem);

            TempData["SuccessMessage"] = isFoundAction
                ? $"Verified Match! Your found report ({newItem.ReportReference}) matched the confidential ownership records for {target.ReportReference}. Campus Administrator has received an urgent alert to review and approve the exchange."
                : $"Verified Match! Your ownership claim ({newItem.ReportReference}) matched the non-public verification secrets for {target.ReportReference}. Campus Security & Admin have received an urgent alert for handover approval.";
        }
        else
        {
            // Suspicious / Pure public repetition: Hold for further enquiries without sounding urgent admin alert
            TempData["ErrorMessage"] = "Notice: The details provided could not be matched with the confidential non-public verification records on file. Your report has been queued (" + newItem.ReportReference + ") pending further campus security enquiries.";
        }

        return RedirectToAction(nameof(Details), new { id = newItem.Id });
    }

    [Authorize]
    public async Task<IActionResult> MyReports()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId)) return Challenge();

        var myItems = await _itemService.GetMyReportsAsync(currentUserId);
        return View(myItems);
    }

    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp"
    };

    private const long MaxPhotoBytes = 5 * 1024 * 1024; // 5 MB

    /// <summary>
    /// Validates image extension and file size before saving uploaded item evidence to wwwroot/uploads.
    /// </summary>
    private static async Task<(string? ImagePath, string? ErrorMessage)> SaveValidatedPhotoAsync(IFormFile photo)
    {
        var ext = Path.GetExtension(photo.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedImageExtensions.Contains(ext))
        {
            return (null, "Invalid image format. Allowed formats: .jpg, .jpeg, .png, .gif, .webp.");
        }

        if (photo.Length > MaxPhotoBytes)
        {
            return (null, "Image file size exceeds the 5 MB limit.");
        }

        var safeFileName = $"{Guid.NewGuid()}{ext.ToLowerInvariant()}";
        var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        Directory.CreateDirectory(uploadDir);

        var filePath = Path.Combine(uploadDir, safeFileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await photo.CopyToAsync(stream);
        }

        return ($"/uploads/{safeFileName}", null);
    }
}
