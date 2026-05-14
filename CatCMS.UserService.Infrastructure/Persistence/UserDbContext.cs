using CatCMS.UserService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatCMS.UserService.Infrastructure.Persistence;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.FullName)
                  .IsRequired()
                  .HasMaxLength(100);
            entity.Property(u => u.Email)
                  .IsRequired()
                  .HasMaxLength(150);
            entity.HasIndex(u => u.Email)
                  .IsUnique();
            entity.Property(u => u.Status)
                  .IsRequired();
            entity.Property(u => u.CreatedDate)
                  .IsRequired();
        });
    }
}