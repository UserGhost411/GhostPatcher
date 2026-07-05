Public Class FrmPatcher

    Private Sub FrmPatcher_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ScanAndApplyPlaceholders(Me)
    End Sub
    Private WithEvents patcherMan As New PatcherManager()
    Sub resetInstruments()
        rtbLogs.Clear()
        pbStatus.Value = 0
        lblAction.Text = "Preparing..."
        lblPath.Text = "Waiting to start..."
        lblHeaderTitle.Text = "Patching Components..."
    End Sub
    Sub StartPatching(ByVal selectedPatch As PatchItem, ByVal workingDir As String)

        resetInstruments()
        Dim success As Boolean = patcherMan.ApplyPatch(selectedPatch, workingDir)

        If success Then
            MessageBox.Show("Patch completed successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Patch failed. Check the logs.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        btnFinish.Enabled = True
    End Sub

    Private Sub MyPatcher_PatchLog(ByVal filepath As String, ByVal message As String, ByVal isError As Boolean) Handles patcherMan.PatchLog
        AppendLog(message, If(isError, Color.Red, Color.White))
        lblAction.Text = message
        lblPath.Text = filepath
        Application.DoEvents()
    End Sub

    Private Sub MyPatcher_PatchProgress(ByVal current As Integer, ByVal total As Integer) Handles patcherMan.PatchProgress
        pbStatus.Maximum = total
        pbStatus.Value = current
        Application.DoEvents()
    End Sub

    Public Sub AppendLog(ByVal message As String, ByVal textColor As System.Drawing.Color)
        If rtbLogs.InvokeRequired Then
            rtbLogs.Invoke(New Action(Of String, System.Drawing.Color)(AddressOf AppendLog), message, textColor)
            Return
        End If

        rtbLogs.SuspendLayout()
        rtbLogs.SelectionStart = rtbLogs.TextLength
        rtbLogs.SelectionLength = 0
        rtbLogs.SelectionColor = System.Drawing.Color.Gray
        rtbLogs.AppendText(DateTime.Now.ToString("[HH:mm:ss] "))
        rtbLogs.SelectionStart = rtbLogs.TextLength
        rtbLogs.SelectionLength = 0
        rtbLogs.SelectionColor = textColor
        rtbLogs.AppendText(message & Environment.NewLine)
        rtbLogs.ScrollToCaret()
        rtbLogs.ResumeLayout()
    End Sub

    Private Sub btnFinish_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFinish.Click
        FrmNewPatch.Show()
        Me.Close()
    End Sub
End Class