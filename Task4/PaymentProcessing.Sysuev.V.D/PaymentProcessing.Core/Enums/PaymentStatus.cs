namespace PaymentProcessing.Core.Enums;

/// <summary>
/// Результат сопоставления фактической и плановой суммы платежа.
/// </summary>
public enum PaymentStatus
{
    Paid,
    Overpayment,
    Underpayment
}
