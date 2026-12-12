Namespace Views

    Partial Public Class OptionsView
        Inherits Form
        Implements IServiceProvider

        Private components As IContainer
        Private ReadOnly _serviceProvider As IServiceProvider

        ''' <summary>
        '''  Initializes a new instance of the <see cref="OptionsView"/> class for the WinForms Designer.
        ''' </summary>
        Public Sub New()
            InitializeComponent()
        End Sub

        ''' <summary>
        '''  Initializes a new instance of the <see cref="OptionsView"/> class with dependency injection support.
        ''' </summary>
        ''' <param name="serviceProvider">The application service provider.</param>
        Public Sub New(serviceProvider As IServiceProvider)
            Me.New()
            ArgumentNullException.ThrowIfNull(serviceProvider)

            _serviceProvider = New DeferredServiceProvider(serviceProvider)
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
        '''  Releases resources used by the dialog.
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
            Me._tlpMain = New TableLayoutPanel()
            Me._grpOptions = New GroupBox()
            Me._tlpOptions = New TableLayoutPanel()
            Me._lblFilePath = New Label()
            Me._txtFilePath = New TextBox()
            Me._btnFileSelector = New Button()
            Me._lblNumericOption = New Label()
            Me._nudNumericOption = New NumericUpDown()
            Me._chkBooleanOption = New CheckBox()
            Me._lblSelectedOption = New Label()
            Me._cmbSelectedOption = New ComboBox()
            Me._btnOK = New Button()
            Me._btnCancel = New Button()
            Me._optionsViewModelBindingSource = New BindingSource(Me.components)
            Me._tlpMain.SuspendLayout()
            Me._grpOptions.SuspendLayout()
            Me._tlpOptions.SuspendLayout()
            CType(Me._nudNumericOption, ISupportInitialize).BeginInit()
            CType(Me._optionsViewModelBindingSource, ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            ' _tlpMain
            '
            Me._tlpMain.ColumnCount = 2
            Me._tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me._tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            Me._tlpMain.Controls.Add(Me._grpOptions, 0, 0)
            Me._tlpMain.Controls.Add(Me._btnOK, 1, 0)
            Me._tlpMain.Controls.Add(Me._btnCancel, 1, 1)
            Me._tlpMain.Dock = DockStyle.Fill
            Me._tlpMain.Location = New Point(12, 12)
            Me._tlpMain.Name = "_tlpMain"
            Me._tlpMain.RowCount = 3
            Me._tlpMain.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Me._tlpMain.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Me._tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me._tlpMain.Size = New Size(758, 329)
            Me._tlpMain.TabIndex = 0
            '
            ' _grpOptions
            '
            Me._grpOptions.Controls.Add(Me._tlpOptions)
            Me._grpOptions.Dock = DockStyle.Fill
            Me._grpOptions.Location = New Point(3, 3)
            Me._grpOptions.Name = "_grpOptions"
            Me._grpOptions.Padding = New Padding(10)
            Me._tlpMain.SetRowSpan(Me._grpOptions, 3)
            Me._grpOptions.Size = New Size(584, 323)
            Me._grpOptions.TabIndex = 0
            Me._grpOptions.TabStop = False
            Me._grpOptions.Text = "Options"
            '
            ' _tlpOptions
            '
            Me._tlpOptions.ColumnCount = 3
            Me._tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            Me._tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me._tlpOptions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            Me._tlpOptions.Controls.Add(Me._lblFilePath, 0, 0)
            Me._tlpOptions.Controls.Add(Me._txtFilePath, 1, 0)
            Me._tlpOptions.Controls.Add(Me._btnFileSelector, 2, 0)
            Me._tlpOptions.Controls.Add(Me._lblNumericOption, 0, 1)
            Me._tlpOptions.Controls.Add(Me._nudNumericOption, 1, 1)
            Me._tlpOptions.Controls.Add(Me._chkBooleanOption, 1, 2)
            Me._tlpOptions.Controls.Add(Me._lblSelectedOption, 0, 3)
            Me._tlpOptions.Controls.Add(Me._cmbSelectedOption, 1, 3)
            Me._tlpOptions.Dock = DockStyle.Fill
            Me._tlpOptions.Location = New Point(10, 30)
            Me._tlpOptions.Name = "_tlpOptions"
            Me._tlpOptions.RowCount = 5
            Me._tlpOptions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Me._tlpOptions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Me._tlpOptions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Me._tlpOptions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Me._tlpOptions.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me._tlpOptions.Size = New Size(564, 283)
            Me._tlpOptions.TabIndex = 0
            '
            ' _lblFilePath
            '
            Me._lblFilePath.Anchor = AnchorStyles.Left
            Me._lblFilePath.AutoSize = True
            Me._lblFilePath.Location = New Point(3, 8)
            Me._lblFilePath.Name = "_lblFilePath"
            Me._lblFilePath.Size = New Size(68, 20)
            Me._lblFilePath.TabIndex = 0
            Me._lblFilePath.Text = "File path:"
            '
            ' _txtFilePath
            '
            Me._txtFilePath.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            Me._txtFilePath.DataBindings.Add(New Binding("Text", Me._optionsViewModelBindingSource, "FilePath", True, DataSourceUpdateMode.OnPropertyChanged))
            Me._txtFilePath.Location = New Point(126, 4)
            Me._txtFilePath.Name = "_txtFilePath"
            Me._txtFilePath.Size = New Size(389, 27)
            Me._txtFilePath.TabIndex = 1
            '
            ' _btnFileSelector
            '
            Me._btnFileSelector.Location = New Point(521, 3)
            Me._btnFileSelector.Name = "_btnFileSelector"
            Me._btnFileSelector.Size = New Size(40, 29)
            Me._btnFileSelector.TabIndex = 2
            Me._btnFileSelector.Text = "..."
            Me._btnFileSelector.UseVisualStyleBackColor = True
            '
            ' _lblNumericOption
            '
            Me._lblNumericOption.Anchor = AnchorStyles.Left
            Me._lblNumericOption.AutoSize = True
            Me._lblNumericOption.Location = New Point(3, 43)
            Me._lblNumericOption.Name = "_lblNumericOption"
            Me._lblNumericOption.Size = New Size(117, 20)
            Me._lblNumericOption.TabIndex = 3
            Me._lblNumericOption.Text = "Numeric option:"
            '
            ' _nudNumericOption
            '
            Me._nudNumericOption.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            Me._tlpOptions.SetColumnSpan(Me._nudNumericOption, 2)
            Me._nudNumericOption.DataBindings.Add(New Binding("Value", Me._optionsViewModelBindingSource, "NumericOption", True, DataSourceUpdateMode.OnPropertyChanged))
            Me._nudNumericOption.Location = New Point(126, 39)
            Me._nudNumericOption.Name = "_nudNumericOption"
            Me._nudNumericOption.Size = New Size(435, 27)
            Me._nudNumericOption.TabIndex = 4
            '
            ' _chkBooleanOption
            '
            Me._chkBooleanOption.AutoSize = True
            Me._chkBooleanOption.DataBindings.Add(New Binding("Checked", Me._optionsViewModelBindingSource, "IsChecked", True, DataSourceUpdateMode.OnPropertyChanged))
            Me._chkBooleanOption.Location = New Point(126, 72)
            Me._chkBooleanOption.Name = "_chkBooleanOption"
            Me._chkBooleanOption.Size = New Size(133, 24)
            Me._chkBooleanOption.TabIndex = 5
            Me._chkBooleanOption.Text = "Boolean option"
            Me._chkBooleanOption.UseVisualStyleBackColor = True
            '
            ' _lblSelectedOption
            '
            Me._lblSelectedOption.Anchor = AnchorStyles.Left
            Me._lblSelectedOption.AutoSize = True
            Me._lblSelectedOption.Location = New Point(3, 108)
            Me._lblSelectedOption.Name = "_lblSelectedOption"
            Me._lblSelectedOption.Size = New Size(115, 20)
            Me._lblSelectedOption.TabIndex = 6
            Me._lblSelectedOption.Text = "Selected option:"
            '
            ' _cmbSelectedOption
            '
            Me._cmbSelectedOption.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            Me._cmbSelectedOption.DataBindings.Add(New Binding("DataSource", Me._optionsViewModelBindingSource, "AvailableOptions", True))
            Me._cmbSelectedOption.DataBindings.Add(New Binding("SelectedItem", Me._optionsViewModelBindingSource, "SelectedOption", True, DataSourceUpdateMode.OnPropertyChanged))
            Me._cmbSelectedOption.DropDownStyle = ComboBoxStyle.DropDownList
            Me._cmbSelectedOption.FormattingEnabled = True
            Me._cmbSelectedOption.Location = New Point(126, 104)
            Me._cmbSelectedOption.Name = "_cmbSelectedOption"
            Me._cmbSelectedOption.Size = New Size(389, 28)
            Me._cmbSelectedOption.TabIndex = 7
            '
            ' _btnOK
            '
            Me._btnOK.DialogResult = DialogResult.OK
            Me._btnOK.Location = New Point(593, 3)
            Me._btnOK.Name = "_btnOK"
            Me._btnOK.Size = New Size(162, 40)
            Me._btnOK.TabIndex = 1
            Me._btnOK.Text = "OK"
            Me._btnOK.UseVisualStyleBackColor = True
            '
            ' _btnCancel
            '
            Me._btnCancel.DialogResult = DialogResult.Cancel
            Me._btnCancel.Location = New Point(593, 49)
            Me._btnCancel.Name = "_btnCancel"
            Me._btnCancel.Size = New Size(162, 40)
            Me._btnCancel.TabIndex = 2
            Me._btnCancel.Text = "Cancel"
            Me._btnCancel.UseVisualStyleBackColor = True
            '
            ' _optionsViewModelBindingSource
            '
            Me._optionsViewModelBindingSource.DataSource = GetType(Global.WarpNetLanLab.App.ViewModels.OptionsViewModel)
            '
            ' OptionsView
            '
            Me.AcceptButton = Me._btnOK
            Me.AutoScaleDimensions = New SizeF(8.0F, 20.0F)
            Me.AutoScaleMode = AutoScaleMode.Font
            Me.CancelButton = Me._btnCancel
            Me.ClientSize = New Size(782, 353)
            Me.Controls.Add(Me._tlpMain)
            Me.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
            Me.MinimumSize = New Size(800, 400)
            Me.Name = "OptionsView"
            Me.Padding = New Padding(12)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.Text = "Options"
            Me._tlpMain.ResumeLayout(False)
            Me._grpOptions.ResumeLayout(False)
            Me._tlpOptions.ResumeLayout(False)
            Me._tlpOptions.PerformLayout()
            CType(Me._nudNumericOption, ISupportInitialize).EndInit()
            CType(Me._optionsViewModelBindingSource, ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

#End Region

        Friend WithEvents _tlpMain As TableLayoutPanel
        Friend WithEvents _grpOptions As GroupBox
        Friend WithEvents _tlpOptions As TableLayoutPanel
        Friend WithEvents _lblFilePath As Label
        Friend WithEvents _txtFilePath As TextBox
        Friend WithEvents _btnFileSelector As Button
        Friend WithEvents _lblNumericOption As Label
        Friend WithEvents _nudNumericOption As NumericUpDown
        Friend WithEvents _chkBooleanOption As CheckBox
        Friend WithEvents _lblSelectedOption As Label
        Friend WithEvents _cmbSelectedOption As ComboBox
        Friend WithEvents _btnOK As Button
        Friend WithEvents _btnCancel As Button
        Friend WithEvents _optionsViewModelBindingSource As BindingSource

    End Class

End Namespace
