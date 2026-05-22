using LMS_Domain.Common;
using LMS_Domain.Enums;

namespace LMS_Domain.Entities;

/// <summary>
/// Attendance entity - Attendance records
/// </summary>
public class Attendance : BaseEntity
{
    public Guid StudentId { get; set; }
    public DateTime AttendanceDate { get; set; }
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }
    public AttendanceStatusEnum Status { get; set; } = AttendanceStatusEnum.Pending;
    public string? QRCodeScanned { get; set; }
    public string? CheckInMode { get; set; } // e.g., "QR", "Manual"
    public string? CheckOutMode { get; set; }
    public string? Notes { get; set; }
    public Guid? ApprovedBy { get; set; }
    
    // Navigation properties
    public Student Student { get; set; } = null!;
}
