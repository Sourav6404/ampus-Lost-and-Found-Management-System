# Local Development Setup Guide

This guide walks through setting up and running the **Campus Lost & Found Management System** locally.

---

## 1. Prerequisites

| Requirement | Version | Notes |
| :--- | :--- | :--- |
| **.NET SDK** | 10.0 LTS (`net10.0`) | Verify with `dotnet --version` |
| **SQL Server** | SQL Server LocalDB (Windows) or SQL Server 2022/2025 | LocalDB is included with Visual Studio / SQL Server Express |
| **IDE (Optional)** | Visual Studio Code (with C# Dev Kit) or Visual Studio 2022+ | Pre-configured `.vscode/` tasks and `CampusLostFound.sln` included |
| **Git** | 2.x+ | Required for source control |

---

## 2. Clone & Restore Dependencies

```bash
git clone https://github.com/Sourav6404/ampus-Lost-and-Found-Management-System.git
cd ampus-Lost-and-Found-Management-System

dotnet restore CampusLostFound.sln
```

---

## 3. Database Configuration

By default, [src/CampusLostFound.Web/appsettings.json](../src/CampusLostFound.Web/appsettings.json) connects to Windows **SQL Server LocalDB**:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CampusLostFoundDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

### Option A: Using Default LocalDB (Windows)
Ensure the LocalDB instance is running:
```powershell
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```
No manual migration command is required for initial startup—`DbInitializer.SeedAsync` executes `EnsureCreatedAsync()` on launch and seeds roles, sample 8-digit student directory records, demo accounts, and initial sample items.

### Option B: Custom SQL Server Connection
Copy `.env.example` or `src/CampusLostFound.Web/appsettings.Example.json` and override `ConnectionStrings__DefaultConnection` using an environment variable or .NET User Secrets:
```bash
dotnet user-secrets --project src/CampusLostFound.Web set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=CampusLostFoundDb;User Id=sa;Password=<YOUR_STRONG_PASSWORD>;TrustServerCertificate=True"
```

---

## 4. Running the Application

### Via .NET CLI
```bash
dotnet run --project src/CampusLostFound.Web
```
By default (defined in `Properties/launchSettings.json`), the application listens on:
- HTTP: `http://localhost:5017`
- HTTPS profile (`--launch-profile https`): `https://localhost:7040` and `http://localhost:5017`

### Via Visual Studio Code
1. Open the repository root folder in VS Code.
2. Install the recommended **C# Dev Kit** extension (`.vscode/extensions.json`).
3. Press **`F5`** to run using `.vscode/launch.json` (`Launch Campus Lost & Found (Web)`), or press `Ctrl + Shift + P` -> **Tasks: Run Task** -> `watch` for hot reload.

---

## 5. Seeded Development Accounts

On first launch (`DbInitializer.cs`), the database seeds sample roles (`Admin`, `Security`, `Student`) and accounts for local evaluation (also displayed on the login page in Development):

| Role | Login Identifier | Password | Notes |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@lpu.in` | `Admin@12345` | Access to `/Admin` and `/Admin/CollegeDirectory` |
| **Student 1** | `12308463` *(or `sourav.12308463@lpu.in`)* | `Student@12345` | Pre-registered student |
| **Student 2** | `12345678` *(or `rahul.12345678@lpu.in`)* | `Student@12345` | Pre-registered student |

To test **new 4-factor student registration** at `/Account/Register`, pick an unregistered student record visible in the Admin **College Student Directory** (`/Admin/CollegeDirectory`), e.g. Student ID `34567890` (`Vikramaditya Singh`, Father: `Devendra Singh`, Phone: `9834567890`).

---

## 6. Running Unit Tests

```bash
dotnet test CampusLostFound.sln
```
