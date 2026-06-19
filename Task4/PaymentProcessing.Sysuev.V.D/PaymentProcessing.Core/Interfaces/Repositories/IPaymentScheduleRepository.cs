using PaymentProcessing.Core.Models;

namespace PaymentProcessing.Core.Interfaces.Repositories;

/// <summary>
/// Описывает операции хранения плановых платежей.
/// </summary>
public interface IPaymentScheduleRepository
{
    Task Create(PaymentScheduleItem scheduleItem);
    Task<bool> ExistsByDate(DateOnly plannedDate);
    Task<List<PaymentScheduleItem>> GetAll();
    Task<PaymentScheduleItem?> GetById(Guid id);
}
