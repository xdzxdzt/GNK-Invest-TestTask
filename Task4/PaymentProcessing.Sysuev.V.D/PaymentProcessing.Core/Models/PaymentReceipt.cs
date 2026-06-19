using CSharpFunctionalExtensions;

namespace PaymentProcessing.Core.Models;

/// <summary>
/// Представляет фактическое поступление денежных средств.
/// </summary>
public sealed class PaymentReceipt
{
    private PaymentReceipt(Guid id, Guid scheduleItemId, decimal amount, DateTime receivedAt)
    {
        Id = id;
        ScheduleItemId = scheduleItemId;
        Amount = amount;
        ReceivedAt = receivedAt;
    }

    /// <summary>Идентификатор поступления.</summary>
    public Guid Id { get; private set; }

    /// <summary>Идентификатор планового платежа.</summary>
    public Guid ScheduleItemId { get; private set; }

    /// <summary>Сумма поступления.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Дата и время поступления.</summary>
    public DateTime ReceivedAt { get; private set; }

    /// <summary>
    /// Создаёт фактическое поступление после проверки входных данных.
    /// </summary>
    public static Result<PaymentReceipt> Create(
        Guid id,
        Guid scheduleItemId,
        decimal amount,
        DateTime receivedAt)
    {
        if (id == Guid.Empty)
        {
            return Result.Failure<PaymentReceipt>("Идентификатор поступления не может быть пустым");
        }

        if (scheduleItemId == Guid.Empty)
        {
            return Result.Failure<PaymentReceipt>("Идентификатор планового платежа не может быть пустым");
        }

        if (amount <= 0)
        {
            return Result.Failure<PaymentReceipt>("Сумма поступления должна быть больше нуля");
        }

        if (receivedAt == default)
        {
            return Result.Failure<PaymentReceipt>("Дата поступления не может быть пустой");
        }

        var utcReceivedAt = receivedAt.Kind == DateTimeKind.Utc
            ? receivedAt
            : receivedAt.ToUniversalTime();

        return Result.Success(new PaymentReceipt(
            id,
            scheduleItemId,
            decimal.Round(amount, 2),
            utcReceivedAt));
    }
}
