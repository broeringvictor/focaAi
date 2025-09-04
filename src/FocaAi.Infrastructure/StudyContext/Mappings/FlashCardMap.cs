using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.ValueObjects;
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
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        // Owned Subject (optional)
        builder.OwnsOne(f => f.Subject, sb =>
        {
            sb.Property(s => s.SubjectsId)
              .HasColumnName("SubjectName")
              .HasMaxLength(120)
              .HasConversion(
                    v => v.HasValue ? v.Value.ToString() : null,
                    v => string.IsNullOrEmpty(v) ? (FocaAi.Domain.StudyContext.Enums.LawSubject?)null : Enum.Parse<FocaAi.Domain.StudyContext.Enums.LawSubject>(v!, true)
               );
            sb.Property(s => s.Presence)
              .HasColumnName("SubjectPresence")
              .IsRequired();

            sb.HasIndex(s => s.SubjectsId)
              .HasDatabaseName("IX_Flashcard_SubjectName");
        });
        builder.Navigation(f => f.Subject).IsRequired(false);

        // Removed composite indexes combining owned property with root properties (not supported by EF Core currently)

        builder.Property(x => x.HasEmbedding);
        builder.Property(x => x.EmbeddingCreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.VectorEmbedding)
            .HasColumnType("varbinary(6144)")
            .IsRequired(false);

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
        });
    }
}