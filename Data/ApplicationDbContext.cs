using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectDash.Models.Entities;

namespace ProjectDash.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<MonthlyRecord> MonthlyRecords => Set<MonthlyRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Project>(e =>
        {
            e.HasIndex(p => p.Code).IsUnique();
            e.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        builder.Entity<MonthlyRecord>(e =>
        {
            e.HasOne(r => r.Project)
                .WithMany(p => p.MonthlyRecords)
                .HasForeignKey(r => r.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(r => new { r.ProjectId, r.RecordDate });
            e.HasQueryFilter(r => !r.IsDeleted);
        });

        builder.Entity<ApplicationUser>(e =>
        {
            e.Property(u => u.FullName).IsRequired().HasMaxLength(150);
        });
    }
}
