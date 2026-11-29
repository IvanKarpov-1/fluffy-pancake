using FluffyPancake.Application.Abstractions.Auth;
using FluffyPancake.Application.Features.Auth;
using FluffyPancake.Domain.Common;
using FluffyPancake.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace FluffyPancake.Infrastructure.Auth;

internal sealed class IdentityService(UserManager<ApplicationUser> users) : IIdentityService
{
    public async Task<Result<AuthUser>> CreateUserAsync(string email, string password, CancellationToken ct = default)
    {
        var user = new ApplicationUser { UserName = email, Email = email };
        var result = await users.CreateAsync(user, password);

        if (result.Succeeded) return new AuthUser(user.Id, user.UserName, []);

        var mapped = result.Errors.Select(Map).ToList();
        return Errors.Of(mapped[0], mapped.Skip(1));
    }

    public async Task<AuthUser?> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null || !await users.CheckPasswordAsync(user, password)) return null;

        var roles = await users.GetRolesAsync(user);
        return new AuthUser(user.Id, user.UserName!, [.. roles]);
    }

    public async Task<Result> AddToRoleAsync(string userId, string role, CancellationToken ct = default)
    {
        var user = await users.FindByIdAsync(userId);
        if (user is null) return Errors.Of(Error.NotFound("", ""));

        var result = await users.AddToRoleAsync(user, role);
        if (result.Succeeded) return Result.Ok();

        var mapped = result.Errors.Select(Map).ToList();
        return Errors.Of(mapped[0], mapped.Skip(1));
    }

    private static Error Map(IdentityError e) => e.Code switch
    {
        nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName) =>
            AuthErrors.EmailTaken,
        _ when e.Code.StartsWith("Password") => Error.Validation($"Auth.{e.Code}", e.Description),
        _ => Error.Failure($"Auth.{e.Code}", e.Description),
    };
}