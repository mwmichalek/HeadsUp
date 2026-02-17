using System.Text.Json.Serialization;

namespace HeadsUp.ClickUp.Models;

public class ClickUpList
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string? Content { get; set; }

    [JsonPropertyName("status")]
    public ClickUpStatus? Status { get; set; }

    [JsonPropertyName("orderindex")]
    public int OrderIndex { get; set; }

    [JsonPropertyName("task_count")]
    public int? TaskCount { get; set; }

    [JsonPropertyName("folder")]
    public ClickUpReference? Folder { get; set; }

    [JsonPropertyName("space")]
    public ClickUpReference? Space { get; set; }

    [JsonPropertyName("statuses")]
    public List<ClickUpStatus> Statuses { get; set; } = [];
}
