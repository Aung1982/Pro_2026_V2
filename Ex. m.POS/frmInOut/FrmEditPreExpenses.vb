Imports Newtonsoft.Json.Linq

Public Class FrmEditPreExpenses
    Public isEdited As Boolean

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button3.Click
        isEdited = True
        Me.Close()

    End Sub

        Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
            Select Case e.KeyData
                Case Keys.Enter
                isEdited = True
                Me.Close()
        End Select
        End Sub

        Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
            Me.Close()
        End Sub

    Private Sub FrmEditPreExpenses_Load(sender As Object, e As EventArgs) Handles Me.Load
        isEdited = False
        Me.ControlBox = False
    End Sub
End Class