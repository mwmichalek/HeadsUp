using System.Text.Json.Serialization;

namespace HeadsUp.ClickUp.Models;

public class TaskListResponse
{
    [JsonPropertyName("tasks")]
    public List<ClickUpTask> Tasks { get; set; } = [];

    [JsonPropertyName("last_page")]
    public bool LastPage { get; set; }
}

public class ListsResponse
{
    [JsonPropertyName("lists")]
    public List<ClickUpList> Lists { get; set; } = [];
}
