using System.Text.Json.Serialization;

namespace HeadsUp.ClickUp.Models;

public class ClickUpSpace
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("color")]
    public string? Color { get; set; }

    [JsonPropertyName("private")]
    public bool Private { get; set; }

    [JsonPropertyName("statuses")]
    public List<ClickUpStatus> Statuses { get; set; } = [];

    [JsonPropertyName("members")]
    public List<SpaceMember> Members { get; set; } = [];
}

public class SpaceMember
{
    [JsonPropertyName("user")]
    public ClickUpUser? User { get; set; }
}
