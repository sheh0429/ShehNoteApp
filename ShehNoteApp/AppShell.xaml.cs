namespace ShehNoteApp;

// Add this line to access your Views folder
using ShehNoteApp.Views;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // This teaches the app how to navigate to your "NotePage"
        Routing.RegisterRoute(nameof(NotePage), typeof(NotePage));
    }
}