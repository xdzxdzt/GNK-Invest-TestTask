using CSharpFunctionalExtensions;
using PaymentProcessing.Application.Models;

namespace PaymentProcessing.Application.Interfaces.Services;

/// <summary>
/// Описывает сценарии обработки плановых и фактических платежей.
/// </summary>
public interface IPaymentService
{
    Task<Result<Guid>> CreateScheduleItem(DateOnly plannedDate, decimal plannedAmount);
    Task<Result<Guid>> RegisterPayment(Guid scheduleItemId, decimal amount, DateTime receivedAt);
    Task<Result<List<PaymentTableRow>>> GetPaymentTable(DateOnly asOfDate);
}
