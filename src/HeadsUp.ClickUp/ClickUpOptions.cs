namespace HeadsUp.ClickUp;

public class ClickUpOptions
{
    public const string SectionName = "ClickUp";

    public string ApiToken { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.clickup.com/api";
    public string WorkspaceId { get; set; } = string.Empty;
    public Dictionary<string, SpaceOptions> Spaces { get; set; } = new();
}

public class SpaceOptions
{
    public string Id { get; set; } = string.Empty;
    public Dictionary<string, string> Lists { get; set; } = new();
}
