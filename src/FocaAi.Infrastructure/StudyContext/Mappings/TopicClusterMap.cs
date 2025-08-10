using FocaAi.Domain.StudyContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class TopicClusterMap : IEntityTypeConfiguration<TopicCluster>
{
    public void Configure(EntityTypeBuilder<TopicCluster> builder)
    {
        builder.ToTable("TopicCluster");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(200);
        
    }
}