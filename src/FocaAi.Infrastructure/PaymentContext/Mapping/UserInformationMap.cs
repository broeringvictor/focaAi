using FocaAi.Domain.PaymentContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.PaymentContext.Mapping;

public sealed class UserInformationMap : IEntityTypeConfiguration<UserInformation>
{
    public void Configure(EntityTypeBuilder<UserInformation> builder)
    {
        builder.ToTable("UserInformations");

        // Primary key as requested
        builder.HasKey(x => x.UserId);
        builder.Property(x => x.UserId).ValueGeneratedNever();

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
                .HasConversion<string>() // store enum name/abbr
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
            p.Property(pd => pd.BirthDate)
                .HasColumnName("BirthDate")
                .HasColumnType("date");

            p.Property(pd => pd.Nationality)
                .HasColumnName("Nationality")
                .HasMaxLength(40)
                .IsRequired();
        });

        // Ensure owned navigations are required
        builder.Navigation(x => x.Address).IsRequired();
        builder.Navigation(x => x.Cpf).IsRequired();
        builder.Navigation(x => x.PersonalData).IsRequired();
    }
}