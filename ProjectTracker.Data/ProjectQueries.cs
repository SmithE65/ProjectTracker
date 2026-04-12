namespace ProjectTracker.Data;

public static class ProjectQueries
{
    public static IQueryable<Project> OrderedForBacklog(this IQueryable<Project> query)
    {
        return query
            .OrderBy(x => 
                x.Status == ProjectStatus.Wip ? 0 :
                x.Status == ProjectStatus.Ready ? 1 :
                x.Status == ProjectStatus.Idea ? 2 :
                x.Status == ProjectStatus.Complete ? 3 : 4)
            .ThenByDescending(x => x.Priority)
            .ThenBy(x => x.OriginationDate)
            .ThenBy(x => x.UpdatedAtUtc);
    }

    public static IQueryable<ProjectTask> OrderedForWipDashboard(this IQueryable<ProjectTask> query)
    {
        return query
            .Where(x => x.Project.Status == ProjectStatus.Wip)
            .OrderByDescending(x => x.Project.Priority)
            .ThenBy(x => 
                x.Status == ProjectTaskStatus.Doing ? 0 :
                x.Status == ProjectTaskStatus.Todo ? 1 :
                x.Status == ProjectTaskStatus.Blocked ? 2 : 3)
            .ThenByDescending(x => x.Priority)
            .ThenBy(x => x.CreatedAtUtc);
    }
}
