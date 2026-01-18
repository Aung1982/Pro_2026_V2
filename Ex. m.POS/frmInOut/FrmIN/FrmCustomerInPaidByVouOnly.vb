Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmCustomerInPaidByVouOnly

    Public CAID As Integer
    Public CName As String
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke
            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub FrmCustomerInPaidByVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        CAID = 0
        CName = ""
        txtCName.Text = ""
        txtAmtIn.Text = ""

        If Me.Text = "Deli COD ရငွေ" Then
            lblgpName.Text = "Delivery"
        Else
            lblgpName.Text = "Customer"
        End If

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ဘောက်ချာလိုက်ငွေချေရန်", Nothing, New EventHandler(AddressOf PaidByVr))
        MenuStrip2.Items.Add("ဘောက်ချာလိုက် ပေးငွေစာရင်းပြင်ရန်", Nothing, New EventHandler(AddressOf EditByVr))
        MenuStrip2.Hide()
        AddHandler DGVVr.MouseClick, AddressOf DataGridView2_MouseClick
        DgvDesign2(DGVVr)

        DgvDesign2(DgvRow)
        loadToday()

        DGVVr.DataSource = Nothing
        'DGVVr.DataSource = Nothing

        'MenuStrip1.Font = Ft11
        'MenuStrip1.ForeColor = Color.White
        'MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit))
        'MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        'MenuStrip1.Hide()

        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub PaidByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(10).Value.ToString)
            Dim pQty As Double = ChangeNumber(DGVVr.CurrentRow.Cells(14).Value.ToString)
            'Dim RtnQty As Double = GetString_to_Double("Select Sum(ISNULL(RQty,0)) as OQty From TblSale Where VNo = N'" &
            '                                           DGVVr.CurrentRow.Cells(2).Value & "'  and isReturn = '1' and CID = '" & CAID_ & "' Group By VNo")
            Dim Vno As String = (DGVVr.CurrentRow.Cells(2).Value.ToString)
            Dim RtnQty As Double = 0 ' GetDataFromApi("http://" & ApiUrl & "/api/Cash/Cash_RtnQty/" & DbName & "/" & Vno & "/" & CAID_ & "/" & RegKey)
            'New
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            jsonObject("CAID_") = CAID_.ToString
            Dim jsonToSend As String = jsonObject.ToString()
            'Dim dt As DataTable = PostJsonToApi_DT("Cash/Cash_RtnQty_2", jsonToSend)
            Dim api As ApiResult = PostJsonToApi_DT("Cash/Cash_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            'New End
            If pQty <= RtnQty Then
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အကြွေးဆပ်မရပါ!")
                Exit Sub
            End If

            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            If DGVVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If
            Dim DliName As String = DGVVr.CurrentRow.Cells(11).Value.ToString
            Dim CAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(6).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(7).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmCPaidByVr
                    .Text = Me.Text
                    .txtCash.Text = "0"
                    .txtRAmt.Text = BAmt
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtSDt.Text = DGVVr.CurrentRow.Cells(1).Value
                    .txtRemark.Text = ""
                    .txtVr.Text = DGVVr.CurrentRow.Cells(2).Value
                    .txtCName.Text = DGVVr.CurrentRow.Cells(3).Value
                    Dim v_() As String = Find_CustData(CAID_)
                    .txtAddress.Text = v_(1)
                    .txtPh.Text = v_(0)
                    .DAID.Text = DGVVr.CurrentRow.Cells(12).Value.ToString
                    .DmAID.Text = DGVVr.CurrentRow.Cells(13).Value.ToString
                    .txtDName.Text = DliName
                    .CAID.Text = CAID_
                    .ShowDialog()
                    loadToday()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Function Find_CustData(ByVal aid As Integer) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim sLite As String = "Select PhNo,Address From TblCProfile Where AID = '" & aid & "' LIMIT 1"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sLite, con_off)
            da.Fill(ds, "A")
            Dim dt As DataTable
            dt = ds.Tables("A")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Rtn(0) = dt.Rows(0).Item("PhNo").ToString
                Rtn(1) = dt.Rows(0).Item("Address").ToString
            Else
                Rtn(0) = ""
                Rtn(1) = ""
            End If
        Catch ex As Exception
            Rtn(0) = ""
            Rtn(1) = ""
        End Try
        Return Rtn
    End Function
    Private Sub EditByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(10).Value.ToString)
            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            If DGVVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If

            Dim pQty As Double = ChangeNumber(DGVVr.CurrentRow.Cells(14).Value.ToString)
            'Dim RtnQty As Double = GetString_to_Double("Select Sum(ISNULL(RQty,0)) as OQty From TblSale Where VNo = N'" &
            '                                           DGVVr.CurrentRow.Cells(2).Value & "'  and isReturn = '1' and CID = '" & CAID_ & "' Group By VNo")
            Dim Vno As String = (DGVVr.CurrentRow.Cells(2).Value.ToString)
            Dim RtnQty As Double = 0 ' GetDataFromApi("http://" & ApiUrl & "/api/Cash/Cash_RtnQty/" & DbName & "/" & Vno & "/" & CAID_ & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            jsonObject("CAID_") = CAID_.ToString
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Cash/Cash_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If pQty <= RtnQty Then
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အကြွေးဆပ်မရပါ!")
                Exit Sub
            End If
            Dim Deli As String = DGVVr.CurrentRow.Cells(11).Value.ToString
            Dim CAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(6).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(7).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmCEditByVr
                    '.Text = "ပြင်ရန် " & FrmCustomerIn.Text
                    'If Deli <> "" Then .Text = "ပြင်ရန် " & FrmCustomerIn.Text & " (" & Deli & ")"
                    .Text = "ပြင်ရန် " & Me.Text
                    If Deli <> "" Then .Text = "ပြင်ရန် " & Me.Text & " (" & Deli & ")"
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtOrgPaidAmt.Text = PAmt
                    .txtVr.Text = DGVVr.CurrentRow.Cells(2).Value
                    .txtSDt.Text = DGVVr.CurrentRow.Cells(1).Value

                    .CAID.Text = CAID_
                    .DAID.Text = DGVVr.CurrentRow.Cells(12).Value.ToString
                    .DmAID.Text = DGVVr.CurrentRow.Cells(13).Value.ToString
                    .txtDName.Text = Deli

                    Dim Name_ As String = ""
                    Dim jsonObj As New JObject()
                    jsonObj("RegKey") = RegKey
                    jsonObj("CAID_") = CAID_.ToString
                    Dim jsonSend As String = jsonObj.ToString()
                    Dim ai As ApiResult = PostJsonToApi_DT("Cash/EditByVr_Name_2", jsonSend)
                    If ai.Success Then
                        Name_ = ai.val_1
                    Else
                        MsgBox("Error: " & ai.Message & " (Code: " & ai.ErrorCode & ")")
                        Exit Sub
                    End If

                    If Name_ <> "" Then
                        .txtCName.Text = Name_
                    Else
                        .CAID.Text = ""
                        .txtCName.Text = ""
                        MsgBox("Invalid Customer!")
                        Exit Sub
                    End If
                    .ShowDialog()
                    loadToday()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub DataGridView2_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Try
            If DGVVr.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGVVr.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGVVr.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGVVr.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X, e.Y + 130)
                        MenuStrip2.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            'MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub

    Public Sub PaidByVouchercusp(ByVal sdt As String, ByVal edt As String, ByVal ID As Integer, ByVal findtype As String, ByVal meText As String, ByVal isDeli As Boolean)
        Me.Cursor = Cursors.WaitCursor
        Try
            If isDeli = False Then
                DGVVr.Columns(11).Visible = False
            Else
                DGVVr.Columns(11).Visible = True
            End If
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sdt") = edt
            jsonObject("edt") = sdt
            jsonObject("LoginStore") = LoginStore
            jsonObject("findString") = findtype
            jsonObject("MeText") = meText
            jsonObject("CID") = ID.ToString
            jsonObject("isDeli") = isDeli
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/PaidByVouchercusp_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                Me.Cursor = Cursors.Arrow
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With DGVVr
                .Visible = True
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "paidAmt"
                    .Columns(8).DataPropertyName = "BlcAmt"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "CID"
                    .Columns(11).DataPropertyName = "DName"
                    .Columns(12).DataPropertyName = "DliAID"
                    .Columns(13).DataPropertyName = "DMenAID"
                    .Columns(14).DataPropertyName = "pQty"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    .Columns(5).Visible = False
                End If
            End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        CAID = 0
        CName = ""
        Dim abt As String = Me.Text
        If abt = "" Then
            MsgBox("အကြောင်းအရာ ရွေးချယ်ပါ။")
        Else
            If Me.Text = "Deli COD ရငွေ" Then
                FrmCustomerInList.isDeli = True
                FrmCustomerInList.lblTile.Text = "Deli အမည်ရွေးချယ်ရန်"
            Else
                FrmCustomerInList.isDeli = False
                FrmCustomerInList.lblTile.Text = "ဝယ်သူ အမည်ရွေးချယ်ရန်"
            End If
            FrmCustomerInList.ShowDialog()
            txtCName.Text = CName
            If CAID > 0 Then
                cboName_TextChanged()
            End If
        End If
    End Sub
    Private Sub cboName_TextChanged()
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("CAID") = CAID.ToString()
        jsonObject("MeText") = Me.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Cash/cboName_TextChanged_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        'New End
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim Amt As Double = dt.Rows(0).Item("Amt")
            If Amt > 0 Then
                txtAmtIn.Text = Tp(Amt)
                Label6.Text = "စုစုပေါင်းရရန်ကျန်"
            Else
                txtAmtIn.Text = Tp((-1) * Amt)
                Label6.Text = "စုစုပေါင်းပေးရန်ကျန်"
            End If
        Else
            txtAmtIn.Text = "0"
        End If
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        If CAID = 0 Then
            MsgBox(lblgpName.Text & " အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        FindByVr()
    End Sub
    Private Sub FindByVr()
        Dim dte1 As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim dte2 As String = txtEDate.Value.ToString("yyyy-MM-dd")
        Dim isdli As Boolean = False
        If Me.Text = "Deli COD ရငွေ" Then
            isdli = True
        End If
        PaidByVouchercusp(dte1, dte2, CAID, "CustomerIn", Me.Text, isdli)
    End Sub
    Private Sub loadToday()
        Try
            Dim isD As Integer = 0
            If Me.Text = "Deli COD ရငွေ" Then
                isD = 1
            End If
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("type") = GetDoType()
            jsonObject("isDeli") = isD.ToString
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/loadToday_forPaidByVouAndDeli", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            'New End
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Name_"
                    .Columns(1).DataPropertyName = "InAmt"
                    .Columns(2).DataPropertyName = "InAmt_b"
                    .Columns(3).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(InAmt_b)", "") 'OutAmt,OutAmt_b

                    Dim rR1 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim rR2 As Double = dt.Compute("SUM(OutAmt_b)", "")
                    R("Name_") = "ပြင်ဆင်ခြင်းသို့ ပြန်အမ်း"
                    R("InAmt") = rR1
                    R("InAmt_b") = rR2

                    Dim Rw As DataRow = dt.NewRow
                    Rw("Name_") = "Total"
                    Rw("InAmt") = r1 - rR1
                    Rw("InAmt_b") = r2 - rR2

                    If rR1 > 0 Or rR2 > 0 Then dt.Rows.Add(R)
                    dt.Rows.Add(Rw)
                    .DataSource = dt
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try

    End Sub

    Private Function GetDoType() As String
        Dim rtn As String = ""
        Select Case Me.Text
            Case "အကြွေးရငွေ (ဘောက်ချာဖြင့်)"
                rtn = "CInByVou"
            Case "Deli COD ရငွေ"
                rtn = "CInCODYa"

        End Select
        Return rtn
    End Function

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvRow.MouseClick
        Try
            If DgvRow.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvRow.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvRow.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvRow.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X + 300, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
                Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("cash") = cash.ToString
                jsonObjectnew("bank") = bank.ToString
                jsonObjectnew("MeText") = Me.Text
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CustomerIn", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        loadToday()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
            Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
            If aid <> "" Then
                With FrmEditInCashAccount
                    If bank > 0 Then
                        .txtAmt.Text = Tp(bank)
                    Else
                        .txtAmt.Text = Tp(cash)
                    End If
                    .ShowDialog()
                    Dim eAmt As Double = ChangeNumber(.txtAmt.Text)
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = aid
                    jsonObjectnew("cash") = cash.ToString
                    jsonObjectnew("bank") = bank.ToString
                    jsonObjectnew("eAmt") = eAmt.ToString

                    jsonObjectnew("MeText") = Me.Text
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey

                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Edit_CustomerIn", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            loadToday()
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If

                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
