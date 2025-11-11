namespace ShehNoteApp.Views;

public partial class AllNotesPage : ContentPage
{
    public AllNotesPage()
    {
        InitializeComponent();
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        // This makes sure no item stays selected when you return to the page
        notesCollection.SelectedItem = null;
    }
}