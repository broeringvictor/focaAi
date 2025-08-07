using FocaAi.Domain.StudyContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class SubjectsMap : IEntityTypeConfiguration<Subjects>
{
    public void Configure(EntityTypeBuilder<Subjects> builder)
    {
        builder.ToTable("Subjects");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AreaDoDireito)
            .IsRequired();


        builder
            .HasMany(x => x.Tags)
            .WithMany(x => x.Subjects)
            .UsingEntity(j => j.ToTable("SubjectTag")); 


        builder.HasMany(x => x.Questions)
            .WithOne(x => x.Subjects)
            .HasForeignKey(x => x.SubjectsId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}