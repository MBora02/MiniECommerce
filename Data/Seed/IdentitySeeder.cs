using Data.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MiniECommerce.Models;

namespace MiniECommerce.Data.Seed
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<AppDbContext>();

            // Create Roles
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Default Admin Information
            string adminEmail = "admin@gmail.com";
            string adminPassword = "Admin123!";

            // Check if admin already exists
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    // Assign Admin Role
                    await userManager.AddToRoleAsync(adminUser, "Admin");

                    // Create Admin Profile
                    context.Profiles.Add(new Profile
                    {
                        UserId = adminUser.Id,
                        FullName = "System Administrator",
                        PhoneNumber = "5555555555",
                        Address = "Administrator",
                        ImageUrl = null,
                        CreatedDate = DateTime.Now
                    });

                    await context.SaveChangesAsync();
                }
            }
        }
    }
}