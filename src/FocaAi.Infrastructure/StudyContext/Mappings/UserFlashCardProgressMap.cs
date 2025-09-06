using FocaAi.Domain.StudyContext.Entities.Flashcards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class UserFlashCardProgressMap : IEntityTypeConfiguration<UserFlashCardProgress>
{
    public void Configure(EntityTypeBuilder<UserFlashCardProgress> builder)
    {
        builder.ToTable("UserFlashCardProgress");

        builder.HasKey(x => new { x.UserId, x.FlashCardId });

        builder.OwnsOne(x => x.Progress, prog =>
        {
            prog.Property(p => p.EaseFactor).HasColumnName("EaseFactor").IsRequired();
            prog.Property(p => p.IntervalDays).HasColumnName("IntervalDays").IsRequired();
            prog.Property(p => p.NextReviewDate).HasColumnName("NextReviewDate").IsRequired();
            prog.Property(p => p.CardStatus).HasColumnName("CardStatus").IsRequired();
            prog.Property(p => p.LapsedCount).HasColumnName("LapsedCount").IsRequired();
            // Index only on NextReviewDate inside owned scope (helps global scans, composite added below)
            prog.HasIndex(p => p.NextReviewDate).HasDatabaseName("IX_UserFlashCardProgress_NextReviewDate");
        });
        builder.Navigation(x => x.Progress).IsRequired();

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Flashcard)
            .WithMany()
            .HasForeignKey(x => x.FlashCardId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.FlashCardId);
        builder.HasIndex(x => x.UserId);
        // Composite indexes for due queries and status filtering
        builder.HasIndex("UserId", "NextReviewDate")
            .HasDatabaseName("IX_UserFlashCardProgress_User_NextReviewDate");
        builder.HasIndex("UserId", "CardStatus", "NextReviewDate")
            .HasDatabaseName("IX_UserFlashCardProgress_User_Status_NextReview");
    }
}
