Namespace Views

    ''' <summary>
    '''  Displays and edits application options.
    ''' </summary>
    Partial Public Class OptionsView

        ''' <summary>
        '''  Connects the dialog controls to the assigned view model.
        ''' </summary>
        ''' <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)

            If DataContext IsNot Nothing Then
                _optionsViewModelBindingSource.DataSource = DataContext
            End If
        End Sub

        Private Sub BtnFileSelector_Click(sender As Object, e As EventArgs) Handles _btnFileSelector.Click
            Using dialog As New OpenFileDialog()
                dialog.FileName = _txtFilePath.Text

                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    _txtFilePath.Text = dialog.FileName
                End If
            End Using
        End Sub

    End Class

End Namespace
