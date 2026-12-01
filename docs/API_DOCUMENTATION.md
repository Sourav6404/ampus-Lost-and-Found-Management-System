# Web Routes & Endpoint Reference

The Campus Lost & Found Management System is an **ASP.NET Core MVC** web application (server-rendered Razor Views with form POST endpoints and Anti-Forgery protection). It does not expose an unauthenticated JSON REST API; instead, all endpoints enforce cookie-based Identity authentication and role-based authorization where required.

---

## 1. Public & Discovery Endpoints (`HomeController`, `ItemsController`)

| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/` (`Home/Index`) | Public | Landing page displaying the 6 most recent active Lost & Found item cards with search bar and quick actions. |
| `GET` | `/Home/Privacy` | Public | Institutional privacy policy view. |
| `GET` | `/Items` (`Items/Index`) | Public | Full searchable catalog. Supports optional query filters: `?type=Lost|Found`, `?category=<ItemCategory>`, `?query=<keyword>`. |
| `GET` | `/Items/Details/{id}` | Public | Item details inspection view. Shows safe `PublicDescription` and masked reporter identity if `HideIdentity == true`. `PrivateDetails` is redacted unless authenticated as the item's owner or in `Admin`/`Security` role. |

---

## 2. Authentication Endpoints (`AccountController`)

| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/Account/Register` | Anonymous | Displays the 4-factor student registration form. |
| `POST` | `/Account/Register` | Anonymous + CSRF | Validates 8-digit numeric Student ID, Full Name, Father's Name, and Phone Number against `CollegeStudentDirectory`. Creates `ApplicationUser`, assigns `Student` role, marks directory record registered, and signs in. |
| `GET` | `/Account/Login` | Anonymous | Displays login form. Accepts optional `returnUrl` query parameter. |
| `POST` | `/Account/Login` | Anonymous + CSRF | Authenticates by 8-digit `StudentId` (`UserName`) or `Email` + `Password`. Redirects safely to local `returnUrl` if present. |
| `POST` | `/Account/Logout` | Authenticated + CSRF | Signs out the current Identity session and redirects to `/`. |
| `GET` | `/Account/AccessDenied` | Public | Displayed when an authenticated user lacks required `Admin`/`Security` roles. |

---

## 3. Authenticated Student Reporting & Claims (`ItemsController`)

| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/Items/ReportLost` | `[Authorize]` | Displays the Report Lost Item form. |
| `POST` | `/Items/ReportLost` | `[Authorize]` + CSRF | Creates a `Lost` report (`LST-YYYY-NNNNN`), optionally validates & saves photo (`.jpg/.jpeg/.png/.gif/.webp`, max 5 MB), and triggers background `MatchingEngine.EvaluateNewItemMatchesAsync`. |
| `GET` | `/Items/ReportFound` | `[Authorize]` | Displays the Report Found Item form. |
| `POST` | `/Items/ReportFound` | `[Authorize]` + CSRF | Creates a `Found` report (`FND-YYYY-NNNNN`). **Requires** a valid uploaded image file (`photo`). Triggers background `MatchingEngine`. |
| `GET` | `/Items/ClaimOrFound` | `[Authorize]` | Displays the two-step claim/found verification form for `targetItemId` and `actionType` (`FoundIt` or `LostIt`). |
| `POST` | `/Items/ClaimOrFound` | `[Authorize]` + CSRF | Creates a counterpart report, enforces mandatory photo when `actionType=FoundIt`, runs `MatchingEngine.EvaluateAntiFraudClaim`, creates a `MatchRecord`, and alerts Admin only if confidential secrets match (`score >= 50`). |
| `GET` | `/Items/MyReports` | `[Authorize]` | Lists all Lost & Found reports submitted by the currently signed-in user. |

---

## 4. Notifications (`NotificationsController`)

| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/Notifications` | `[Authorize]` | Lists all notifications for the current user and marks unread items as read. |

---

## 5. Administration & Campus Security (`AdminController`)

All routes under `AdminController` require `[Authorize(Roles = "Admin,Security")]`.

| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/Admin` (`Admin/Index`) | `Admin, Security` | Admin dashboard displaying KPI metrics, pending high-confidence match alerts (`MatchScore >= 50`) with side-by-side confidential details, and historical match records. |
| `GET` | `/Admin/CollegeDirectory` | `Admin, Security` | Displays the confidential `CollegeStudentDirectory` table (8-digit Student IDs, names, father names, phones, departments, registration status). |
| `POST` | `/Admin/ApproveMatch` | `Admin, Security` + CSRF | Approves a `MatchRecord` (`matchId`, optional `adminNotes`), sets both items to `AdminApprovedForExchange`, and sends mutual `MatchApproved` notifications to both Lost and Found reporters. |
| `POST` | `/Admin/RejectMatch` | `Admin, Security` + CSRF | Rejects a `MatchRecord` (`matchId`, optional `adminNotes`) and resets both items to `Active`. |
