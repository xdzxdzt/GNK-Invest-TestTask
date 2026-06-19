using PaymentProcessing.Core.Models;

namespace PaymentProcessing.Core.Interfaces.Repositories;

/// <summary>
/// Описывает операции хранения фактических поступлений.
/// </summary>
public interface IPaymentReceiptRepository
{
    Task Create(PaymentReceipt payment);
    Task<List<PaymentReceipt>> GetByScheduleItemIds(IEnumerable<Guid> scheduleItemIds, DateOnly asOfDate);
}
