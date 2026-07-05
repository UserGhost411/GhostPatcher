<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmNewPatch
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblPatchConfig = New System.Windows.Forms.Label()
        Me.txtPatchConfig = New System.Windows.Forms.TextBox()
        Me.btnFetch = New System.Windows.Forms.Button()
        Me.lvPatches = New System.Windows.Forms.ListView()
        Me.colId = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colAppName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colDesc = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.lblWorkingDir = New System.Windows.Forms.Label()
        Me.txtWorkingDir = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.btnStartPatch = New System.Windows.Forms.Button()
        Me.FBD1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.SuspendLayout()
        '
        'lblPatchConfig
        '
        Me.lblPatchConfig.Location = New System.Drawing.Point(12, 17)
        Me.lblPatchConfig.Name = "lblPatchConfig"
        Me.lblPatchConfig.Size = New System.Drawing.Size(84, 21)
        Me.lblPatchConfig.TabIndex = 0
        Me.lblPatchConfig.Text = "Patch Config:"
        Me.lblPatchConfig.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtPatchConfig
        '
        Me.txtPatchConfig.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPatchConfig.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPatchConfig.Location = New System.Drawing.Point(102, 15)
        Me.txtPatchConfig.Name = "txtPatchConfig"
        Me.txtPatchConfig.Size = New System.Drawing.Size(298, 23)
        Me.txtPatchConfig.TabIndex = 1
        Me.txtPatchConfig.Tag = "Config URL or Path"
        '
        'btnFetch
        '
        Me.btnFetch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFetch.Location = New System.Drawing.Point(406, 14)
        Me.btnFetch.Name = "btnFetch"
        Me.btnFetch.Size = New System.Drawing.Size(66, 25)
        Me.btnFetch.TabIndex = 2
        Me.btnFetch.Text = "Fetch"
        '
        'lvPatches
        '
        Me.lvPatches.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvPatches.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lvPatches.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colId, Me.colAppName, Me.colDesc})
        Me.lvPatches.Enabled = False
        Me.lvPatches.FullRowSelect = True
        Me.lvPatches.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.lvPatches.HideSelection = False
        Me.lvPatches.Location = New System.Drawing.Point(15, 52)
        Me.lvPatches.MultiSelect = False
        Me.lvPatches.Name = "lvPatches"
        Me.lvPatches.Size = New System.Drawing.Size(457, 180)
        Me.lvPatches.TabIndex = 3
        Me.lvPatches.UseCompatibleStateImageBehavior = False
        Me.lvPatches.View = System.Windows.Forms.View.Details
        '
        'colId
        '
        Me.colId.Text = "Patch ID"
        Me.colId.Width = 120
        '
        'colAppName
        '
        Me.colAppName.Text = "App Name"
        Me.colAppName.Width = 120
        '
        'colDesc
        '
        Me.colDesc.Text = "Description"
        Me.colDesc.Width = 200
        '
        'lblWorkingDir
        '
        Me.lblWorkingDir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblWorkingDir.Enabled = False
        Me.lblWorkingDir.Location = New System.Drawing.Point(12, 248)
        Me.lblWorkingDir.Name = "lblWorkingDir"
        Me.lblWorkingDir.Size = New System.Drawing.Size(120, 15)
        Me.lblWorkingDir.TabIndex = 4
        Me.lblWorkingDir.Text = "Working Directory:"
        Me.lblWorkingDir.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtWorkingDir
        '
        Me.txtWorkingDir.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtWorkingDir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWorkingDir.Enabled = False
        Me.txtWorkingDir.Location = New System.Drawing.Point(138, 246)
        Me.txtWorkingDir.Name = "txtWorkingDir"
        Me.txtWorkingDir.ReadOnly = True
        Me.txtWorkingDir.Size = New System.Drawing.Size(298, 23)
        Me.txtWorkingDir.TabIndex = 5
        Me.txtWorkingDir.Tag = "Patcher Working Dir"
        '
        'btnBrowse
        '
        Me.btnBrowse.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBrowse.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnBrowse.Enabled = False
        Me.btnBrowse.Location = New System.Drawing.Point(442, 245)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(30, 25)
        Me.btnBrowse.TabIndex = 6
        Me.btnBrowse.Text = "..."
        Me.btnBrowse.UseVisualStyleBackColor = False
        '
        'btnStartPatch
        '
        Me.btnStartPatch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnStartPatch.Enabled = False
        Me.btnStartPatch.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnStartPatch.Location = New System.Drawing.Point(346, 290)
        Me.btnStartPatch.Name = "btnStartPatch"
        Me.btnStartPatch.Size = New System.Drawing.Size(126, 35)
        Me.btnStartPatch.TabIndex = 7
        Me.btnStartPatch.Text = "Start Patch"
        '
        'FrmNewPatch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(484, 341)
        Me.Controls.Add(Me.btnStartPatch)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.txtWorkingDir)
        Me.Controls.Add(Me.lblWorkingDir)
        Me.Controls.Add(Me.lvPatches)
        Me.Controls.Add(Me.btnFetch)
        Me.Controls.Add(Me.txtPatchConfig)
        Me.Controls.Add(Me.lblPatchConfig)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MinimumSize = New System.Drawing.Size(500, 380)
        Me.Name = "FrmNewPatch"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "New Patch"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblPatchConfig As System.Windows.Forms.Label
    Friend WithEvents txtPatchConfig As System.Windows.Forms.TextBox
    Friend WithEvents btnFetch As System.Windows.Forms.Button
    Friend WithEvents lvPatches As System.Windows.Forms.ListView
    Friend WithEvents colId As System.Windows.Forms.ColumnHeader
    Friend WithEvents colAppName As System.Windows.Forms.ColumnHeader
    Friend WithEvents colDesc As System.Windows.Forms.ColumnHeader
    Friend WithEvents lblWorkingDir As System.Windows.Forms.Label
    Friend WithEvents txtWorkingDir As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents btnStartPatch As System.Windows.Forms.Button
    Friend WithEvents FBD1 As System.Windows.Forms.FolderBrowserDialog
End Class