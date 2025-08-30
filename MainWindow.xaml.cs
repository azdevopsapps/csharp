using Microsoft.UI.Xaml;
using AzureDevOpsBoardsApp.Views;

namespace AzureDevOpsBoardsApp;

/// <summary>
/// Main application window
/// </summary>
public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        this.InitializeComponent();
        
        // Navigate to the main page
        MainContentFrame.Navigate(typeof(MainPage));
    }
}
