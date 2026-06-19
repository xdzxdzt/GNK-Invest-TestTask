using System.ComponentModel.DataAnnotations;

namespace PaymentProcessing.API.Contracts.Requests;

/// <summary>
/// Запрос на добавление планового платежа.
/// </summary>
public record CreateScheduleItemRequest(
    [Required] DateOnly PlannedDate,
    [Range(0.01, 9999999999999999d)] decimal PlannedAmount);
