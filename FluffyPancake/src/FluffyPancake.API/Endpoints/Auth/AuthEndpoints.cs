using FluffyPancake.API.Extensions;
using FluffyPancake.Application.Features.Auth;
using FluffyPancake.Application.Features.Auth.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FluffyPancake.API.Endpoints.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder RegisterAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("api/auth")
            .WithTags("Auth")
            .AllowAnonymous()
            .RequireRateLimiting("auth-api");

        auth.MapPost("/register", Register)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        auth.MapPost("/login", Login)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return app;
    }

    private static async Task<Results<Ok<LoginResponse>, ProblemHttpResult>> Register(
        RegisterRequest request, IAuthService authService, CancellationToken ct)
        => (await authService.RegisterAsync(request, ct)).ToHttp();

    private static async Task<Results<Ok<LoginResponse>, ProblemHttpResult>> Login(
        LoginRequest request, IAuthService authService, CancellationToken ct)
        => (await authService.LoginAsync(request, ct)).ToHttp();
}