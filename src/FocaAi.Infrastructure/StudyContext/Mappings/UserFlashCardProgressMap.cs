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
            prog.HasIndex(p => p.NextReviewDate).HasDatabaseName("IX_UserFlashCardProgress_NextReviewDate");
            prog.HasIndex(p => p.CardStatus).HasDatabaseName("IX_UserFlashCardProgress_Status");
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
        // Composite via shadow not added para evitar conflitos com owned; se necessário criar migration manual.
    }
}
