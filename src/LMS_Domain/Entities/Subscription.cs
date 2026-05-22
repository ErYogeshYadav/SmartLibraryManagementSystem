using LMS_Domain.Common;
using LMS_Domain.Enums;

namespace LMS_Domain.Entities;

/// <summary>
/// Subscription entity - Student subscriptions
/// </summary>
public class Subscription : BaseEntity
{
    public Guid StudentId { get; set; }
    public string PlanName { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public int DurationDays { get; set; }
    public SubscriptionStatusEnum Status { get; set; } = SubscriptionStatusEnum.Active;
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; }
    public DateTime? RenewalDate { get; set; }
    public bool IsAutoRenewal { get; set; } = true;
    public int GracePeriodDays { get; set; } = 0;
    
    // Navigation properties
    public Student Student { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
