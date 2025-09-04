using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class UserQuestionProgressMap : IEntityTypeConfiguration<UserQuestionProgress>
{
    public void Configure(EntityTypeBuilder<UserQuestionProgress> builder)
    {
        builder.ToTable("UserQuestionProgress");

        // --- Chave Primária Composta ---
        // Define que a combinação de userId e QuestionId é única.
        builder.HasKey(x => new { x.userId, x.QuestionId });

        // --- Mapeamento das Propriedades da Entidade ---
        builder.Property(x => x.EaseFactor)
            .IsRequired();

        builder.Property(x => x.IntervalDays)
            .IsRequired();

        builder.Property(x => x.NextReviewDate)
            .IsRequired();

        builder.Property(x => x.CardStatus)
            .IsRequired();

        builder.Property(x => x.LapsedCount)
            .IsRequired();

        // --- Relacionamento com User ---
        builder.HasOne(x => x.ExtendIdentityUser)
            .WithMany(u => u.UserQuestionProgresses)
            .HasForeignKey(x => x.userId)
            .OnDelete(DeleteBehavior.Restrict);

        // --- Relacionamento com Question ---
        builder.HasOne(x => x.Question)
            .WithMany(q => q.UserQuestionProgresses)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}