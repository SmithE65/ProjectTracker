var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres(ProjectTracker.ServiceDefaults.Constants.Postgres.Name)
    .WithLifetime(ContainerLifetime.Persistent);
var postgresDb = postgres.AddDatabase(ProjectTracker.ServiceDefaults.Constants.Postgres.ProjectTrackerDb);

var migrations = builder.AddProject<Projects.ProjectTracker_Web_MigrationService>("migrations")
    .WithReference(postgresDb)
    .WaitFor(postgresDb);

builder.AddProject<Projects.ProjectTracker_Web>(ProjectTracker.ServiceDefaults.Constants.Web.Name)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WaitFor(postgresDb)
    .WithReference(postgresDb);

builder.Build().Run();
