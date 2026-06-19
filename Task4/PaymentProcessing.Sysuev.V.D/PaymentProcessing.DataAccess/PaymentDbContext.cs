using Microsoft.EntityFrameworkCore;
using PaymentProcessing.DataAccess.Entities;

namespace PaymentProcessing.DataAccess;

/// <summary>
/// Контекст базы данных платёжного приложения.
/// </summary>
public sealed class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
        : base(options)
    {
    }

    public DbSet<PaymentScheduleEntity> PaymentSchedule => Set<PaymentScheduleEntity>();
    public DbSet<PaymentReceiptEntity> PaymentReceipts => Set<PaymentReceiptEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PaymentDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
