using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// ActivityLog entity - Audit trail
/// </summary>
public class ActivityLog : BaseEntity
{
    public Guid UserId { get; set; }
    public string Module { get; set; } = null!;
    public string Action { get; set; } = null!;
    public string? Description { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public User User { get; set; } = null!;
}
