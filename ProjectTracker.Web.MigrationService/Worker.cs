using Microsoft.EntityFrameworkCore;
using ProjectTracker.Data;
using System.Diagnostics;

namespace ProjectTracker.Web.MigrationService;

public class Worker(IServiceProvider serviceProvider, IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
{
    public const string ActivitySourceName = "Migrations";
    private const string SeedProjectTitle = "Build ProjectTracker MVP";

    private static readonly string[] s_seedCategoryNames =
    [
        "CustomSoftware",
        "CsLearning",
        "Electronics",
        "Robotics",
        "Maker",
        "HomeAutomation",
        "GeneralResearch",
        "Maintenance"
    ];

    private static readonly (string Title, string? Description, ProjectTaskStatus Status, int Priority, EffortLevel? Effort)[] s_seedTasks =
    [
        (
            Title: "Wire up authentication",
            Description: "Integrate sign-in and protect project management routes.",
            Status: ProjectTaskStatus.Doing,
            Priority: (int)ProjectPriority.Critical,
            Effort: EffortLevel.High
        ),
        (
            Title: "Implement project CRUD",
            Description: "Build create, edit, archive, and list flows for projects.",
            Status: ProjectTaskStatus.Todo,
            Priority: (int)ProjectPriority.High,
            Effort: EffortLevel.High
        ),
        (
            Title: "Create dashboard metrics",
            Description: "Add status rollups and WIP visibility for active work.",
            Status: ProjectTaskStatus.Todo,
            Priority: (int)ProjectPriority.Medium,
            Effort: EffortLevel.Medium
        )
    ];

    private static readonly ActivitySource s_activitySource = new(ActivitySourceName);

    protected override async Task ExecuteAsync(
        CancellationToken cancellationToken)
    {
        using var activity = s_activitySource.StartActivity(
            "Migrating database", ActivityKind.Client);

        try
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProjectTrackerWebContext>();

            await RunMigrationAsync(dbContext, cancellationToken);
            await SeedDataAsync(dbContext, cancellationToken);
        }
        catch (Exception ex)
        {
            activity?.AddException(ex);
            throw;
        }

        hostApplicationLifetime.StopApplication();
    }

    private static async Task RunMigrationAsync(
        ProjectTrackerWebContext dbContext, CancellationToken cancellationToken)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(
            state: dbContext,
            operation: static async (_, context, ct) =>
            {
                // Run migration in a transaction to avoid partial migration if it fails.
                await context.Database.MigrateAsync(ct);
                return true;
            },
            verifySucceeded: null,
            cancellationToken: cancellationToken);
    }

    private static async Task SeedDataAsync(
        ProjectTrackerWebContext dbContext, CancellationToken cancellationToken)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(
            state: dbContext,
            operation: static async (_, context, ct) =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync(ct);

                await SeedCategoriesAsync(context, ct);
                var projectId = await SeedProjectAsync(context, ct);
                await SeedTasksAsync(context, projectId, ct);

                await transaction.CommitAsync(ct);
                return true;
            },
            verifySucceeded: null,
            cancellationToken: cancellationToken);
    }

    private static async Task SeedCategoriesAsync(ProjectTrackerWebContext dbContext, CancellationToken cancellationToken)
    {
        var existingCategoryNames = await dbContext.Categories
            .Select(c => c.Name)
            .ToListAsync(cancellationToken);

        var existingNames = existingCategoryNames
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var categoriesToAdd = s_seedCategoryNames
            .Where(name => !existingNames.Contains(name))
            .Select((name, index) => new ProjectCategory
            {
                Name = name,
                DisplayOrder = index,
                IsActive = true
            })
            .ToList();

        if (categoriesToAdd.Count == 0)
        {
            return;
        }

        await dbContext.Categories.AddRangeAsync(categoriesToAdd, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task<int> SeedProjectAsync(ProjectTrackerWebContext dbContext, CancellationToken cancellationToken)
    {
        var existingProject = await dbContext.Projects
            .Where(p => p.Title == SeedProjectTitle)
            .Select(p => new { p.Id })
            .FirstOrDefaultAsync(cancellationToken);

        if (existingProject is not null)
        {
            return existingProject.Id;
        }

        var project = new Project
        {
            Title = SeedProjectTitle,
            Description = "Create the first working version with auth, project CRUD, and dashboard metrics.",
            Status = ProjectStatus.Wip,
            Priority = (int)ProjectPriority.High,
            OriginationDate = new DateOnly(2026, 4, 6),
            NextActionSummary = "Complete MVP stories and verify core workflows.",
            Notes = "Seeded by migration worker for local development and smoke testing.",
            Effort = EffortLevel.High,
            CostLevel = CostLevel.Medium
        };

        await dbContext.Projects.AddAsync(project, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return project.Id;
    }

    private static async Task SeedTasksAsync(ProjectTrackerWebContext dbContext, int projectId, CancellationToken cancellationToken)
    {
        var taskSet = dbContext.Set<ProjectTask>();

        var existingTitles = await taskSet
            .Where(t => t.ProjectId == projectId)
            .Select(t => t.Title)
            .ToListAsync(cancellationToken);

        var existingTitleSet = existingTitles
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var tasksToAdd = s_seedTasks
            .Where(task => !existingTitleSet.Contains(task.Title))
            .Select(task => new ProjectTask
            {
                ProjectId = projectId,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                Effort = task.Effort
            })
            .ToList();

        if (tasksToAdd.Count == 0)
        {
            return;
        }

        await taskSet.AddRangeAsync(tasksToAdd, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
