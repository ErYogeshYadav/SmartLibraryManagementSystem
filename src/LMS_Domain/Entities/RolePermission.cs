using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// RolePermission - Mapping between roles and permissions
/// </summary>
public class RolePermission : BaseEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    
    // Navigation properties
    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}
