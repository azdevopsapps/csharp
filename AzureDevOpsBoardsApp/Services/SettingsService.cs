using System.Text.Json;
using Windows.Security.Credentials;
using Windows.Storage;
using AzureDevOpsBoardsApp.Models;

namespace AzureDevOpsBoardsApp.Services;

/// <summary>
/// Service for managing application settings and secure credential storage
/// </summary>
public class SettingsService
{
    private const string CredentialResource = "AzureDevOpsBoardsApp";
    private const string SettingsKey = "AppSettings";
    
    private readonly ApplicationDataContainer _localSettings;
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public SettingsService()
    {
        _localSettings = ApplicationData.Current.LocalSettings;
    }

    /// <summary>
    /// Save Azure DevOps credentials securely
    /// </summary>
    public async Task SaveCredentialsAsync(AzureDevOpsConfiguration configuration)
    {
        var vault = new PasswordVault();
        
        // Remove existing credentials
        try
        {
            var existingCredentials = vault.FindAllByResource(CredentialResource);
            foreach (var cred in existingCredentials)
            {
                vault.Remove(cred);
            }
        }
        catch (Exception)
        {
            // No existing credentials to remove
        }
        
        // Save new credentials
        var credentialName = $"{configuration.Organization}_{configuration.Project}";
        var credential = new PasswordCredential(CredentialResource, credentialName, configuration.PersonalAccessToken);
        vault.Add(credential);
        
        // Save non-sensitive configuration
        var settings = await GetSettingsAsync();
        settings = settings with
        {
            AzureDevOps = configuration with { PersonalAccessToken = "" } // Don't store PAT in settings
        };
        await SaveSettingsAsync(settings);
    }

    /// <summary>
    /// Load Azure DevOps credentials securely
    /// </summary>
    public async Task<AzureDevOpsConfiguration?> LoadCredentialsAsync()
    {
        try
        {
            var settings = await GetSettingsAsync();
            if (settings.AzureDevOps == null)
                return null;
                
            var vault = new PasswordVault();
            var credentialName = $"{settings.AzureDevOps.Organization}_{settings.AzureDevOps.Project}";
            
            var credential = vault.Retrieve(CredentialResource, credentialName);
            credential.RetrievePassword();
            
            return settings.AzureDevOps with { PersonalAccessToken = credential.Password };
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Delete stored credentials
    /// </summary>
    public async Task DeleteCredentialsAsync()
    {
        var vault = new PasswordVault();
        
        try
        {
            var existingCredentials = vault.FindAllByResource(CredentialResource);
            foreach (var cred in existingCredentials)
            {
                vault.Remove(cred);
            }
        }
        catch (Exception)
        {
            // No credentials to remove
        }
        
        // Clear settings
        var settings = await GetSettingsAsync();
        settings = settings with { AzureDevOps = null };
        await SaveSettingsAsync(settings);
    }

    /// <summary>
    /// Get application settings
    /// </summary>
    public async Task<AppSettings> GetSettingsAsync()
    {
        try
        {
            if (_localSettings.Values.TryGetValue(SettingsKey, out var settingsJson) && 
                settingsJson is string jsonString)
            {
                var settings = JsonSerializer.Deserialize<AppSettings>(jsonString, JsonOptions);
                return settings ?? new AppSettings();
            }
        }
        catch (Exception)
        {
            // If settings are corrupted, return default
        }
        
        return new AppSettings();
    }

    /// <summary>
    /// Save application settings
    /// </summary>
    public async Task SaveSettingsAsync(AppSettings settings)
    {
        try
        {
            var jsonString = JsonSerializer.Serialize(settings, JsonOptions);
            _localSettings.Values[SettingsKey] = jsonString;
        }
        catch (Exception)
        {
            // Handle serialization error
            throw new InvalidOperationException("Failed to save application settings.");
        }
    }

    /// <summary>
    /// Update a specific setting
    /// </summary>
    public async Task UpdateSettingAsync<T>(Func<AppSettings, AppSettings> updateFunc)
    {
        var settings = await GetSettingsAsync();
        var updatedSettings = updateFunc(settings);
        await SaveSettingsAsync(updatedSettings);
    }

    /// <summary>
    /// Check if credentials are saved
    /// </summary>
    public async Task<bool> HasCredentialsAsync()
    {
        var settings = await GetSettingsAsync();
        return settings.AzureDevOps != null;
    }

    /// <summary>
    /// Clear all application data
    /// </summary>
    public async Task ClearAllDataAsync()
    {
        await DeleteCredentialsAsync();
        _localSettings.Values.Clear();
    }
}
