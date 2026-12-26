using FluffyPancake.Application.Abstractions;
using FluffyPancake.Application.Abstractions.Auth;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Abstractions.Posts;
using FluffyPancake.Domain.Entities.Identity;
using FluffyPancake.Infrastructure.Auth;
using FluffyPancake.Infrastructure.Files;
using FluffyPancake.Infrastructure.Persistence;
using FluffyPancake.Infrastructure.Persistence.Queries;
using FluffyPancake.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FluffyPancake.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(cfg.GetConnectionString("DefaultConnection"),
                builder => builder.EnableRetryOnFailure()));

        services.AddScoped<DbConnectionAccessor>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IPostRepository, PostRepository>();
        services.AddScoped<IPostQueries, PostQueries>();
        services.AddScoped<IFileRepository, FileRepository>();

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireUppercase = true;
                options.Password.RequireDigit = true;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        services.AddOptionsWithValidateOnStart<JwtOptions>()
            .BindConfiguration(JwtOptions.Section)
            .ValidateDataAnnotations();

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<ITokenService, TokenService>();

        services.AddOptionsWithValidateOnStart<FileStorageOptions>()
            .BindConfiguration(FileStorageOptions.Section)
            .ValidateDataAnnotations();

        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<IPhotoProcessor, PhotoProcessor>();

        return services;
    }
}