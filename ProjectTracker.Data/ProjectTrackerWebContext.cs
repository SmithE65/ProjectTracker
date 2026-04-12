using Microsoft.EntityFrameworkCore;

namespace ProjectTracker.Data;

public class ProjectTrackerWebContext(DbContextOptions<ProjectTrackerWebContext> options) : DbContext(options)
{
    public DbSet<ProjectCategory> Categories { get; set; } = default!;
    public DbSet<Project> Projects { get; set; } = default!;
    public DbSet<ProjectTask> Tasks { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProjectTrackerWebContext).Assembly);

        // Global query filter for archived projects
        modelBuilder.Entity<Project>()
            .HasQueryFilter(p => !p.IsArchived);

        modelBuilder.Entity<ProjectTask>()
            .HasQueryFilter(t => t.Project != null && !t.Project.IsArchived);
    }

    public override int SaveChanges()
    {
        ApplyAuditTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditTimestamps()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var project in ChangeTracker.Entries<Project>())
        {
            if (project.State == EntityState.Added)
            {
                project.Entity.CreatedAtUtc = now;
                project.Entity.UpdatedAtUtc = now;
            }
            else if (project.State == EntityState.Modified)
            {
                project.Entity.UpdatedAtUtc = now;
            }
        }

        foreach (var task in ChangeTracker.Entries<ProjectTask>())
        {
            var entity = task.Entity;
            if (task.State == EntityState.Added)
            {
                entity.CreatedAtUtc = now;
                entity.UpdatedAtUtc = now;
            }
            else if (task.State == EntityState.Modified)
            {
                entity.UpdatedAtUtc = now;

                if (entity.Project is not null)
                {
                    var project = entity.Project;
                    project.UpdatedAtUtc = now;
                }
            }
        }
    }
}
