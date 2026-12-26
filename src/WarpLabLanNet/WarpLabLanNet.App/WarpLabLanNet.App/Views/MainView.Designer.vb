Namespace Views

    Partial Public Class MainView
        Inherits Form
        Implements IServiceProvider

        Private components As IContainer
        Private ReadOnly _serviceProvider As IServiceProvider
        ' #if (UseUserSettings)
        Private ReadOnly _userSettingsService As WarpToolkit.ComponentModel.IUserSettingsService
        ' #endif

        ''' <summary>
        '''  Initializes a new instance of the <see cref="MainView"/> class for the WinForms Designer.
        ''' </summary>
        Public Sub New()
            InitializeComponent()
        End Sub

        ''' <summary>
        '''  Initializes a new instance of the <see cref="MainView"/> class with dependency injection support.
        ''' </summary>
        ''' <param name="serviceProvider">The application service provider.</param>
        Public Sub New(serviceProvider As IServiceProvider)
            Me.New()
            ArgumentNullException.ThrowIfNull(serviceProvider)

            _serviceProvider = New DeferredServiceProvider(serviceProvider)
            ' #if (UseUserSettings)
            _userSettingsService = serviceProvider.GetRequiredService(Of WarpToolkit.ComponentModel.IUserSettingsService)()
            ' #endif
        End Sub

        Private Function IServiceProvider_GetService(serviceType As Type) As Object Implements IServiceProvider.GetService
            ArgumentNullException.ThrowIfNull(serviceType)

            If _serviceProvider Is Nothing Then
                Throw New InvalidOperationException("Service provider is not initialized.")
            End If

            Dim service As Object = _serviceProvider.GetService(serviceType)

            If service Is Nothing Then
                Throw New InvalidOperationException($"Service of type '{serviceType.Name}' is not registered.")
            End If

            Return service
        End Function

#Disable Warning WFOWARP9901
        Private NotInheritable Class DeferredServiceProvider
            Implements IServiceProvider

            Private ReadOnly _serviceProviderFactory As Func(Of IServiceProvider)

            Public Sub New(serviceProvider As IServiceProvider)
                _serviceProviderFactory = Function() serviceProvider
            End Sub

            Public Function GetService(serviceType As Type) As Object Implements IServiceProvider.GetService
                Dim service As Object = _serviceProviderFactory().GetService(serviceType)

                If service Is Nothing Then
                    Throw New InvalidOperationException($"Service of type '{serviceType.Name}' is not registered.")
                End If

                Return service
            End Function
        End Class
#Enable Warning WFOWARP9901

        ''' <summary>
        '''  Releases resources used by the view.
        ''' </summary>
        ''' <param name="disposing"><see langword="True"/> to release managed resources.</param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If

            MyBase.Dispose(disposing)
        End Sub

#Region "Windows Form Designer generated code"

        Private Sub InitializeComponent()
            Me.components = New Container()
            Me._menuStrip = New MenuStrip()
            Me._tsmFile = New ToolStripMenuItem()
            Me._tsmQuit = New ToolStripMenuItem()
            Me._tsmTools = New ToolStripMenuItem()
            Me._tsmOptions = New ToolStripMenuItem()
            Me._tsmHelp = New ToolStripMenuItem()
            Me._tsmInfo = New ToolStripMenuItem()
            Me._statusStrip = New StatusStrip()
            Me._tslStatusInfo = New ToolStripStatusLabel()
            Me._tslDateAndTime = New ToolStripStatusLabel()
            Me._mainViewModelBindingSource = New BindingSource(Me.components)
            Me._menuStrip.SuspendLayout()
            Me._statusStrip.SuspendLayout()
            CType(Me._mainViewModelBindingSource, ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            ' _menuStrip
            '
            Me._menuStrip.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
            Me._menuStrip.Items.AddRange(New ToolStripItem() {Me._tsmFile, Me._tsmTools, Me._tsmHelp})
            Me._menuStrip.Location = New Point(0, 0)
            Me._menuStrip.Name = "_menuStrip"
            Me._menuStrip.Size = New Size(900, 28)
            Me._menuStrip.TabIndex = 0
            '
            ' _tsmFile
            '
            Me._tsmFile.DataBindings.Add(New Binding("Command", Me._mainViewModelBindingSource, "TopLevelMenuCommand", True))
            Me._tsmFile.DropDownItems.AddRange(New ToolStripItem() {Me._tsmQuit})
            Me._tsmFile.Name = "_tsmFile"
            Me._tsmFile.Size = New Size(45, 24)
            Me._tsmFile.Text = "&File"
            '
            ' _tsmQuit
            '
            Me._tsmQuit.Name = "_tsmQuit"
            Me._tsmQuit.Size = New Size(112, 26)
            Me._tsmQuit.Text = "&Quit"
            '
            ' _tsmTools
            '
            Me._tsmTools.DataBindings.Add(New Binding("Command", Me._mainViewModelBindingSource, "TopLevelMenuCommand", True))
            Me._tsmTools.DropDownItems.AddRange(New ToolStripItem() {Me._tsmOptions})
            Me._tsmTools.Name = "_tsmTools"
            Me._tsmTools.Size = New Size(58, 24)
            Me._tsmTools.Text = "&Tools"
            '
            ' _tsmOptions
            '
            Me._tsmOptions.DataBindings.Add(New Binding("Command", Me._mainViewModelBindingSource, "ShowOptionsCommand", True))
            Me._tsmOptions.Name = "_tsmOptions"
            Me._tsmOptions.Size = New Size(153, 26)
            Me._tsmOptions.Text = "&Options..."
            '
            ' _tsmHelp
            '
            Me._tsmHelp.DataBindings.Add(New Binding("Command", Me._mainViewModelBindingSource, "TopLevelMenuCommand", True))
            Me._tsmHelp.DropDownItems.AddRange(New ToolStripItem() {Me._tsmInfo})
            Me._tsmHelp.Name = "_tsmHelp"
            Me._tsmHelp.Size = New Size(55, 24)
            Me._tsmHelp.Text = "&Help"
            '
            ' _tsmInfo
            '
            Me._tsmInfo.Name = "_tsmInfo"
            Me._tsmInfo.Size = New Size(123, 26)
            Me._tsmInfo.Text = "&Info..."
            '
            ' _statusStrip
            '
            Me._statusStrip.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
            Me._statusStrip.Items.AddRange(New ToolStripItem() {Me._tslStatusInfo, Me._tslDateAndTime})
            Me._statusStrip.Location = New Point(0, 476)
            Me._statusStrip.Name = "_statusStrip"
            Me._statusStrip.Size = New Size(900, 26)
            Me._statusStrip.TabIndex = 1
            '
            ' _tslStatusInfo
            '
            Me._tslStatusInfo.DataBindings.Add(New Binding("Text", Me._mainViewModelBindingSource, "StatusInfo", True))
            Me._tslStatusInfo.Name = "_tslStatusInfo"
            Me._tslStatusInfo.Size = New Size(718, 20)
            Me._tslStatusInfo.Spring = True
            Me._tslStatusInfo.Text = "#Info"
            Me._tslStatusInfo.TextAlign = ContentAlignment.MiddleLeft
            '
            ' _tslDateAndTime
            '
            Me._tslDateAndTime.DataBindings.Add(New Binding("Text", Me._mainViewModelBindingSource, "DateAndTime", True))
            Me._tslDateAndTime.Name = "_tslDateAndTime"
            Me._tslDateAndTime.Size = New Size(167, 20)
            Me._tslDateAndTime.Text = "#DateAndTime"
            '
            ' _mainViewModelBindingSource
            '
            Me._mainViewModelBindingSource.DataSource = GetType(Global.WarpLabLanNet.App.ViewModels.MainViewModel)
            '
            ' MainView
            '
            Me.AutoScaleDimensions = New SizeF(8.0F, 20.0F)
            Me.AutoScaleMode = AutoScaleMode.Font
            Me.ClientSize = New Size(900, 502)
            Me.Controls.Add(Me._statusStrip)
            Me.Controls.Add(Me._menuStrip)
            Me.DataBindings.Add(New Binding("Text", Me._mainViewModelBindingSource, "Title", True))
            Me.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
            Me.MainMenuStrip = Me._menuStrip
            Me.Name = "MainView"
            Me.Text = "MVVM WinForms App"
            Me._menuStrip.ResumeLayout(False)
            Me._menuStrip.PerformLayout()
            Me._statusStrip.ResumeLayout(False)
            Me._statusStrip.PerformLayout()
            CType(Me._mainViewModelBindingSource, ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

#End Region

        Friend WithEvents _menuStrip As MenuStrip
        Friend WithEvents _tsmFile As ToolStripMenuItem
        Friend WithEvents _tsmQuit As ToolStripMenuItem
        Friend WithEvents _tsmTools As ToolStripMenuItem
        Friend WithEvents _tsmOptions As ToolStripMenuItem
        Friend WithEvents _tsmHelp As ToolStripMenuItem
        Friend WithEvents _tsmInfo As ToolStripMenuItem
        Friend WithEvents _statusStrip As StatusStrip
        Friend WithEvents _tslStatusInfo As ToolStripStatusLabel
        Friend WithEvents _tslDateAndTime As ToolStripStatusLabel
        Friend WithEvents _mainViewModelBindingSource As BindingSource

    End Class

End Namespace
