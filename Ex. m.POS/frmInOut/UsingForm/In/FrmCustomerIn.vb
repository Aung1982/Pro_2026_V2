Imports Newtonsoft.Json.Linq

Public Class FrmCustomerIn
    Public CAID As Integer
    Public CName, CPh, CAddress As String

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        CAID = 0
        CName = ""
        CPh = ""
        CAddress = ""
        Dim abt As String = Me.Text
        If abt = "" Then
            MsgBox("အကြောင်းအရာ ရွေးချယ်ပါ။")
        Else
            FrmCustomerInList.isDeli = False
            FrmCustomerInList.ShowDialog()
            txtCName.Text = CName
        End If
    End Sub

    Private Sub DgvDesign2(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
        CAID = 0
        CName = ""
        txtCName.Text = ""

        CPh = ""
        CAddress = ""
        If Me.Text = "အကြွေးရငွေ (ငွေပမာဏဖြင့်)" Then
            pnlPrinter.Visible = True
        Else
            pnlPrinter.Visible = False
            chkPrint.Checked = False
        End If

        cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(True))
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"

        DgvDesign2(DgvRow)
        loadToday()

        LoadAbt()

        If x_VrInPoint = True Then
            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            'DgvRow.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            'DgvRow.Columns(2).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub Dele()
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
                            txtClrs()
                            cboCashBank.SelectedText = 0
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Async Sub loadToday()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("type") = GetDoType()
            jsonObject("isDeli") = "0"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/loadToday_forPaidByVouAndDeli", jsonToSend)
            Me.Cursor = Cursors.Arrow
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
                    .ColumnCount = 2
                    .Columns(0).DataPropertyName = "Name_"
                    .Columns(1).DataPropertyName = "InTotal"
                    '.Columns(2).DataPropertyName = "InAmt_b"
                    '.Columns(3).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(InTotal)", "")
                    'Dim r2 As Double = dt.Compute("SUM(InAmt_b)", "")
                    R("Name_") = "Total"
                    R("InTotal") = r1
                    'R("InAmt_b") = r2
                    dt.Rows.Add(R)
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
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DoAction()
    End Sub
    Private Sub DoAction()
        If LoginCashAccount = "" Then
            MsgBox("invalid your cash account!")
            Exit Sub
        End If
        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If
        Dim TranAmt As Double = ChangeNumber(txtAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        If CAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        If TranAmt = 0 Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If
        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim Disc As Double = ChangeNumber(txtDiscount.Text)

        Me.Cursor = Cursors.WaitCursor
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtCashAccount") = LoginCashAccount
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("TranAmt") = TranAmt.ToString
        jsonObjectnew("Disc") = Disc.ToString
        jsonObjectnew("CAID") = CAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim t As String = GetDoType()
        jsonObjectnew("t") = t
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoAction", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Print()
                Dim Dr() As DataRow = ExpenseTitle_Table.Select("Abt = '" & abt & "'  and Type = '" & t & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = ExpenseTitle_Table.NewRow
                    R("Abt") = abt
                    R("Type") = t
                    ExpenseTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()
                cboCashBank.SelectedIndex = 0
                CAID = 0
                CName = ""
                CPh = ""
                CAddress = ""
                txtClrs()
                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Function GetDoType() As String
        Dim rtn As String = ""
        Select Case Me.Text
            Case "အကြွေးရငွေ (ငွေပမာဏဖြင့်)"
                rtn = "CInByAmt"
            Case "စရံရ (Advance received)" '"စရံရငွေ"
                rtn = "CInSaYan"
            Case "ပေးရန်ရှိစာရင်းသွင်းရန်"
                rtn = "CInPayYanShiNote"
            Case "ခေတ္တချေးငွေ-ကြိုတင်ငွေ-စိုက်ငွေ (ရ)" ' "ခေတ္တချေးငွေ/ကြိုတင်ငွေ/စိုက်ငွေ (ရ)"
                rtn = "CInSiteBack"
        End Select
        Return rtn
    End Function
    Private Sub LoadAbt()
        Try
            Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = '" & GetDoType() & "'")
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
        txtRemark.Text = ""
        txtAmount.Text = ""
        cboAboutTitle.Text = ""
        cboCashBank.SelectedIndex = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmSelectVrSetup.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Print()
        If chkPrint.Checked = True Then
            AddToVrDGV()
            Dim Lbl_P() As String
            ReDim Lbl_P(9)
            Lbl_P(0) = Label6.Text
            Lbl_P(1) = "ပေးငွေ"
            Lbl_P(2) = ""
            Lbl_P(3) = ""
            Lbl_P(4) = "လျော့ငွေ"
            Lbl_P(5) = ""
            Lbl_P(6) = ""
            Lbl_P(7) = ""
            Lbl_P(8) = ""
            Lbl_P(9) = ""
            Dim tAmt As Double = 0 ' ChangeNumber(txtAmtIn.Text)
            Dim pAmt As Double = ChangeNumber(txtAmount.Text)
            Dim RAmt As Double = ChangeNumber(txtDiscount.Text)

            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
            VouFooterList.Add(Tuple.Create(Label6.Text, Tpc(tAmt), False))
            VouFooterList.Add(Tuple.Create("ပေးငွေ", Tpc(pAmt), False))
            VouFooterList.Add(Tuple.Create("လျော့ငွေ", Tpc(RAmt), False))

            Dim Lbl_Dta() As String
            ReDim Lbl_Dta(9)
            Lbl_Dta(0) = Tpc(tAmt)
            Lbl_Dta(1) = Tpc(pAmt)
            Lbl_Dta(2) = ""
            Lbl_Dta(3) = ""
            Lbl_Dta(4) = Tpc(RAmt)
            Lbl_Dta(5) = ""
            Lbl_Dta(6) = ""
            Lbl_Dta(7) = ""
            Lbl_Dta(8) = ""
            Lbl_Dta(9) = ""

            Dim V_lbl() As String
            ReDim V_lbl(11)
            V_lbl(0) = txtCName.Text
            V_lbl(1) = CAddress ' txtAddress.Text
            V_lbl(2) = CPh ' txtPh.Text
            V_lbl(3) = "( - )" 'txtVr.Text
            V_lbl(4) = LoginDate & ": " & TimeOfDay()
            V_lbl(5) = RegAcNo
            V_lbl(6) = ""
            V_lbl(7) = "0"
            V_lbl(8) = ""
            V_lbl(9) = ""
            V_lbl(10) = ""
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, txtCName.Text, False)
        End If
    End Sub
    Private Sub AddToVrDGV()
        Dim Amt As Double = ChangeNumber(txtAmount.Text)
        Dim Dis As Double = ChangeNumber(txtDiscount.Text)
        Prt_Vr_DGV_2.Rows.Clear()
        Prt_Vr_DGV_2.Rows.Add()
        Dim rmk As String = ""
        If txtRemark.Text <> "" Then rmk = "မှတ်ချက်။    " & txtRemark.Text
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = "1" ' .Cells(0).Value
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = "အကြွေးရငွေ၊ " & rmk
        Prt_Vr_DGV_2.Rows(0).Cells(2).Value = "" '.Cells(3).Value
        Prt_Vr_DGV_2.Rows(0).Cells(3).Value = "" ' Tpc(.Cells(6).Value)
        Prt_Vr_DGV_2.Rows(0).Cells(4).Value = Tpc(Amt) ' Tpc(.Cells(8).Value)
        Prt_Vr_DGV_2.Rows(0).Cells(5).Value = Tpc(Dis)
        Prt_Vr_DGV_2.Rows(0).Cells(6).Value = "" '.Cells(5).Value.ToString
    End Sub

End Class
