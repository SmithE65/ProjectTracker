namespace ProjectTracker.Data;

public class ProjectCategory
{
    public int Id { get; set; }
    public required string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}
