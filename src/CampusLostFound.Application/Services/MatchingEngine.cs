using System.Text.RegularExpressions;
using CampusLostFound.Application.DTOs;
using CampusLostFound.Application.Interfaces;
using CampusLostFound.Domain.Entities;
using CampusLostFound.Domain.Enums;

namespace CampusLostFound.Application.Services;

public class MatchingEngine : IMatchingEngine
{
    private readonly IMatchRepository _matchRepo;
    private readonly IItemRepository _itemRepo;
    private readonly INotificationService _notificationService;

    public MatchingEngine(
        IMatchRepository matchRepo, 
        IItemRepository itemRepo, 
        INotificationService notificationService)
    {
        _matchRepo = matchRepo;
        _itemRepo = itemRepo;
        _notificationService = notificationService;
    }

    public async Task EvaluateNewItemMatchesAsync(Item newItem)
    {
        // Find active items of the opposite type
        var oppositeType = newItem.ReportType == ReportType.Lost ? ReportType.Found : ReportType.Lost;
        var candidates = await _itemRepo.GetOppositeTypeActiveItemsAsync(oppositeType);

        foreach (var candidate in candidates)
        {
            var lostItem = newItem.ReportType == ReportType.Lost ? newItem : candidate;
            var foundItem = newItem.ReportType == ReportType.Found ? newItem : candidate;

            if (await _matchRepo.MatchExistsAsync(lostItem.Id, foundItem.Id))
            {
                continue;
            }

            var (score, reasons) = CalculateSimilarity(lostItem, foundItem);

            // Minimum threshold for potential match alert
            if (score >= 50)
            {
                var match = new MatchRecord
                {
                    LostItemId = lostItem.Id,
                    FoundItemId = foundItem.Id,
                    MatchScore = score,
                    MatchReasons = string.Join("; ", reasons),
                    Status = MatchStatus.PendingAdminReview
                };

                await _matchRepo.AddAsync(match);

                // Update items to indicate pending potential match
                if (lostItem.Status == ItemStatus.Active)
                {
                    lostItem.Status = ItemStatus.PotentialMatchFound;
                    await _itemRepo.UpdateAsync(lostItem);
                }
                if (foundItem.Status == ItemStatus.Active)
                {
                    foundItem.Status = ItemStatus.PotentialMatchFound;
                    await _itemRepo.UpdateAsync(foundItem);
                }
            }
        }
    }

    public async Task<List<AdminMatchAlertDto>> GetPendingAlertsAsync()
    {
        var pendingMatches = await _matchRepo.GetPendingMatchesAsync();
        var alerts = new List<AdminMatchAlertDto>();

        // Only alert admin for matches with Score >= 50 (Filters out suspicious / public-only claims)
        foreach (var m in pendingMatches.Where(p => p.MatchScore >= 50))
        {
            if (m.LostItem == null || m.FoundItem == null) continue;

            alerts.Add(new AdminMatchAlertDto
            {
                MatchId = m.Id,
                MatchScore = m.MatchScore,
                MatchReasons = m.MatchReasons,
                Status = m.Status,
                CreatedAtUtc = m.CreatedAtUtc,

                LostItemId = m.LostItem.Id,
                LostReportRef = m.LostItem.ReportReference,
                LostTitle = m.LostItem.Title,
                LostCategory = m.LostItem.Category.ToString(),
                LostLocation = m.LostItem.Location,
                LostPublicDesc = m.LostItem.PublicDescription,
                LostPrivateDetails = m.LostItem.PrivateDetails,
                LostReporterName = m.LostItem.ReporterName,
                LostReporterPhone = m.LostItem.ReporterPhone,
                LostReporterStudentId = m.LostItem.ReporterStudentId,

                FoundItemId = m.FoundItem.Id,
                FoundReportRef = m.FoundItem.ReportReference,
                FoundTitle = m.FoundItem.Title,
                FoundCategory = m.FoundItem.Category.ToString(),
                FoundLocation = m.FoundItem.Location,
                FoundPublicDesc = m.FoundItem.PublicDescription,
                FoundPrivateDetails = m.FoundItem.PrivateDetails,
                FoundReporterName = m.FoundItem.ReporterName,
                FoundReporterPhone = m.FoundItem.ReporterPhone,
                FoundReporterStudentId = m.FoundItem.ReporterStudentId
            });
        }

        return alerts;
    }

    public async Task<bool> ReviewMatchAsync(Guid matchId, bool approve, string? adminNotes, string adminUserId)
    {
        var match = await _matchRepo.GetByIdAsync(matchId);
        if (match == null || match.LostItem == null || match.FoundItem == null)
        {
            return false;
        }

        match.Status = approve ? MatchStatus.Approved : MatchStatus.Rejected;
        match.AdminNotes = adminNotes;
        match.ApprovedAtUtc = approve ? DateTime.UtcNow : null;

        await _matchRepo.UpdateAsync(match);

        if (approve)
        {
            match.LostItem.Status = ItemStatus.AdminApprovedForExchange;
            match.FoundItem.Status = ItemStatus.AdminApprovedForExchange;
            await _itemRepo.UpdateAsync(match.LostItem);
            await _itemRepo.UpdateAsync(match.FoundItem);

            // Notify Member who lost the item
            await _notificationService.SendNotificationAsync(
                userId: match.LostItem.ReporterUserId,
                studentId: match.LostItem.ReporterStudentId,
                title: $"Item Match Approved: {match.LostItem.Title}",
                message: $"Great news! Campus Admin has reviewed and APPROVED a match for your lost item ({match.LostItem.ReportReference}). " +
                         $"Found Item Reference: {match.FoundItem.ReportReference}. " +
                         $"Finder: {(match.FoundItem.HideIdentity ? "Campus Security Reception / Anonymous" : match.FoundItem.ReporterName)} " +
                         $"({(match.FoundItem.HideIdentity ? "Report to Security Desk" : match.FoundItem.ReporterPhone)}). " +
                         "You can now connect and coordinate exchange at your mutual convenience.",
                type: "MatchApproved",
                itemId: match.LostItem.Id,
                matchId: match.Id
            );

            // Notify Member who found the item
            await _notificationService.SendNotificationAsync(
                userId: match.FoundItem.ReporterUserId,
                studentId: match.FoundItem.ReporterStudentId,
                title: $"Found Item Match Approved: {match.FoundItem.Title}",
                message: $"Thank you for reporting! Campus Admin has reviewed and APPROVED the match for the item you found ({match.FoundItem.ReportReference}). " +
                         $"Owner: {(match.LostItem.HideIdentity ? "Campus Student / Authorized Owner" : match.LostItem.ReporterName)} " +
                         $"({(match.LostItem.HideIdentity ? "Security Desk Handover" : match.LostItem.ReporterPhone)}). " +
                         "The owner has been notified to coordinate exchange according to their availability.",
                type: "MatchApproved",
                itemId: match.FoundItem.Id,
                matchId: match.Id
            );
        }
        else
        {
            // Reset status back to active if rejected
            match.LostItem.Status = ItemStatus.Active;
            match.FoundItem.Status = ItemStatus.Active;
            await _itemRepo.UpdateAsync(match.LostItem);
            await _itemRepo.UpdateAsync(match.FoundItem);
        }

        return true;
    }

    /// <summary>
    /// Anti-Fraud Verification Protocol:
    /// Evaluates whether a claimant/finder provides genuine NON-PUBLIC verification secrets,
    /// or if they simply repeated publicly visible information (Potential Fraud).
    /// </summary>
    public static (int score, string reason, bool isPotentialFraud) EvaluateAntiFraudClaim(Item targetItem, string submittedPrivateSecrets)
    {
        if (string.IsNullOrWhiteSpace(targetItem.PrivateDetails) || string.IsNullOrWhiteSpace(submittedPrivateSecrets))
        {
            return (35, "Insufficient secret verification details provided; awaiting further inquiries", true);
        }

        var origSecrets = ExtractKeywords(targetItem.PrivateDetails);
        var submittedSecrets = ExtractKeywords(submittedPrivateSecrets);
        var secretMatches = origSecrets.Intersect(submittedSecrets).ToList();

        // Check alphanumeric codes/serial numbers specifically
        var origCodes = Regex.Matches(targetItem.PrivateDetails, @"\b[A-Za-z0-9]{3,}\b")
            .Select(m => m.Value)
            .Where(v => v.Length >= 4 && (v.Any(char.IsDigit) || v.Any(char.IsUpper)))
            .ToList();

        bool codeMatched = false;
        foreach (var code in origCodes)
        {
            if (submittedPrivateSecrets.Contains(code, StringComparison.OrdinalIgnoreCase))
            {
                codeMatched = true;
                secretMatches.Add($"Code/Serial: {code}");
            }
        }

        // If non-public secret details match -> High-Confidence Match (Admin Alerted)
        if (codeMatched || secretMatches.Count >= 2)
        {
            int finalScore = codeMatched ? 95 : Math.Min(90, 70 + secretMatches.Count * 10);
            return (finalScore, $"Verified Match: Non-public secrets matched ({string.Join(", ", secretMatches.Take(3))})", false);
        }
        else
        {
            // Only public or vague info provided -> Fraud Prevention hold
            return (35, "Suspicious / Unverified: Claimant did not match non-public secret details; awaiting further inquiries", true);
        }
    }

    private static (int score, List<string> reasons) CalculateSimilarity(Item lost, Item found)
    {
        int score = 0;
        var reasons = new List<string>();

        // 1. Category exact match (30 pts)
        if (lost.Category == found.Category)
        {
            score += 30;
            reasons.Add($"Exact Category match ({lost.Category})");
        }

        // 2. Keyword overlap in Title and Public Description (up to 30 pts)
        var lostWords = ExtractKeywords($"{lost.Title} {lost.PublicDescription}");
        var foundWords = ExtractKeywords($"{found.Title} {found.PublicDescription}");
        var commonWords = lostWords.Intersect(foundWords).ToList();

        if (commonWords.Count > 0)
        {
            int wordScore = Math.Min(30, commonWords.Count * 10);
            score += wordScore;
            reasons.Add($"Matching keywords: {string.Join(", ", commonWords.Take(4))}");
        }

        // 3. Colour similarity (15 pts)
        if (!string.IsNullOrWhiteSpace(lost.Colour) && !string.IsNullOrWhiteSpace(found.Colour))
        {
            if (lost.Colour.Trim().Equals(found.Colour.Trim(), StringComparison.OrdinalIgnoreCase) ||
                lost.Colour.Contains(found.Colour, StringComparison.OrdinalIgnoreCase) ||
                found.Colour.Contains(lost.Colour, StringComparison.OrdinalIgnoreCase))
            {
                score += 15;
                reasons.Add($"Colour similarity ({lost.Colour} ~ {found.Colour})");
            }
        }

        // 4. Brand similarity (10 pts)
        if (!string.IsNullOrWhiteSpace(lost.Brand) && !string.IsNullOrWhiteSpace(found.Brand))
        {
            if (lost.Brand.Trim().Equals(found.Brand.Trim(), StringComparison.OrdinalIgnoreCase) ||
                lost.Brand.Contains(found.Brand, StringComparison.OrdinalIgnoreCase) ||
                found.Brand.Contains(lost.Brand, StringComparison.OrdinalIgnoreCase))
            {
                score += 10;
                reasons.Add($"Brand match ({lost.Brand})");
            }
        }

        // 5. Location proximity (15 pts)
        if (!string.IsNullOrWhiteSpace(lost.Location) && !string.IsNullOrWhiteSpace(found.Location))
        {
            var lostLocWords = ExtractKeywords(lost.Location);
            var foundLocWords = ExtractKeywords(found.Location);
            var locCommon = lostLocWords.Intersect(foundLocWords).ToList();
            if (locCommon.Count > 0)
            {
                score += 15;
                reasons.Add($"Location proximity ({string.Join(", ", locCommon)})");
            }
        }

        return (score, reasons);
    }

    private static HashSet<string> ExtractKeywords(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return new HashSet<string>();
        var stopwords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "the", "a", "an", "and", "or", "in", "on", "at", "to", "for", "with", "by", "of", "from", "near", "floor", "block", "room", "item", "lost", "found", "has", "with"
        };

        var tokens = text.ToLowerInvariant()
            .Split(new[] { ' ', ',', '.', ';', ':', '-', '(', ')', '/', '\\', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length >= 2 && !stopwords.Contains(w));

        return new HashSet<string>(tokens, StringComparer.OrdinalIgnoreCase);
    }
}
