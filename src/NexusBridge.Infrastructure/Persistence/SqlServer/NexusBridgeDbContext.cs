using Microsoft.EntityFrameworkCore;
using NexusBridge.Core.Domain.Integrations;

namespace NexusBridge.Infrastructure.Persistence.SqlServer;

/// <summary>
/// EF Core context backing the relational (SQL Server) side of the polyglot persistence layer.
/// </summary>
public class NexusBridgeDbContext : DbContext
{
    public NexusBridgeDbContext(DbContextOptions<NexusBridgeDbContext> options) : base(options)
    {
    }

    public DbSet<IntegrationEndpoint> IntegrationEndpoints => Set<IntegrationEndpoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IntegrationEndpoint>(builder =>
        {
            builder.ToTable("integration_endpoints");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
            builder.Property(e => e.Address).HasMaxLength(2000).IsRequired();
            builder.Property(e => e.Protocol).HasConversion<string>().HasMaxLength(20).IsRequired();
        });
    }
}
