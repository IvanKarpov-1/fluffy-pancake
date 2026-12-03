using FluffyPancake.Application.Abstractions.Auth;
using FluffyPancake.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FluffyPancake.Infrastructure.Persistence.Seeding;

public static class IdentitySeeder
{
    public static async Task SeedIdentityAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var roles = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var cfg = provider.GetRequiredService<IConfiguration>();
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeeder));

        foreach (var role in Roles.All)
            if (!await roles.RoleExistsAsync(role))
                Ensure(await roles.CreateAsync(new IdentityRole(role)), $"create role {role}");

        var email = cfg["Seed:Admin:Email"];
        var password = cfg["Seed:Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:Admin not configured; skipping admin user.");
            return;
        }
        
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser{ UserName = email, Email = email, EmailConfirmed = true };
            Ensure(await users.CreateAsync(admin), $"create admin");
            logger.LogInformation("Seeded admin user {Email}", email);
        }
        
        if (!await users.IsInRoleAsync(admin, Roles.Admin))
            Ensure(await users.AddToRoleAsync(admin, Roles.Admin), $"assign Admin role");
    }

    private static void Ensure(IdentityResult r, string what)
    {
        if (!r.Succeeded)
            throw new InvalidOperationException($"Failed to {what}: {string.Join("; ", r.Errors.Select(x => x.Description))}");
    }
}