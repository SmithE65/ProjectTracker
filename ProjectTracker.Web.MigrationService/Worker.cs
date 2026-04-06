using Microsoft.EntityFrameworkCore;
using ProjectTracker.Data;
using System.Diagnostics;

namespace ProjectTracker.Web.MigrationService;

public class Worker(IServiceProvider serviceProvider, IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
{
    public const string ActivitySourceName = "Migrations";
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
        var firstProject = new Project
        {
            Id = 0,
            Title = "Build ProjectTracker MVP",
            Description = "Create the first working version with auth, project CRUD, and dashboard metrics.",
            Category = "Product Development",
            Status = "In Progress",
            Priority = 1,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = DateTime.UtcNow.Year * 10000 + DateTime.UtcNow.Month * 100 + DateTime.UtcNow.Day,
            Notes = "Seeded by migration worker for local development and smoke testing.",
            Effort = 40,
            EstimatedCost = 7500
        };

        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(
            state: (dbContext, firstProject),
            operation: static async (_, state, ct) =>
            {
                // Seed the database
                await using var transaction = await state.dbContext.Database
                    .BeginTransactionAsync(ct);

                await state.dbContext.Project.AddAsync(state.firstProject, ct);
                await state.dbContext.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
                return true;
            },
            verifySucceeded: null,
            cancellationToken: cancellationToken);
    }
}
