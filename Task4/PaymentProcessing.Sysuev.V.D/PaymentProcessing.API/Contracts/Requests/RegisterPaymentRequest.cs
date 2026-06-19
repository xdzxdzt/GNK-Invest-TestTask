using System.ComponentModel.DataAnnotations;

namespace PaymentProcessing.API.Contracts.Requests;

/// <summary>
/// Запрос на регистрацию фактического поступления.
/// </summary>
public record RegisterPaymentRequest(
    [Required] Guid ScheduleItemId,
    [Range(0.01, 9999999999999999d)] decimal Amount,
    [Required] DateTime ReceivedAt);
