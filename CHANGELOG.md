# Changelog

All notable changes to the **Campus Lost & Found Management System** are documented in this file.

---

## [1.0.0] - 2026-12-01

### Added
- **Modular Clean Architecture Solution (`CampusLostFound.sln`):** Separated into `Domain`, `Application`, `Infrastructure`, `Web`, and `UnitTests` projects targeting .NET 10.
- **4-Factor Student Registration Verification (`CollegeVerificationService`):** Validates strict 8-digit numeric student IDs alongside Full Name, Father's Name, and Phone Number against `CollegeStudentDirectory`.
- **Role-Based Access Control:** Configured `Admin`, `Security`, and `Student` roles via ASP.NET Core Identity. Restricted `/Admin` and `/Admin/CollegeDirectory` to authorized staff.
- **Privacy-Preserving Reporting:** Added `HideIdentity` (Anonymous Mode) toggle and separated public listings (`PublicDescription`) from confidential secrets (`PrivateDetails`).
- **Two-Step E-Commerce Inspection Workflow:** Added `"Found It"` and `"I Lost This"` action buttons on item cards routing through `/Items/Details/{id}` before authenticated `/Items/ClaimOrFound` submission.
- **Photo Evidence Policy:** Enforced mandatory photo upload on Found reports and optional photo upload on Lost reports, validated for allowed image formats and size limits.
- **Automated Matching & Anti-Fraud Protocol (`MatchingEngine`):**
  - Multi-factor background similarity scoring (Category, NLP keywords, Colour, Brand, Location; threshold `>= 50`).
  - `EvaluateAntiFraudClaim` detecting alphanumeric serial codes and confidential secret keywords while placing public-only repetitions on hold (`35` score).
- **Admin Cross-Check Desk & Mutual Notifications:** Side-by-side comparison of confidential secrets in `/Admin` with approve/reject actions that trigger dual `Notification` records for both owner and finder.
- **Developer & Repository Tooling:** Added `.vscode/` launch/task configs, `.gitignore`, `.env.example`, `appsettings.Example.json`, `docs/`, and xUnit suite (`tests/CampusLostFound.UnitTests`).

### Security & Quality Improvements
- Added image extension allowlist (`.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`) and 5 MB upload size guard via shared helper `SaveValidatedPhotoAsync` in `ItemsController`.
- Removed real test/demo secret values from `.env.example` template and ignored `.docx`, `.env`, and runtime uploads via `.gitignore`.
