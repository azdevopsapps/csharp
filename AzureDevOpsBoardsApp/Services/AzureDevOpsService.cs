using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AzureDevOpsBoardsApp.Models;

namespace AzureDevOpsBoardsApp.Services;

/// <summary>
/// Service for interacting with Azure DevOps REST API
/// </summary>
public class AzureDevOpsService
{
    private readonly HttpClient _httpClient;
    private AzureDevOpsConfiguration? _configuration;
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AzureDevOpsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    /// <summary>
    /// Configure the service with Azure DevOps settings
    /// </summary>
    public void Configure(AzureDevOpsConfiguration configuration)
    {
        _configuration = configuration;
        _httpClient.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Basic", configuration.AuthorizationHeader);
    }

    /// <summary>
    /// Test connection to Azure DevOps
    /// </summary>
    public async Task<bool> TestConnectionAsync(AzureDevOpsConfiguration configuration, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var tempClient = new HttpClient();
            tempClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Basic", configuration.AuthorizationHeader);
            
            var url = $"{configuration.BaseUrl}/{configuration.Project}/_apis/wit/workitems?ids=1&api-version=7.1-preview.3";
            var response = await tempClient.GetAsync(url, cancellationToken);
            
            return response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NotFound;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Get work items by IDs
    /// </summary>
    public async Task<List<WorkItem>> GetWorkItemsAsync(IEnumerable<int> ids, 
        CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        
        var idsString = string.Join(",", ids);
        var url = $"{_configuration!.BaseUrl}/{_configuration.Project}/_apis/wit/workitems" +
                  $"?ids={idsString}&api-version=7.1-preview.3&$expand=relations";
        
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonSerializer.Deserialize<WorkItemsResponse>(content, JsonOptions);
        
        return result?.Value ?? [];
    }

    /// <summary>
    /// Execute a WIQL query to get work items
    /// </summary>
    public async Task<List<WorkItem>> QueryWorkItemsAsync(string wiql, 
        CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        
        var queryUrl = $"{_configuration!.BaseUrl}/{_configuration.Project}/_apis/wit/wiql?api-version=7.1-preview.2";
        
        var queryRequest = new { query = wiql };
        var jsonContent = JsonSerializer.Serialize(queryRequest, JsonOptions);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync(queryUrl, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var queryResult = JsonSerializer.Deserialize<WorkItemQueryResponse>(responseContent, JsonOptions);
        
        if (queryResult?.WorkItems?.Count > 0)
        {
            var ids = queryResult.WorkItems.Select(wi => wi.Id);
            return await GetWorkItemsAsync(ids, cancellationToken);
        }
        
        return [];
    }

    /// <summary>
    /// Get work items based on filter criteria
    /// </summary>
    public async Task<List<WorkItem>> GetFilteredWorkItemsAsync(WorkItemFilter filter, 
        CancellationToken cancellationToken = default)
    {
        var wiqlBuilder = new StringBuilder("SELECT [System.Id], [System.Title], [System.State], [System.AssignedTo] FROM workitems WHERE [System.TeamProject] = @project");
        
        if (filter.State.HasValue)
            wiqlBuilder.Append($" AND [System.State] = '{filter.State}'");
            
        if (filter.Type.HasValue)
            wiqlBuilder.Append($" AND [System.WorkItemType] = '{filter.Type.Value.GetDisplayName()}'");
            
        if (!string.IsNullOrEmpty(filter.AssignedTo))
            wiqlBuilder.Append($" AND [System.AssignedTo] = '{filter.AssignedTo}'");
            
        if (!string.IsNullOrEmpty(filter.AreaPath))
            wiqlBuilder.Append($" AND [System.AreaPath] UNDER '{filter.AreaPath}'");
            
        if (!string.IsNullOrEmpty(filter.IterationPath))
            wiqlBuilder.Append($" AND [System.IterationPath] UNDER '{filter.IterationPath}'");
            
        if (filter.Priority.HasValue)
            wiqlBuilder.Append($" AND [Microsoft.VSTS.Common.Priority] = {(int)filter.Priority.Value}");
            
        if (filter.CreatedAfter.HasValue)
            wiqlBuilder.Append($" AND [System.CreatedDate] >= '{filter.CreatedAfter:yyyy-MM-dd}'");
            
        if (filter.ChangedAfter.HasValue)
            wiqlBuilder.Append($" AND [System.ChangedDate] >= '{filter.ChangedAfter:yyyy-MM-dd}'");
            
        if (!string.IsNullOrEmpty(filter.SearchText))
            wiqlBuilder.Append($" AND [System.Title] CONTAINS '{filter.SearchText}'");
            
        if (filter.Tags?.Count > 0)
        {
            var tagConditions = filter.Tags.Select(tag => $"[System.Tags] CONTAINS '{tag}'");
            wiqlBuilder.Append($" AND ({string.Join(" OR ", tagConditions)})");
        }
        
        wiqlBuilder.Append(" ORDER BY [System.ChangedDate] DESC");
        
        return await QueryWorkItemsAsync(wiqlBuilder.ToString(), cancellationToken);
    }

    /// <summary>
    /// Create a new work item
    /// </summary>
    public async Task<WorkItem> CreateWorkItemAsync(WorkItemRequest request, 
        CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        
        var url = $"{_configuration!.BaseUrl}/{_configuration.Project}/_apis/wit/workitems/${request.Type.GetDisplayName()}?api-version=7.1-preview.3";
        
        var operations = new List<WorkItemUpdateOperation>
        {
            WorkItemUpdateOperation.Add("System.Title", request.Title)
        };
        
        if (!string.IsNullOrEmpty(request.Description))
            operations.Add(WorkItemUpdateOperation.Add("System.Description", request.Description));
            
        if (!string.IsNullOrEmpty(request.AssignedTo))
            operations.Add(WorkItemUpdateOperation.Add("System.AssignedTo", request.AssignedTo));
            
        if (request.Priority.HasValue)
            operations.Add(WorkItemUpdateOperation.Add("Microsoft.VSTS.Common.Priority", (int)request.Priority.Value));
            
        if (request.State.HasValue)
            operations.Add(WorkItemUpdateOperation.Add("System.State", request.State.ToString()));
            
        if (!string.IsNullOrEmpty(request.AreaPath))
            operations.Add(WorkItemUpdateOperation.Add("System.AreaPath", request.AreaPath));
            
        if (!string.IsNullOrEmpty(request.IterationPath))
            operations.Add(WorkItemUpdateOperation.Add("System.IterationPath", request.IterationPath));
            
        if (!string.IsNullOrEmpty(request.Tags))
            operations.Add(WorkItemUpdateOperation.Add("System.Tags", request.Tags));
            
        if (request.StoryPoints.HasValue)
            operations.Add(WorkItemUpdateOperation.Add("Microsoft.VSTS.Scheduling.StoryPoints", request.StoryPoints.Value));
            
        if (request.RemainingWork.HasValue)
            operations.Add(WorkItemUpdateOperation.Add("Microsoft.VSTS.Scheduling.RemainingWork", request.RemainingWork.Value));
            
        if (!string.IsNullOrEmpty(request.AcceptanceCriteria))
            operations.Add(WorkItemUpdateOperation.Add("Microsoft.VSTS.Common.AcceptanceCriteria", request.AcceptanceCriteria));
        
        var jsonContent = JsonSerializer.Serialize(operations, JsonOptions);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json-patch+json");
        
        var response = await _httpClient.PostAsync(url, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var workItem = JsonSerializer.Deserialize<WorkItem>(responseContent, JsonOptions);
        
        return workItem!;
    }

    /// <summary>
    /// Update an existing work item
    /// </summary>
    public async Task<WorkItem> UpdateWorkItemAsync(int id, List<WorkItemUpdateOperation> operations, 
        CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        
        var url = $"{_configuration!.BaseUrl}/{_configuration.Project}/_apis/wit/workitems/{id}?api-version=7.1-preview.3";
        
        var jsonContent = JsonSerializer.Serialize(operations, JsonOptions);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json-patch+json");
        
        var request = new HttpRequestMessage(HttpMethod.Patch, url) { Content = content };
        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var workItem = JsonSerializer.Deserialize<WorkItem>(responseContent, JsonOptions);
        
        return workItem!;
    }

    /// <summary>
    /// Get my assigned work items
    /// </summary>
    public async Task<List<WorkItem>> GetMyWorkItemsAsync(CancellationToken cancellationToken = default)
    {
        var wiql = """
            SELECT [System.Id], [System.Title], [System.State], [System.AssignedTo]
            FROM workitems
            WHERE [System.TeamProject] = @project
            AND [System.AssignedTo] = @me
            AND [System.State] <> 'Closed'
            AND [System.State] <> 'Removed'
            ORDER BY [System.ChangedDate] DESC
            """;
            
        return await QueryWorkItemsAsync(wiql, cancellationToken);
    }

    /// <summary>
    /// Get recently changed work items
    /// </summary>
    public async Task<List<WorkItem>> GetRecentWorkItemsAsync(int days = 7, 
        CancellationToken cancellationToken = default)
    {
        var cutoffDate = DateTime.Today.AddDays(-days);
        var filter = new WorkItemFilter { ChangedAfter = cutoffDate };
        return await GetFilteredWorkItemsAsync(filter, cancellationToken);
    }

    private void EnsureConfigured()
    {
        if (_configuration == null)
            throw new InvalidOperationException("Azure DevOps service is not configured. Call Configure() first.");
    }
}
