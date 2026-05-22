using LMS_Domain.Common;
using LMS_Domain.Enums;

namespace LMS_Domain.Entities;

/// <summary>
/// Payment entity - Payment records
/// </summary>
public class Payment : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid SubscriptionId { get; set; }
    public string TransactionId { get; set; } = null!;
    public decimal Amount { get; set; }
    public decimal? Discount { get; set; }
    public decimal? Tax { get; set; }
    public decimal FinalAmount { get; set; }
    public PaymentStatusEnum Status { get; set; } = PaymentStatusEnum.Pending;
    public string PaymentMethod { get; set; } = null!; // e.g., "Credit Card", "Net Banking", "UPI"
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
    
    // Navigation properties
    public Student Student { get; set; } = null!;
    public Subscription Subscription { get; set; } = null!;
}
