using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.IdentityContext.Mappings;

public class IdentityUserMap : IEntityTypeConfiguration<ExtendIdentityUser>
{
    public void Configure(EntityTypeBuilder<ExtendIdentityUser> builder)
    {
        builder.ToTable("Identity");

        builder.HasKey(x => x.Id);

        builder.HasIndex(u => u.NormalizedUserName).IsUnique();
        builder.HasIndex(u => u.NormalizedEmail).IsUnique();

        // --- Propriedades Ignoradas para Remover 2FA ---
        // Ignora a propriedade que habilita/desabilita 2FA. Nenhuma coluna será criada.
        builder.Ignore(u => u.TwoFactorEnabled);

        // Ignora o número de telefone e sua confirmação, comumente usados para 2FA.
        builder.Ignore(u => u.PhoneNumber);
        builder.Ignore(u => u.PhoneNumberConfirmed);
        // -------------------------------------------------

        builder.Property(u => u.Email).HasMaxLength(180);
        builder.Property(u => u.NormalizedEmail).HasMaxLength(180);
        builder.Property(u => u.UserName).HasMaxLength(180);
        builder.Property(u => u.NormalizedUserName).HasMaxLength(180);


        builder.Property(u => u.ConcurrencyStamp).IsConcurrencyToken();
        builder.HasMany<IdentityUserClaim<long>>().WithOne().HasForeignKey(uc => uc.UserId).IsRequired();
        builder.HasMany<IdentityUserLogin<long>>().WithOne().HasForeignKey(ul => ul.UserId).IsRequired();
        builder.HasMany<IdentityUserToken<long>>().WithOne().HasForeignKey(ut => ut.UserId).IsRequired();
        builder.HasMany<IdentityUserRole<long>>().WithOne().HasForeignKey(ur => ur.UserId).IsRequired();

        builder.Property(u => u.RefreshToken).HasColumnName("RefreshToken").HasMaxLength(500);
        builder.Property(u => u.RefreshTokenExpiry).HasColumnName("RefreshTokenExpiry");
        builder.Property(u => u.LastUpdated).HasColumnName("LastUpdated");
        builder.Property(u => u.CreatedDate)
               .HasColumnName("CreatedDate")
               .HasDefaultValueSql("GETDATE()")
               .ValueGeneratedOnAdd();

        ;
    }
}