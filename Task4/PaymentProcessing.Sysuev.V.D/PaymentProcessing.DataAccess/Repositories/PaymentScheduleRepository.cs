using Microsoft.EntityFrameworkCore;
using PaymentProcessing.Core.Interfaces.Repositories;
using PaymentProcessing.Core.Models;
using PaymentProcessing.DataAccess.Entities;

namespace PaymentProcessing.DataAccess.Repositories;

/// <summary>
/// Репозиторий плановых платежей.
/// </summary>
public sealed class PaymentScheduleRepository : IPaymentScheduleRepository
{
    private readonly PaymentDbContext _context;

    public PaymentScheduleRepository(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task Create(PaymentScheduleItem scheduleItem)
    {
        var entity = new PaymentScheduleEntity
        {
            Id = scheduleItem.Id,
            PlannedDate = scheduleItem.PlannedDate,
            PlannedAmount = scheduleItem.PlannedAmount
        };

        await _context.PaymentSchedule.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByDate(DateOnly plannedDate)
    {
        return await _context.PaymentSchedule
            .AsNoTracking()
            .AnyAsync(x => x.PlannedDate == plannedDate);
    }

    public async Task<List<PaymentScheduleItem>> GetAll()
    {
        var entities = await _context.PaymentSchedule
            .AsNoTracking()
            .OrderBy(x => x.PlannedDate)
            .ToListAsync();

        return entities.Select(MapToDomain).ToList();
    }

    public async Task<PaymentScheduleItem?> GetById(Guid id)
    {
        var entity = await _context.PaymentSchedule
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return entity is null ? null : MapToDomain(entity);
    }

    private static PaymentScheduleItem MapToDomain(PaymentScheduleEntity entity)
    {
        var result = PaymentScheduleItem.Create(entity.Id, entity.PlannedDate, entity.PlannedAmount);

        if (result.IsFailure)
        {
            throw new InvalidOperationException(result.Error);
        }

        return result.Value;
    }
}
