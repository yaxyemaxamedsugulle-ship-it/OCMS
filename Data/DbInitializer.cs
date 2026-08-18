using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OCMS2.Models;

namespace OCMS2.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Liiska 7-da roles
            string[] roleNames = { "Admin", "Manager", "CargoOfficer", "WarehouseOfficer", "Cashier", "Customer", "Driver" };

            // 2. Ku celceli (loop) liiska, abuur mid kasta haddii uusan jirin
            foreach (var roleName in roleNames)
            {
                bool roleExists = await roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 3. Hubi haddii Admin account uu horeba u jiro
            string adminEmail = "admin@ocms.com";
            string adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                // 4. Abuur Admin user cusub
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "System Administrator",
                    IsActive = true
                };

                var result = await userManager.CreateAsync(newAdmin, adminPassword);

                // 5. Haddii la abuuro si guul leh, ku dar Role = "Admin"
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }
    }
}