# Campus Lost & Found Management System (CLFMS)

A secure, privacy-preserving web platform for university campuses to report, verify, match, and recover misplaced personal belongings—built with **.NET 10**, **ASP.NET Core MVC**, **Entity Framework Core**, and **Microsoft SQL Server**.

---

## Table of Contents

1. [Problem Statement & Motivation](#1-problem-statement--motivation)
2. [Project Objectives](#2-project-objectives)
3. [Key Features & Functionalities](#3-key-features--functionalities)
4. [Technology Stack](#4-technology-stack)
5. [System Architecture Overview](#5-system-architecture-overview)
6. [Project Folder Structure](#6-project-folder-structure)
7. [Prerequisites](#7-prerequisites)
8. [Installation & Setup Instructions](#8-installation--setup-instructions)
9. [Environment Variable Configuration](#9-environment-variable-configuration)
10. [Frontend Setup & Execution](#10-frontend-setup--execution)
11. [Backend Setup & Execution](#11-backend-setup--execution)
12. [Database Configuration & Seeding](#12-database-configuration--seeding)
13. [Endpoints & Route Reference](#13-endpoints--route-reference)
14. [Application Workflow](#14-application-workflow)
15. [Screenshots](#15-screenshots)
16. [Testing Instructions](#16-testing-instructions)
17. [Deployment Instructions](#17-deployment-instructions)
18. [Future Improvements](#18-future-improvements)
19. [Contribution Guidelines](#19-contribution-guidelines)
20. [License](#20-license)

---

## 1. Problem Statement & Motivation

Large university campuses handle hundreds of misplaced laptops, wallets, ID cards, keys, and accessories every semester. Relying on informal WhatsApp groups, Telegram chats, or physical noticeboards creates four major failures:

- **Privacy Leaks:** Students expose personal phone numbers and identity documents on public feeds.
- **Impersonation & External Access:** Unauthenticated channels allow non-students or bad actors to view and interact with reports.
- **Opportunistic Claim Fraud:** When full item details are posted publicly, dishonest individuals can memorize public descriptions and claim valuables they do not own.
- **No Custody Audit Trail:** Campus security lacks a central verification desk to cross-check ownership proof or notify both parties after verification.

---

## 2. Project Objectives

- Centralize Lost and Found reporting into a single authenticated campus portal.
- Gate user registration strictly against an official **8-digit numeric College Student Directory** using 4-factor verification.
- Separate **public visual details** from **confidential ownership secrets** visible only to `Admin` and `Security` staff (and the original reporter).
- Provide an automated **Anti-Fraud Matching Engine** that distinguishes genuine ownership proofs from copied public descriptions.
- Empower students with an optional **Anonymous Identity Mode** (`HideIdentity`) while allowing Admin-mediated handovers.

---

## 3. Key Features & Functionalities

- **4-Factor Institutional Verification (`CollegeVerificationService`):** Account registration requires an exact 8-digit numeric Student ID (`^\d{8}$`), matching Full Name, Father's Name, and 10+ digit Phone Number present in the `CollegeStudentDirectory` table. One account per Student ID is enforced.
- **Two-Tier Information Privacy:**
  - *Public Board (`/`, `/Items`, `/Items/Details/{id}`):* Shows item title, category, campus location, approximate timestamp, and `PublicDescription`.
  - *Confidential Secrets (`PrivateDetails`):* Serial numbers, wallet cash denominations, lock-screen hints, and internal markings are redacted from public views and surfaced exclusively to `Admin` / `Security` roles.
- **Anonymous Reporting (`HideIdentity`):** Reporters can hide their name and phone number on public cards (`Anonymous Student` / `Confidential (Admin Mediated)`).
- **E-Commerce Style Two-Step Card Flow:**
  - Lost cards render a **"Found It"** CTA; Found cards render an **"I Lost This"** CTA.
  - Clicking navigates to `/Items/Details/{id}` first so users inspect public details before clicking **Proceed** to an authenticated `/Items/ClaimOrFound` submission form.
- **Custody Evidence Validation:** Photograph upload is **mandatory** for Found reports (`ReportFound` and `FoundIt` claims) and **optional** for Lost reports, restricted to `.jpg`, `.jpeg`, `.png`, `.gif`, `.webp` up to 5 MB.
- **Anti-Fraud Matching Engine (`MatchingEngine`):**
  - Background similarity scoring (`0–100` pts) across Category (`30`), NLP keyword overlap (`30`), Colour (`15`), Location (`15`), and Brand (`10`).
  - Direct claim verification (`EvaluateAntiFraudClaim`) awards `95` pts for matching alphanumeric serial codes and `80–90` pts for matching confidential secret keywords; claims that only echo public text receive a `35` pt fraud-prevention hold and do not trigger urgent admin alerts.
- **Admin Verification Desk & Mutual Notifications (`/Admin`, `/Notifications`):** Side-by-side confidential detail inspection with **Approve** / **Reject** actions. Approving dispatches simultaneous `MatchApproved` notifications to both owner and finder.
- **Restricted Student Directory (`/Admin/CollegeDirectory`):** Accessible exclusively to `[Authorize(Roles = "Admin,Security")]` and hidden from public navigation.

---

## 4. Technology Stack

| Layer / Area | Technologies Used |
| :--- | :--- |
| **Backend Framework** | .NET 10 (`net10.0`), ASP.NET Core MVC |
| **Language** | C# (with implicit usings and nullable reference types enabled) |
| **ORM & Database** | Entity Framework Core `10.0.15`, `Microsoft.EntityFrameworkCore.SqlServer`, SQL Server LocalDB / SQL Server |
| **Authentication & RBAC** | ASP.NET Core Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`), Cookie Auth, Roles (`Admin`, `Security`, `Student`) |
| **Frontend UI** | Server-rendered Razor Views (`.cshtml`), Bootstrap 5.3.3 (CDN & local `wwwroot/lib`), Bootstrap Icons 1.11.3, jQuery Validation, custom CSS (`wwwroot/css/site.css`) |
| **Testing** | xUnit `2.9.3`, `Microsoft.NET.Test.Sdk` `17.14.1`, Coverlet `6.0.4` |
| **Developer Tooling** | Visual Studio Code (`.vscode/` launch & tasks), `CampusLostFound.sln` / `CampusLostFound.slnx` |

---

## 5. System Architecture Overview

The codebase follows a **4-Layer Modular Clean Architecture**:

```text
Web (CampusLostFound.Web)
 ├──► Application (CampusLostFound.Application) ──► Domain (CampusLostFound.Domain)
 └──► Infrastructure (CampusLostFound.Infrastructure) ──► Application & Domain
```

- **Domain:** Pure entities (`Item`, `MatchRecord`, `CollegeStudentDirectory`, `Notification`) and enums (`ReportType`, `ItemCategory`, `ItemStatus`, `MatchStatus`).
- **Application:** Business services (`ItemService`, `CollegeVerificationService`, `NotificationService`), heuristic/anti-fraud matcher (`MatchingEngine`), DTOs, and repository interfaces.
- **Infrastructure:** EF Core `ApplicationDbContext`, Identity `ApplicationUser`, `EfRepositories`, and `DbInitializer`.
- **Web:** MVC Controllers, Razor views, photo validation, and `Program.cs` dependency injection.

For detailed ER diagrams and scoring algorithms, see [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

---

## 6. Project Folder Structure

```text
CampusLostFound.sln
CampusLostFound.slnx
.env.example
.gitignore
CONTRIBUTING.md
CHANGELOG.md
README.md
docs/
├── ARCHITECTURE.md
├── API_DOCUMENTATION.md
└── SETUP.md
src/
├── CampusLostFound.Domain/
│   ├── Entities/
│   │   ├── CollegeStudentDirectory.cs
│   │   ├── Item.cs
│   │   ├── MatchRecord.cs
│   │   └── Notification.cs
│   └── Enums.cs
├── CampusLostFound.Application/
│   ├── DTOs/ (AuthDtos.cs, ItemDtos.cs, MatchDtos.cs)
│   ├── Interfaces/ (IRepositories.cs, IServices.cs)
│   └── Services/ (CollegeVerificationService.cs, ItemService.cs, MatchingEngine.cs, NotificationService.cs)
├── CampusLostFound.Infrastructure/
│   ├── Data/ (ApplicationDbContext.cs, DbInitializer.cs)
│   ├── Identity/ApplicationUser.cs
│   └── Repositories/EfRepositories.cs
└── CampusLostFound.Web/
    ├── Controllers/ (AccountController.cs, AdminController.cs, HomeController.cs, ItemsController.cs, NotificationsController.cs)
    ├── Models/ErrorViewModel.cs
    ├── Properties/launchSettings.json
    ├── Views/ (Account/, Admin/, Home/, Items/, Notifications/, Shared/)
    ├── wwwroot/ (css/, js/, lib/, uploads/.gitkeep)
    ├── appsettings.json
    ├── appsettings.Example.json
    └── Program.cs
tests/
└── CampusLostFound.UnitTests/
    ├── CollegeVerificationServiceTests.cs
    └── MatchingEngineTests.cs
```

---

## 7. Prerequisites

- **.NET 10 SDK** (`net10.0`)
- **Microsoft SQL Server LocalDB** (Windows) or SQL Server 2022/2025
- **Git** (optional, for cloning)
- **Visual Studio Code** (with C# Dev Kit) or **Visual Studio 2022+** (optional)

---

## 8. Installation & Setup Instructions

```bash
# 1. Clone the repository
git clone https://github.com/Sourav6404/ampus-Lost-and-Found-Management-System.git
cd ampus-Lost-and-Found-Management-System

# 2. Restore NuGet packages and build the solution
dotnet restore CampusLostFound.sln
dotnet build CampusLostFound.sln
```

See [docs/SETUP.md](docs/SETUP.md) for IDE debugging and troubleshooting notes.

---

## 9. Environment Variable Configuration

Configuration uses ASP.NET Core's hierarchical `IConfiguration` provider (`appsettings.json`, environment variables, and .NET User Secrets). A template without secrets is provided in [`.env.example`](.env.example):

```env
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://localhost:5017
ConnectionStrings__DefaultConnection="Server=(localdb)\\MSSQLLocalDB;Database=CampusLostFoundDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Never commit `.env`, `appsettings.Production.json`, or real database credentials.

---

## 10. Frontend Setup & Execution

The frontend consists of server-rendered **ASP.NET Core Razor Views** styled with Bootstrap 5.3, Bootstrap Icons, and custom CSS (`src/CampusLostFound.Web/wwwroot/css/site.css`). There is no separate Node.js or SPA build step—all frontend views compile and serve automatically with the ASP.NET Core Web project.

---

## 11. Backend Setup & Execution

Run the full-stack application directly via the .NET CLI:

```bash
dotnet run --project src/CampusLostFound.Web
```

- Default HTTP URL: `http://localhost:5017`
- HTTPS profile (`dotnet run --project src/CampusLostFound.Web --launch-profile https`): `https://localhost:7040`

In Visual Studio Code, open the project folder and press **`F5`** to build and launch via `.vscode/launch.json`.

---

## 12. Database Configuration & Seeding

The connection string in `src/CampusLostFound.Web/appsettings.json` defaults to Windows LocalDB (`CampusLostFoundDb`). On startup, `Program.cs` invokes `DbInitializer.SeedAsync`, which:

1. Runs `db.Database.EnsureCreatedAsync()` to create Identity and domain tables automatically.
2. Seeds the `Admin`, `Security`, and `Student` roles.
3. Seeds 10 sample 8-digit Student IDs (`12308463`, `12345678`, `23456789`–`90123456`) in `CollegeStudents`.
4. Seeds initial development accounts and 4 sample Lost/Found items with a sample pending match record.

> **Security Note:** Seeded accounts in `DbInitializer.cs` and `Login.cshtml` are strictly for local evaluation and testing. Change or disable default demo credentials before exposing any instance publicly.

---

## 13. Endpoints & Route Reference

Key MVC routes (full table in [docs/API_DOCUMENTATION.md](docs/API_DOCUMENTATION.md)):

- `GET /` — Public home feed (latest 6 active items)
- `GET /Items?type=&category=&query=` — Searchable public Lost & Found board
- `GET /Items/Details/{id}` — Public item inspection (`PrivateDetails` redacted for public)
- `GET|POST /Account/Register` — 4-factor 8-digit college ID registration
- `GET|POST /Account/Login` — Student ID or email sign-in
- `GET|POST /Items/ReportLost` — Authenticated Lost item report (photo optional)
- `GET|POST /Items/ReportFound` — Authenticated Found item report (photo mandatory)
- `GET|POST /Items/ClaimOrFound` — Two-step claim/found verification with anti-fraud scoring
- `GET /Notifications` — Authenticated match approval inbox
- `GET /Admin` — `[Authorize(Roles = "Admin,Security")]` pending match review desk
- `GET /Admin/CollegeDirectory` — `[Authorize(Roles = "Admin,Security")]` official 8-digit student registry
- `POST /Admin/ApproveMatch` / `POST /Admin/RejectMatch` — Admin cross-check decisions

---

## 14. Application Workflow

1. **Registration:** Student enters 8-digit numeric ID, Full Name, Father's Name, and Phone Number -> verified against `CollegeStudentDirectory`.
2. **Reporting:** User posts Lost (photo optional) or Found (photo mandatory), adding public info and confidential secrets, and chooses whether to hide identity (`HideIdentity`).
3. **Browsing & Inspection:** Visitors click **"Found It"** or **"I Lost This"** on cards to inspect `/Items/Details/{id}` without seeing confidential secrets.
4. **Claim / Custody Verification:** Proceeding redirects unauthenticated visitors to `/Account/Login?ReturnUrl=...`. Authenticated users submit confidential verification secrets in `/Items/ClaimOrFound`.
5. **Anti-Fraud Filtering & Admin Approval:**
   - Public-only repetition (`35` score) is held quietly without alerting Admin.
   - Secret/serial matches (`>= 50` score) alert `/Admin` with side-by-side confidential details.
   - Upon Admin approval, both items become `AdminApprovedForExchange` and both parties receive mutual notifications.

---

## 15. Screenshots

> Screenshots of the running UI can be captured locally from `http://localhost:5017` and placed in `docs/screenshots/`.

- `[Placeholder]` **Public Home & Search Board** — Item cards with `"Found It"` / `"I Lost This"` CTAs and optional anonymous reporter badges.
- `[Placeholder]` **Item Details & Confidential Redaction** — Public inspection view hiding `PrivateDetails`.
- `[Placeholder]` **Admin Match Alert & Cross-Check Desk** — Side-by-side secret comparison and one-click Approve/Reject actions.
- `[Placeholder]` **Restricted 8-Digit Student Directory** — Admin-only registration status overview.

---

## 16. Testing Instructions

Run the automated xUnit suite covering 4-factor student verification and the anti-fraud matching engine:

```bash
dotnet test CampusLostFound.sln
```

---

## 17. Deployment Instructions

1. Provision a production **Microsoft SQL Server** database.
2. Build a release artifact:
   ```bash
   dotnet publish src/CampusLostFound.Web/CampusLostFound.Web.csproj -c Release -o ./publish
   ```
3. Configure production environment variables on your host:
   - `ASPNETCORE_ENVIRONMENT=Production`
   - `ConnectionStrings__DefaultConnection=<Production SQL Server Connection String>`
   - Ensure HTTPS termination and restricted write permissions for `wwwroot/uploads/`.
4. Remove or disable development demo credentials from login UI and seeders prior to production launch.

---

## 18. Future Improvements

- Migrate from `EnsureCreatedAsync()` to versioned EF Core Migrations (`dotnet ef migrations add`) for zero-downtime schema upgrades.
- Integrate semantic text embeddings (e.g., ONNX `all-MiniLM-L6-v2` or external LLM embeddings) to catch synonym matches beyond exact keyword overlap.
- Add automated email/SMS/push notifications alongside in-app alerts upon Admin match approval.
- Add QR-code asset stickers for registered campus electronics and ID cards.

---

## 19. Contribution Guidelines

Contributions are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) for branch naming, architecture boundaries, security rules, and PR requirements.

---

## 20. License

No open-source license has been established for this repository yet. All rights are reserved by the project authors unless a specific license file is added later.
