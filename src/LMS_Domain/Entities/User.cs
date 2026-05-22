using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// User entity - System users
/// </summary>
public class User : BaseEntity
{
    public Guid InstitutionId { get; set; }
    public Guid? BranchId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? ProfileImage { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsTwoFactorEnabled { get; set; } = false;
    public DateTime? LastLoginAt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryDate { get; set; }
    
    // Navigation properties
    public Institution Institution { get; set; } = null!;
    public Branch? Branch { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
}
