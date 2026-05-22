using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// UserRole - Mapping between users and roles
/// </summary>
public class UserRole : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
