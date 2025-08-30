# Azure DevOps Boards - Modern C# Windows App

A modern .NET 9 WinUI 3 application for managing Azure DevOps Boards work items with full async/await patterns and MVVM architecture.

## Features

- 🔒 **Secure Authentication**: Personal Access Token-based authentication with Windows Credential Manager
- 🚀 **Modern .NET 9**: Built with the latest C# language features and async patterns
- 📱 **WinUI 3**: Beautiful native Windows interface with Fluent Design
- 🔄 **Real-time Updates**: Live work item management with Azure DevOps REST API
- 🎯 **Work Item Management**: Create, read, update work items (User Stories, Tasks, Bugs, etc.)
- 🔍 **Advanced Filtering**: Filter by state, type, assignee with real-time search
- 📊 **Rich Detail Views**: Comprehensive work item information and editing capabilities
- 🏗️ **MVVM Architecture**: Clean separation using CommunityToolkit.Mvvm
- 💉 **Dependency Injection**: Modern DI container with Microsoft.Extensions

## Architecture

### Modern C# Features
- **Records**: Immutable data models with modern syntax
- **Pattern Matching**: Enhanced switch expressions and patterns
- **Nullable Reference Types**: Compile-time null safety
- **Global Using**: Simplified namespace imports
- **File-Scoped Namespaces**: Cleaner code organization

### Technology Stack
- **.NET 9.0**: Latest .NET runtime and APIs
- **WinUI 3**: Modern native Windows UI framework
- **CommunityToolkit.Mvvm**: Source generators for MVVM patterns
- **Microsoft.Extensions**: Dependency injection and hosting
- **System.Text.Json**: High-performance JSON serialization

### Core Components

#### Models (Records)
- `WorkItem`: Core work item data structure using records
- `AzureDevOpsConfiguration`: Authentication and connection settings
- `WorkItemFilter`: Type-safe filtering options

#### Services
- `AzureDevOpsService`: Azure DevOps REST API client with HttpClient
- `SettingsService`: Secure credential management with Windows Credential Manager

#### ViewModels (Source Generated MVVM)
- `MainViewModel`: Application navigation and state
- `AuthenticationViewModel`: Secure login and connection management
- `WorkItemListViewModel`: Work item collection with filtering
- `WorkItemDetailViewModel`: Individual work item editing

#### Views (WinUI 3 XAML)
- `MainPage`: Navigation and layout
- `AuthenticationPage`: Secure login interface
- `WorkItemsPage`: List and detail views
- `WorkItemDetailPage`: Comprehensive editing interface

## Requirements

- Windows 10 version 1809 (build 17763) or later
- .NET 9.0 Runtime
- Visual Studio 2022 17.8+ or VS Code with C# Dev Kit

## Installation

1. Clone the repository:
```bash
git clone https://github.com/azdevopsapps/csharp.git
cd csharp/AzureDevOpsBoardsApp
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

4. Run the application:
```bash
dotnet run
```

## Development Setup

### Prerequisites
- Install .NET 9.0 SDK
- Install Windows App SDK
- Enable Developer Mode in Windows Settings

### Building from Source
```bash
# Restore packages
dotnet restore

# Build solution
dotnet build --configuration Release

# Run application
dotnet run --project AzureDevOpsBoardsApp.csproj
```

### Package for Distribution
```bash
# Create self-contained deployment
dotnet publish -c Release -r win-x64 --self-contained

# Create MSIX package (requires MSIX packaging project)
msbuild AzureDevOpsBoardsApp.sln /p:Configuration=Release /p:Platform=x64 /p:GenerateAppxPackageOnBuild=true
```

## Configuration

1. **Azure DevOps Setup**:
   - Create a Personal Access Token (PAT) in Azure DevOps
   - Grant necessary permissions: Work Items (Read & Write)

2. **App Configuration**:
   - Launch the application
   - Enter your organization name (e.g., "mycompany" for dev.azure.com/mycompany)
   - Enter your project name
   - Enter your Personal Access Token
   - Credentials are securely stored in Windows Credential Manager

## API Coverage

### Implemented Features
- ✅ Work item retrieval (individual and batch)
- ✅ Work item queries (WIQL)
- ✅ Work item creation
- ✅ Work item updates
- ✅ Filtering by state, type, assignee
- ✅ Search functionality
- ✅ Secure credential storage

### Azure DevOps REST API Endpoints Used
- `GET /_apis/wit/workitems` - Retrieve work items
- `POST /_apis/wit/wiql` - Execute work item queries
- `POST /_apis/wit/workitems/$type` - Create work items
- `PATCH /_apis/wit/workitems/{id}` - Update work items

## Project Structure
```
AzureDevOpsBoardsApp/
├── Models/                    # Data models using records
│   ├── WorkItem.cs           # Core work item types
│   └── Configuration.cs      # App configuration
├── Services/                  # Business logic services
│   ├── AzureDevOpsService.cs # API client
│   └── SettingsService.cs    # Settings management
├── ViewModels/               # MVVM view models
│   ├── MainViewModel.cs      # App navigation
│   ├── AuthenticationViewModel.cs
│   ├── WorkItemListViewModel.cs
│   └── WorkItemDetailViewModel.cs
├── Views/                    # WinUI 3 XAML views
│   ├── MainPage.xaml
│   ├── AuthenticationPage.xaml
│   └── WorkItemsPage.xaml
├── Assets/                   # Application assets
├── App.xaml                  # Application definition
├── MainWindow.xaml           # Main window
└── Package.appxmanifest      # App manifest
```

## Modern C# Patterns Used

### Records for Data Models
```csharp
public record WorkItem
{
    [JsonPropertyName("id")]
    public int Id { get; init; }
    
    [JsonPropertyName("fields")]
    public WorkItemFields Fields { get; init; } = new();
}
```

### Source Generated MVVM
```csharp
public partial class AuthenticationViewModel : ObservableObject
{
    [ObservableProperty]
    private string _organization = string.Empty;
    
    [RelayCommand]
    private async Task ConnectAsync() { /* ... */ }
}
```

### Modern Async Patterns
```csharp
public async Task<List<WorkItem>> GetWorkItemsAsync(
    IEnumerable<int> ids, 
    CancellationToken cancellationToken = default)
{
    // Modern async implementation
}
```

## Security

- 🔐 Personal Access Tokens stored securely in Windows Credential Manager
- 🛡️ TLS/HTTPS for all API communications
- 🔒 No credentials stored in plain text or app settings
- 🚫 Automatic credential cleanup on logout

## Contributing

1. Fork the repository
2. Create a feature branch
3. Ensure .NET 9 compatibility and modern C# patterns
4. Add tests for new functionality
5. Submit a pull request

## License

MIT License - see LICENSE file for details

## Related Projects

- [Azure DevOps Boards - Swift 6 macOS App](../swift/README.md)
