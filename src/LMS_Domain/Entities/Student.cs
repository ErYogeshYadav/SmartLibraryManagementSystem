using LMS_Domain.Common;
using LMS_Domain.Enums;

namespace LMS_Domain.Entities;

/// <summary>
/// Student entity - Student members
/// </summary>
public class Student : BaseEntity
{
    public Guid LibraryId { get; set; }
    public Guid? UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? EnrollmentNumber { get; set; }
    public string? QRCode { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    public string? CurrentShift { get; set; }
    
    // Navigation properties
    public Library Library { get; set; } = null!;
    public User? User { get; set; }
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
