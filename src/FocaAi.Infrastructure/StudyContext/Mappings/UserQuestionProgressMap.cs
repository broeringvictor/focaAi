using FocaAi.Domain.StudyContext.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class UserQuestionProgressMap : IEntityTypeConfiguration<UserQuestionProgress>
{
    public void Configure(EntityTypeBuilder<UserQuestionProgress> builder)
    {
        builder.ToTable("UserQuestionProgress");

        builder.HasKey(x => new { x.UserId, x.QuestionId });

        // Owned Value Object (Stats) substitui campos SM-2 legacy
        builder.OwnsOne(x => x.Stats, stats =>
        {
            stats.Property(p => p.TotalAttempts).HasColumnName("TotalAttempts").IsRequired();
            stats.Property(p => p.CorrectAnswers).HasColumnName("CorrectAnswers").IsRequired();
            stats.Property(p => p.IncorrectAnswers).HasColumnName("IncorrectAnswers").IsRequired();
            stats.Property(p => p.CurrentStreak).HasColumnName("CurrentStreak").IsRequired();
            stats.Property(p => p.LongestStreak).HasColumnName("LongestStreak").IsRequired();
            stats.Property(p => p.LastAnswerAtUtc).HasColumnName("LastAnswerAtUtc");
            stats.Property(p => p.LastAnswerWasCorrect).HasColumnName("LastAnswerWasCorrect");
        });
        builder.Navigation(x => x.Stats).IsRequired();

        builder.HasOne(x => x.ExtendIdentityUser)
            .WithMany(u => u.UserQuestionProgresses)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Question)
            .WithMany(q => q.UserQuestionProgresses)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Index para ordenar revisões vencidas por data da última resposta
        builder.HasIndex("UserId", "LastAnswerAtUtc")
            .HasDatabaseName("IX_UserQuestionProgress_User_LastAnswerAtUtc");
    }
}