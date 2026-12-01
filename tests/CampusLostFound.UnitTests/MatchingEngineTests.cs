using CampusLostFound.Application.Services;
using CampusLostFound.Domain.Entities;
using CampusLostFound.Domain.Enums;

namespace CampusLostFound.UnitTests;

public class MatchingEngineTests
{
    [Fact]
    public void EvaluateAntiFraudClaim_MatchingSerialCode_ReturnsHighConfidenceAndNotFraud()
    {
        var target = new Item
        {
            ReportType = ReportType.Found,
            Title = "HP Laptop in Grey Sleeve",
            PublicDescription = "Black 15-inch HP laptop left behind in computer lab.",
            PrivateDetails = "Serial Number: 5CD12349XZ inside battery bay; Charger brick labeled SK."
        };

        var (score, reason, isPotentialFraud) = MatchingEngine.EvaluateAntiFraudClaim(
            target,
            "My laptop serial number is 5CD12349XZ and has a blue mountain lock screen.");

        Assert.False(isPotentialFraud);
        Assert.Equal(95, score);
        Assert.Contains("5CD12349XZ", reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void EvaluateAntiFraudClaim_OnlyPublicDescriptionRepeated_FlagsAsPotentialFraud()
    {
        var target = new Item
        {
            ReportType = ReportType.Found,
            Title = "Brown Leather Men's Wallet",
            PublicDescription = "Brown bi-fold wallet found near Central Library table.",
            PrivateDetails = "Contains Rs. 1,450 cash (two 500 notes, four 100 notes) and metro card ending 4821."
        };

        var (score, _, isPotentialFraud) = MatchingEngine.EvaluateAntiFraudClaim(
            target,
            "It is a brown bi-fold leather wallet found near Central Library study table.");

        Assert.True(isPotentialFraud);
        Assert.Equal(35, score);
    }

    [Fact]
    public void EvaluateAntiFraudClaim_MultipleNonPublicKeywordsMatch_ReturnsVerifiedMatch()
    {
        var target = new Item
        {
            ReportType = ReportType.Lost,
            Title = "Titan Analog Watch",
            PublicDescription = "Silver dial analog watch with brown strap.",
            PrivateDetails = "Back dial engraved with Annual Award 2024 and tiny scratch near marker."
        };

        var (score, _, isPotentialFraud) = MatchingEngine.EvaluateAntiFraudClaim(
            target,
            "Back dial is engraved with Annual Award and has a tiny scratch.");

        Assert.False(isPotentialFraud);
        Assert.True(score >= 80);
    }

    [Fact]
    public void EvaluateAntiFraudClaim_EmptySecrets_ReturnsPotentialFraudHold()
    {
        var target = new Item
        {
            PrivateDetails = "Secret engraving inside lid."
        };

        var (score, _, isPotentialFraud) = MatchingEngine.EvaluateAntiFraudClaim(target, "");

        Assert.True(isPotentialFraud);
        Assert.Equal(35, score);
    }
}
