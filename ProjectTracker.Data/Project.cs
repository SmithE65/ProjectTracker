namespace ProjectTracker.Data;

public class Project
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Priority { get; set; }
    public DateTime CreatedDate { get; set; }
    public int UpdatedDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int Effort { get; set; }
    public int EstimatedCost { get; set; }
}
