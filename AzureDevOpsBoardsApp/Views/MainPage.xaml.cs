using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using AzureDevOpsBoardsApp.ViewModels;

namespace AzureDevOpsBoardsApp.Views;

/// <summary>
/// Main application page with navigation
/// </summary>
public sealed partial class MainPage : Page
{
    public MainViewModel ViewModel { get; }

    public MainPage()
    {
        this.InitializeComponent();
        
        // Get ViewModel from App's dependency injection
        ViewModel = ((App)Application.Current).GetService<MainViewModel>();
        this.DataContext = ViewModel;
        
        // Subscribe to view changes
        ViewModel.PropertyChanged += ViewModel_PropertyChanged;
        
        // Navigate to initial view
        NavigateToCurrentView();
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.CurrentView))
        {
            NavigateToCurrentView();
        }
    }

    private void NavigateToCurrentView()
    {
        var targetPage = ViewModel.CurrentView switch
        {
            "Authentication" => typeof(AuthenticationPage),
            "WorkItems" => typeof(WorkItemsPage),
            "MyItems" => typeof(WorkItemsPage),
            "Recent" => typeof(WorkItemsPage),
            _ => typeof(AuthenticationPage)
        };

        if (ContentFrame.Content?.GetType() != targetPage)
        {
            ContentFrame.Navigate(targetPage);
        }
    }

    private void MainNavigation_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item && item.Tag is string tag)
        {
            switch (tag)
            {
                case "Authentication":
                    ViewModel.ShowAuthenticationCommand.Execute(null);
                    break;
                case "WorkItems":
                    ViewModel.ShowWorkItemsCommand.Execute(null);
                    break;
                case "MyItems":
                    if (ViewModel.WorkItemListViewModel != null)
                    {
                        ViewModel.WorkItemListViewModel.ChangeViewCommand.Execute("MyItems");
                    }
                    ViewModel.ShowWorkItemsCommand.Execute(null);
                    break;
                case "Recent":
                    if (ViewModel.WorkItemListViewModel != null)
                    {
                        ViewModel.WorkItemListViewModel.ChangeViewCommand.Execute("Recent");
                    }
                    ViewModel.ShowWorkItemsCommand.Execute(null);
                    break;
            }
        }
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        await ViewModel.RefreshCommand.ExecuteAsync(null);
    }

    private async void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        await ViewModel.LogoutCommand.ExecuteAsync(null);
    }
}
