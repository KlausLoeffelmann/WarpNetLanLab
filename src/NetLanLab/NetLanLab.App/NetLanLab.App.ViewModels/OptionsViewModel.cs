using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace NetLanLab.App.ViewModels
{
    public partial class OptionsViewModel : ObservableObject
    {
        // Represents the file path entered in textBox1
        [ObservableProperty]
        private string? _filePath;

        // Represents the numeric value from numericUpDown1
        [ObservableProperty]
        private int _numericOption;

        // Represents the checked state of checkBox1
        [ObservableProperty]
        private bool _isChecked;

        // Represents the selected item in comboBox1
        [ObservableProperty]
        private string? _selectedOption;

        // Represents the available options for comboBox1
        [ObservableProperty]
        private ObservableCollection<string> _availableOptions = new()
        {
            "Option 1: Do Nothing",
            "Option 2: Make Coffee",
            "Option 3: Pretend to Work",
            "Option 4: Debug the Debugger",
            "Option 5: Rename Everything to Foo"
        };
    }
}
