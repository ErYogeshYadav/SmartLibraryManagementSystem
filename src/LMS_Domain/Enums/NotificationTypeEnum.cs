namespace LMS_Domain.Enums;

/// <summary>
/// Types of notifications in the system
/// </summary>
public enum NotificationTypeEnum
{
    SeatChange = 1,
    FeesReminder = 2,
    ShiftChange = 3,
    AttendanceReminder = 4,
    SubscriptionExpiry = 5,
    PaymentConfirmation = 6,
    SystemAlert = 7,
    CustomNotification = 8
}
