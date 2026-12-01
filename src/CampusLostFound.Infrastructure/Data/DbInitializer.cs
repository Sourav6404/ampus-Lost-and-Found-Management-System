using CampusLostFound.Domain.Entities;
using CampusLostFound.Domain.Enums;
using CampusLostFound.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusLostFound.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await db.Database.EnsureCreatedAsync();

        // 1. Seed Roles
        string[] roles = { "Admin", "Security", "Student" };
        foreach (var r in roles)
        {
            if (!await roleManager.RoleExistsAsync(r))
            {
                await roleManager.CreateAsync(new IdentityRole(r));
            }
        }

        // 2. Seed College Student Directory (Unique 8-digit numeric IDs)
        if (!await db.CollegeStudents.AnyAsync())
        {
            var students = new List<CollegeStudentDirectory>
            {
                new() { StudentId = "12308463", FullName = "Sourav Kueiakose", FatherName = "Kueiakose Varghese", PhoneNumber = "9876543210", Department = "Computer Science and Engineering" },
                new() { StudentId = "12345678", FullName = "Rahul Sharma", FatherName = "Rajesh Sharma", PhoneNumber = "9812345678", Department = "Mechanical Engineering" },
                new() { StudentId = "23456789", FullName = "Ananya Iyer", FatherName = "Ramesh Iyer", PhoneNumber = "9823456789", Department = "Electronics and Communication" },
                new() { StudentId = "34567890", FullName = "Vikramaditya Singh", FatherName = "Devendra Singh", PhoneNumber = "9834567890", Department = "Civil Engineering" },
                new() { StudentId = "45678901", FullName = "Sneha Patel", FatherName = "Mahesh Patel", PhoneNumber = "9845678901", Department = "Information Technology" },
                new() { StudentId = "56789012", FullName = "Mohammed Farhan", FatherName = "Abdul Rahman", PhoneNumber = "9856789012", Department = "Computer Science and Engineering" },
                new() { StudentId = "67890123", FullName = "Riya Sen", FatherName = "Subir Sen", PhoneNumber = "9867890123", Department = "Business Administration" },
                new() { StudentId = "78901234", FullName = "Harpreet Kaur", FatherName = "Gurpreet Singh", PhoneNumber = "9878901234", Department = "Biotechnology" },
                new() { StudentId = "89012345", FullName = "Aditya Verma", FatherName = "Praveen Verma", PhoneNumber = "9889012345", Department = "Mechanical Engineering" },
                new() { StudentId = "90123456", FullName = "Pooja Nair", FatherName = "Gopinath Nair", PhoneNumber = "9890123456", Department = "Electrical Engineering" }
            };

            await db.CollegeStudents.AddRangeAsync(students);
            await db.SaveChangesAsync();
        }

        // 3. Seed Default Admin User
        var adminEmail = "admin@lpu.in";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Campus Central Security & Lost-Found Admin",
                StudentId = "00000000",
                FatherName = "University Administration",
                Department = "Department of Campus Safety and Security",
                EmailConfirmed = true,
                PhoneNumber = "+91 1824 517000"
            };

            var createRes = await userManager.CreateAsync(adminUser, "Admin@12345");
            if (createRes.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // 4. Seed Pre-Registered Demo Student (Sourav)
        var studentEmail = "sourav.12308463@lpu.in";
        var studentUser = await userManager.FindByEmailAsync(studentEmail);
        if (studentUser == null)
        {
            studentUser = new ApplicationUser
            {
                UserName = "12308463",
                Email = studentEmail,
                FullName = "Sourav Kueiakose",
                StudentId = "12308463",
                FatherName = "Kueiakose Varghese",
                Department = "Computer Science and Engineering",
                EmailConfirmed = true,
                PhoneNumber = "9876543210"
            };

            var res = await userManager.CreateAsync(studentUser, "Student@12345");
            if (res.Succeeded)
            {
                await userManager.AddToRoleAsync(studentUser, "Student");
                var sRecord = await db.CollegeStudents.FirstOrDefaultAsync(s => s.StudentId == "12308463");
                if (sRecord != null) sRecord.IsRegistered = true;
                await db.SaveChangesAsync();
            }
        }

        // 5. Seed Pre-Registered Demo Student 2 (Rahul Sharma)
        var student2Email = "rahul.12345678@lpu.in";
        var student2User = await userManager.FindByEmailAsync(student2Email);
        if (student2User == null)
        {
            student2User = new ApplicationUser
            {
                UserName = "12345678",
                Email = student2Email,
                FullName = "Rahul Sharma",
                StudentId = "12345678",
                FatherName = "Rajesh Sharma",
                Department = "Mechanical Engineering",
                EmailConfirmed = true,
                PhoneNumber = "9812345678"
            };

            var res2 = await userManager.CreateAsync(student2User, "Student@12345");
            if (res2.Succeeded)
            {
                await userManager.AddToRoleAsync(student2User, "Student");
                var sRecord = await db.CollegeStudents.FirstOrDefaultAsync(s => s.StudentId == "12345678");
                if (sRecord != null) sRecord.IsRegistered = true;
                await db.SaveChangesAsync();
            }
        }

        // 6. Seed Realistic Lost and Found Items
        if (!await db.Items.AnyAsync())
        {
            var lostLaptop = new Item
            {
                ReportReference = "LST-2026-00101",
                ReportType = ReportType.Lost,
                Title = "HP Pavilion Gaming Laptop 15-inch (Black/Green)",
                Category = ItemCategory.Electronics,
                Location = "Block 38 -> Floor 3 -> Computer Lab 304",
                ApproximateDate = DateTime.UtcNow.AddHours(-18),
                Brand = "Hewlett Packard (HP)",
                Colour = "Black with green logo",
                PublicDescription = "Has an Intel Core i7 sticker and slight scratch on top right corner. Kept inside a dark grey padded sleeve.",
                PrivateDetails = "Serial Number: 5CD12349XZ; Charger brick marked with initial 'SK' in permanent marker; 512GB NVMe SSD installed.",
                ReporterUserId = studentUser?.Id ?? Guid.NewGuid().ToString(),
                ReporterName = "Sourav Kueiakose",
                ReporterStudentId = "12308463",
                ReporterPhone = "9876543210",
                HideIdentity = false,
                Status = ItemStatus.PotentialMatchFound,
                CreatedAtUtc = DateTime.UtcNow.AddHours(-18)
            };

            var foundLaptop = new Item
            {
                ReportReference = "FND-2026-00102",
                ReportType = ReportType.Found,
                Title = "HP Laptop in Grey Sleeve with green logo",
                Category = ItemCategory.Electronics,
                Location = "Block 38 -> Ground Floor Security Reception Desk",
                ApproximateDate = DateTime.UtcNow.AddHours(-12),
                Brand = "HP",
                Colour = "Black and green",
                PublicDescription = "Found black 15-inch HP laptop left behind in computer lab corridor bench, stored in dark grey sleeve.",
                PrivateDetails = "Verified Serial Number: 5CD12349XZ inside battery bay; Charger brick labeled 'SK'.",
                ReporterUserId = student2User?.Id ?? Guid.NewGuid().ToString(),
                ReporterName = "Rahul Sharma",
                ReporterStudentId = "12345678",
                ReporterPhone = "9812345678",
                HideIdentity = true, // Finder chose anonymous reporting!
                Status = ItemStatus.PotentialMatchFound,
                CreatedAtUtc = DateTime.UtcNow.AddHours(-12)
            };

            var foundWallet = new Item
            {
                ReportReference = "FND-2026-00103",
                ReportType = ReportType.Found,
                Title = "Brown Leather Men's Wallet found near Central Library",
                Category = ItemCategory.WalletsAndPurses,
                Location = "Central Library -> Ground Floor Discussion Room 2",
                ApproximateDate = DateTime.UtcNow.AddDays(-1),
                Brand = "Wildhorn",
                Colour = "Dark Brown",
                PublicDescription = "Brown bi-fold men's wallet found on study table near newspaper section. Safely deposited at Library Front Desk.",
                PrivateDetails = "Contains Rs. 1,450 in cash (two 500 notes, four 100 notes, one 50 note), Delhi Metro smartcard ending with 4821, and library token.",
                ReporterUserId = student2User?.Id ?? Guid.NewGuid().ToString(),
                ReporterName = "Rahul Sharma",
                ReporterStudentId = "12345678",
                ReporterPhone = "9812345678",
                HideIdentity = false,
                Status = ItemStatus.Active,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
            };

            var lostWatch = new Item
            {
                ReportReference = "LST-2026-00104",
                ReportType = ReportType.Lost,
                Title = "Titan Classic Brown Leather Analog Watch",
                Category = ItemCategory.WatchesAndAccessories,
                Location = "Block 34, Auditorium 2",
                ApproximateDate = DateTime.UtcNow.AddDays(-2),
                Brand = "Titan",
                Colour = "Brown / Silver Dial",
                PublicDescription = "Silver dial analog watch with brown genuine leather strap, lost during afternoon orientation workshop.",
                PrivateDetails = "Back dial is engraved with 'Annual Award 2024'; tiny scratch near 4 o'clock marker.",
                ReporterUserId = studentUser?.Id ?? Guid.NewGuid().ToString(),
                ReporterName = "Sourav Kueiakose",
                ReporterStudentId = "12308463",
                ReporterPhone = "9876543210",
                HideIdentity = false,
                Status = ItemStatus.Active,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            };

            await db.Items.AddRangeAsync(lostLaptop, foundLaptop, foundWallet, lostWatch);
            await db.SaveChangesAsync();

            // 7. Seed Pending Admin Match Alert
            var matchRecord = new MatchRecord
            {
                LostItemId = lostLaptop.Id,
                FoundItemId = foundLaptop.Id,
                MatchScore = 95,
                MatchReasons = "Exact Category match (Electronics); Matching keywords: hp, pavilion, laptop, sleeve; Colour similarity; Brand match (HP); Location proximity (Block 38)",
                Status = MatchStatus.PendingAdminReview,
                CreatedAtUtc = DateTime.UtcNow.AddHours(-10)
            };

            await db.Matches.AddAsync(matchRecord);
            await db.SaveChangesAsync();
        }
    }
}
