Imports Microsoft.Office.Interop.Excel
Imports Newtonsoft.Json.Linq

Public Class FrmAddPUnit
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        doStore()
    End Sub
    Private Sub doStore()
        'Dim TblName As String = ""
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

        'Dim StUpdSqLiteOth As String = ""
        'Dim Rnt As String = ""
        'Dim Sq_Lite As String = ""
        'Dim Upd_AID As Integer = 0

        'If AID.Text = "" Then
        '    TblName = TblName & "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit"
        '    TblName = TblName & " WHERE UName = N'" & txtUnit.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblUnit (UName,rKey) values (N'" & txtUnit.Text & "','" & RegKey & "') End;"
        'Else
        '    Upd_AID = GetString_to_ID("Select Top(1) AID From TblUnit  Where  UName = N'" & txtUnit.Text & "' and rKey = '" & RegKey & "'")
        '    TblName = "Update TblUnit Set UName = N'" & txtUnit.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblPurchase Set UName = N'" & txtUnit.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblSale Set UName = N'" & txtUnit.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblStock Set UName = N'" & txtUnit.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblUsgDmg Set UName = N'" & txtUnit.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblStockTranfer Set UName = N'" & txtUnit.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    'End
        'End If

        'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "'"
        'If txtOName.Text = "" Then
        '    Sq_Lite = Sq_Lite & "Insert Into TblUnit (UName) Values ('" & txtUnit.Text & "');"
        'Else
        '    Dim Std As String = GetID_to_String_off("SELECT AID FROM TblUnit  WHERE UName = '" & txtOName.Text & "' LIMIT 1")
        '    Sq_Lite = Sq_Lite & "Update TblUnit Set UName = '" & txtUnit.Text & "' Where AID = '" & Std & "';"
        '    Sq_Lite = Sq_Lite & "Update TblStock Set UName = '" & txtUnit.Text & "' Where UName = '" & txtOName.Text & "';"
        'End If

        ''If Upd_AID <> 0 Then
        ''    MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
        ''    Exit Sub
        ''End If
        'If TblName <> "" Then
        '    If Intr_Condi = True Then TblName = TblName & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
        '    If CreateTBL(TblName) = True Then
        '        If Sq_Lite <> "" Then
        '            If SrvCloud = "c" Then CreateTBL_Off(Sq_Lite)
        '            AllStoreLoad()
        '        End If
        '        txtUnit.Text = ""
        '        frmPurchaseUnit.loadDGV()
        '        If AID.Text <> "" Then
        '            txtOName.Text = ""
        '            Me.Close()
        '        End If
        '    End If
        '    End If
    End Sub
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUnit.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                doStore()
        End Select
    End Sub
End Class
