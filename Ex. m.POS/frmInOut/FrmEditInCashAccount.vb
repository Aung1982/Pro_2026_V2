Imports Newtonsoft.Json.Linq

Public Class FrmEditInCashAccount
    Public aid As Integer ' = DgvRow.CurrentRow.Cells(3).Value.ToString
    'Public cash As Double '= ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
    Public isbank As Boolean '= ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
    Public InOutType As String
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Edit()

    End Sub

    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Edit()
        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
    Private Sub Edit()
        Try

            If aid > 0 Then
                Dim eAmt As Double = ChangeNumber(txtAmt.Text)
                Dim cash As Double = 0
                Dim bank As Double = 0
                If isbank Then bank = eAmt Else cash = eAmt
                Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = aid.ToString
                    jsonObjectnew("cash") = cash.ToString
                    jsonObjectnew("bank") = bank.ToString
                'jsonObjectnew("eAmt") = eAmt.ToString
                jsonObjectnew("MeText") = Me.Text
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("InOut") = InOutType '"InAmt"
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Edit_Balance_Table_InOut", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        txtAmt.Text = ""
                        Me.Close()
                        'loadToday()
                        'txtClrs()
                        'cboCashBank.SelectedText = 0
                        'Me.Close()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                    End If

            End If
        Catch ex As Exception

        End Try
    End Sub
End Class