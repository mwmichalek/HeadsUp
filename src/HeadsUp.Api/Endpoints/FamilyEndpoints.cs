using HeadsUp.ClickUp;
using HeadsUp.ClickUp.Models;
using Microsoft.Extensions.Options;

namespace HeadsUp.Api.Endpoints;

public static class FamilyEndpoints
{
    public static RouteGroupBuilder MapFamilyEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/lists", GetLists)
            .WithName("GetFamilyLists")
            .WithSummary("Get all lists in the Family space");

        group.MapGet("/tasks", GetTasks)
            .WithName("GetFamilyTasks")
            .WithSummary("Get tasks across the Family space with optional filters");

        group.MapGet("/tasks/{taskId}", GetTask)
            .WithName("GetFamilyTask")
            .WithSummary("Get a single task by ID with subtasks");

        group.MapGet("/lists/{listId}/tasks", GetListTasks)
            .WithName("GetFamilyListTasks")
            .WithSummary("Get tasks for a specific list");

        return group;
    }

    private static async Task<IResult> GetLists(
        ClickUpClient clickUp)
    {
        var family = clickUp.GetSpaceConfig("Family");
        if (family is null) return Results.Problem("Family space not configured");

        var lists = await clickUp.GetListsAsync(family.Id);
        return Results.Ok(lists);
    }

    private static async Task<IResult> GetTasks(
        ClickUpClient clickUp,
        string? status = null,
        string? listId = null,
        int page = 0)
    {
        var family = clickUp.GetSpaceConfig("Family");
        if (family is null) return Results.Problem("Family space not configured");

        var statuses = string.IsNullOrEmpty(status) ? null : new[] { status };

        if (!string.IsNullOrEmpty(listId))
        {
            var result = await clickUp.GetTasksAsync(listId, page, subtasks: true, includeClosed: true, statuses: statuses);
            var initiatives = ClickUpTask.BuildInitiativeTree(result.Tasks);
            return Results.Ok(new { tasks = initiatives, count = initiatives.Count });
        }

        var allTasks = new List<ClickUpTask>();
        foreach (var kvp in family.Lists)
        {
            var result = await clickUp.GetTasksAsync(kvp.Value, page, subtasks: true, includeClosed: true, statuses: statuses);
            allTasks.AddRange(result.Tasks);
        }

        var allInitiatives = ClickUpTask.BuildInitiativeTree(allTasks);
        return Results.Ok(new { tasks = allInitiatives, count = allInitiatives.Count });
    }

    private static async Task<IResult> GetTask(
        string taskId,
        ClickUpClient clickUp)
    {
        var task = await clickUp.GetTaskAsync(taskId, includeSubtasks: true);
        return task is null ? Results.NotFound() : Results.Ok(task);
    }

    private static async Task<IResult> GetListTasks(
        string listId,
        ClickUpClient clickUp,
        string? status = null,
        int page = 0)
    {
        var statuses = string.IsNullOrEmpty(status) ? null : new[] { status };
        var result = await clickUp.GetTasksAsync(listId, page, subtasks: true, includeClosed: true, statuses: statuses);
        var initiatives = ClickUpTask.BuildInitiativeTree(result.Tasks);
        return Results.Ok(new { tasks = initiatives, count = initiatives.Count });
    }
}
