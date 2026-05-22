using LMS_Domain.Common;

namespace LMS_Domain.Entities;

/// <summary>
/// Book entity - Library inventory
/// </summary>
public class Book : BaseEntity
{
    public Guid LibraryId { get; set; }
    public string Title { get; set; } = null!;
    public string ISBN { get; set; } = null!;
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public decimal? Price { get; set; }
    public DateTime? PublishedDate { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public Library Library { get; set; } = null!;
}
