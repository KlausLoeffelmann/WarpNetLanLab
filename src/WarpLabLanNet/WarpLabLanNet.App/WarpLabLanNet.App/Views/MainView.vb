Imports WarpToolkit.WinForms.Extensions.UI

Namespace Views

    ''' <summary>
    '''  Represents the main window of the application.
    ''' </summary>
    Partial Public Class MainView

        ' #if (UseUserSettings)
        Private Shared ReadOnly SettingsKey_MainViewBounds As String = NameOf(SettingsKey_MainViewBounds)
        ' #endif

        ''' <summary>
        '''  Initializes a new instance of the <see cref="MainView"/> class with its view model.
        ''' </summary>
        ''' <param name="serviceProvider">The application service provider.</param>
        ''' <param name="mainViewModel">The view model for the main window.</param>
        Public Sub New(serviceProvider As IServiceProvider, mainViewModel As MainViewModel)
            Me.New(serviceProvider)
            ArgumentNullException.ThrowIfNull(mainViewModel)

            DataContext = mainViewModel
        End Sub

        ''' <summary>
        '''  Binds the view model and restores the saved window bounds.
        ''' </summary>
        ''' <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)

            _tsmFile.CommandParameter = "File"
            _tsmTools.CommandParameter = "Tools"
            _tsmHelp.CommandParameter = "Help"

            Dim mainViewModel As MainViewModel = TryCast(DataContext, MainViewModel)

            If mainViewModel IsNot Nothing Then
                mainViewModel.StartClock(SynchronizationContext.Current)
                _mainViewModelBindingSource.DataSource = mainViewModel
            End If

            ' #if (UseUserSettings)
            Bounds = _userSettingsService.Get(
                key:=SettingsKey_MainViewBounds,
                defaultValue:=Me.CenterToScreen(
                    horizontalFillGrade:=70,
                    verticalFillGrade:=70))
            ' #endif
        End Sub

        ' #if (UseUserSettings)
        ''' <summary>
        '''  Persists the current window bounds when the form is closing.
        ''' </summary>
        ''' <param name="e">A <see cref="FormClosingEventArgs"/> that contains the event data.</param>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            MyBase.OnFormClosing(e)

            _userSettingsService.Set(
                key:=SettingsKey_MainViewBounds,
                value:=Me.GetRestorableBounds())

            _userSettingsService.Flush()
        End Sub
        ' #endif

    End Class

End Namespace
