using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentProcessing.DataAccess.Entities;

namespace PaymentProcessing.DataAccess.Configurations;

/// <summary>
/// Конфигурация таблицы плановых платежей.
/// </summary>
public sealed class PaymentScheduleConfiguration : IEntityTypeConfiguration<PaymentScheduleEntity>
{
    public void Configure(EntityTypeBuilder<PaymentScheduleEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PlannedDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.PlannedAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasIndex(x => x.PlannedDate)
            .IsUnique();

        builder.ToTable(x => x.HasCheckConstraint(
            "CK_PaymentSchedule_PlannedAmount",
            "\"PlannedAmount\" > 0"));
    }
}
