using Microsoft.AspNetCore.Mvc;
using PaymentProcessing.API.Contracts.Requests;
using PaymentProcessing.API.Contracts.Responses;
using PaymentProcessing.Application.Interfaces.Services;
using PaymentProcessing.Application.Models;
using PaymentProcessing.Core.Enums;

namespace PaymentProcessing.API.Controllers;

/// <summary>
/// Контроллер плановых платежей и фактических поступлений.
/// </summary>
[ApiController]
[Route("api/payments")]
public sealed class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IPaymentService paymentService,
        ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    /// <summary>
    /// Добавляет плановый платеж.
    /// </summary>
    [HttpPost("schedule")]
    public async Task<IActionResult> CreateScheduleItem([FromBody] CreateScheduleItemRequest request)
    {
        try
        {
            var result = await _paymentService.CreateScheduleItem(
                request.PlannedDate,
                request.PlannedAmount);

            return result.IsSuccess
                ? Ok(new { id = result.Value })
                : BadRequest(result.Error);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Ошибка при создании планового платежа");
            return StatusCode(500, "Произошла внутренняя ошибка сервера");
        }
    }

    /// <summary>
    /// Регистрирует поступление по выбранному плановому платежу.
    /// </summary>
    [HttpPost("receipts")]
    public async Task<IActionResult> RegisterPayment([FromBody] RegisterPaymentRequest request)
    {
        try
        {
            var result = await _paymentService.RegisterPayment(
                request.ScheduleItemId,
                request.Amount,
                request.ReceivedAt);

            return result.IsSuccess
                ? Ok(new { id = result.Value })
                : BadRequest(result.Error);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Ошибка при регистрации поступления");
            return StatusCode(500, "Произошла внутренняя ошибка сервера");
        }
    }

    /// <summary>
    /// Возвращает расчётную таблицу на указанную дату.
    /// </summary>
    [HttpGet("table")]
    public async Task<ActionResult<List<PaymentTableRowResponse>>> GetPaymentTable(
        [FromQuery] DateOnly? asOfDate)
    {
        try
        {
            var calculationDate = asOfDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var result = await _paymentService.GetPaymentTable(calculationDate);

            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }

            return Ok(result.Value.Select(MapToResponse).ToList());
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Ошибка при формировании платежной таблицы");
            return StatusCode(500, "Произошла внутренняя ошибка сервера");
        }
    }

    private static PaymentTableRowResponse MapToResponse(PaymentTableRow row)
    {
        return new PaymentTableRowResponse(
            row.ScheduleItemId,
            row.PlannedDate,
            row.PlannedAmount,
            row.ActualAmount,
            row.Status is null ? null : GetStatusText(row.Status.Value),
            row.Balance);
    }

    private static string GetStatusText(PaymentStatus status)
    {
        return status switch
        {
            PaymentStatus.Paid => "Оплачено",
            PaymentStatus.Overpayment => "Переплата",
            PaymentStatus.Underpayment => "Недоплата",
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };
    }
}
