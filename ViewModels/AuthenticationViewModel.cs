using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AzureDevOpsBoardsApp.Models;
using AzureDevOpsBoardsApp.Services;

namespace AzureDevOpsBoardsApp.ViewModels;

/// <summary>
/// ViewModel for authentication and connection to Azure DevOps
/// </summary>
public partial class AuthenticationViewModel : ObservableObject
{
    private readonly AzureDevOpsService _azureDevOpsService;
    private readonly SettingsService _settingsService;

    [ObservableProperty]
    private string _organization = string.Empty;

    [ObservableProperty]
    private string _project = string.Empty;

    [ObservableProperty]
    private string _personalAccessToken = string.Empty;

    [ObservableProperty]
    private bool _rememberCredentials = true;

    [ObservableProperty]
    private bool _isConnecting;

    [ObservableProperty]
    private bool _isConnected;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public AuthenticationViewModel(AzureDevOpsService azureDevOpsService, SettingsService settingsService)
    {
        _azureDevOpsService = azureDevOpsService;
        _settingsService = settingsService;
        
        LoadSavedCredentials();
    }

    [RelayCommand]
    private async Task ConnectAsync()
    {
        if (string.IsNullOrWhiteSpace(Organization) || 
            string.IsNullOrWhiteSpace(Project) || 
            string.IsNullOrWhiteSpace(PersonalAccessToken))
        {
            ErrorMessage = "Please fill in all required fields.";
            return;
        }

        IsConnecting = true;
        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var configuration = new AzureDevOpsConfiguration
            {
                Organization = Organization.Trim(),
                Project = Project.Trim(),
                PersonalAccessToken = PersonalAccessToken.Trim()
            };

            // Test the connection
            var isValid = await _azureDevOpsService.TestConnectionAsync(configuration);
            
            if (isValid)
            {
                // Configure the service
                _azureDevOpsService.Configure(configuration);
                
                // Save credentials if requested
                if (RememberCredentials)
                {
                    await _settingsService.SaveCredentialsAsync(configuration);
                }
                
                IsConnected = true;
                SuccessMessage = "Successfully connected to Azure DevOps!";
                
                // Clear the form
                PersonalAccessToken = string.Empty;
            }
            else
            {
                ErrorMessage = "Failed to connect to Azure DevOps. Please check your credentials and try again.";
                IsConnected = false;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Connection failed: {ex.Message}";
            IsConnected = false;
        }
        finally
        {
            IsConnecting = false;
        }
    }

    [RelayCommand]
    private async Task DisconnectAsync()
    {
        if (!RememberCredentials)
        {
            await _settingsService.DeleteCredentialsAsync();
        }
        
        IsConnected = false;
        SuccessMessage = null;
        ErrorMessage = null;
        
        // Clear sensitive fields
        PersonalAccessToken = string.Empty;
    }

    [RelayCommand]
    private void ClearForm()
    {
        Organization = string.Empty;
        Project = string.Empty;
        PersonalAccessToken = string.Empty;
        ErrorMessage = null;
        SuccessMessage = null;
    }

    [RelayCommand]
    private async Task ForgetCredentialsAsync()
    {
        await _settingsService.DeleteCredentialsAsync();
        ClearForm();
        IsConnected = false;
        SuccessMessage = "Credentials have been removed.";
    }

    private async void LoadSavedCredentials()
    {
        try
        {
            var savedConfig = await _settingsService.LoadCredentialsAsync();
            if (savedConfig != null)
            {
                Organization = savedConfig.Organization;
                Project = savedConfig.Project;
                PersonalAccessToken = savedConfig.PersonalAccessToken;
                
                // Auto-connect with saved credentials
                await ConnectAsync();
            }
        }
        catch (Exception)
        {
            // Ignore errors when loading saved credentials
        }
    }

    partial void OnOrganizationChanged(string value)
    {
        ClearMessages();
    }

    partial void OnProjectChanged(string value)
    {
        ClearMessages();
    }

    partial void OnPersonalAccessTokenChanged(string value)
    {
        ClearMessages();
    }

    private void ClearMessages()
    {
        ErrorMessage = null;
        SuccessMessage = null;
    }
}
