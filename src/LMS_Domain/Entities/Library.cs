using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// Library entity - Sub-division of Branch
/// </summary>
public class Library : BaseEntity
{
    public Guid BranchId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? FloorNumber { get; set; }
    public int TotalSeats { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public Branch Branch { get; set; } = null!;
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Student> Students { get; set; } = new List<Student>();
}
