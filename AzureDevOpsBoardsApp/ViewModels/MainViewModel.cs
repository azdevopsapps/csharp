using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AzureDevOpsBoardsApp.Models;
using AzureDevOpsBoardsApp.Services;

namespace AzureDevOpsBoardsApp.ViewModels;

/// <summary>
/// Main application ViewModel
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly AzureDevOpsService _azureDevOpsService;
    private readonly SettingsService _settingsService;

    [ObservableProperty]
    private bool _isAuthenticated;

    [ObservableProperty]
    private WorkItemListViewModel? _workItemListViewModel;

    [ObservableProperty]
    private WorkItemDetailViewModel? _workItemDetailViewModel;

    [ObservableProperty]
    private AuthenticationViewModel? _authenticationViewModel;

    [ObservableProperty]
    private string _currentView = "Authentication";

    [ObservableProperty]
    private WorkItem? _selectedWorkItem;

    public MainViewModel(
        AzureDevOpsService azureDevOpsService, 
        SettingsService settingsService,
        WorkItemListViewModel workItemListViewModel,
        WorkItemDetailViewModel workItemDetailViewModel,
        AuthenticationViewModel authenticationViewModel)
    {
        _azureDevOpsService = azureDevOpsService;
        _settingsService = settingsService;
        
        WorkItemListViewModel = workItemListViewModel;
        WorkItemDetailViewModel = workItemDetailViewModel;
        AuthenticationViewModel = authenticationViewModel;

        // Subscribe to authentication state changes
        AuthenticationViewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(AuthenticationViewModel.IsConnected))
            {
                IsAuthenticated = AuthenticationViewModel.IsConnected;
                if (IsAuthenticated)
                {
                    CurrentView = "WorkItems";
                    _ = WorkItemListViewModel.LoadWorkItemsAsync();
                }
                else
                {
                    CurrentView = "Authentication";
                }
            }
        };

        // Subscribe to work item selection
        WorkItemListViewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(WorkItemListViewModel.SelectedWorkItem))
            {
                SelectedWorkItem = WorkItemListViewModel.SelectedWorkItem;
                if (SelectedWorkItem != null)
                {
                    WorkItemDetailViewModel.LoadWorkItem(SelectedWorkItem);
                }
            }
        };

        CheckAuthenticationStatus();
    }

    [RelayCommand]
    private void ShowAuthentication()
    {
        CurrentView = "Authentication";
    }

    [RelayCommand]
    private void ShowWorkItems()
    {
        if (IsAuthenticated)
        {
            CurrentView = "WorkItems";
        }
    }

    [RelayCommand]
    private void ShowSettings()
    {
        CurrentView = "Settings";
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        if (IsAuthenticated && WorkItemListViewModel != null)
        {
            await WorkItemListViewModel.LoadWorkItemsAsync();
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        if (AuthenticationViewModel != null)
        {
            await AuthenticationViewModel.DisconnectAsync();
        }
    }

    private async void CheckAuthenticationStatus()
    {
        try
        {
            var hasCredentials = await _settingsService.HasCredentialsAsync();
            if (hasCredentials)
            {
                // Let the AuthenticationViewModel handle auto-login
                return;
            }
        }
        catch (Exception)
        {
            // If there's an error checking credentials, show authentication
        }
        
        CurrentView = "Authentication";
    }

    partial void OnSelectedWorkItemChanged(WorkItem? value)
    {
        if (value != null && WorkItemDetailViewModel != null)
        {
            WorkItemDetailViewModel.LoadWorkItem(value);
        }
    }
}
