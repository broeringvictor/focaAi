using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Domain.StudyContext.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class QuestionMap : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Question");

        builder.HasKey(x => x.Id);

        builder.OwnsOne(q => q.Statement, sb =>
        {
            sb.Property(p => p.Value)
              .HasColumnName("Statement")
              .HasColumnType("NVARCHAR(2500)")
              .IsRequired();
        });

        // Removido mapeamento direto de AlternativeA/B/C/D e CorrectAnswer.
        // Configuração correta via owned AlternativeQuestions.
        builder.OwnsOne(q => q.AlternativeQuestions, ao =>
        {
            ao.Property(p => p.A)
              .HasColumnName("AlternativeA")
              .HasColumnType("NVARCHAR(1000)")
              .IsRequired();
            ao.Property(p => p.B)
              .HasColumnName("AlternativeB")
              .HasColumnType("NVARCHAR(1000)")
              .IsRequired();
            ao.Property(p => p.C)
              .HasColumnName("AlternativeC")
              .HasColumnType("NVARCHAR(1000)")
              .IsRequired();
            ao.Property(p => p.D)
              .HasColumnName("AlternativeD")
              .HasColumnType("NVARCHAR(1000)")
              .IsRequired();
            ao.Property(p => p.CorrectAnswer)
              .HasColumnName("CorrectAnswer")
              .IsRequired()
              .HasConversion<int>();
        });
        builder.Navigation(q => q.AlternativeQuestions).IsRequired();

        // 1536 floats * 4 bytes = 6144 bytes. Usar tamanho fixo otimiza armazenamento e evita blobs grandes.
        builder.Property(x => x.VectorEmbedding)
            .HasColumnType("varbinary(6144)")
            .IsRequired(false);

        builder.Property(x => x.CitationsSnapshotJson)
            .HasColumnType("NVARCHAR(2000)")
            .IsRequired(false);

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
              .HasDatabaseName("IX_Question_SubjectName");
        });
        builder.Navigation(f => f.Subject).IsRequired(false);



        builder
            .HasMany(question => question.FlashCards) // Uma Questão tem muitos FlashCards
            .WithMany(flashCard => flashCard.Questions); // Um Flashcard tem muitas Questões

        // Relacionamento com QuestionCitation configurado no mapa da entidade de junção.
    }
}