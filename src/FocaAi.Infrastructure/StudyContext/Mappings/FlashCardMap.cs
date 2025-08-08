using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.StudyContext.Mappings;

public class FlashCardMap : IEntityTypeConfiguration<FlashCard>
{
    public void Configure(EntityTypeBuilder<FlashCard> builder)
    {
        builder.ToTable("FlashCard");

        builder.HasKey(x => x.Id);

        // --- CORREÇÃO ADICIONADA AQUI ---
        // Diz ao EF Core para não tentar mapear a propriedade pública 'Images'.
        // Isso resolve o erro, pois já estamos mapeando o campo privado '_images' abaixo.
        builder.Ignore(x => x.Images);

        builder.Property(x => x.Statement)
            .HasColumnType("NVARCHAR(MAX)")
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder
            .HasOne(flashCard => flashCard.Question) // Um FlashCard tem uma (ou nenhuma) Questão
            .WithMany() // Uma Questão pode estar associada a muitos FlashCards
            .HasForeignKey(flashCard => flashCard.QuestionId) 
            .IsRequired(false) // Informa que a relação é opcional
            .OnDelete(DeleteBehavior.SetNull);

        // Este mapeamento para o campo privado já está correto.
        builder.OwnsMany<Image>("_images", imageBuilder =>
        {
            imageBuilder.ToTable("FlashCardImage");
            imageBuilder.WithOwner().HasForeignKey("FlashCardId");
            imageBuilder.HasKey("Id");

            imageBuilder.Property(x => x.Name)
                .HasColumnName("Name")
                .HasColumnType("NVARCHAR(100)")
                .IsRequired();

            imageBuilder.Property(x => x.Url)
                .HasColumnName("Url")
                .HasColumnType("NVARCHAR(2000)")
                .IsRequired();
        });
    }
}