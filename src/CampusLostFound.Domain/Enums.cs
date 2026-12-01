namespace CampusLostFound.Domain.Enums;

public enum ReportType
{
    Lost = 1,
    Found = 2
}

public enum ItemCategory
{
    Electronics = 1,
    WalletsAndPurses = 2,
    CollegeIdAndDocuments = 3,
    KeysAndAccessCards = 4,
    WatchesAndAccessories = 5,
    BooksAndStationery = 6,
    ClothingAndBags = 7,
    Other = 8
}

public enum ItemStatus
{
    Active = 1,
    PotentialMatchFound = 2,
    AdminApprovedForExchange = 3,
    HandedOver = 4,
    Closed = 5
}

public enum MatchStatus
{
    PendingAdminReview = 1,
    Approved = 2,
    Rejected = 3
}
