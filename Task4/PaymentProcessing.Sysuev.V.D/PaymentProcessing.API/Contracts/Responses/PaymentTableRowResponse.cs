namespace PaymentProcessing.API.Contracts.Responses;

/// <summary>
/// Строка таблицы пользовательской формы.
/// </summary>
public record PaymentTableRowResponse(
    Guid ScheduleItemId,
    DateOnly PlannedDate,
    decimal PlannedAmount,
    decimal? ActualAmount,
    string? Status,
    decimal? Balance);
