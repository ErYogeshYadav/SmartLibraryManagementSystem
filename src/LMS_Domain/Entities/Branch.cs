using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// Branch entity - Sub-division of Institution
/// </summary>
public class Branch : BaseEntity
{
    public Guid InstitutionId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? ManagerEmail { get; set; }
    public bool IsActive { get; set; } = true;
    public int TotalCapacity { get; set; }
    
    // Navigation properties
    public Institution Institution { get; set; } = null!;
    public ICollection<Library> Libraries { get; set; } = new List<Library>();
    public ICollection<User> Users { get; set; } = new List<User>();
}
