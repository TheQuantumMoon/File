using System.Security.Claims;
using Duende.IdentityModel;
using HWT.IdentityServer.Data;
using HWT.IdentityServer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace HWT.IdentityServer;

public class SeedData
{
public static async Task EnsureSeedData(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<ApplicationDbContext>();
    await context.Database.MigrateAsync();

    await SeedRolesAsync(services);

    var userMgr = services.GetRequiredService<UserManager<ApplicationUser>>();

   var dorien = userMgr.FindByNameAsync("DorienGaublomme").Result;
            if (dorien == null)
            {
                dorien = new ApplicationUser
                {
                    UserName = "DorienGaublomme",
                    Email = "dorien.gaublomme@hogent.be",
                    EmailConfirmed = true,
                };
                var result = userMgr.CreateAsync(dorien, "Pass123$").Result;
                if (!result.Succeeded)
                {
                    throw new Exception(result.Errors.First().Description);
                }
                 var roleResult = await userMgr.AddToRolesAsync(dorien, ["Admin"]);
}
}
private static async Task SeedRolesAsync(IServiceProvider services)
{
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = ["Admin", "Onderzoeker", "Student"];

    foreach (var role in roles)
    {
        Log.Debug("Checking role {Role}", role);

        if (await roleManager.RoleExistsAsync(role))
            continue;

        var result = await roleManager.CreateAsync(new IdentityRole(role));

        if (!result.Succeeded)
        {
            throw new Exception(
                $"Could not create role {role}: " +
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        Log.Debug("Created role {Role}", role);
    }
}


}
