using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AzureDevOpsBoardsApp.Models;
using AzureDevOpsBoardsApp.Services;

namespace AzureDevOpsBoardsApp.ViewModels;

/// <summary>
/// ViewModel for displaying and editing work item details
/// </summary>
public partial class WorkItemDetailViewModel : ObservableObject
{
    private readonly AzureDevOpsService _azureDevOpsService;

    [ObservableProperty]
    private WorkItem? _workItem;

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private bool _isSaving;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    // Editable properties
    [ObservableProperty]
    private string _editTitle = string.Empty;

    [ObservableProperty]
    private string _editDescription = string.Empty;

    [ObservableProperty]
    private string _editAssignedTo = string.Empty;

    [ObservableProperty]
    private WorkItemState? _editState;

    [ObservableProperty]
    private Priority? _editPriority;

    [ObservableProperty]
    private string _editAreaPath = string.Empty;

    [ObservableProperty]
    private string _editIterationPath = string.Empty;

    [ObservableProperty]
    private string _editTags = string.Empty;

    [ObservableProperty]
    private double? _editStoryPoints;

    [ObservableProperty]
    private double? _editRemainingWork;

    [ObservableProperty]
    private string _editAcceptanceCriteria = string.Empty;

    public WorkItemDetailViewModel(AzureDevOpsService azureDevOpsService)
    {
        _azureDevOpsService = azureDevOpsService;
    }

    public void LoadWorkItem(WorkItem workItem)
    {
        WorkItem = workItem;
        LoadEditableFields();
        IsEditing = false;
        ClearMessages();
    }

    [RelayCommand]
    private void StartEditing()
    {
        if (WorkItem == null) return;
        
        LoadEditableFields();
        IsEditing = true;
        ClearMessages();
    }

    [RelayCommand]
    private void CancelEditing()
    {
        IsEditing = false;
        LoadEditableFields(); // Reset to original values
        ClearMessages();
    }

    [RelayCommand]
    private async Task SaveChangesAsync()
    {
        if (WorkItem == null || IsSaving) return;

        IsSaving = true;
        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var operations = new List<WorkItemUpdateOperation>();

            // Check for changes and create update operations
            if (EditTitle != WorkItem.Fields.Title)
                operations.Add(WorkItemUpdateOperation.Replace("System.Title", EditTitle));

            if (EditDescription != WorkItem.Fields.Description)
                operations.Add(WorkItemUpdateOperation.Replace("System.Description", EditDescription ?? string.Empty));

            if (EditAssignedTo != WorkItem.Fields.AssignedTo?.DisplayName)
                operations.Add(WorkItemUpdateOperation.Replace("System.AssignedTo", EditAssignedTo ?? string.Empty));

            if (EditState.HasValue && EditState.ToString() != WorkItem.Fields.State)
                operations.Add(WorkItemUpdateOperation.Replace("System.State", EditState.ToString()!));

            if (EditPriority.HasValue && (int)EditPriority.Value != WorkItem.Fields.Priority)
                operations.Add(WorkItemUpdateOperation.Replace("Microsoft.VSTS.Common.Priority", (int)EditPriority.Value));

            if (EditAreaPath != WorkItem.Fields.AreaPath)
                operations.Add(WorkItemUpdateOperation.Replace("System.AreaPath", EditAreaPath ?? string.Empty));

            if (EditIterationPath != WorkItem.Fields.IterationPath)
                operations.Add(WorkItemUpdateOperation.Replace("System.IterationPath", EditIterationPath ?? string.Empty));

            if (EditTags != WorkItem.Fields.Tags)
                operations.Add(WorkItemUpdateOperation.Replace("System.Tags", EditTags ?? string.Empty));

            if (EditStoryPoints != WorkItem.Fields.StoryPoints)
                operations.Add(WorkItemUpdateOperation.Replace("Microsoft.VSTS.Scheduling.StoryPoints", EditStoryPoints ?? 0));

            if (EditRemainingWork != WorkItem.Fields.RemainingWork)
                operations.Add(WorkItemUpdateOperation.Replace("Microsoft.VSTS.Scheduling.RemainingWork", EditRemainingWork ?? 0));

            if (EditAcceptanceCriteria != WorkItem.Fields.AcceptanceCriteria)
                operations.Add(WorkItemUpdateOperation.Replace("Microsoft.VSTS.Common.AcceptanceCriteria", EditAcceptanceCriteria ?? string.Empty));

            if (operations.Count > 0)
            {
                var updatedWorkItem = await _azureDevOpsService.UpdateWorkItemAsync(WorkItem.Id, operations);
                WorkItem = updatedWorkItem;
                SuccessMessage = "Work item updated successfully!";
            }
            else
            {
                SuccessMessage = "No changes to save.";
            }

            IsEditing = false;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to save changes: {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand]
    private async Task RefreshWorkItemAsync()
    {
        if (WorkItem == null) return;

        try
        {
            var refreshedItems = await _azureDevOpsService.GetWorkItemsAsync([WorkItem.Id]);
            if (refreshedItems.Count > 0)
            {
                WorkItem = refreshedItems[0];
                LoadEditableFields();
                SuccessMessage = "Work item refreshed successfully!";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to refresh work item: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task ChangeStateAsync(WorkItemState newState)
    {
        if (WorkItem == null || IsSaving) return;

        if (EnumExtensions.ParseWorkItemState(WorkItem.Fields.State) == newState)
            return; // Already in this state

        IsSaving = true;
        ErrorMessage = null;

        try
        {
            var operations = new List<WorkItemUpdateOperation>
            {
                WorkItemUpdateOperation.Replace("System.State", newState.ToString())
            };

            var updatedWorkItem = await _azureDevOpsService.UpdateWorkItemAsync(WorkItem.Id, operations);
            WorkItem = updatedWorkItem;
            LoadEditableFields();
            SuccessMessage = $"Work item state changed to {newState}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to change state: {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    private void LoadEditableFields()
    {
        if (WorkItem == null) return;

        EditTitle = WorkItem.Fields.Title ?? string.Empty;
        EditDescription = WorkItem.Fields.Description ?? string.Empty;
        EditAssignedTo = WorkItem.Fields.AssignedTo?.DisplayName ?? string.Empty;
        EditState = EnumExtensions.ParseWorkItemState(WorkItem.Fields.State);
        EditPriority = WorkItem.Fields.Priority.HasValue ? (Priority)WorkItem.Fields.Priority.Value : null;
        EditAreaPath = WorkItem.Fields.AreaPath ?? string.Empty;
        EditIterationPath = WorkItem.Fields.IterationPath ?? string.Empty;
        EditTags = WorkItem.Fields.Tags ?? string.Empty;
        EditStoryPoints = WorkItem.Fields.StoryPoints;
        EditRemainingWork = WorkItem.Fields.RemainingWork;
        EditAcceptanceCriteria = WorkItem.Fields.AcceptanceCriteria ?? string.Empty;
    }

    private void ClearMessages()
    {
        ErrorMessage = null;
        SuccessMessage = null;
    }

    // Computed properties for display
    public string FormattedCreatedDate => WorkItem?.Fields.CreatedDate?.ToString("MMM dd, yyyy 'at' h:mm tt") ?? "Unknown";
    public string FormattedChangedDate => WorkItem?.Fields.ChangedDate?.ToString("MMM dd, yyyy 'at' h:mm tt") ?? "Unknown";
    public string WorkItemTypeIcon => GetWorkItemTypeIcon(WorkItem?.Fields.WorkItemType);
    public string StateIcon => GetStateIcon(WorkItem?.Fields.State);
    public string PriorityText => GetPriorityText(WorkItem?.Fields.Priority);
    public string AssignedToText => WorkItem?.Fields.AssignedTo?.DisplayName ?? "Unassigned";

    private static string GetWorkItemTypeIcon(string? type) => type?.ToLowerInvariant() switch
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

    private static string GetStateIcon(string? state) => state?.ToLowerInvariant() switch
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

    private static string GetPriorityText(int? priority) => priority switch
    {
        1 => "Critical",
        2 => "High",
        3 => "Medium",
        4 => "Low",
        _ => "Unset"
    };
}
