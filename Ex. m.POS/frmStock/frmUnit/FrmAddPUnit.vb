Imports Microsoft.Office.Interop.Excel
Imports Newtonsoft.Json.Linq

Public Class FrmAddPUnit
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        doStore()
    End Sub
    Private Sub doStore()

        Dim StName As String = UnUsedRemove(txtUnit.Text)
        If StName = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If
        Dim Sq_Lite As String = ""
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("StName") = StName
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegKey") = RegKey
        Dim Rnt As String = ""
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/doStore_AddUnit", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "'"
                If txtOName.Text = "" Then
                    Sq_Lite = Sq_Lite & "Insert Into TblUnit (UName) Values ('" & txtUnit.Text & "');"
                Else
                    Dim Std As String = GetID_to_String_off("SELECT AID FROM TblUnit  WHERE UName = '" & txtOName.Text & "' LIMIT 1")
                    Sq_Lite = Sq_Lite & "Update TblUnit Set UName = '" & txtUnit.Text & "' Where AID = '" & Std & "';"
                    Sq_Lite = Sq_Lite & "Update TblStock Set UName = '" & txtUnit.Text & "' Where UName = '" & txtOName.Text & "';"
                End If
                If Sq_Lite <> "" Then
                    CreateTBL_Off(Sq_Lite)
                    'AllStoreLoad() ဒါမလိုပါ
                End If
                SendNoti("PurchaseUnit", "")
                txtUnit.Text = ""
                frmPurchaseUnit.loadDGV()
                If AID.Text <> "" Then
                    txtOName.Text = ""
                    Me.Close()
                End If
            End If
            AID.Text = ""
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub


    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUnit.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                doStore()
        End Select
    End Sub
End Class
