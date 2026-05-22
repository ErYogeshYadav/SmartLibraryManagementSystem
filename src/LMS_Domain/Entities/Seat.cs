using LMS_Domain.Common;
using LMS_Domain.Enums;

namespace LMS_Domain.Entities;

/// <summary>
/// Seat entity - Physical seats in libraries
/// </summary>
public class Seat : BaseEntity
{
    public Guid LibraryId { get; set; }
    public string SeatNumber { get; set; } = null!;
    public int FloorNumber { get; set; }
    public int RowNumber { get; set; }
    public int ColumnNumber { get; set; }
    public SeatStatusEnum Status { get; set; } = SeatStatusEnum.Available;
    public Guid? AllocatedToStudentId { get; set; }
    public DateTime? AllocatedDate { get; set; }
    public bool HasSocketAccess { get; set; } = false;
    public bool HasWindowAccess { get; set; } = false;
    public string? Notes { get; set; }
    
    // Navigation properties
    public Library Library { get; set; } = null!;
    public Student? Student { get; set; }
}
