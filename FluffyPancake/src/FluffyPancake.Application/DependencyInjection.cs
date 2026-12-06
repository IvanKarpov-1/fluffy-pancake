using FluffyPancake.Application.Features.Auth;
using FluffyPancake.Application.Features.Posts;
using FluffyPancake.Application.Features.Posts.PostPhotograph;
using FluffyPancake.Application.Features.Posts.PostWriting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FluffyPancake.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration cfg)
    {
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IPostFeedService, PostFeedService>();
        services.AddScoped<PostWritingService>();
        services.AddScoped<PostPhotographService>();

        return services;
    }
}