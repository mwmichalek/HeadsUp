using System.Net.Http.Json;
using HeadsUp.ClickUp.Models;
using Microsoft.Extensions.Options;

namespace HeadsUp.ClickUp;

public class ClickUpClient
{
    private readonly HttpClient _http;
    private readonly ClickUpOptions _options;

    public ClickUpClient(HttpClient http, IOptions<ClickUpOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public async Task<List<ClickUpList>> GetListsAsync(string spaceId, CancellationToken ct = default)
    {
        var response = await _http.GetFromJsonAsync<ListsResponse>(
            $"v2/space/{spaceId}/list", ct);
        return response?.Lists ?? [];
    }

    public async Task<TaskListResponse> GetTasksAsync(
        string listId,
        int page = 0,
        bool subtasks = false,
        bool includeClosed = false,
        string[]? statuses = null,
        string? orderBy = null,
        bool reverse = false,
        CancellationToken ct = default)
    {
        var queryParams = new List<string>
        {
            $"page={page}",
            $"subtasks={subtasks.ToString().ToLowerInvariant()}",
            $"include_closed={includeClosed.ToString().ToLowerInvariant()}",
            "include_markdown_description=true"
        };

        if (statuses is { Length: > 0 })
        {
            foreach (var status in statuses)
                queryParams.Add($"statuses[]={Uri.EscapeDataString(status)}");
        }

        if (!string.IsNullOrEmpty(orderBy))
        {
            queryParams.Add($"order_by={Uri.EscapeDataString(orderBy)}");
            if (reverse) queryParams.Add("reverse=true");
        }

        var query = string.Join("&", queryParams);
        var response = await _http.GetFromJsonAsync<TaskListResponse>(
            $"v2/list/{listId}/task?{query}", ct);
        return response ?? new TaskListResponse();
    }

    public async Task<ClickUpTask?> GetTaskAsync(
        string taskId,
        bool includeSubtasks = true,
        CancellationToken ct = default)
    {
        var query = $"include_subtasks={includeSubtasks.ToString().ToLowerInvariant()}&include_markdown_description=true";
        return await _http.GetFromJsonAsync<ClickUpTask>(
            $"v2/task/{taskId}?{query}", ct);
    }

    public async Task<ClickUpSpace?> GetSpaceAsync(string spaceId, CancellationToken ct = default)
    {
        return await _http.GetFromJsonAsync<ClickUpSpace>(
            $"v2/space/{spaceId}", ct);
    }

    public SpaceOptions? GetSpaceConfig(string spaceName)
    {
        _options.Spaces.TryGetValue(spaceName, out var space);
        return space;
    }
}
