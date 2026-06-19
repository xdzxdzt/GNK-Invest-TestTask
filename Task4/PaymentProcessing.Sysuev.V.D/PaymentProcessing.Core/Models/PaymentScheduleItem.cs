using CSharpFunctionalExtensions;

namespace PaymentProcessing.Core.Models;

/// <summary>
/// Представляет плановый платеж.
/// </summary>
public sealed class PaymentScheduleItem
{
    private PaymentScheduleItem(Guid id, DateOnly plannedDate, decimal plannedAmount)
    {
        Id = id;
        PlannedDate = plannedDate;
        PlannedAmount = plannedAmount;
    }

    /// <summary>Идентификатор планового платежа.</summary>
    public Guid Id { get; private set; }

    /// <summary>Плановая дата платежа.</summary>
    public DateOnly PlannedDate { get; private set; }

    /// <summary>Плановая сумма платежа.</summary>
    public decimal PlannedAmount { get; private set; }

    /// <summary>
    /// Создаёт плановый платеж после проверки входных данных.
    /// </summary>
    public static Result<PaymentScheduleItem> Create(Guid id, DateOnly plannedDate, decimal plannedAmount)
    {
        if (id == Guid.Empty)
        {
            return Result.Failure<PaymentScheduleItem>("Идентификатор планового платежа не может быть пустым");
        }

        if (plannedDate == default)
        {
            return Result.Failure<PaymentScheduleItem>("Плановая дата не может быть пустой");
        }

        if (plannedAmount <= 0)
        {
            return Result.Failure<PaymentScheduleItem>("Плановая сумма должна быть больше нуля");
        }

        return Result.Success(new PaymentScheduleItem(id, plannedDate, decimal.Round(plannedAmount, 2)));
    }
}
