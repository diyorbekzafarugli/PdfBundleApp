using Microsoft.EntityFrameworkCore;
using PdfBundleApp.Core.Entities;

namespace PdfBundleApp.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Bundle> Bundles { get; set; }
    public DbSet<BundleSection> BundleSections { get; set; }
    public DbSet<DocumentFile> DocumentFiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bundle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FontType).HasMaxLength(50);
            entity.Property(e => e.PageNumberingStyle).HasMaxLength(50);
        });

        modelBuilder.Entity<BundleSection>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);

            entity.HasOne(s => s.Bundle)
                  .WithMany(b => b.Sections)
                  .HasForeignKey(s => s.BundleId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(s => s.ParentSection)
                  .WithMany(p => p.SubSections)
                  .HasForeignKey(s => s.ParentSectionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DocumentFile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Extension).HasMaxLength(10);
            entity.Property(e => e.SavedFilePath).IsRequired().HasMaxLength(1000);

            entity.HasOne(d => d.Section)
                  .WithMany(s => s.Documents)
                  .HasForeignKey(d => d.SectionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
