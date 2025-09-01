using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class FlashCardMap : IEntityTypeConfiguration<FlashCard>
{
    public void Configure(EntityTypeBuilder<FlashCard> builder)
    {
        builder.ToTable("FlashCard");

        builder.HasKey(x => x.Id);

        builder.Ignore(x => x.Images);

        builder.Property(x => x.Statement)
            .HasColumnType("NVARCHAR(MAX)")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(x => x.UpdatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(x => x.ExtendIdentityUser)
            .WithMany()
            .HasForeignKey(x => x.userId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(x => x.Subjects)
            .WithMany()
            .HasForeignKey(x => x.SubjectsId)
            .HasPrincipalKey(x => x.AreaDoDireito)
            .IsRequired(false);

        builder.HasIndex(x => new { x.SubjectsId, x.CreatedAt });
        builder.HasIndex(x => new { x.SubjectsId, x.Title });

        builder.OwnsMany<Image>("_images", imageBuilder =>
        {
            imageBuilder.ToTable("FlashCardImage");
            imageBuilder.WithOwner().HasForeignKey("FlashCardId");
            imageBuilder.HasKey("Id");

            imageBuilder.Property(x => x.Name)
                .HasColumnName("Name")
                .HasColumnType("NVARCHAR(100)")
                .IsRequired();

            imageBuilder.Property(x => x.Url)
                .HasColumnName("Url")
                .HasColumnType("NVARCHAR(2000)")
                .IsRequired();

            builder.Property(x => x.HasEmbedding);
                

            builder.Property(x => x.EmbeddingCreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()");

            // 1536 floats * 4 bytes = 6144 bytes. Usar tamanho fixo otimiza armazenamento e evita blobs grandes.
            builder.Property(x => x.VectorEmbedding)
                .HasColumnType("varbinary(6144)")
                .IsRequired(false);
        });
    }
}