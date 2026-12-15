using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LCR_Infrastructure.Data;

/// <summary>
/// Used only by the <c>dotnet ef</c> tools (migrations add, database update), so they
/// can build an <see cref="ApplicationContext"/> without starting the API.
/// Set the LCR_CONNECTION_STRING environment variable to target another server.
/// </summary>
internal sealed class ApplicationContextFactory : IDesignTimeDbContextFactory<ApplicationContext>
{
    /// <summary>SQL Server LocalDB on the developer's PC, used when no environment variable is set.</summary>
    private const string LocalDbConnectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=LCRPortfolio;Trusted_Connection=True;TrustServerCertificate=True";

    /// <summary>Creates the context the <c>dotnet ef</c> tools work with.</summary>
    /// <param name="args">Extra arguments passed after <c>--</c> on the dotnet ef command line; not used.</param>
    /// <returns>A context connected to LocalDB, or to LCR_CONNECTION_STRING when it is set.</returns>
    public ApplicationContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("LCR_CONNECTION_STRING") ?? LocalDbConnectionString;

        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ApplicationContext(options);
    }
}
