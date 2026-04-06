using Microsoft.EntityFrameworkCore;
using ProjectTracker.Data;
using ProjectTracker.Web.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContextFactory<ProjectTrackerWebContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString(ProjectTracker.ServiceDefaults.Constants.Postgres.ProjectTrackerDb)
        ?? throw new InvalidOperationException($"Connection string '{ProjectTracker.ServiceDefaults.Constants.Postgres.ProjectTrackerDb}' not found.")));

builder.Services.AddQuickGridEntityFrameworkAdapter();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddOutputCache();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseMigrationsEndPoint();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseOutputCache();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();
