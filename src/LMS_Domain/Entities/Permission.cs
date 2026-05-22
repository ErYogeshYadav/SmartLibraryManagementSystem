using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// Permission entity - System permissions
/// </summary>
public class Permission : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string Module { get; set; } = null!; // e.g., "Student", "Seat", "Attendance"
    public string Action { get; set; } = null!; // e.g., "Create", "Read", "Update", "Delete"
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
