Imports System.Security.Cryptography
Imports Microsoft.AspNetCore.SignalR.Client
Imports Newtonsoft.Json.Linq

Public Class FrmUpdateCatgBrdName
    Private client As SignalRClient
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                doStore()
        End Select
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        doStore()
    End Sub
    Private Sub doStore()
        Dim TblName As String = ""
        Dim StName As String = UnUsedRemove(txtName.Text)

        If StName = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If

        Dim StUpdSqLiteOth As String = ""
        'Dim b As String = ""
        Dim Sq_Lite As String = ""
        Dim Upd_AID As Integer = 0
        Select Case FrmEditCatgBrdN.cboType.Text
            Case "အမျိုးအစား"
                ' TblName = "Update TblPurchase Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '"Update TblSale Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                ' "Update TblStock Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '  "Update TblUsgDmg Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '  "Update TblStockTranfer Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"

                Dim Std As String = GetID_to_String_off("SELECT AID FROM TblCatg  WHERE Catg = '" & txtOName.Text & "' LIMIT 1")
                Sq_Lite = "Update TblCatg Set Catg = '" & txtName.Text & "' Where AID = '" & Std & "';" &
             "Update TblStock Set Catg = '" & txtName.Text & "' Where Catg = '" & txtOName.Text & "';"

                'b = "Select DISTINCT Catg as dta From TblStock Where Catg <>'' and Catg IS NOT NULL"

            Case "အမျိုးအစား ခွဲ"
                '             TblName = "Update TblPurchase Set SubCatg = N'" & txtName.Text & "' Where SubCatg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '"Update TblSale Set SubCatg = N'" & txtName.Text & "' Where SubCatg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                ' "Update TblStock Set SubCatg = N'" & txtName.Text & "' Where SubCatg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '  "Update TblUsgDmg Set SubCatg = N'" & txtName.Text & "' Where SubCatg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '  "Update TblStockTranfer Set SubCatg = N'" & txtName.Text & "' Where SubCatg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"

                Dim Std As String = GetID_to_String_off("SELECT AID FROM TblSubCatg  WHERE SubCatg = '" & txtOName.Text & "' LIMIT 1")
                Sq_Lite = "Update TblSubCatg Set SubCatg = '" & txtName.Text & "' Where AID = '" & Std & "';" &
             "Update TblSubCatg Set SubCatg = '" & txtName.Text & "' Where Catg = '" & txtOName.Text & "';"

                'b = "Select DISTINCT SubCatg as dta From TblStock Where SubCatg <>'' and SubCatg IS NOT NULL"

            Case "Brand Name"
                '                TblName = "Update TblPurchase Set BrdnName = N'" & txtName.Text & "' Where BrdnName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '"Update TblSale Set BrdnName = N'" & txtName.Text & "' Where BrdnName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '"Update TblStock Set BrdnName = N'" & txtName.Text & "' Where BrdnName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '"Update TblUsgDmg Set BrdnName = N'" & txtName.Text & "' Where BrdnName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';" &
                '"Update TblStockTranfer Set BrdnName = N'" & txtName.Text & "' Where BrdnName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"

                Dim Std As String = GetID_to_String_off("SELECT AID FROM TblBrdnName  WHERE BrdnName = '" & txtOName.Text & "' LIMIT 1")
                Sq_Lite = "Update TblBrdnName Set BrdnName = '" & txtName.Text & "' Where AID = '" & Std & "';" &
             "Update TblBrdnName Set BrdnName = '" & txtName.Text & "' Where Catg = '" & txtOName.Text & "';"
                'b = "Select DISTINCT BrdnName as dta From TblStock Where BrdnName <>'' and BrdnName IS NOT NULL"

        End Select
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("cboType") = FrmEditCatgBrdN.cboType.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegKey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/Dele_Stock_PurchaseUnit_Chk_AID", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Task.Run(Async Function()
                             Await client.HubConnection.InvokeAsync("SendMessage", RegAcNo, Sq_Lite)
                         End Function)
                If Sq_Lite <> "" Then
                    If SrvCloud = "c" Then CreateTBL_Off(Sq_Lite)
                    'AllStoreLoad()
                End If
                txtName.Text = ""
                FrmEditCatgBrdN.Load_data(FrmEditCatgBrdN.cboType.Text)

                txtOName.Text = ""
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If



        'If AID.Text = "" Then
        '    TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg"
        '    TblName = TblName & " WHERE Catg = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" & txtName.Text & "','" & RegKey & "') End;"
        'Else
        Upd_AID = GetString_to_ID("Select Top(1) AID From TblCatg  Where  Catg = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")

        StUpdSqLiteOth = Sq_Lite

        If Upd_AID <> 0 Then
            MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
            Exit Sub
        End If
        If TblName <> "" Then
            If Intr_Condi = True Then TblName = TblName & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
            If CreateTBL(TblName) = True Then
                If Sq_Lite <> "" Then
                    If SrvCloud = "c" Then CreateTBL_Off(Sq_Lite)
                    'AllStoreLoad()
                End If
                txtName.Text = ""
                FrmEditCatgBrdN.Load_data(FrmEditCatgBrdN.cboType.Text)

                txtOName.Text = ""
                Me.Close()

            End If
        End If
    End Sub

    Private Sub FrmUpdateCatgBrdName_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        client = New SignalRClient()

        Task.Run(Async Function()
                     Await client.InitConnection(RegAcNo)
                 End Function)
    End Sub
End Class