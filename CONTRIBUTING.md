# Contributing to Campus Lost & Found Management System

Thank you for your interest in contributing to the **Campus Lost & Found Management System**. All contributions—bug fixes, unit tests, documentation improvements, and feature proposals—are welcome.

---

## Ways to Contribute

- **Report Bugs:** Open an issue with clear steps to reproduce, expected behavior, actual behavior, and environment details (.NET SDK version, OS, SQL Server version).
- **Suggest Enhancements:** Describe the use case, security or privacy implications, and proposed changes before writing code.
- **Submit Pull Requests:** Implement focused, tested improvements following the project's Clean Architecture layout.

---

## Development Setup

1. Fork or clone the repository and inspect [docs/SETUP.md](docs/SETUP.md) for local prerequisites.
2. Restore, build, and run tests locally before creating a branch:
   ```bash
   dotnet restore CampusLostFound.sln
   dotnet build CampusLostFound.sln
   dotnet test CampusLostFound.sln
   ```
3. Create a descriptive feature or fix branch from `main`:
   ```bash
   git checkout -b feat/your-feature-name
   ```

---

## Coding & Architecture Standards

- **Respect Layer Boundaries:**
  - `CampusLostFound.Domain`: Entities and enums only; no dependencies on EF Core or ASP.NET Core.
  - `CampusLostFound.Application`: Business logic, DTOs, interfaces, matching engine, and verification services.
  - `CampusLostFound.Infrastructure`: EF Core `ApplicationDbContext`, Identity, repositories, and seeding.
  - `CampusLostFound.Web`: Controllers, Razor views, static assets, and DI wiring.
- **Privacy & Security First:**
  - Never expose `PrivateDetails`, sensitive `CollegeStudentDirectory` fields, or masked reporter phone numbers on unauthenticated or public endpoints.
  - Protect state-changing POST endpoints with `[ValidateAntiForgeryToken]` and role checks (`[Authorize(Roles = "Admin,Security")]` where applicable).
  - Never commit secrets, `.env` files, personal connection strings, binary reports (`.docx`, `.pdf`), or `bin/` / `obj/` build artifacts.
- **Testing:** Add or update unit tests in `tests/CampusLostFound.UnitTests` for any change to verification logic, matching heuristics, or domain rules.

---

## Commit Message Style

Use clear, concise commit prefixes:
- `feat:` new feature or user-facing capability
- `fix:` bug fix or security patch
- `docs:` documentation updates
- `test:` unit or integration tests
- `refactor:` code cleanup without behavioral change

---

## Pull Request Checklist

- [ ] `dotnet build CampusLostFound.sln` succeeds with 0 errors.
- [ ] `dotnet test CampusLostFound.sln` passes all tests.
- [ ] No sensitive data, passwords, or `.env` files are included in the diff.
- [ ] Related documentation (`README.md`, `docs/`) is updated if endpoints, configuration, or architecture changed.
