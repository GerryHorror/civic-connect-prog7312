using CivicConnect.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CivicConnect.Infrastructure.Data;

public sealed class CivicConnectDbContext : DbContext
{
    public CivicConnectDbContext(DbContextOptions<CivicConnectDbContext> options)
        : base(options)
    {
    }

    public DbSet<AdminEvent> AdminEvents => Set<AdminEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdminEvent>(builder =>
        {
            builder.ToTable("AdminEvents");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(160);

            builder.Property(e => e.Description)
                .HasMaxLength(2000);

            builder.Property(e => e.Location)
                .HasMaxLength(200);

            builder.Property(e => e.ImagePath)
                .HasMaxLength(500);

            builder.Property(e => e.StartsAt)
                .IsRequired();

            builder.Property(e => e.CreatedAt)
                .IsRequired();

            builder.Property(e => e.UpdatedAt)
                .IsRequired();

            builder.HasIndex(e => e.StartsAt);
        });
    }
}
