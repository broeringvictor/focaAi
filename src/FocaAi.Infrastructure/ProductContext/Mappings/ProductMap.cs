using FocaAi.Domain.ProductContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.ProductContext.Mappings;

public class ProductMap : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product");
        builder.HasKey(x => x.Id);

        // Map Description value object
        builder.OwnsOne(p => p.Description, db =>
        {
            db.Property(d => d.Title)
              .HasColumnName("Title")
              .HasMaxLength(200)
              .IsRequired();
            db.Property(d => d.Description)
              .HasColumnName("Description")
              .HasMaxLength(2000)
              .IsRequired(false);
            db.Property(d => d.Note)
              .HasColumnName("Note")
              .HasMaxLength(500)
              .IsRequired(false);
        });

        // Map Slug
        builder.OwnsOne(p => p.Slug, sb =>
        {
            sb.Property(s => s.Value)
              .HasColumnName("Slug")
              .HasMaxLength(200)
              .IsRequired();
            sb.HasIndex(s => s.Value).HasDatabaseName("IX_Product_Slug").IsUnique(false);
        });

        // Map Amount
        builder.OwnsOne(p => p.Amount, ab =>
        {
            ab.Property(a => a.Value)
              .HasColumnName("Price")
              .HasColumnType("decimal(18,2)")
              .IsRequired();
        });

        // Map Tracker
        builder.OwnsOne(x => x.Tracker, tb =>
        {
            tb.Property(p => p.CreatedAtUtc)
              .HasColumnName("CreatedAt")
              .HasColumnType("datetime2");
            tb.Property(p => p.UpdatedAtUtc)
              .HasColumnName("UpdatedAt")
              .HasColumnType("datetime2");
            tb.Property(p => p.DeletedAtUtc)
              .HasColumnName("DeletedAt")
              .HasColumnType("datetime2")
              .IsRequired(false);
        });
    }
}
