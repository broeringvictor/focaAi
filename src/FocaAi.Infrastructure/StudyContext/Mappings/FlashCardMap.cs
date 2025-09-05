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

        // Statement as owned value object
        builder.OwnsOne(f => f.Statement, sb =>
        {
            sb.Property(p => p.Value)
              .HasColumnName("Statement")
              .HasMaxLength(200000) // limit for flashcard
              .IsRequired(false);
        });

        // Map Tracker value object
        builder.OwnsOne(x => x.Tracker, tb =>
        {
            tb.Property(p => p.CreatedAtUtc)
              .HasColumnName("CreatedAt")
              .HasColumnType("datetime2")
              .HasDefaultValueSql("GETUTCDATE()");
            tb.Property(p => p.UpdatedAtUtc)
              .HasColumnName("UpdatedAt")
              .HasColumnType("datetime2")
              .HasDefaultValueSql("GETUTCDATE()");
        });

        builder.HasOne(x => x.ExtendIdentityUser)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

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