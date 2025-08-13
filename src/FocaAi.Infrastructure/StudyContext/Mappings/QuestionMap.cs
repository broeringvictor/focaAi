using FocaAi.Domain.StudyContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class QuestionMap : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Question");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Statement)
            .HasColumnType("NVARCHAR(MAX)")
            .IsRequired();

        builder.Property(x => x.AlternativeA)
            .HasColumnType("NVARCHAR(1000)")
            .IsRequired();

        builder.Property(x => x.AlternativeB)
            .HasColumnType("NVARCHAR(1000)")
            .IsRequired();

        builder.Property(x => x.AlternativeC)
            .HasColumnType("NVARCHAR(1000)")
            .IsRequired();

        builder.Property(x => x.AlternativeD)
            .HasColumnType("NVARCHAR(1000)")
            .IsRequired();

        builder.Property(x => x.CorrectAnswer)
            .IsRequired();

        // 1536 floats * 4 bytes = 6144 bytes. Usar tamanho fixo otimiza armazenamento e evita blobs grandes.
        builder.Property(x => x.VectorEmbedding)
            .HasColumnType("varbinary(6144)")
            .IsRequired(false);
        
        builder.Property(x => x.CitationsSnapshotJson)
            .HasColumnType("NVARCHAR(2000)")
            .IsRequired(false);

        builder.HasOne(x => x.Subjects)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => x.SubjectsId)
            .IsRequired(false);
        
        builder
            .HasMany(question => question.FlashCards) // Uma Questão tem muitos FlashCards
            .WithMany(flashCard => flashCard.Questions); // Um FlashCard tem muitas Questões

        // Relacionamento com QuestionCitation configurado no mapa da entidade de junção.
    }
}
