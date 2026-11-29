using FluffyPancake.Application.Features.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FluffyPancake.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration cfg)
    {
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}