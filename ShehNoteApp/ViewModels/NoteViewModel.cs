using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Input;

namespace ShehNoteApp.ViewModels
{
    internal class NoteViewModel : ObservableObject, IQueryAttributable
    {
        private Models.Notes _note;

        public string Text
        {
            get => _note.Text;
            set
            {
                if (_note.Text != value)
                {
                    _note.Text = value;
                    OnPropertyChanged();
                    // NEW FEATURE: Tell the UI the character count changed
                    OnPropertyChanged(nameof(CharCountDisplay));
                }
            }
        }

        public DateTime Date => _note.Date;

        public string Identifier => _note.Filename;

        // NEW FEATURE: A property to display the character count
        public string CharCountDisplay => $"Characters: {Text?.Length ?? 0}";

        public ICommand SaveCommand { get; private set; }
        public ICommand DeleteCommand { get; private set; }


        public NoteViewModel()
        {
            _note = new Models.Notes();
            SaveCommand = new AsyncRelayCommand(Save);
            DeleteCommand = new AsyncRelayCommand(Delete);
        }

        public NoteViewModel(Models.Notes note)
        {
            _note = note;
            SaveCommand = new AsyncRelayCommand(Save);
            DeleteCommand = new AsyncRelayCommand(Delete);
        }

        private async Task Save()
        {
            _note.Date = DateTime.Now;
            _note.Save();
            await Shell.Current.GoToAsync($"..?saved={_note.Filename}");
        }

        private async Task Delete()
        {
            _note.Delete();
            await Shell.Current.GoToAsync($"..?deleted={_note.Filename}");
        }

        void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("load"))
            {
                _note = Models.Notes.Load(query["load"].ToString());
                RefreshProperties();
            }
        }
        public void Reload()
        {
            _note = Models.Notes.Load(_note.Filename);
            RefreshProperties();
        }

        private void RefreshProperties()
        {
            OnPropertyChanged(nameof(Text));
            OnPropertyChanged(nameof(Date));
            // NEW FEATURE: Update the count when a note is loaded
            OnPropertyChanged(nameof(CharCountDisplay));
        }
    }
}