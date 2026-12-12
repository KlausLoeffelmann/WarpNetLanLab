''' <summary>
'''  Provides presentation state and commands for the main application view.
''' </summary>
Public NotInheritable Class MainViewModel
    Inherits ObservableObject
    Implements IDisposable

    Private ReadOnly _serviceProvider As IServiceProvider
    Private ReadOnly _dialogService As IDialogService
    Private ReadOnly _timer As Timer
    Private _synchronizationContext As SynchronizationContext
    Private _isDisposed As Boolean
    Private _statusInfo As String = "Ready"
    Private _title As String = "Classic MVVM WinForms App"
    Private _dateAndTime As String = $"{DateTime.Now:g}"

    ''' <summary>
    '''  Initializes a new instance of the <see cref="MainViewModel"/> class.
    ''' </summary>
    ''' <param name="serviceProvider">The application service provider.</param>
    Public Sub New(serviceProvider As IServiceProvider)
        ArgumentNullException.ThrowIfNull(serviceProvider)

        _serviceProvider = serviceProvider
        _dialogService = serviceProvider.GetRequiredService(Of IDialogService)()
        _timer = New Timer(
            AddressOf UpdateDateAndTime,
            Nothing,
            Timeout.InfiniteTimeSpan,
            Timeout.InfiniteTimeSpan)

        TopLevelMenuCommand = New RelayCommand(Of String)(AddressOf ExecuteTopLevelMenuCommand)
        ShowOptionsCommand = New AsyncRelayCommand(AddressOf ShowOptionsAsync)
    End Sub

    ''' <summary>
    '''  Gets or sets the status message displayed by the main view.
    ''' </summary>
    Public Property StatusInfo As String
        Get
            Return _statusInfo
        End Get
        Set(value As String)
            SetProperty(_statusInfo, value)
        End Set
    End Property

    ''' <summary>
    '''  Gets or sets the main view title.
    ''' </summary>
    Public Property Title As String
        Get
            Return _title
        End Get
        Set(value As String)
            SetProperty(_title, value)
        End Set
    End Property

    ''' <summary>
    '''  Gets or sets the current localized date and time text.
    ''' </summary>
    Public Property DateAndTime As String
        Get
            Return _dateAndTime
        End Get
        Set(value As String)
            SetProperty(_dateAndTime, value)
        End Set
    End Property

    ''' <summary>
    '''  Gets the command used by the top-level menu items.
    ''' </summary>
    Public ReadOnly Property TopLevelMenuCommand As IRelayCommand(Of String)

    ''' <summary>
    '''  Gets the command that displays the options dialog.
    ''' </summary>
    Public ReadOnly Property ShowOptionsCommand As IAsyncRelayCommand

    ''' <summary>
    '''  Starts clock updates on the specified UI synchronization context.
    ''' </summary>
    ''' <param name="synchronizationContext">The UI synchronization context.</param>
    Public Sub StartClock(synchronizationContext As SynchronizationContext)
        ArgumentNullException.ThrowIfNull(synchronizationContext)
        ObjectDisposedException.ThrowIf(_isDisposed, Me)

        _synchronizationContext = synchronizationContext
        _timer.Change(TimeSpan.Zero, TimeSpan.FromSeconds(1))
    End Sub

    ''' <inheritdoc/>
    Public Sub Dispose() Implements IDisposable.Dispose
        _isDisposed = True
        _timer.Dispose()
    End Sub

    Private Sub UpdateDateAndTime(state As Object)
        Dim synchronizationContext As SynchronizationContext = _synchronizationContext

        If synchronizationContext Is Nothing Then
            Return
        End If

        synchronizationContext.Post(AddressOf SetDateAndTime, Nothing)
    End Sub

    Private Sub SetDateAndTime(state As Object)
        If _isDisposed Then
            Return
        End If

        DateAndTime = $"{DateTime.Now:g}"
    End Sub

    Private Sub ExecuteTopLevelMenuCommand(commandParameter As String)
        StatusInfo = $"You engaged the {commandParameter} command."
    End Sub

    Private Async Function ShowOptionsAsync() As Task
        Dim optionsViewModel As OptionsViewModel =
            _serviceProvider.GetRequiredService(Of OptionsViewModel)()

        Await _dialogService.ShowDialogAsync(optionsViewModel)
    End Function

End Class
