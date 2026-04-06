using Microsoft.EntityFrameworkCore;

namespace ProjectTracker.Data;

public class ProjectTrackerWebContext(DbContextOptions<ProjectTrackerWebContext> options) : DbContext(options)
{
    public DbSet<Project> Project { get; set; } = default!;
}
