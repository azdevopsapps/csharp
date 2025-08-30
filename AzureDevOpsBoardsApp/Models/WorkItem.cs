using System.Text.Json.Serialization;

namespace AzureDevOpsBoardsApp.Models;

/// <summary>
/// Represents a work item from Azure DevOps
/// </summary>
public record WorkItem
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("url")]
    public string? Url { get; init; }

    [JsonPropertyName("fields")]
    public WorkItemFields Fields { get; init; } = new();

    [JsonPropertyName("_links")]
    public Dictionary<string, object>? Links { get; init; }

    [JsonPropertyName("relations")]
    public List<WorkItemRelation>? Relations { get; init; }
}

/// <summary>
/// Represents the fields of a work item
/// </summary>
public record WorkItemFields
{
    [JsonPropertyName("System.Title")]
    public string? Title { get; init; }

    [JsonPropertyName("System.WorkItemType")]
    public string? WorkItemType { get; init; }

    [JsonPropertyName("System.State")]
    public string? State { get; init; }

    [JsonPropertyName("System.AssignedTo")]
    public AssignedTo? AssignedTo { get; init; }

    [JsonPropertyName("System.CreatedDate")]
    public DateTime? CreatedDate { get; init; }

    [JsonPropertyName("System.ChangedDate")]
    public DateTime? ChangedDate { get; init; }

    [JsonPropertyName("System.Description")]
    public string? Description { get; init; }

    [JsonPropertyName("Microsoft.VSTS.Common.Priority")]
    public int? Priority { get; init; }

    [JsonPropertyName("Microsoft.VSTS.Common.Severity")]
    public string? Severity { get; init; }

    [JsonPropertyName("System.AreaPath")]
    public string? AreaPath { get; init; }

    [JsonPropertyName("System.IterationPath")]
    public string? IterationPath { get; init; }

    [JsonPropertyName("System.Tags")]
    public string? Tags { get; init; }

    [JsonPropertyName("Microsoft.VSTS.Common.StateChangeDate")]
    public DateTime? StateChangeDate { get; init; }

    [JsonPropertyName("System.Reason")]
    public string? Reason { get; init; }

    [JsonPropertyName("Microsoft.VSTS.Common.AcceptanceCriteria")]
    public string? AcceptanceCriteria { get; init; }

    [JsonPropertyName("Microsoft.VSTS.Scheduling.StoryPoints")]
    public double? StoryPoints { get; init; }

    [JsonPropertyName("Microsoft.VSTS.Scheduling.RemainingWork")]
    public double? RemainingWork { get; init; }

    [JsonPropertyName("Microsoft.VSTS.Scheduling.CompletedWork")]
    public double? CompletedWork { get; init; }
}

/// <summary>
/// Represents a person assigned to a work item
/// </summary>
public record AssignedTo
{
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonPropertyName("uniqueName")]
    public string? UniqueName { get; init; }

    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; init; }

    [JsonPropertyName("descriptor")]
    public string? Descriptor { get; init; }
}

/// <summary>
/// Represents a relation between work items
/// </summary>
public record WorkItemRelation
{
    [JsonPropertyName("rel")]
    public string? Rel { get; init; }

    [JsonPropertyName("url")]
    public string? Url { get; init; }

    [JsonPropertyName("attributes")]
    public Dictionary<string, object>? Attributes { get; init; }
}

/// <summary>
/// Represents the response from a work items query
/// </summary>
public record WorkItemsResponse
{
    [JsonPropertyName("count")]
    public int Count { get; init; }

    [JsonPropertyName("value")]
    public List<WorkItem> Value { get; init; } = [];
}

/// <summary>
/// Represents the response from a WIQL query
/// </summary>
public record WorkItemQueryResponse
{
    [JsonPropertyName("queryType")]
    public string? QueryType { get; init; }

    [JsonPropertyName("queryResultType")]
    public string? QueryResultType { get; init; }

    [JsonPropertyName("asOf")]
    public DateTime AsOf { get; init; }

    [JsonPropertyName("workItems")]
    public List<WorkItemReference> WorkItems { get; init; } = [];

    [JsonPropertyName("columns")]
    public List<WorkItemColumn>? Columns { get; init; }
}

/// <summary>
/// Represents a reference to a work item (ID and URL only)
/// </summary>
public record WorkItemReference
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("url")]
    public string? Url { get; init; }
}

/// <summary>
/// Represents a column definition in a work item query
/// </summary>
public record WorkItemColumn
{
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("url")]
    public string? Url { get; init; }
}

/// <summary>
/// Work item types enumeration
/// </summary>
public enum WorkItemType
{
    UserStory,
    Task,
    Bug,
    Feature,
    Epic,
    Issue,
    TestCase
}

/// <summary>
/// Work item states enumeration
/// </summary>
public enum WorkItemState
{
    New,
    Active,
    Resolved,
    Closed,
    Removed,
    Approved,
    Committed,
    Done
}

/// <summary>
/// Priority levels enumeration
/// </summary>
public enum Priority
{
    Critical = 1,
    High = 2,
    Medium = 3,
    Low = 4
}

/// <summary>
/// Extensions for enums to get display names
/// </summary>
public static class EnumExtensions
{
    public static string GetDisplayName(this WorkItemType type) => type switch
    {
        WorkItemType.UserStory => "User Story",
        WorkItemType.TestCase => "Test Case",
        _ => type.ToString()
    };

    public static string GetDisplayName(this Priority priority) => priority switch
    {
        Priority.Critical => "1 - Critical",
        Priority.High => "2 - High", 
        Priority.Medium => "3 - Medium",
        Priority.Low => "4 - Low"
    };

    public static WorkItemType? ParseWorkItemType(string? type) => type?.ToLowerInvariant() switch
    {
        "user story" => WorkItemType.UserStory,
        "task" => WorkItemType.Task,
        "bug" => WorkItemType.Bug,
        "feature" => WorkItemType.Feature,
        "epic" => WorkItemType.Epic,
        "issue" => WorkItemType.Issue,
        "test case" => WorkItemType.TestCase,
        _ => null
    };

    public static WorkItemState? ParseWorkItemState(string? state) => state?.ToLowerInvariant() switch
    {
        "new" => WorkItemState.New,
        "active" => WorkItemState.Active,
        "resolved" => WorkItemState.Resolved,
        "closed" => WorkItemState.Closed,
        "removed" => WorkItemState.Removed,
        "approved" => WorkItemState.Approved,
        "committed" => WorkItemState.Committed,
        "done" => WorkItemState.Done,
        _ => null
    };
}
