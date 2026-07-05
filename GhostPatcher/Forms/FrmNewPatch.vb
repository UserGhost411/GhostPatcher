Public Class FrmNewPatch
    Dim patcherMan As New PatcherManager()
    Private Sub btnFetch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFetch.Click
        Dim url As String = txtPatchConfig.Text

        If String.IsNullOrWhiteSpace(url) Then
            MessageBox.Show("Please provide a Patch Config URL.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        lvPatches.Items.Clear()
        lvPatches.Enabled = False
        SetBottomControlsEnabled(False)

        HttpFetchMetadata(url, "", AddressOf OnFetchCompleted)
        FrmDialogLoading.Instance.ShowDialog(Me)
    End Sub

    Private Sub OnFetchCompleted(ByVal result As FetchReturn)
        If Me.InvokeRequired Then
            Me.Invoke(New Action(Of FetchReturn)(AddressOf OnFetchCompleted), result)
            Return
        End If

        If FrmDialogLoading.Instance.Visible Then
            FrmDialogLoading.Instance.Close()
        End If

        If result.Status AndAlso result.Data IsNot Nothing AndAlso result.Data.patches IsNot Nothing Then
            For Each p In result.Data.patches
                Dim item As New ListViewItem(p.id)
                item.SubItems.Add(p.app_name)
                item.SubItems.Add(p.desc)
                p._source = result.Data._source
                p._base = result.Data._base
                item.Tag = p
                lvPatches.Items.Add(item)
            Next

            If lvPatches.Items.Count > 0 Then
                lvPatches.Enabled = True
            End If
        Else
            MessageBox.Show("Fetch failed: " & result.ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub lvPatches_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles lvPatches.SelectedIndexChanged
        Dim hasSelection As Boolean = (lvPatches.SelectedItems.Count > 0)
        SetBottomControlsEnabled(hasSelection)

        If hasSelection Then
            txtWorkingDir.Text = ""
            Dim selectedPatch As PatchItem = CType(lvPatches.SelectedItems(0).Tag, PatchItem)
            For Each instpath As String In selectedPatch.default_installation_path
                Dim thepath As String = Environment.ExpandEnvironmentVariables(instpath)
                If ValidDir(thepath) And patcherMan.AreRulesMet(selectedPatch.app_signature_rules, thepath) Then
                    txtWorkingDir.Text = IO.Path.GetFullPath(thepath)
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Sub SetBottomControlsEnabled(ByVal enabled As Boolean)
        lblWorkingDir.Enabled = enabled
        txtWorkingDir.Enabled = enabled
        btnBrowse.Enabled = enabled
        btnStartPatch.Enabled = enabled
    End Sub
    Private Sub AllowStart(ByVal enabled As Boolean)
        btnStartPatch.Enabled = enabled
    End Sub
    Private Sub btnStartPatch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnStartPatch.Click
        Dim isValidDir As Boolean = ValidDir(txtWorkingDir.Text)
        If lvPatches.SelectedItems.Count = 0 OrElse String.IsNullOrWhiteSpace(txtWorkingDir.Text) OrElse Not isValidDir Then
            MessageBox.Show("Please select a patch and define the working directory.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedPatch As PatchItem = CType(lvPatches.SelectedItems(0).Tag, PatchItem)

        Dim isReadyToPatch As Boolean = patcherMan.AreRulesMet(selectedPatch.app_signature_rules, txtWorkingDir.Text)
        If isReadyToPatch Then
            FrmPatcher.Show()
            FrmPatcher.StartPatching(selectedPatch, txtWorkingDir.Text)
            Me.Hide()
        Else
            MessageBox.Show("Patch Rules didnt Meet.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
    End Sub

    Private Sub btnBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowse.Click
        If FBD1.ShowDialog() = DialogResult.OK Then
            txtWorkingDir.Text = FBD1.SelectedPath
        End If
    End Sub


    Private Sub FrmNewPatch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ScanAndApplyPlaceholders(Me)
    End Sub
End Class