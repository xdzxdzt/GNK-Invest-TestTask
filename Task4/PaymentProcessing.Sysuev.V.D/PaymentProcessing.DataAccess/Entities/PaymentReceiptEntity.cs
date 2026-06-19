namespace PaymentProcessing.DataAccess.Entities;

/// <summary>
/// Сущность фактического поступления.
/// </summary>
public sealed class PaymentReceiptEntity
{
    public Guid Id { get; set; }
    public Guid ScheduleItemId { get; set; }
    public PaymentScheduleEntity ScheduleItem { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime ReceivedAt { get; set; }
}
