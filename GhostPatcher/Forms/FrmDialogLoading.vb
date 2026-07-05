Public Class FrmDialogLoading
    Private Shared _instance As FrmDialogLoading

    Public Shared ReadOnly Property Instance As FrmDialogLoading
        Get
            If _instance Is Nothing OrElse _instance.IsDisposed Then
                _instance = New FrmDialogLoading()
            End If
            Return _instance
        End Get
    End Property
    Private Sub FrmDialogLoading_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class