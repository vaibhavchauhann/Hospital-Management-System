using HospitalManagement.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalManagement.Infrastructure.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.EnsureCreatedAsync();

        // Seed roles
        string[] roles = { "Admin", "Doctor", "Nurse", "Patient" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed admin user
        if (await userManager.FindByEmailAsync("admin@hospital.com") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin@hospital.com",
                Email = "admin@hospital.com",
                FirstName = "System",
                LastName = "Admin",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin@123456");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed departments
        if (!db.Departments.Any())
        {
            var departments = new List<Department>
            {
                new() { Name = "Cardiology", Description = "Heart and cardiovascular system", Location = "Building A, Floor 2" },
                new() { Name = "Neurology", Description = "Brain and nervous system", Location = "Building A, Floor 3" },
                new() { Name = "Orthopedics", Description = "Musculoskeletal system", Location = "Building B, Floor 1" },
                new() { Name = "Pediatrics", Description = "Children's healthcare", Location = "Building C, Floor 1" },
                new() { Name = "Emergency Medicine", Description = "Emergency and trauma care", Location = "Building A, Floor 1" },
                new() { Name = "General Surgery", Description = "Surgical procedures", Location = "Building B, Floor 2" },
            };
            db.Departments.AddRange(departments);
            await db.SaveChangesAsync();
        }
    }
}