namespace LMS_Domain.Enums;

/// <summary>
/// Payment transaction status
/// </summary>
public enum PaymentStatusEnum
{
    Pending = 1,
    Completed = 2,
    Failed = 3,
    Refunded = 4,
    PartiallyRefunded = 5,
    Cancelled = 6
}
