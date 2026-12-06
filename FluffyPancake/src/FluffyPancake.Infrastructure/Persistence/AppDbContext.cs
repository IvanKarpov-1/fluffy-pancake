using FluffyPancake.Domain.Entities.Files;
using FluffyPancake.Domain.Entities.Identity;
using FluffyPancake.Domain.Entities.Posts;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FluffyPancake.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    /// <summary>All post kinds in one table (TPH). Use <c>Set&lt;PostWriting&gt;()</c> etc. for a single kind.</summary>
    public DbSet<PostBase> Posts => Set<PostBase>();

    public DbSet<FileBase> Files => Set<FileBase>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}