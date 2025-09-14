using FocaAi.Domain.PaymentContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.PaymentContext.Mapping;

public sealed class VoucherMap : IEntityTypeConfiguration<Voucher>
{
    public void Configure(EntityTypeBuilder<Voucher> builder)
    {
        // Table / Key
        builder.ToTable("Vouchers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        // CreatedByEmail (required)
        builder.Property(x => x.CreatedByEmail)
            .HasColumnName("CreatedByEmail")
            .HasMaxLength(160)
            .IsRequired();

        // VoucherCode (owned)
        builder.OwnsOne(x => x.VoucherCode, vc =>
        {
            vc.Property(p => p.Value)
              .HasColumnName("Code")
              .HasMaxLength(32) // code normalized (alnum/hyphen), adjust if needed
              .IsRequired();

            vc.Property(p => p.Amount)
              .HasColumnName("Amount")
              .HasColumnType("decimal(18,2)")
              .IsRequired();
        });

        // Unique index on Code
        builder.HasIndex(x => x.VoucherCode.Value).IsUnique();

        // Description (owned)
        builder.OwnsOne(x => x.Description, d =>
        {
            d.Property(p => p.Title)
             .HasColumnName("Title")
             .HasMaxLength(160)
             .IsRequired();

            d.Property(p => p.Description)
             .HasColumnName("Description")
             .HasMaxLength(1024);

            d.Property(p => p.Note)
             .HasColumnName("Note")
             .HasMaxLength(512);
        });

        // DiscountValidity (owned)
        builder.OwnsOne(x => x.DiscountValidity, v =>
        {
            v.Property(p => p.StartDateUtc)
             .HasColumnName("StartDateUtc")
             .HasColumnType("datetime2")
             .IsRequired();

            v.Property(p => p.EndDateUtc)
             .HasColumnName("EndDateUtc")
             .HasColumnType("datetime2")
             .IsRequired();

            v.Property(p => p.IsUsed)
             .HasColumnName("IsUsed")
             .IsRequired();

            v.Property(p => p.UsedAtUtc)
             .HasColumnName("UsedAtUtc")
             .HasColumnType("datetime2");
        });

        // Tracker (owned) — if your Entity has it
        builder.OwnsOne(x => x.Tracker, t =>
        {
            t.Property(p => p.CreatedAtUtc)
             .HasColumnName("CreatedAtUtc")
             .HasColumnType("datetime2")
             .IsRequired();

            t.Property(p => p.UpdatedAtUtc)
             .HasColumnName("UpdatedAtUtc")
             .HasColumnType("datetime2");

            t.Property(p => p.IsDeleted)
             .HasColumnName("IsDeleted")
             .HasDefaultValue(false)
             .IsRequired();

            t.Property(p => p.DeletedAtUtc)
             .HasColumnName("DeletedAtUtc")
             .HasColumnType("datetime2");
        });

        // Required navigations
        builder.Navigation(x => x.VoucherCode).IsRequired();
        builder.Navigation(x => x.Description).IsRequired();
        builder.Navigation(x => x.DiscountValidity).IsRequired();
        builder.Navigation(x => x.Tracker).IsRequired();
    }
}