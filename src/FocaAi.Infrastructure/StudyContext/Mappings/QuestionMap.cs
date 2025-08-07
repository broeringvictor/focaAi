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
            .HasColumnType("NVARCHAR(500)")
            .IsRequired();

        builder.Property(x => x.AlternativeB)
            .HasColumnType("NVARCHAR(500)")
            .IsRequired();

        builder.Property(x => x.AlternativeC)
            .HasColumnType("NVARCHAR(500)")
            .IsRequired();

        builder.Property(x => x.AlternativeD)
            .HasColumnType("NVARCHAR(500)")
            .IsRequired();

        builder.Property(x => x.CorrectAnswer)
            .IsRequired();

        builder.Property(x => x.VectorEmbedding)
            .HasColumnType("varbinary(max)");


    }
}
