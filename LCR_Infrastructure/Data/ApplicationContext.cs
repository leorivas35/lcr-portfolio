using LCR_Domain.Entities;
using LCR_Infrastructure.SecurityManager.AspNetIdentity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LCR_Infrastructure.Data;

/// <summary>
/// The EF Core session with the database. It inherits the ASP.NET Core Identity
/// tables (AspNetUsers, AspNetRoles, ...) from <see cref="IdentityDbContext{TUser}"/>
/// and adds the application's own tables.
/// </summary>
/// <remarks>
/// The <c>(DbContextOptions&lt;ApplicationContext&gt; options)</c> after the class name is a
/// primary constructor: the options (connection string, provider, interceptors) come from
/// <c>AddDbContext</c> in DependencyInjection, or from ApplicationContextFactory at design time.
/// </remarks>
/// <param name="options">Provider and connection settings for this context.</param>
public class ApplicationContext(DbContextOptions<ApplicationContext> options)
    : IdentityDbContext<AppUser>(options)
{
    /// <summary>The Profiles table. Query it with LINQ; EF Core translates the LINQ to SQL.</summary>
    public DbSet<Profile> Profiles => Set<Profile>();

    /// <summary>The AddressHistories table.</summary>
    public DbSet<AddressHistory> AddressHistories => Set<AddressHistory>();

    /// <summary>The FileDocuments table (metadata only; the bytes live in IFileStorage).</summary>
    public DbSet<FileDocument> FileDocuments => Set<FileDocument>();

    /// <summary>The FileImages table (metadata only; the bytes live in IFileStorage).</summary>
    public DbSet<FileImage> FileImages => Set<FileImage>();

    /// <summary>
    /// Builds the EF Core model, the in-memory description of tables, columns and
    /// relationships. EF Core calls it once and caches the result.
    /// </summary>
    /// <param name="builder">The model builder the configurations add to.</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity configures its own tables first; our configurations then add to them.
        base.OnModelCreating(builder);

        // Picks up every IEntityTypeConfiguration in the Config folder.
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
    }
}
