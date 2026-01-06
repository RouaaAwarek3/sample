using Microsoft.EntityFrameworkCore;
using sample.Domain;

namespace sample;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<ReferenceContribution> ReferenceContributions { get; set; }
    public DbSet<Reference> References { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reference>()
            .HasKey(r => r.Id);

        modelBuilder.Entity<ReferenceContribution>()
            .HasKey(rc => new { rc.ParentRefId, rc.ChildRefId });

        modelBuilder.Entity<ReferenceContribution>()
            .HasOne(rc => rc.ParentRef)
            .WithMany()
            .HasForeignKey(rc => rc.ParentRefId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReferenceContribution>()
            .HasOne(rc => rc.ChildRef)
            .WithMany()
            .HasForeignKey(rc => rc.ChildRefId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Reference)
            .WithMany()
            .HasForeignKey(t => t.RefId);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Wallet)
            .WithMany()
            .HasForeignKey(t => t.WalletId);

        base.OnModelCreating(modelBuilder);
    }
}

