using System.ComponentModel.DataAnnotations;

namespace ProjectTracker.Data;

public class Project
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }

    public int? CategoryId { get; set; }
    
    public ProjectCategory? Category { get; set; }
    
    public ProjectStatus Status { get; set; }

    [Range(0, 100)]
    public int Priority { get; set; }

    public DateOnly? OriginationDate { get; set; }
    
    public DateTimeOffset CreatedAtUtc { get; set; }
    
    public DateTimeOffset UpdatedAtUtc { get; set; }

    [MaxLength(500)]
    public string? NextActionSummary { get; set; }

    [MaxLength(1000)]
    public string? BlockedReason { get; set; }

    public string? Notes { get; set; }
    
    public EffortLevel? Effort { get; set; }
    
    public CostLevel? CostLevel { get; set; }

    public bool IsArchived { get; set; }

    public ICollection<ProjectTask> Tasks { get; set; } = [];
}
