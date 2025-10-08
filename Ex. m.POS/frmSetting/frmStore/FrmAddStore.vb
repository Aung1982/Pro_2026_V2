
Imports Newtonsoft.Json.Linq

Public Class FrmAddStore
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        doStore()
    End Sub
    Private Sub doStore()
        Dim TblName As String = ""
        Dim StName As String = UnUsedRemove(txtStore.Text)

        If StName = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If

        Dim StUpdSqLiteOth As String = ""
        Dim Rnt As String = ""
        Dim Sq_Lite As String = ""
        Dim Upd_AID As Integer = 0

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text

        jsonObjectnew("StName") = StName
        jsonObjectnew("RegKey") = RegKey

        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("Oth_AccountNo_List") = Oth_AccountNo_List
        If txtOName.Text = "" Then
            'M_Lite = "INSERT INTO TblServices (SName,Price,UName) values ('"
            'M_Lite = M_Lite & txtName.Text & "','" & ChangeNumber(txtPrice.Text) & "','" & cboUnit.Text & "');"
            jsonObjectnew("Std") = ""
        Else
            Dim Std As String = GetID_to_String_off("SELECT AID FROM TblStore  WHERE Store = '" & txtOName.Text & "' LIMIT 1")
            'M_Lite = "Update TblServices Set SName = '" & txtName.Text & "',Price = '" & ChangeNumber(txtPrice.Text) & "',UName = '" & cboUnit.Text & "' Where SName = '" & Std & "';"
            jsonObjectnew("Std") = Std
        End If



        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Store_Add", jsonToSendnew)

        If responseDictnew.ContainsKey("message") Then

            If responseDictnew("std") = 0 Then
                Sq_Lite = responseDictnew("sqlite").ToString

                If Sq_Lite <> "" Then
                    CreateTBL_Off(Sq_Lite)
                    AllStoreLoad()
                End If
                txtStore.Text = ""
                FrmStore.loadDGV()
                If AID.Text <> "" Then
                    txtOName.Text = ""
                    Me.Close()
                End If
            End If
            MsgBox(responseDictnew("message").ToString)

        End If




        'If AID.Text = "" Then
        '    TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
        '    TblName = TblName & " WHERE Store = N'" & StName & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'" & StName & "','" & RegKey & "') End;"
        'Else
        '    Upd_AID = GetString_to_ID("Select Top(1) AID From TblStore  Where  Store = N'" & StName & "' and rKey = '" & RegKey & "'")
        '    TblName = "Update TblStore Set Store = N'" & StName & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblBalance Set Store = N'" & StName & "' Where Store = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblPSaveDraft Set Station = N'" & StName & "' Where Station = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblPurchase Set Store = N'" & StName & "' Where Store = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblPurchasePrice Set Store = N'" & StName & "' Where Store = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblSale Set Store = N'" & StName & "' Where Store = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblSSaveDraft Set Store = N'" & StName & "' Where Store = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblStock Set Store = N'" & StName & "' Where Store = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblUsgDmg Set Store = N'" & StName & "' Where Store = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblStockTranfer Set FrmStore = N'" & StName & "' Where FrmStore = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        '    TblName = TblName & "Update TblStockTranfer Set ToStore = N'" & StName & "' Where ToStore = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        'End If
        ''ShKey = "Store"
        ''Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store As gName,AID,rKey From TblStore Where rKey = '" & RegKey & "'"
        ''TblCatg AID, Catg, rKey
        'If txtOName.Text = "" Then
        '    Sq_Lite = Sq_Lite & "Insert Into TblStore (Store) Values ('" & StName & "');"
        'Else
        '    Dim Std As String = GetID_to_String_off("SELECT AID FROM TblStore  WHERE Store = '" & txtOName.Text & "' LIMIT 1")
        '    Sq_Lite = Sq_Lite & "Update TblStore Set Store = '" & StName & "' Where AID = '" & Std & "';"
        '    Sq_Lite = Sq_Lite & "Update TblPurchasePrice Set Store = '" & StName & "' Where Store = '" & txtOName.Text & "';"
        '    Sq_Lite = Sq_Lite & "Update TblStock Set Store = '" & StName & "' Where Store = '" & txtOName.Text & "';"
        'End If
        'If Upd_AID <> 0 Then
        '    MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
        '    Exit Sub
        'End If
        'If TblName <> "" Then
        '    If Intr_Condi = True Then TblName = TblName & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
        '    If CreateTBL(TblName) = True Then
        '        If Sq_Lite <> "" Then
        '            CreateTBL_Off(Sq_Lite)
        '            AllStoreLoad()
        '        End If
        '        txtStore.Text = ""
        '        FrmStore.loadDGV()
        '        If AID.Text <> "" Then
        '            txtOName.Text = ""
        '            Me.Close()
        '        End If
        '    End If
        'End If
    End Sub
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtStore.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                doStore()
        End Select
    End Sub
End Class