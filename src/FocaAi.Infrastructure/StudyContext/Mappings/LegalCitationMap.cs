using FocaAi.Domain.StudyContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class LegalCitationMap : IEntityTypeConfiguration<LegalCitation>
{
    public void Configure(EntityTypeBuilder<LegalCitation> builder)
    {
        builder.ToTable("LegalCitation");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Source).HasColumnType("NVARCHAR(50)").IsRequired();
        builder.Property(x => x.InstrumentNumber).HasColumnType("NVARCHAR(50)").IsRequired();
        builder.Property(x => x.Article).HasColumnType("NVARCHAR(20)");
        builder.Property(x => x.SubdivisionType).HasColumnType("NVARCHAR(20)");
        builder.Property(x => x.SubdivisionValue).HasColumnType("NVARCHAR(20)");
        builder.Property(x => x.FullCanonical).HasColumnType("NVARCHAR(150)").IsRequired();
        builder.HasIndex(x => x.FullCanonical).IsUnique();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.CurrentText).HasColumnType("NVARCHAR(MAX)");
        builder.Property(x => x.SynonymsJson).HasColumnType("NVARCHAR(1000)");
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();
        builder.Property(x => x.EffectiveFrom);
        builder.Property(x => x.EffectiveTo);
    }
}
