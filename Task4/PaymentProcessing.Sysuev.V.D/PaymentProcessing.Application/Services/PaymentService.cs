using CSharpFunctionalExtensions;
using PaymentProcessing.Application.Interfaces.Services;
using PaymentProcessing.Application.Models;
using PaymentProcessing.Core.Enums;
using PaymentProcessing.Core.Interfaces.Repositories;
using PaymentProcessing.Core.Models;

namespace PaymentProcessing.Application.Services;

/// <summary>
/// Реализует алгоритм обработки поступлений и построения платежной таблицы.
/// </summary>
public sealed class PaymentService : IPaymentService
{
    private readonly IPaymentScheduleRepository _scheduleRepository;
    private readonly IPaymentReceiptRepository _receiptRepository;

    public PaymentService(
        IPaymentScheduleRepository scheduleRepository,
        IPaymentReceiptRepository receiptRepository)
    {
        _scheduleRepository = scheduleRepository;
        _receiptRepository = receiptRepository;
    }

    /// <inheritdoc />
    public async Task<Result<Guid>> CreateScheduleItem(DateOnly plannedDate, decimal plannedAmount)
    {
        if (await _scheduleRepository.ExistsByDate(plannedDate))
        {
            return Result.Failure<Guid>("Плановый платеж на указанную дату уже существует");
        }

        var scheduleItemResult = PaymentScheduleItem.Create(
            Guid.NewGuid(),
            plannedDate,
            plannedAmount);

        if (scheduleItemResult.IsFailure)
        {
            return Result.Failure<Guid>(scheduleItemResult.Error);
        }

        await _scheduleRepository.Create(scheduleItemResult.Value);
        return Result.Success(scheduleItemResult.Value.Id);
    }

    /// <inheritdoc />
    public async Task<Result<Guid>> RegisterPayment(
        Guid scheduleItemId,
        decimal amount,
        DateTime receivedAt)
    {
        var scheduleItem = await _scheduleRepository.GetById(scheduleItemId);

        if (scheduleItem is null)
        {
            return Result.Failure<Guid>("Плановый платеж не найден");
        }

        var paymentResult = PaymentReceipt.Create(
            Guid.NewGuid(),
            scheduleItemId,
            amount,
            receivedAt);

        if (paymentResult.IsFailure)
        {
            return Result.Failure<Guid>(paymentResult.Error);
        }

        await _receiptRepository.Create(paymentResult.Value);
        return Result.Success(paymentResult.Value.Id);
    }

    /// <inheritdoc />
    public async Task<Result<List<PaymentTableRow>>> GetPaymentTable(DateOnly asOfDate)
    {
        if (asOfDate == default)
        {
            return Result.Failure<List<PaymentTableRow>>("Дата формирования таблицы не может быть пустой");
        }

        var scheduleItems = await _scheduleRepository.GetAll();
        var scheduleItemIds = scheduleItems.Select(x => x.Id).ToList();
        var receipts = await _receiptRepository.GetByScheduleItemIds(scheduleItemIds, asOfDate);

        var actualAmounts = receipts
            .GroupBy(x => x.ScheduleItemId)
            .ToDictionary(x => x.Key, x => x.Sum(payment => payment.Amount));

        var rows = new List<PaymentTableRow>(scheduleItems.Count);
        decimal cumulativeBalance = 0;

        foreach (var scheduleItem in scheduleItems.OrderBy(x => x.PlannedDate))
        {
            if (scheduleItem.PlannedDate > asOfDate)
            {
                rows.Add(new PaymentTableRow(
                    scheduleItem.Id,
                    scheduleItem.PlannedDate,
                    scheduleItem.PlannedAmount,
                    null,
                    null,
                    null));

                continue;
            }

            var actualAmount = actualAmounts.GetValueOrDefault(scheduleItem.Id, 0);
            cumulativeBalance += actualAmount - scheduleItem.PlannedAmount;

            rows.Add(new PaymentTableRow(
                scheduleItem.Id,
                scheduleItem.PlannedDate,
                scheduleItem.PlannedAmount,
                actualAmount,
                DetermineStatus(scheduleItem.PlannedAmount, actualAmount),
                cumulativeBalance));
        }

        return Result.Success(rows);
    }

    private static PaymentStatus DetermineStatus(decimal plannedAmount, decimal actualAmount)
    {
        if (actualAmount == plannedAmount)
        {
            return PaymentStatus.Paid;
        }

        return actualAmount > plannedAmount
            ? PaymentStatus.Overpayment
            : PaymentStatus.Underpayment;
    }
}
