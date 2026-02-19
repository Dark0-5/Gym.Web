using Microsoft.AspNetCore.Identity;

namespace Gym.Web.Data.Seed;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        string[] roles = { "Admin", "Reception", "Client" };

        foreach (var r in roles)
        {
            if (!await roleManager.RoleExistsAsync(r))
                await roleManager.CreateAsync(new IdentityRole(r));
        }

        var adminEmail = "admin@gym.local";
        var adminPassword = "Admin123!";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var createRes = await userManager.CreateAsync(adminUser, adminPassword);
            if (createRes.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }
        else
        {
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        var receptionEmail = "reception@gym.local";
        var receptionPassword = "Reception123!";

        var receptionUser = await userManager.FindByEmailAsync(receptionEmail);
        if (receptionUser == null)
        {
            receptionUser = new IdentityUser
            {
                UserName = receptionEmail,
                Email = receptionEmail,
                EmailConfirmed = true
            };

            var createRes = await userManager.CreateAsync(receptionUser, receptionPassword);
            if (createRes.Succeeded)
                await userManager.AddToRoleAsync(receptionUser, "Reception");
        }
        else
        {
            if (!await userManager.IsInRoleAsync(receptionUser, "Reception"))
                await userManager.AddToRoleAsync(receptionUser, "Reception");
        }
    }
}
