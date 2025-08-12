using FocaAi.Domain.StudyContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class QuestionCitationMap : IEntityTypeConfiguration<QuestionCitation>
{
    public void Configure(EntityTypeBuilder<QuestionCitation> builder)
    {
        builder.ToTable("QuestionCitation");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.MentionType).IsRequired();
        builder.Property(x => x.Confidence).HasColumnType("float").IsRequired();
        builder.Property(x => x.SnapshotText).HasColumnType("NVARCHAR(MAX)");

        builder.HasOne(x => x.Question)
            .WithMany(q => q.QuestionCitations)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.LegalCitation)
            .WithMany(c => c.QuestionCitations)
            .HasForeignKey(x => x.LegalCitationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.QuestionId, x.LegalCitationId }).IsUnique();
        builder.HasIndex(x => x.LegalCitationId);
    }
}
