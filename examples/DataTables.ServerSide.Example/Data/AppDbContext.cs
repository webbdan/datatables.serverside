using Microsoft.EntityFrameworkCore;

namespace DataTables.ServerSide.Example.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Name).HasMaxLength(200).IsRequired();
            entity.Property(m => m.Email).HasMaxLength(320).IsRequired();
            entity.Property(m => m.MembershipType).HasMaxLength(50).IsRequired();
            entity.Property(m => m.Status).HasMaxLength(50).IsRequired();
        });
    }
}
