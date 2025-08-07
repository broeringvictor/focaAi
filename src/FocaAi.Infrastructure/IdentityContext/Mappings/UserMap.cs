using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.IdentityContext.Mappings;

public class UserMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FullName)
            .HasColumnName("Name")
            .HasColumnType("NVARCHAR")
            .HasMaxLength(100)
            .IsRequired(true);

        // --- Bloco ÚNICO para o Value Object 'Email' ---
        builder.OwnsOne(x => x.Email, emailBuilder =>
        {
            emailBuilder.Property(e => e.Address)
                .HasColumnName("Email")
                .IsRequired(true);

            // --- Bloco para o 'Verification', que é aninhado dentro de 'Email' ---
            emailBuilder.OwnsOne(e => e.Verification, verificationBuilder =>
            {
                verificationBuilder.Property(v => v.Code)
                    .HasColumnName("EmailVerificationCode")
                    .IsRequired(true);

                verificationBuilder.Property(v => v.ExpiresAt)
                    .HasColumnName("EmailVerificationExpiresAt")
                    .IsRequired(false);

                verificationBuilder.Property(v => v.VerifiedAt)
                    .HasColumnName("EmailVerificationVerifiedAt")
                    .IsRequired(false);

                verificationBuilder.Ignore(v => v.IsActive);
            });
        });

        // --- Bloco ÚNICO para o Value Object 'Password' ---
        builder.OwnsOne(x => x.Password, passwordBuilder =>
        {
            passwordBuilder.Property(p => p.Hash)
                .HasColumnName("PasswordHash")
                .IsRequired();

            passwordBuilder.Property(p => p.ResetCode)
                .HasColumnName("PasswordResetCode")
                .IsRequired();
        });

        // --- Mapeamento Muitos-para-Muitos com Role (já estava bom) ---
        builder
            .HasMany(x => x.Roles)
            .WithMany(x => x.Users)
            .UsingEntity<Dictionary<string, object>>(
                "UserRole",
                role => role
                    .HasOne<Role>()
                    .WithMany()
                    .HasForeignKey("RoleId")
                    .OnDelete(DeleteBehavior.Cascade),
                user => user
                    .HasOne<User>()
                    .WithMany()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.Cascade));
    }
}