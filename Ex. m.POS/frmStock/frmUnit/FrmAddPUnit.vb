Imports Microsoft.Office.Interop.Excel
Imports Newtonsoft.Json.Linq

Public Class FrmAddPUnit
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button1.Click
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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
    Private Sub Dele()

        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then

                Dim AID_ As Integer = AID.Text ' DgvEdit.CurrentRow.Cells(2).Value
                Dim Name_ As String = txtOName.Text 'DgvEdit.CurrentRow.Cells(1).Value.ToString
                Dim AID_SqLite As Integer = 0
                If AID_ > 0 Then ' check all Store in table
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("Name_") = Name_
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("AID_") = AID_.ToString
                    jsonObjectnew("RegAcNo") = RegAcNo
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/Dele_Stock_PurchaseUnit_Chk_AID", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            AID_SqLite = GetString_to_ID_off("Select AID From TblUnit Where UName = '" & Name_ & "' LIMIT 1")
                            If AID_SqLite > 0 Then CreateTBL_Off("Delete From TblUnit where AID = '" & AID_SqLite & "'")
                            SendNoti("PurchaseUnit", "")
                            frmPurchaseUnit.DgvEdit.Rows.Remove(frmPurchaseUnit.DgvEdit.CurrentRow)
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                Else
                    MsgBox("Invalid Delete!")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Dele()
    End Sub

    Private Sub FrmAddPUnit_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub
End Class
