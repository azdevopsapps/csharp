namespace AzureDevOpsBoardsApp.Models;

/// <summary>
/// Configuration for connecting to Azure DevOps
/// </summary>
public record AzureDevOpsConfiguration
{
    public required string Organization { get; init; }
    public required string Project { get; init; }
    public required string PersonalAccessToken { get; init; }
    
    public string BaseUrl => $"https://dev.azure.com/{Organization}";
    
    public string AuthorizationHeader => 
        Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($":{PersonalAccessToken}"));
}

/// <summary>
/// Application settings
/// </summary>
public record AppSettings
{
    public AzureDevOpsConfiguration? AzureDevOps { get; init; }
    public bool RememberCredentials { get; init; } = true;
    public string? DefaultWorkItemView { get; init; } = "MyItems";
    public int RefreshIntervalMinutes { get; init; } = 5;
    public bool ShowNotifications { get; init; } = true;
    public string Theme { get; init; } = "Default";
}

/// <summary>
/// Filter options for work items
/// </summary>
public record WorkItemFilter
{
    public string? AssignedTo { get; init; }
    public WorkItemState? State { get; init; }
    public WorkItemType? Type { get; init; }
    public string? AreaPath { get; init; }
    public string? IterationPath { get; init; }
    public string? SearchText { get; init; }
    public Priority? Priority { get; init; }
    public DateTime? CreatedAfter { get; init; }
    public DateTime? ChangedAfter { get; init; }
    public List<string>? Tags { get; init; }
}

/// <summary>
/// Create/Update work item request
/// </summary>
public record WorkItemRequest
{
    public required WorkItemType Type { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public string? AssignedTo { get; init; }
    public Priority? Priority { get; init; }
    public WorkItemState? State { get; init; }
    public string? AreaPath { get; init; }
    public string? IterationPath { get; init; }
    public string? Tags { get; init; }
    public double? StoryPoints { get; init; }
    public double? RemainingWork { get; init; }
    public string? AcceptanceCriteria { get; init; }
}

/// <summary>
/// Work item update operation for patch requests
/// </summary>
public record WorkItemUpdateOperation
{
    public required string Op { get; init; } = "replace";
    public required string Path { get; init; }
    public required object Value { get; init; }
    
    public static WorkItemUpdateOperation Replace(string field, object value) =>
        new() { Op = "replace", Path = $"/fields/{field}", Value = value };
    
    public static WorkItemUpdateOperation Add(string field, object value) =>
        new() { Op = "add", Path = $"/fields/{field}", Value = value };
    
    public static WorkItemUpdateOperation Remove(string field) =>
        new() { Op = "remove", Path = $"/fields/{field}", Value = "" };
}
