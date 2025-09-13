using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.ProductContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocaAi.Infrastructure.PaymentContext.Mapping;

public sealed class OrderMap : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        // Table + PK
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();

        // Relations
        builder.HasOne(o => o.User)
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);



        // ADD: PaymentGateway as owned value object (persist enum code)
        builder.OwnsOne(o => o.PaymentGateway, pg =>
        {
            pg.Property(p => p.Selected)
              .HasColumnName("PaymentGateway")
              .HasConversion<string>()
              .HasMaxLength(80)
              .HasColumnType("nvarchar(80)")
              .IsRequired();
        });

        // Many-to-many Order <-> Product
        builder.HasMany(o => o.Products)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "OrderProducts",
                r => r.HasOne<Product>()
                      .WithMany()
                      .HasForeignKey("ProductId")
                      .OnDelete(DeleteBehavior.Restrict),
                l => l.HasOne<Order>()
                      .WithMany()
                      .HasForeignKey("OrderId")
                      .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.ToTable("OrderProducts");
                    j.HasKey("OrderId", "ProductId");
                });

        // Owned: Tracker
        builder.OwnsOne(o => o.Tracker, tb =>
        {
            tb.Property(p => p.CreatedAtUtc)
              .HasColumnName("CreatedAt")
              .HasColumnType("datetime2");
            tb.Property(p => p.UpdatedAtUtc)
              .HasColumnName("UpdatedAt")
              .HasColumnType("datetime2");
            tb.Property(p => p.DeletedAtUtc)
              .HasColumnName("DeletedAt")
              .HasColumnType("datetime2")
              .IsRequired(false);
            tb.Property(p => p.IsDeleted)
              .HasColumnName("IsDeleted")
              .HasColumnType("bit");
        });

        // Owned: Amounts (Subtotal/Discount/Total)
        builder.OwnsOne(o => o.Subtotal, ab =>
        {
            ab.Property(a => a.Value)
              .HasColumnName("Subtotal")
              .HasColumnType("decimal(18,2)")
              .IsRequired();
        });
        builder.OwnsOne(o => o.Discount, ab =>
        {
            ab.Property(a => a.Value)
              .HasColumnName("Discount")
              .HasColumnType("decimal(18,2)")
              .IsRequired();
        });
        builder.OwnsOne(o => o.Total, ab =>
        {
            ab.Property(a => a.Value)
              .HasColumnName("Total")
              .HasColumnType("decimal(18,2)")
              .IsRequired();
        });

        // Owned: Reference/External references
        builder.OwnsOne(o => o.ReferenceCode, rb =>
        {
            rb.Property(r => r.Value)
              .HasColumnName("ReferenceCode")
              .HasMaxLength(64)
              .IsRequired();

            // move index into the owned mapping (safer with owned types)
            rb.HasIndex(r => r.Value).IsUnique();
        });
        // REMOVE: index on root for owned property
        // builder.HasIndex(o => o.ReferenceCode.Value).IsUnique();

        builder.OwnsOne(o => o.ExternalReference, eb =>
        {
            eb.Property(e => e.Value)
              .HasColumnName("ExternalReference")
              .HasMaxLength(128)
              .IsRequired(false);
        });

        // Owned: Status (enum value)
        builder.OwnsOne(o => o.Status, sb =>
        {
            sb.Property(s => s.Value)
              .HasColumnName("Status")
              .HasConversion<int>()
              .IsRequired();
        });

        // Owned: Voucher (nested owns)
        builder.OwnsOne(o => o.Voucher, vb =>
        {
            // VoucherCode (code + amount)
            vb.OwnsOne(v => v.VoucherCode, vcb =>
            {
                vcb.Property(vc => vc.Value)
                   .HasColumnName("VoucherCode")
                   .HasMaxLength(200)
                   .IsRequired(false);
                vcb.Property(vc => vc.Amount)
                   .HasColumnName("VoucherAmount")
                   .HasColumnType("decimal(18,2)")
                   .IsRequired(false);
            });

            // DiscountValidity (period + usage)
            vb.OwnsOne(v => v.DiscountValidity, dvb =>
            {
                dvb.Property(d => d.StartDateUtc)
                   .HasColumnName("VoucherStartAt")
                   .HasColumnType("datetime2");
                dvb.Property(d => d.EndDateUtc)
                   .HasColumnName("VoucherEndAt")
                   .HasColumnType("datetime2");
                dvb.Property(d => d.IsUsed)
                   .HasColumnName("VoucherIsUsed");
                dvb.Property(d => d.UsedAtUtc)
                   .HasColumnName("VoucherUsedAt")
                   .HasColumnType("datetime2")
                   .IsRequired(false);
            });
        });

        // Optional: hide soft-deleted Orders
         builder.HasQueryFilter(o => !o.Tracker.IsDeleted);
    }
}