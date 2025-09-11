using FocaAi.Domain.ProductContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.ProductContext.Mappings;

public class ProductMap : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products"); // antes: "Product"
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
               .ValueGeneratedNever(); 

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

            sb.Property(s => s.SeoDescription)
              .HasColumnName("SeoDescription")
              .HasMaxLength(160)
              .IsRequired(false);
        });

        // Correto: índice único sobre o valor do owned
        builder.HasIndex(p => p.Slug.Value).IsUnique();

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
            tb.Property(p => p.IsDeleted)
              .HasColumnName("IsDeleted")
              .HasColumnType("bit");
        });

        // (Opcional) Filtro global se existir regra para excluir soft deleted:
        // builder.HasQueryFilter(p => !p.Tracker.IsDeleted);
    }
}
