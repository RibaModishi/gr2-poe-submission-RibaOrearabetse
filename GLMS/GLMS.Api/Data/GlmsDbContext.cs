using GLMS.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Data;

// same db context idea as part 2 but this copy lives in the api project cos api owns sql in part 3
public class GlmsDbContext : DbContext
{
    public GlmsDbContext(DbContextOptions<GlmsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ContactDetails).HasMaxLength(500);
            entity.Property(e => e.Region).HasMaxLength(100);
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.ContractId);
            entity.Property(e => e.ServiceLevel).IsRequired().HasMaxLength(100);
            entity.Property(e => e.SignedAgreementFileName).HasMaxLength(260);
            entity.HasIndex(e => e.ClientId);
            entity.HasIndex(e => new { e.Status, e.EndDate });
            entity.HasOne(e => e.Client)
                .WithMany(e => e.Contracts)
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.HasKey(e => e.ServiceRequestId);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.Cost).HasPrecision(18, 2);
            entity.HasIndex(e => e.ContractId);
            entity.HasOne(e => e.Contract)
                .WithMany(e => e.ServiceRequests)
                .HasForeignKey(e => e.ContractId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

// References (accessed 4 Jun 2026):
// - EF Core DbContext: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
// - Fluent API (OnModelCreating): https://learn.microsoft.com/en-us/ef/core/modeling/
// - Fluent API relationships: https://learn.microsoft.com/en-us/ef/core/modeling/relationships
// - DeleteBehavior.Restrict on fk: https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete
// - Indexes in EF Core: https://learn.microsoft.com/en-us/ef/core/modeling/indexes
// - Migrations overview: https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/
