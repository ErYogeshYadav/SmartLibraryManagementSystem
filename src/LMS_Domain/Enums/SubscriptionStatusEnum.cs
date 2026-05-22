namespace LMS_Domain.Enums;

/// <summary>
/// Student subscription status
/// </summary>
public enum SubscriptionStatusEnum
{
    Active = 1,
    Inactive = 2,
    Suspended = 3,
    Cancelled = 4,
    GracePeriod = 5,
    Expired = 6
}
