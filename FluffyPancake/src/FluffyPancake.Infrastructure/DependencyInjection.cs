using FluffyPancake.Domain.Abstractions;
using FluffyPancake.Infrastructure.Persistence;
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

        return services;
    }
}