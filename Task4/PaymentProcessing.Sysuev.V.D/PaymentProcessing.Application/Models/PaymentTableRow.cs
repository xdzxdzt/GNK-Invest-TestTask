using PaymentProcessing.Core.Enums;

namespace PaymentProcessing.Application.Models;

/// <summary>
/// Строка пользовательской таблицы платежей.
/// </summary>
public record PaymentTableRow(
    Guid ScheduleItemId,
    DateOnly PlannedDate,
    decimal PlannedAmount,
    decimal? ActualAmount,
    PaymentStatus? Status,
    decimal? Balance);
