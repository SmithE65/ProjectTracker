using System.ComponentModel.DataAnnotations;

namespace ProjectTracker.Data;

public class ProjectTask
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    [MaxLength(200)]
    public required string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }

    public ProjectTaskStatus Status { get; set; }

    public int Priority { get; set; }

    public EffortLevel? Effort { get; set; }

    [MaxLength(1000)]
    public string? BlockedReason { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
