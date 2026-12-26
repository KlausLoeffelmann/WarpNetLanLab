''' <summary>
'''  Provides editable settings for the options dialog.
''' </summary>
Public NotInheritable Class OptionsViewModel
    Inherits ObservableObject

    Private _filePath As String = String.Empty
    Private _numericOption As Decimal
    Private _isChecked As Boolean
    Private _selectedOption As String

    ''' <summary>
    '''  Initializes a new instance of the <see cref="OptionsViewModel"/> class.
    ''' </summary>
    Public Sub New()
        AvailableOptions = New ObservableCollection(Of String) From
        {
            "Option 1: Do Nothing",
            "Option 2: Make Coffee",
            "Option 3: Pretend to Work",
            "Option 4: Debug the Debugger",
            "Option 5: Rename Everything to Foo"
        }
    End Sub

    ''' <summary>
    '''  Gets or sets the selected file path.
    ''' </summary>
    Public Property FilePath As String
        Get
            Return _filePath
        End Get
        Set(value As String)
            SetProperty(_filePath, value)
        End Set
    End Property

    ''' <summary>
    '''  Gets or sets the numeric option.
    ''' </summary>
    Public Property NumericOption As Decimal
        Get
            Return _numericOption
        End Get
        Set(value As Decimal)
            SetProperty(_numericOption, value)
        End Set
    End Property

    ''' <summary>
    '''  Gets or sets a value indicating whether the Boolean option is selected.
    ''' </summary>
    Public Property IsChecked As Boolean
        Get
            Return _isChecked
        End Get
        Set(value As Boolean)
            SetProperty(_isChecked, value)
        End Set
    End Property

    ''' <summary>
    '''  Gets or sets the selected option.
    ''' </summary>
    Public Property SelectedOption As String
        Get
            Return _selectedOption
        End Get
        Set(value As String)
            SetProperty(_selectedOption, value)
        End Set
    End Property

    ''' <summary>
    '''  Gets the available choices.
    ''' </summary>
    Public ReadOnly Property AvailableOptions As ObservableCollection(Of String)

End Class
