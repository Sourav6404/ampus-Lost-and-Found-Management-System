using System.Security.Claims;
using CampusLostFound.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusLostFound.Web.Controllers;

[Authorize(Roles = "Admin,Security")]
public class AdminController : Controller
{
    private readonly IMatchingEngine _matchingEngine;
    private readonly IMatchRepository _matchRepo;
    private readonly IItemRepository _itemRepo;
    private readonly ICollegeDirectoryRepository _collegeDirRepo;

    public AdminController(
        IMatchingEngine matchingEngine,
        IMatchRepository matchRepo,
        IItemRepository itemRepo,
        ICollegeDirectoryRepository collegeDirRepo)
    {
        _matchingEngine = matchingEngine;
        _matchRepo = matchRepo;
        _itemRepo = itemRepo;
        _collegeDirRepo = collegeDirRepo;
    }

    public async Task<IActionResult> Index()
    {
        // 1. Fetch pending match alerts that require Admin Cross-Check & Approval
        var pendingAlerts = await _matchingEngine.GetPendingAlertsAsync();
        
        // 2. Fetch all matches
        var allMatches = await _matchRepo.GetAllMatchesAsync();
        
        // 3. Overall item stats
        var totalItems = await _itemRepo.GetCountAsync();

        // 4. Student directory count
        var allStudents = await _collegeDirRepo.GetAllAsync();

        ViewBag.PendingAlerts = pendingAlerts;
        ViewBag.TotalItems = totalItems;
        ViewBag.TotalStudents = allStudents.Count;
        ViewBag.PendingAlertsCount = pendingAlerts.Count;

        return View(allMatches);
    }

    // Confidential Student Directory - Admin / Security ONLY
    [HttpGet]
    public async Task<IActionResult> CollegeDirectory()
    {
        var records = await _collegeDirRepo.GetAllAsync();
        return View(records);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveMatch(Guid matchId, string? adminNotes)
    {
        var adminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Admin";
        var result = await _matchingEngine.ReviewMatchAsync(matchId, approve: true, adminNotes, adminUserId);

        if (result)
        {
            TempData["SuccessMessage"] = "Match APPROVED successfully! Dual notifications have been dispatched to both the Lost reporter and Found reporter with exchange instructions.";
        }
        else
        {
            TempData["ErrorMessage"] = "Could not approve the match. Record not found.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectMatch(Guid matchId, string? adminNotes)
    {
        var adminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Admin";
        var result = await _matchingEngine.ReviewMatchAsync(matchId, approve: false, adminNotes, adminUserId);

        if (result)
        {
            TempData["SuccessMessage"] = "Match rejected. Items have been returned to active search status.";
        }
        else
        {
            TempData["ErrorMessage"] = "Could not reject the match. Record not found.";
        }

        return RedirectToAction(nameof(Index));
    }
}
