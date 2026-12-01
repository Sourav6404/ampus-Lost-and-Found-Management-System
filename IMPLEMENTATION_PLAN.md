# Master Implementation Plan — Campus Lost & Found Management System

## 1. Project Overview & Identity
- **Project Name:** Campus Lost & Found Management System
- **Project Type:** Full-Stack Web Application (Modular Monolith)
- **Primary Institution:** Lovely Professional University (Multi-Institution Ready with `InstitutionId`)
- **Core Technology Stack:**
  - **Backend:** C# (.NET 10 LTS), ASP.NET Core MVC, Entity Framework Core, ASP.NET Core Identity
  - **Database:** Microsoft SQL Server (LocalDB for development, SQL Server 2025/2022)
  - **Frontend:** Razor Views, Bootstrap 5.3, Bootstrap Icons, JavaScript (ES6+), HTML5, CSS3
  - **Validation & Docs:** FluentValidation, Swagger / OpenAPI
  - **Background Jobs:** ASP.NET Core `BackgroundService`
  - **Testing:** xUnit, Moq, FluentAssertions, `Microsoft.AspNetCore.Mvc.Testing`

---

## 2. Solution & Project Architecture
Follow a clean Modular Monolith structure:

```text
CampusLostFound.sln
src/
    CampusLostFound.Web/
        Controllers/
        Views/
        ViewModels/
        wwwroot/ (css, js, images)
        Middleware/
        Extensions/
    CampusLostFound.Application/
        Interfaces/
        Services/
        DTOs/
        Validators/
        Features/ (Items, Matching, Claims, Verification, Handover, Disposal, Administration)
    CampusLostFound.Domain/
        Entities/
        Enums/
        Constants/
        Exceptions/
    CampusLostFound.Infrastructure/
        Data/ (ApplicationDbContext, Configurations, Migrations, Seed)
        Identity/
        Repositories/
        Services/
        FileStorage/
        BackgroundJobs/
tests/
    CampusLostFound.UnitTests/
    CampusLostFound.IntegrationTests/
docs/
    ARCHITECTURE.md
    DATABASE_SCHEMA.md
    API_DOCUMENTATION.md
    SECURITY.md
    USER_GUIDE.md
README.md
```

### Architectural Rules:
1. Controllers must remain thin (orchestrate application service calls only).
2. Business logic resides strictly in `CampusLostFound.Application`.
3. Database access uses EF Core with asynchronous queries (`async`/`await`).
4. Strict dependency injection throughout.
5. DTOs and ViewModels used exclusively; domain entities never returned to public views/APIs.
6. Server-side authorization enforced on every operation (never rely on frontend UI hiding).
7. Database transactions for all multi-step sensitive operations (e.g., handover completion).

---

## 3. Database Schema (17 Core Tables)
All main domain entities use **GUID** primary keys and carry `InstitutionId` for multi-tenancy.

1. **Institutions:** `Id`, `Name`, `Code`, `Address`, `IsActive`, `CreatedAtUtc`
2. **ApplicationUsers:** Extends `IdentityUser<Guid>`, `FullName`, `StudentOrStaffId`, `InstitutionId`, `Department`, `PhoneNumber`, `IsActive`, `CreatedAtUtc`
3. **ItemCategories:** `Id`, `InstitutionId`, `Name`, `Description`, `Icon`, `IsActive`, `CreatedAtUtc`
4. **CampusLocations:** `Id`, `InstitutionId`, `ParentLocationId` (self-referencing tree), `Name`, `Description`, `Building`, `Floor`, `IsActive`, `CreatedAtUtc`
5. **Items:** `Id`, `InstitutionId`, `ReportReference`, `ReportType` (Lost/Found), `Title`, `PublicDescription`, `CategoryId`, `LocationId`, `ApproximateDateTimeUtc`, `Brand`, `Colour`, `Status`, `ReporterUserId`, `CurrentCustodyLocationId`, `CreatedAtUtc`, `UpdatedAtUtc`, `IsActive`
6. **ItemImages:** `Id`, `InstitutionId`, `ItemId`, `StorageKey`, `OriginalFileName`, `ContentType`, `FileSize`, `IsPrimary`, `CreatedAtUtc`
7. **PrivateDetails:** `Id`, `InstitutionId`, `ItemId`, `DetailType`, `EncryptedValue` (AES-256-GCM), `VerificationHash` (HMAC-SHA256), `IsActive`, `CreatedAtUtc`
8. **MatchSuggestions:** `Id`, `InstitutionId`, `LostItemId`, `FoundItemId`, `MatchScore`, `MatchCategory`, `MatchReasonsJson`, `IsReviewed`, `ReviewedByUserId`, `CreatedAtUtc`, `UpdatedAtUtc`
9. **Claims:** `Id`, `InstitutionId`, `ItemId`, `ClaimantUserId`, `ClaimDescription`, `Status`, `SubmittedAtUtc`, `ReviewedByUserId`, `ReviewedAtUtc`, `RejectionReason`, `CreatedAtUtc`, `UpdatedAtUtc`
10. **VerificationChallenges:** `Id`, `InstitutionId`, `ClaimId`, `ChallengeStatus`, `AttemptCount`, `MaximumAttempts` (e.g., 3), `ExpiresAtUtc`, `CompletedAtUtc`, `Passed`, `CreatedAtUtc`
11. **VerificationQuestions:** `Id`, `InstitutionId`, `ChallengeId`, `PrivateDetailId`, `QuestionText`, `AnsweredAtUtc`, `IsCorrect` (never store correct answers here)
12. **CustodyRecords:** `Id`, `InstitutionId`, `ItemId`, `FromLocationId`, `ToLocationId`, `ResponsibleUserId`, `Condition`, `Notes`, `ReceivedAtUtc`, `CreatedAtUtc`
13. **Handovers:** `Id`, `InstitutionId`, `ItemId`, `ClaimId`, `ClaimantUserId`, `SecurityUserId`, `ScheduledAtUtc`, `CompletedAtUtc`, `OtpHash` (SHA-256), `OtpExpiresAtUtc`, `OtpAttemptCount`, `Status`, `AcknowledgementReference`, `ProofImageId`, `Notes`, `CreatedAtUtc`
14. **DisposalRecords:** `Id`, `InstitutionId`, `ItemId`, `DisposedByUserId`, `DisposalReason`, `DisposalMethod`, `DisposedAtUtc`, `Notes`, `CreatedAtUtc`
15. **Notifications:** `Id`, `InstitutionId`, `UserId`, `Title`, `Message`, `NotificationType`, `RelatedEntityId`, `IsRead`, `CreatedAtUtc`, `ReadAtUtc`
16. **AuditEntries:** `Id`, `InstitutionId`, `ActorUserId`, `Action`, `EntityType`, `EntityId`, `BeforeJson`, `AfterJson`, `IpAddress`, `CreatedAtUtc` (sensitive fields redacted)
17. **SystemSettings:** `Id`, `InstitutionId`, `SettingKey`, `SettingValue`, `Description`, `UpdatedByUserId`, `UpdatedAtUtc`

---

## 4. User Roles & Permissions
1. **Student / Staff:**
   - Report lost/found items with photo upload
   - Browse public listings with privacy redaction
   - Submit claims and complete verification challenges
   - Track personal reports and claim statuses; receive in-app notifications
2. **Security Personnel:**
   - Manage custody locations and inventory ledger
   - Review claims, examine verification scores, approve or reject claims
   - Schedule handovers, validate single-use 6-digit OTPs, record handover proof
   - Execute authorized disposal for overdue unclaimed items
3. **Campus Administrator:**
   - Manage item categories and hierarchical campus location tree
   - Configure retention periods and operational parameters
   - View analytical reports (return rates, category distributions, loss hotspots)
4. **System Administrator:**
   - User and role management
   - Configure matching algorithm weights
   - View immutable system audit logs

---

## 5. Core Business Workflows & Security Rules

### A. Private Ownership Verification (Zero-Leakage Security)
- Found items have public attributes and separate **Private Identifying Details**.
- Answers encrypted at rest via AES-256-GCM (`IDataProtectionProvider`).
- Keyed HMAC-SHA256 of normalized text stored for direct answer matching.
- Public DTOs structurally exclude private fields.
- Challenge presents questions to claimant without answers; evaluation runs server-side with strict attempt limits (max 3) and lockout.

### B. Rule-Based Matching Engine
- 100-Point Weighted Scoring Algorithm:
  - Category Match: 25 pts
  - Title/Description Similarity (normalized tokenization): 30 pts
  - Location Proximity (campus tree depth/distance): 15 pts
  - Color Match: 10 pts
  - Brand Match: 10 pts
  - Date/Time Proximity: 10 pts
- Score Tiers: Strong Match (80-100), Possible Match (60-79), Low Match (<60).
- Stores explainable match reasons in JSON format.

### C. Handover & OTP Verification
- Approval requires human security authorization after verification succeeds.
- Handover uses cryptographically random 6-digit OTP; only SHA-256 hash stored.
- Execution updates Item (`Returned`), Claim (`Completed`), and Custody records inside an atomic database transaction.
- Duplicate handover attempts are rejected.

### D. Item Ageing & Disposal
- Configurable retention window (e.g., 90 days).
- Background job flags overdue items into `DisposalPending`.
- Final disposal requires reason, method, and officer signature/id.

---

## 6. Step-by-Step Implementation Phases

### Phase 1: Foundation & Infrastructure
- Initialize `CampusLostFound.sln` and all 6 projects (.NET 10 LTS).
- Install NuGet dependencies:
  - EF Core, EF Core SqlServer, EF Core Tools
  - ASP.NET Core Identity EFCore
  - FluentValidation.AspNetCore
  - Swashbuckle.AspNetCore (Swagger)
- Create Domain entities, enums, and constants.
- Implement `ApplicationDbContext` with Fluent API configurations, indexes, and constraints.
- Create initial EF Core migration and generate database on `(localdb)\MSSQLLocalDB`.
- Seed initial institution, categories, campus location tree, and test accounts.

### Phase 2: Authentication & Role Authorization
- Configure Identity cookies, password policies, and lockout.
- Build MVC AccountController (Register, Login, Logout, AccessDenied).
- Configure policies: `RequireStudent`, `RequireSecurity`, `RequireCampusAdmin`, `RequireSystemAdmin`.

### Phase 3: Item Reporting & File Handling
- Implement `ItemService` and reporting forms (Lost vs. Found).
- Secure upload pipeline: extension whitelist, MIME validation, magic byte checking, EXIF stripping, randomized storage names outside `wwwroot`.
- Found item private details encryption and HMAC hashing.

### Phase 4: Public Board & Search
- Implement `PublicItemDto` projection.
- Build search and filtering interface (keyword, category, location, date).
- Implement server-side pagination.
- Write automated privacy tests confirming zero leakage of private details.

### Phase 5: Matching Engine
- Build `MatchingService` with 100-point formula.
- Implement background scheduled refresh via `BackgroundService`.
- UI widgets for matched suggestions with score breakdown.

### Phase 6: Claim & Verification Challenge
- Claim submission workflow.
- Interactive verification challenge page with attempt counter.
- Server-side answer validation and score recording.
- Security officer review and approval/rejection interface.

### Phase 7: Custody & Supervised Handover
- Custody ledger tracking location movements.
- Handover scheduling and OTP generation.
- Security OTP verification desk with atomic transaction commit.

### Phase 8: Ageing & Disposal Queue
- Scheduled item ageing calculation service.
- Disposal queue management and formal disposal record logging.

### Phase 9: Dashboards & Notifications
- Build 4 role-specific dashboards with real database aggregates.
- In-app notification center with navbar bell and unread badge.
- Campus analytics charts (return rate, monthly trends, location hotspots).

### Phase 10: Testing & Final Polish
- Unit tests: matching scores, status transitions, OTP validation, answer checking.
- Integration tests: complete end-to-end lifecycle from report to handover.
- Privacy test suite across all API endpoints and views.
- Documentation generation (`README.md`, `ARCHITECTURE.md`, `DATABASE_SCHEMA.md`, `SECURITY.md`).

---

## 7. Development Quick-Start Commands

```powershell
# Check .NET and LocalDB
dotnet --version
sqllocaldb info MSSQLLocalDB
sqllocaldb start MSSQLLocalDB

# Build Solution
dotnet build

# Apply EF Core Migrations
dotnet ef database update --project src/CampusLostFound.Infrastructure --startup-project src/CampusLostFound.Web

# Run Application
dotnet run --project src/CampusLostFound.Web

# Run Automated Test Suite
dotnet test
```
