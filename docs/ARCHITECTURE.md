# System Architecture — Campus Lost & Found Management System

## 1. Architectural Pattern

The application is designed as a **4-Layer Modular Monolith** following **Clean Architecture** principles in **.NET 10**:

```mermaid
flowchart TD
    Web["CampusLostFound.Web<br/>(ASP.NET Core MVC, Razor Views, Static Assets)"]
    App["CampusLostFound.Application<br/>(Services, MatchingEngine, DTOs, Interfaces)"]
    Domain["CampusLostFound.Domain<br/>(Core Entities & Enums)"]
    Infra["CampusLostFound.Infrastructure<br/>(EF Core 10, SQL Server, ASP.NET Identity, Repositories)"]

    Web --> App
    Web --> Infra
    App --> Domain
    Infra --> App
    Infra --> Domain
```

### Layer Responsibilities

| Layer | Project | Responsibilities |
| :--- | :--- | :--- |
| **Domain** | `CampusLostFound.Domain` | Framework-agnostic core entities (`Item`, `MatchRecord`, `CollegeStudentDirectory`, `Notification`) and domain enums (`ReportType`, `ItemCategory`, `ItemStatus`, `MatchStatus`). |
| **Application** | `CampusLostFound.Application` | Business services (`ItemService`, `CollegeVerificationService`, `NotificationService`), heuristic matching & anti-fraud engine (`MatchingEngine`), DTOs (`PublicItemDto`, `ItemDetailDto`, `AdminMatchAlertDto`), and repository/service contracts. |
| **Infrastructure** | `CampusLostFound.Infrastructure` | `ApplicationDbContext` (EF Core 10 + Identity), `ApplicationUser`, `EfRepositories` (`ItemRepository`, `MatchRepository`, `CollegeDirectoryRepository`, `NotificationRepository`), and `DbInitializer` database seeding. |
| **Web (Presentation)** | `CampusLostFound.Web` | ASP.NET Core MVC controllers (`HomeController`, `ItemsController`, `AccountController`, `AdminController`, `NotificationsController`), Razor views, Bootstrap 5.3 UI, file upload validation, and dependency injection configuration in `Program.cs`. |

---

## 2. Database Schema & Entity Relationships

Persistence is handled by **Microsoft SQL Server (LocalDB)** through **Entity Framework Core 10** and **ASP.NET Core Identity**.

```mermaid
erDiagram
    CollegeStudentDirectory {
        Guid Id PK
        string StudentId UK "8-digit numeric (max 8)"
        string FullName
        string FatherName
        string PhoneNumber
        string Department
        bool IsRegistered
        datetime CreatedAtUtc
    }

    ApplicationUser {
        string Id PK "ASP.NET Identity Key"
        string UserName "StudentId or Email"
        string FullName
        string StudentId
        string FatherName
        string Department
        string PhoneNumber
        datetime CreatedAtUtc
    }

    Item {
        Guid Id PK
        string ReportReference UK "LST-YYYY-NNNNN / FND-YYYY-NNNNN"
        int ReportType "1: Lost, 2: Found"
        string Title
        int Category "1..8 ItemCategory"
        string Location
        datetime ApproximateDate
        string Brand
        string Colour
        string PublicDescription "Visible on public feed"
        string PrivateDetails "Hidden secrets (Admin/Owner only)"
        string ImagePath "Mandatory for Found reports"
        int Status "1: Active..5: Closed"
        string ReporterUserId
        string ReporterName
        string ReporterStudentId
        string ReporterPhone
        bool HideIdentity "Anonymous mode toggle"
        datetime CreatedAtUtc
    }

    MatchRecord {
        Guid Id PK
        Guid LostItemId FK
        Guid FoundItemId FK
        int MatchScore "0 - 100"
        string MatchReasons
        int Status "1: Pending, 2: Approved, 3: Rejected"
        string AdminNotes
        datetime ApprovedAtUtc
        datetime CreatedAtUtc
    }

    Notification {
        Guid Id PK
        string UserId
        string UserStudentId
        string Title
        string Message
        string NotificationType
        Guid RelatedItemId
        Guid RelatedMatchId
        bool IsRead
        datetime CreatedAtUtc
    }

    CollegeStudentDirectory ||--o| ApplicationUser : "validates registration"
    ApplicationUser ||--o{ Item : "submits"
    Item ||--o{ MatchRecord : "linked as LostItem or FoundItem"
    ApplicationUser ||--o{ Notification : "receives"
```

### Key Database Constraints
- `CollegeStudentDirectory.StudentId`: Unique index, max length 8 characters.
- `Item.ReportReference`: Unique index, max length 30 characters.
- `MatchRecord`: Foreign keys `LostItemId` and `FoundItemId` use `DeleteBehavior.Restrict` to avoid multiple cascade delete paths in SQL Server.
- `Notification.UserId`: Indexed for fast inbox queries.

---

## 3. Core Algorithms & Security Design

### 3.1 Differential Data Privacy
- **Public View (`PublicItemDto` / `ItemDetailDto`):** Exposes `Title`, `Category`, `Location`, `ApproximateDate`, `Brand`, `Colour`, `PublicDescription`, and safe `ReporterDisplayName`.
- **Identity Masking (`HideIdentity`):** When `HideIdentity == true`, `ReporterDisplayName` evaluates to `"Anonymous Student"`, `ReporterContact` evaluates to `"Confidential (Admin Mediated)"`, and `ReporterStudentId` is redacted unless viewed by the owner or an `Admin`/`Security` role.
- **Secret Isolation:** `PrivateDetails` is replaced with `"[REDACTED - Visible only to Campus Security & Admin]"` unless `isAdminOrSecurity || isOwner`.

### 3.2 Heuristic Matching Engine (`MatchingEngine`)
1. **Background Automated Scan (`CalculateSimilarity`, max 100 pts):**
   - Exact `Category` match: **30 pts**
   - Keyword overlap in `Title` + `PublicDescription` (stopwords stripped): up to **30 pts** (10 pts/word)
   - `Colour` substring/equality match: **15 pts**
   - `Location` keyword proximity: **15 pts**
   - `Brand` substring/equality match: **10 pts**
   - Records with `score >= 50` create a `MatchRecord` (`PendingAdminReview`) and flag both items as `PotentialMatchFound`.
2. **Anti-Fraud Direct Claim Protocol (`EvaluateAntiFraudClaim`):**
   - Extracts alphanumeric codes/serial numbers (`\b[A-Za-z0-9]{4,}\b` containing digits or uppercase) and non-public keywords from `targetItem.PrivateDetails`.
   - Exact code/serial match -> **95 pts** (`isPotentialFraud = false`).
   - 2 or more confidential keyword matches -> **80–90 pts** (`isPotentialFraud = false`).
   - Public-only repetition or insufficient secrets -> **35 pts** (`isPotentialFraud = true`). Because `GetPendingAlertsAsync()` filters on `MatchScore >= 50`, low-score suspicious claims do not trigger urgent admin alerts.

### 3.3 Authentication & Role-Based Access Control
- **4-Factor Registration (`CollegeVerificationService`):** Requires `^\d{8}$` numeric Student ID, matching `FullName`, `FatherName`, and 10+ digit `PhoneNumber` against an unregistered `CollegeStudentDirectory` record.
- **Roles:** `Admin`, `Security`, `Student`. Only `Admin` and `Security` can access `/Admin` and `/Admin/CollegeDirectory`.
