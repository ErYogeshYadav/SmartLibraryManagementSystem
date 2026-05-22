using LMS_Domain.Common;
using LMS_Domain.Enums;

namespace LMS_Domain.Entities;

/// <summary>
/// Notification entity - System notifications
/// </summary>
public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public NotificationTypeEnum Type { get; set; }
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? RelatedEntityId { get; set; }
    public string? RelatedEntityType { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    public string? ActionUrl { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
}
