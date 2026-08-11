using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NexusBridge.Infrastructure.Persistence.SqlServer;

/// <summary>
/// Design-time factory so `dotnet ef migrations add` can construct the context without running the full host.
/// </summary>
public class NexusBridgeDbContextFactory : IDesignTimeDbContextFactory<NexusBridgeDbContext>
{
    public NexusBridgeDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<NexusBridgeDbContext>();
        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=NexusBridge;Trusted_Connection=True;TrustServerCertificate=True;");
        return new NexusBridgeDbContext(optionsBuilder.Options);
    }
}
