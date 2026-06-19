using Microsoft.EntityFrameworkCore;
using PaymentProcessing.Core.Interfaces.Repositories;
using PaymentProcessing.Core.Models;
using PaymentProcessing.DataAccess.Entities;

namespace PaymentProcessing.DataAccess.Repositories;

/// <summary>
/// Репозиторий фактических поступлений.
/// </summary>
public sealed class PaymentReceiptRepository : IPaymentReceiptRepository
{
    private readonly PaymentDbContext _context;

    public PaymentReceiptRepository(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task Create(PaymentReceipt payment)
    {
        var entity = new PaymentReceiptEntity
        {
            Id = payment.Id,
            ScheduleItemId = payment.ScheduleItemId,
            Amount = payment.Amount,
            ReceivedAt = payment.ReceivedAt
        };

        await _context.PaymentReceipts.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<PaymentReceipt>> GetByScheduleItemIds(
        IEnumerable<Guid> scheduleItemIds,
        DateOnly asOfDate)
    {
        var ids = scheduleItemIds.Distinct().ToList();

        if (ids.Count == 0)
        {
            return new List<PaymentReceipt>();
        }

        var nextDayUtc = DateTime.SpecifyKind(
            asOfDate.AddDays(1).ToDateTime(TimeOnly.MinValue),
            DateTimeKind.Utc);

        var entities = await _context.PaymentReceipts
            .AsNoTracking()
            .Where(x => ids.Contains(x.ScheduleItemId) && x.ReceivedAt < nextDayUtc)
            .ToListAsync();

        return entities.Select(MapToDomain).ToList();
    }

    private static PaymentReceipt MapToDomain(PaymentReceiptEntity entity)
    {
        var result = PaymentReceipt.Create(
            entity.Id,
            entity.ScheduleItemId,
            entity.Amount,
            entity.ReceivedAt);

        if (result.IsFailure)
        {
            throw new InvalidOperationException(result.Error);
        }

        return result.Value;
    }
}
