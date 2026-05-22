using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// Role entity - User roles with permissions
/// </summary>
public class Role : BaseEntity
{
    public Guid InstitutionId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDefault { get; set; } = false;
    
    // Navigation properties
    public Institution Institution { get; set; } = null!;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
