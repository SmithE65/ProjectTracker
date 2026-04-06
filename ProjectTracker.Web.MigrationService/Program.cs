using ProjectTracker.Data;
using ProjectTracker.Web.MigrationService;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHostedService<Worker>();

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource(Worker.ActivitySourceName));

builder.AddNpgsqlDbContext<ProjectTrackerWebContext>(ProjectTracker.ServiceDefaults.Constants.Postgres.ProjectTrackerDb);

var host = builder.Build();
host.Run();
