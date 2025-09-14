using FocaAi.Domain.PaymentContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Infrastructure.PaymentContext.Mapping;

public sealed class UserInformationMap : IEntityTypeConfiguration<UserInformation>
{
    public void Configure(EntityTypeBuilder<UserInformation> builder)
    {
        builder.ToTable("UserInformations");

        // Primary key as requested
        builder.HasKey(x => x.UserId);
        builder.Property(x => x.UserId).ValueGeneratedNever();
        
        builder.HasOne<ExtendIdentityUser>()
            .WithOne()
            .HasForeignKey<UserInformation>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        // Address (owned)
        builder.OwnsOne(x => x.Address, a =>
        {
            a.Property(p => p.Street)
                .HasColumnName("Street")
                .HasMaxLength(72)
                .IsRequired();

            a.Property(p => p.City)
                .HasColumnName("City")
                .HasMaxLength(60)
                .IsRequired();

            a.Property(p => p.State)
                .HasColumnName("State")
                .HasConversion<string>() // store enum abbreviation/name
                .HasMaxLength(2)
                .IsRequired();

            a.Property(p => p.Number)
                .HasColumnName("Number")
                .HasMaxLength(10)
                .IsRequired();

            a.Property(p => p.Complement)
                .HasColumnName("Complement")
                .HasMaxLength(30);

            a.Property(p => p.ZipCode)
                .HasColumnName("ZipCode")
                .HasColumnType("char(8)")
                .IsRequired();

            a.Property(p => p.Neighborhood)
                .HasColumnName("Neighborhood")
                .HasMaxLength(60)
                .IsRequired();
        });

        // CPF (owned)
        builder.OwnsOne(x => x.Cpf, c =>
        {
            c.Property(p => p.Value)
                .HasColumnName("Cpf")
                .HasColumnType("char(11)")
                .IsRequired();
        });

        // PersonalData (owned)
        builder.OwnsOne(x => x.PersonalData, p =>
        {
            p.Property(pd => pd.FirstName)
                .HasColumnName("FirstName")
                .HasMaxLength(80)
                .IsRequired();

            p.Property(pd => pd.LastName)
                .HasColumnName("LastName")
                .HasMaxLength(120);

            p.Property(pd => pd.FullName)
                .HasColumnName("FullName")
                .HasMaxLength(200)
                .IsRequired();

            p.Property(pd => pd.Nationality)
                .HasColumnName("Nationality")
                .HasMaxLength(8)
                .IsRequired();
        });

        // Ensure owned navigations are required
        builder.Navigation(x => x.Address).IsRequired();
        builder.Navigation(x => x.Cpf).IsRequired();
        builder.Navigation(x => x.PersonalData).IsRequired();
    }
}