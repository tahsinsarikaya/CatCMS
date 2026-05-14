using CatCMS.ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatCMS.ContentService.Infrastructure.Persistence;

public class ContentDbContext : DbContext
{
    public ContentDbContext(DbContextOptions<ContentDbContext> options) : base(options)
    {
    }

    public DbSet<Content> Contents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Content>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Title)
                  .IsRequired()
                  .HasMaxLength(250);
            entity.Property(c => c.Summary)
                  .HasMaxLength(500);
            entity.Property(c => c.Body)
                  .IsRequired();
            entity.Property(c => c.Status)
                  .IsRequired();
            entity.Property(c => c.CreatedDate)
                  .IsRequired();
            entity.Property(c => c.CreatedBy)
                  .IsRequired();
        });
    }
}