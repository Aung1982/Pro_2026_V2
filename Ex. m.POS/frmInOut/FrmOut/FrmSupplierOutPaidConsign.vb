
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSupplierOutPaidConsign
    Public SAID As Integer
    Public CName As String
    'Currency ဖြင့် Consign မရပါ
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        SAID = 0
        CName = ""
        FrmSupplierInList.ShowDialog()
        txtCName.Text = CName
        If SAID > 0 Then
            cboName_TextChanged()
        End If
    End Sub

    Private Sub cboName_TextChanged()
        Dim dt As DataTable
        dt = Api_DtTable("http://" & ApiUrl & "/api/UCOthOut/cboName_SupplierIn/" & DbName & "/" & RegKey & "/" & SAID)
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim Amt As Double = dt.Rows(0).Item("Amt")
            If Amt > 0 Then
                txtAmtIn.Text = Tp(Amt)
                Label6.Text = "စုစုပေါင်းပေးရန်ကျန်"
            Else
                txtAmtIn.Text = Tp((-1) * Amt)
                Label6.Text = "စုစုပေါင်းရရန်ကျန်"
            End If

            'Dim FrAmt As Double = ds.Tables("E").Rows(0).Item("FrAmt")
            'If FrAmt > 0 Then
            '    txtAmtInC.Text = Tp(FrAmt)
            '    Label8.Text = "စုစုပေါင်းပေးရန်ကျန်"
            'Else
            '    txtAmtInC.Text = Tp((-1) * Amt)
            '    Label8.Text = "စုစုပေါင်းရရန်ကျန်"
            'End If
        Else
            txtClrs()
        End If
    End Sub
    '///////////New Here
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
    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        SAID = 0
        CName = ""
        txtCName.Text = ""
        txtAmtIn.Text = ""

        txtCashAccount.Text = LoginCashAccount
        'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            'Exit Sub
        End If
        cboCashBank.DataSource = CashAccount_Table
        cboCashBank.DisplayMember = "Account"
        DgvDesign2(DgvConsign)
        LoadAbt()
        txtClrs()
        LoadAmount()
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadAmount()
        If cboCashBank.Text <> "" Then
            Dim getBalance As Double = (From r In CashAccount_Table.AsEnumerable()
                                        Where r.Field(Of String)("Account") = cboCashBank.Text
                                        Select r.Field(Of Double)("Amt")).FirstOrDefault()
            txtOBalance.Text = Tp(getBalance)
        Else
            txtOBalance.Text = "0"
        End If
    End Sub
    Private Sub cboOAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboCashBank.DropDownClosed
        LoadAmount()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        DoAction()
    End Sub
    Private Sub DoAction()
        If txtCashAccount.Text = "" Then
            MsgBox("invalid your cash account!")
            Exit Sub
        End If
        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        Dim Amt As Double = ChangeNumber(txtOBalance.Text)
        Dim OutAmt As Double = ChangeNumber(txtAmount.Text)
        If OutAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        If SAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim q_clm As String = ""
        Dim q_data As String = ""

        If OutAmt = 0 Then
            MsgBox("Set the Amount!")
            Exit Sub
        End If
        If cboCashBank.Text <> "CASH" Then
            q_clm = "OutAmt_b"
            q_data = OutAmt
        Else
            q_clm = "OutAmt"
            q_data = OutAmt
        End If


        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = txtCashAccount.Text
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("Amt") = Amt.ToString
        jsonObjectnew("OutAmt") = OutAmt.ToString
        jsonObjectnew("SAID") = SAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        For Each row As DataRow In DgvConsign.Rows
            Dim map As New Dictionary(Of String, String)()
            map("isChk") = row(15).Value
            map("amt") = row(9).Value
            map("AID") = row(13).Value.ToString
            orderListnew.Add(map)
        Next

        jsonObjectnew("address") = JArray.FromObject(orderListnew)
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Me.Cursor = Cursors.WaitCursor
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoActionSupplierOutPaidConsign", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = 'SOutConsg'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = "SOutConsg"
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                If chkPrint.Checked = True Then
                    Print()
                End If
                LoadAbt()
                SAID = 0
                CName = ""
                cboCashBank.SelectedIndex = 0
                txtClrs()
                DgvConsign.DataSource = Nothing
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = 'SOutConsg'")
            Dim New_Dt As DataTable
            If rows.Length > 0 Then
                New_Dt = rows.CopyToDataTable()
                cboAboutTitle.DataSource = New_Dt
                cboAboutTitle.DisplayMember = "Abt"
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub txtClrs()
        txtCName.Text = ""
        txtAmtIn.Text = ""
        txtRemark.Text = ""
        txtAmount.Text = ""
        'txtAmountC.Text = ""
        cboAboutTitle.Text = ""
        txtOBalance.Text = ""
        cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        If SAID = 0 Then
            MsgBox("Supplier အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        FindConsign()
    End Sub

    Public Sub FindConsign()
        Dim dte1 As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim dte2 As String = txtEDate.Value.ToString("yyyy-MM-dd")

        If SAID = 0 Then
            MsgBox("Select supplier!")
            Exit Sub
        End If
        Dim cons As Boolean = False
        If chkAllConsign.Checked Then cons = True

        Try

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("SAID") = SAID.ToString
            jsonObject("dte1") = dte1
            jsonObject("dte2") = dte2
            jsonObject("iscon") = cons
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("UCOthOut/FindConsign_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DgvConsign
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 16
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Qty"
                    .Columns(6).DataPropertyName = "Price"
                    .Columns(7).DataPropertyName = "Total"
                    .Columns(8).DataPropertyName = "pAmt"
                    .Columns(9).DataPropertyName = "rAmt"
                    .Columns(10).DataPropertyName = "ConQty"
                    .Columns(11).DataPropertyName = "ConPaidQty"
                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "AID"
                    .Columns(14).DataPropertyName = "SID"
                    .Columns(15).DataPropertyName = "std"
                    'Dim R As DataRow = ds.Tables("E").NewRow
                    'Dim r1 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    'Dim r2 As Double = ds.Tables("E").Compute("SUM(pAmt)", "")
                    'Dim r3 As Double = ds.Tables("E").Compute("SUM(rAmt)", "")

                    'R("VNo") = "Total"
                    'R("Total") = r1
                    'R("pAmt") = r2
                    'R("rAmt") = r3

                    'ds.Tables("E").Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub DgvConsign_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) Handles DgvConsign.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewCheckBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As Boolean = DgvConsign.CurrentRow.Cells(15).Value
                If e.ColumnIndex = 15 Then
                    If chk Then
                        DgvConsign.CurrentRow.Cells(15).Value = False
                    Else
                        DgvConsign.CurrentRow.Cells(15).Value = True
                    End If
                    Cal_Consign_Cash()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub Cal_Consign_Cash() 'ByVal isChk As Boolean)
        Try
            Dim cAmt As Double = 0
            For i As Integer = 0 To DgvConsign.Rows.Count - 1
                With DgvConsign.Rows(i)
                    Dim isChk As Boolean = DgvConsign.Rows(i).Cells(15).Value
                    If isChk Then
                        Dim a_ As Double = DgvConsign.Rows(i).Cells(9).Value
                        cAmt += a_
                    End If
                End With
            Next
            txtAmount.Text = Tp(cAmt)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub AddToVrDGV()
        Dim rmk As String = ""
        If txtRemark.Text <> "" Then rmk = "မှတ်ချက်။    " & txtRemark.Text

        Dim Amt As Double = ChangeNumber(txtAmount.Text)
        Dim AmtC As Double = 0 ' ChangeNumber(txtCashC.Text)
        Dim s_ As String = ""
        If AmtC > 0 Then
            Amt = AmtC
            s_ = Std_Currency
        End If
        Prt_Vr_DGV_2.Rows.Clear()
        Prt_Vr_DGV_2.Rows.Add()
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = "1" ' .Cells(0).Value
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = Me.Text & "၊ " & rmk
        Prt_Vr_DGV_2.Rows(0).Cells(2).Value = "" '.Cells(3).Value
        Prt_Vr_DGV_2.Rows(0).Cells(3).Value = s_ ' Tpc(.Cells(6).Value)
        Prt_Vr_DGV_2.Rows(0).Cells(4).Value = Tpc(Amt) ' Tpc(.Cells(8).Value)

        Prt_Vr_DGV_2.Rows(0).Cells(5).Value = "" 'Tpc(.Cells(6).Value)
        Prt_Vr_DGV_2.Rows(0).Cells(6).Value = "" '.Cells(5).Value.ToString
        '    End With
        'Next
    End Sub
    Private Sub Print()
        AddToVrDGV()
        Dim Amt As Double = ChangeNumber(txtAmount.Text)
        Dim AmtC As Double = 0 ' ChangeNumber(txtCashC.Text)
        Dim rAmt As Double = ChangeNumber(txtAmtIn.Text)

        Dim NowRem As Double = rAmt - Amt
        Dim s_ As String = ""
        If AmtC > 0 Then
            Amt = AmtC
            rAmt = 0 ' ChangeNumber(txtRemainC.Text)
            NowRem = rAmt - AmtC
            s_ = Std_Currency
        End If

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = "ယခင်ကျန်ငွေ" 'lblTotal.Text
        Lbl_P(1) = "Type" 'lblPaidAmt.Text
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = "ပေးငွေ " & s_ 'lblRAmt.Text
        Lbl_P(5) = "ယခုကျန်ငွေ" 'lblCash.Text
        Lbl_P(6) = ""
        Lbl_P(7) = ""
        Lbl_P(8) = ""
        Lbl_P(9) = ""

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create("ယခင်ကျန်ငွေ", Tpc(rAmt), False))
        VouFooterList.Add(Tuple.Create("Type", cboCashBank.Text, False))
        VouFooterList.Add(Tuple.Create("ပေးငွေ " & s_, Tpc(Amt), True))
        VouFooterList.Add(Tuple.Create("ယခုကျန်ငွေ", Tpc(NowRem), False))

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tpc(rAmt)
        Lbl_Dta(1) = cboCashBank.Text 'Tpc(pAmt)
        Lbl_Dta(2) = ""
        Lbl_Dta(3) = ""
        Lbl_Dta(4) = Tpc(Amt)
        Lbl_Dta(5) = Tpc(NowRem)
        Lbl_Dta(6) = ""
        Lbl_Dta(7) = ""
        Lbl_Dta(8) = ""
        Lbl_Dta(9) = ""
        Dim b() As String = Find_SupData()
        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = CName
        V_lbl(1) = b(1)
        V_lbl(2) = b(0)
        V_lbl(3) = Me.Text ' "Supplier သို့ အကြွေးဆပ်"
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = LoginUser
        V_lbl(6) = ""
        V_lbl(7) = "0"
        V_lbl(8) = ""
        V_lbl(9) = ""
        V_lbl(10) = ""
        Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, CName, False)
    End Sub

    Private Function Find_SupData() As Array
        Dim g() As String
        ReDim g(2)
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim sLite As String = "Select  AID,SName,PhNo,Address From TblSProfile Where  AID = '" & SAID & "'"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sLite, con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                g(0) = ds.Tables("A").Rows(0).Item("PhNo").ToString
                g(1) = ds.Tables("A").Rows(0).Item("Address").ToString
            Else
                g(0) = ""
                g(1) = ""
            End If
        Catch ex As Exception
            g(0) = ""
            g(1) = ""
        End Try
        Return g
    End Function

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmSelectVrSetup.ShowDialog()
    End Sub
End Class


