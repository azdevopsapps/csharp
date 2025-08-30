using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AzureDevOpsBoardsApp.Models;
using AzureDevOpsBoardsApp.Services;

namespace AzureDevOpsBoardsApp.ViewModels;

/// <summary>
/// ViewModel for managing the list of work items
/// </summary>
public partial class WorkItemListViewModel : ObservableObject
{
    private readonly AzureDevOpsService _azureDevOpsService;

    [ObservableProperty]
    private ObservableCollection<WorkItem> _workItems = [];

    [ObservableProperty]
    private ObservableCollection<WorkItem> _filteredWorkItems = [];

    [ObservableProperty]
    private WorkItem? _selectedWorkItem;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private WorkItemState? _selectedState;

    [ObservableProperty]
    private WorkItemType? _selectedType;

    [ObservableProperty]
    private string? _selectedAssignee;

    [ObservableProperty]
    private string _selectedView = "MyItems";

    public ObservableCollection<string> ViewOptions { get; } = 
    [
        "MyItems",
        "Recent", 
        "AllActive",
        "AllItems"
    ];

    public ObservableCollection<WorkItemState?> StateFilterOptions { get; } =
    [
        null, // All states
        WorkItemState.New,
        WorkItemState.Active,
        WorkItemState.Resolved,
        WorkItemState.Closed
    ];

    public ObservableCollection<WorkItemType?> TypeFilterOptions { get; } =
    [
        null, // All types
        WorkItemType.UserStory,
        WorkItemType.Task,
        WorkItemType.Bug,
        WorkItemType.Feature,
        WorkItemType.Epic
    ];

    public WorkItemListViewModel(AzureDevOpsService azureDevOpsService)
    {
        _azureDevOpsService = azureDevOpsService;
    }

    [RelayCommand]
    public async Task LoadWorkItemsAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            List<WorkItem> items = SelectedView switch
            {
                "MyItems" => await _azureDevOpsService.GetMyWorkItemsAsync(),
                "Recent" => await _azureDevOpsService.GetRecentWorkItemsAsync(7),
                "AllActive" => await _azureDevOpsService.GetFilteredWorkItemsAsync(new WorkItemFilter 
                { 
                    State = WorkItemState.Active 
                }),
                "AllItems" => await _azureDevOpsService.GetFilteredWorkItemsAsync(new WorkItemFilter()),
                _ => await _azureDevOpsService.GetMyWorkItemsAsync()
            };

            WorkItems.Clear();
            foreach (var item in items)
            {
                WorkItems.Add(item);
            }

            ApplyFilters();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load work items: {ex.Message}";
            WorkItems.Clear();
            FilteredWorkItems.Clear();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ApplyFilters()
    {
        var filtered = WorkItems.AsEnumerable();

        // Apply text search
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var searchLower = SearchText.ToLowerInvariant();
            filtered = filtered.Where(wi => 
                wi.Fields.Title?.ToLowerInvariant().Contains(searchLower) == true ||
                wi.Fields.Description?.ToLowerInvariant().Contains(searchLower) == true ||
                wi.Fields.AssignedTo?.DisplayName?.ToLowerInvariant().Contains(searchLower) == true);
        }

        // Apply state filter
        if (SelectedState.HasValue)
        {
            filtered = filtered.Where(wi => 
                EnumExtensions.ParseWorkItemState(wi.Fields.State) == SelectedState.Value);
        }

        // Apply type filter
        if (SelectedType.HasValue)
        {
            filtered = filtered.Where(wi => 
                EnumExtensions.ParseWorkItemType(wi.Fields.WorkItemType) == SelectedType.Value);
        }

        // Apply assignee filter
        if (!string.IsNullOrWhiteSpace(SelectedAssignee))
        {
            filtered = filtered.Where(wi => 
                wi.Fields.AssignedTo?.DisplayName?.Contains(SelectedAssignee, StringComparison.OrdinalIgnoreCase) == true);
        }

        FilteredWorkItems.Clear();
        foreach (var item in filtered.OrderByDescending(wi => wi.Fields.ChangedDate))
        {
            FilteredWorkItems.Add(item);
        }
    }

    [RelayCommand]
    private void ClearFilters()
    {
        SearchText = string.Empty;
        SelectedState = null;
        SelectedType = null;
        SelectedAssignee = null;
        ApplyFilters();
    }

    [RelayCommand]
    private void SelectWorkItem(WorkItem? workItem)
    {
        SelectedWorkItem = workItem;
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadWorkItemsAsync();
    }

    [RelayCommand]
    private async Task ChangeViewAsync(string view)
    {
        if (SelectedView != view)
        {
            SelectedView = view;
            await LoadWorkItemsAsync();
        }
    }

    // Property change handlers for automatic filtering
    partial void OnSearchTextChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnSelectedStateChanged(WorkItemState? value)
    {
        ApplyFilters();
    }

    partial void OnSelectedTypeChanged(WorkItemType? value)
    {
        ApplyFilters();
    }

    partial void OnSelectedAssigneeChanged(string? value)
    {
        ApplyFilters();
    }

    public string GetWorkItemTypeIcon(string? type) => type?.ToLowerInvariant() switch
    {
        "user story" => "📖",
        "task" => "✅",
        "bug" => "🐛", 
        "feature" => "⭐",
        "epic" => "👑",
        "issue" => "❗",
        "test case" => "🧪",
        _ => "📄"
    };

    public string GetStateIcon(string? state) => state?.ToLowerInvariant() switch
    {
        "new" => "🆕",
        "active" => "🔄",
        "resolved" => "✅",
        "closed" => "✅",
        "removed" => "❌",
        "approved" => "👍",
        "committed" => "📋",
        "done" => "✅",
        _ => "❓"
    };

    public string GetPriorityText(int? priority) => priority switch
    {
        1 => "Critical",
        2 => "High",
        3 => "Medium", 
        4 => "Low",
        _ => "Unset"
    };
}
