Imports Newtonsoft.Json.Linq

Public Class FrmAddAccount
    Public OldAccount As String

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Save()
    End Sub
    Private Sub Save()
        txtAccount.Text = UnUsedRemove(txtAccount.Text)
        If txtAccount.Text = "" Then
            MsgBox("Fill Account Name!")
            Exit Sub
        End If

        'If AID.Text <> "" And OldAccount = "" Then
        '    MsgBox("Invalid Account!")
        '    Exit Sub
        'End If
        Dim M_ As String = ""
        'Dim CA_AID As Integer = ChangeNumber(UCCashAccount.CA_AID)
        Dim isBank As Integer = 0
        'If cboCashBank.Text <> "CASH" Then isBank = 1
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()
        'jsonObjectnew("CA_AID") = CA_AID.ToString
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("isBank") = 1 ' isBank.ToString
        jsonObjectnew("txtAccount") = txtAccount.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("OldAccount") = OldAccount
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Save_AddAccountName_2", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtAccount.Text = ""
                txtOName.Text = ""
                AID.Text = ""
                OldAccount = ""
                UCCashAccount.U.LoadCashBank("Owner Account")
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Sub txtAccount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAccount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Save()
        End Select
    End Sub


    Private Sub FrmAddAccount_Load(sender As Object, e As EventArgs) Handles Me.Load
        UCCashAccount.isProcessed = True
        Me.ControlBox = False
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Dele_Acc()
    End Sub
    Private Sub Dele_Acc()
        Try
            If AID.Text <> "" And OldAccount = "" Then
                MsgBox("Invalid Account!")
                Exit Sub
            End If

            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                'Dim AID_ As Integer = DGV_CBName.CurrentRow.Cells(4).Value
                Dim BankName As String = OldAccount ' DGV_CBName.CurrentRow.Cells(2).Value.ToString
                Dim orderListnew As New List(Of Dictionary(Of String, String))()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID_") = AID.Text
                jsonObjectnew("BankName") = BankName
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_BankAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        txtAccount.Text = ""
                        txtOName.Text = ""
                        AID.Text = ""
                        OldAccount = ""
                        UCCashAccount.U.LoadCashBank("Owner Account")
                        Me.Close()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class