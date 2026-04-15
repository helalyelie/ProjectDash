using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjectDash.Models.Entities;

namespace ProjectDash.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await db.Database.MigrateAsync();

        // Admin role
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // Admin user
        const string adminEmail = "admin@projectdash.local";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "Dashboard Admin"
            };
            var result = await userManager.CreateAsync(admin, "Admin#12345");
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Seed admin failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Projects
        if (!await db.Projects.AnyAsync())
        {
            var projects = new List<Project>
            {
                new() { Name = "Jeddah Tower",        Code = "JED-01", Region = "Western" },
                new() { Name = "Red Sea Expansion",   Code = "RSE-02", Region = "Western" },
                new() { Name = "Riyadh Metro Line 4", Code = "RYD-03", Region = "Central" },
                new() { Name = "Dammam Port Phase 2", Code = "DAM-04", Region = "Eastern" },
                new() { Name = "NEOM Substation",     Code = "NEO-05", Region = "Western" }
            };

            db.Projects.AddRange(projects);
            await db.SaveChangesAsync();

            // 12 months of sample data per project — deterministic so the charts
            // look varied but reproducible.
            var rng = new Random(42);
            var start = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-11);

            foreach (var p in projects)
            {
                for (int m = 0; m < 12; m++)
                {
                    var nearMiss = rng.Next(1, 8);
                    var firstAid = rng.Next(0, 5);
                    var lti = rng.Next(0, 3);
                    db.MonthlyRecords.Add(new MonthlyRecord
                    {
                        ProjectId = p.Id,
                        RecordDate = start.AddMonths(m),
                        ManHours = rng.Next(18_000, 45_000),
                        Observations = rng.Next(10, 40),
                        NearMisses = nearMiss,
                        FirstAid = firstAid,
                        LostTimeInjuries = lti,
                        Incidents = nearMiss + firstAid + lti
                    });
                }
            }

            await db.SaveChangesAsync();
        }
    }
}
