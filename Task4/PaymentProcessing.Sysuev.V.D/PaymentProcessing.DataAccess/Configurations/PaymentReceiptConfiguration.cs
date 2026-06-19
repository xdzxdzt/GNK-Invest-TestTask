using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentProcessing.DataAccess.Entities;

namespace PaymentProcessing.DataAccess.Configurations;

/// <summary>
/// Конфигурация таблицы фактических поступлений.
/// </summary>
public sealed class PaymentReceiptConfiguration : IEntityTypeConfiguration<PaymentReceiptEntity>
{
    public void Configure(EntityTypeBuilder<PaymentReceiptEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.ReceivedAt)
            .IsRequired();

        builder.HasIndex(x => new { x.ScheduleItemId, x.ReceivedAt });

        builder.HasOne(x => x.ScheduleItem)
            .WithMany(x => x.Receipts)
            .HasForeignKey(x => x.ScheduleItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable(x => x.HasCheckConstraint(
            "CK_PaymentReceipt_Amount",
            "\"Amount\" > 0"));
    }
}
