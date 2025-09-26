Imports Newtonsoft.Json.Linq

Public Class FrmEditSaleUnitName
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        DoAction()
    End Sub

    Private Sub DoAction()
        txtSaleUName.Text = UnUsedRemove(txtSaleUName.Text)

        If txtSaleUName.Text = "" Then
            MsgBox("အရောင်း unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If

        Dim jsonObjectnew As New JObject()

        jsonObjectnew("txtSaleUName") = txtSaleUName.Text
        jsonObjectnew("txtOName") = txtOName.Text

        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("RegKey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/DoAction_EditSaleUnitName", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim sLite As String = "Update TblStock Set sUName = '" & txtSaleUName.Text & "' Where sUName = '" & txtOName.Text & "';"
                CreateTBL_Off(sLite)
                FrmSaleUnitFormula.LoadDgv()
                txtSaleUName.Text = ""

                Me.Close()

            End If
            MsgBox(responseDictnew("message").ToString)
        End If




        'Dim sUAid As Integer = GetString_to_ID("Select Top(1) AID From TblSaleUnit  Where  sUName = N'" & txtSaleUName.Text & "' and rKey = '" & RegKey & "'")
        'If sUAid <> 0 Then
        '    MsgBox("အရောင်း unit အမည် ထည့်သွင်းထားပြီးဖြစ်သည် ထပ်မံထည့်သွင်းမရပါ")
        '    Exit Sub
        'End If
        ''elect Top(1) AID From TblStock Where sUName = N'" & SName_ & "' and rKey = '" & RegKey & "'")
        'Dim TblName As String = "Update TblSaleUnit Set sUName = N'" & txtSaleUName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        'TblName = TblName & "Update TblStock Set sUName = N'" & txtSaleUName.Text & "' Where sUName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        'If CreateTBL(TblName) = True Then
        '    Dim sLite As String = "Update TblStock Set sUName = '" & txtSaleUName.Text & "' Where sUName = '" & txtOName.Text & "';"
        '    CreateTBL_Off(sLite)
        '    FrmSaleUnitFormula.LoadDgv()
        '    txtSaleUName.Text = ""
        '    MsgBox("Update Complete!")
        '    Me.Close()
        'End If

    End Sub
    Private Sub txtSaleUName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSaleUName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub
End Class