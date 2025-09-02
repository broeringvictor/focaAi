using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.ValueObjects; // for Subject VO
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class FlashCardMap : IEntityTypeConfiguration<Flashcard>
{
    public void Configure(EntityTypeBuilder<Flashcard> builder)
    {
        builder.ToTable("Flashcard");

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

        // Configure Subject value object as owned (single enum column). Keep legacy column name SubjectsId for backward compatibility.
        builder.OwnsOne(x => x.Subject, sb =>
        {
            sb.Property(s => s.SubjectsId)
                .HasColumnName("SubjectsId")
                .HasConversion<int>()
                .IsRequired(false);
        });
        builder.Navigation(x => x.Subject).IsRequired(false);

        // Indexes using the owned property column name directly
        builder.HasIndex("SubjectsId", "CreatedAt");
        builder.HasIndex("SubjectsId", "Title");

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