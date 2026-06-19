namespace PaymentProcessing.DataAccess.Entities;

/// <summary>
/// Сущность планового платежа.
/// </summary>
public sealed class PaymentScheduleEntity
{
    public Guid Id { get; set; }
    public DateOnly PlannedDate { get; set; }
    public decimal PlannedAmount { get; set; }
    public ICollection<PaymentReceiptEntity> Receipts { get; set; } = new List<PaymentReceiptEntity>();
}
