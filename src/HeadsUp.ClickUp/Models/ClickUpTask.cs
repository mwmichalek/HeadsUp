using System.Text.Json.Serialization;

namespace HeadsUp.ClickUp.Models;

public class ClickUpTask
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("custom_id")]
    public string? CustomId { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("text_content")]
    public string? TextContent { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("markdown_description")]
    public string? MarkdownDescription { get; set; }

    [JsonPropertyName("status")]
    public ClickUpStatus? Status { get; set; }

    [JsonPropertyName("orderindex")]
    public string? OrderIndex { get; set; }

    [JsonPropertyName("date_created")]
    public string? DateCreated { get; set; }

    [JsonPropertyName("date_updated")]
    public string? DateUpdated { get; set; }

    [JsonPropertyName("date_closed")]
    public string? DateClosed { get; set; }

    [JsonPropertyName("creator")]
    public ClickUpUser? Creator { get; set; }

    [JsonPropertyName("assignees")]
    public List<ClickUpUser> Assignees { get; set; } = [];

    [JsonPropertyName("watchers")]
    public List<ClickUpUser> Watchers { get; set; } = [];

    [JsonPropertyName("tags")]
    public List<ClickUpTag> Tags { get; set; } = [];

    [JsonPropertyName("parent")]
    public string? Parent { get; set; }

    [JsonPropertyName("priority")]
    public ClickUpPriority? Priority { get; set; }

    [JsonPropertyName("due_date")]
    public string? DueDate { get; set; }

    [JsonPropertyName("start_date")]
    public string? StartDate { get; set; }

    [JsonPropertyName("points")]
    public double? Points { get; set; }

    [JsonPropertyName("time_estimate")]
    public long? TimeEstimate { get; set; }

    [JsonPropertyName("time_spent")]
    public long? TimeSpent { get; set; }

    [JsonPropertyName("custom_fields")]
    public List<ClickUpCustomField> CustomFields { get; set; } = [];

    [JsonPropertyName("list")]
    public ClickUpReference? List { get; set; }

    [JsonPropertyName("folder")]
    public ClickUpReference? Folder { get; set; }

    [JsonPropertyName("space")]
    public ClickUpReference? Space { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("subtasks")]
    public List<ClickUpTask> Subtasks { get; set; } = [];

    /// <summary>
    /// True if this is a top-level task (Initiative) with no parent.
    /// </summary>
    [JsonIgnore]
    public bool IsInitiative => Parent is null;

    /// <summary>
    /// Takes a flat list of tasks (initiatives + subtasks) and nests subtasks
    /// under their parent initiative, returning only the top-level initiatives.
    /// </summary>
    public static List<ClickUpTask> BuildInitiativeTree(IEnumerable<ClickUpTask> flatTasks)
    {
        var tasksById = new Dictionary<string, ClickUpTask>();
        var initiatives = new List<ClickUpTask>();

        foreach (var task in flatTasks)
        {
            task.Subtasks = []; // reset in case already populated
            tasksById[task.Id] = task;
        }

        foreach (var task in tasksById.Values)
        {
            if (task.Parent is not null && tasksById.TryGetValue(task.Parent, out var parent))
            {
                parent.Subtasks.Add(task);
            }
            else
            {
                initiatives.Add(task);
            }
        }

        return initiatives;
    }
}

public class ClickUpStatus
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("status")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("color")]
    public string? Color { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("orderindex")]
    public int OrderIndex { get; set; }
}

public class ClickUpUser
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("color")]
    public string? Color { get; set; }

    [JsonPropertyName("profilePicture")]
    public string? ProfilePicture { get; set; }
}

public class ClickUpTag
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("tag_fg")]
    public string? ForegroundColor { get; set; }

    [JsonPropertyName("tag_bg")]
    public string? BackgroundColor { get; set; }
}

public class ClickUpPriority
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("priority")]
    public string? Priority { get; set; }

    [JsonPropertyName("color")]
    public string? Color { get; set; }

    [JsonPropertyName("orderindex")]
    public string? OrderIndex { get; set; }
}

public class ClickUpCustomField
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public object? Value { get; set; }

    [JsonPropertyName("type_config")]
    public object? TypeConfig { get; set; }
}

public class ClickUpReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("access")]
    public bool? Access { get; set; }
}
