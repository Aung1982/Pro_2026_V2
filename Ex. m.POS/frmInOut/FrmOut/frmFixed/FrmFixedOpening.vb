'Public Class FrmFixedOpening
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq
Imports Spire.Xls

Public Class FrmFixedOpening
    Public OAID As Integer
    Public OName As String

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

        DgvDesign2(DgvRow)
        loadToday()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        OName = ""
        OAID = 0

    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
                'Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("cash") = cash.ToString
                jsonObjectnew("bank") = "0"
                jsonObjectnew("S_AID") = ""
                jsonObjectnew("MeText") = Me.Text
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_FixedAssets", jsonToSendnew)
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
    'Dim dAmt As Double = cash
    'Dim cb As String = "CASH"
    'If bank > 0 Then
    '    cb = "BANK"
    '    dAmt = bank
    'End If

    'Dim d As String = "Delete From TblBalance Where AID = '" & aid & "' and rKey ='" & RegKey & "';"
    'd = d & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & " / Delete',N'" & RegAcNo & "','" & RegKey & "',N'" & cb & " / Amount: " & Tp(dAmt) & "');"
    'Dim S_AID As String = DgvRow.CurrentRow.Cells(4).Value.ToString
    'If S_AID <> "" Then
    '    Dim g() As String = S_AID.Split("#")
    '    If g.Count > 0 Then
    '        For i As Integer = 0 To g.Count - 2
    '            If g(i).ToString <> "" Then
    '                d = d & "Update TblBalance Set isSYFixedUsed = '0' Where AID = '" & g(i) & "' and rKey = '" & RegKey & "';"
    '            End If
    '        Next
    '    End If
    'End If
    ''log ထပ်ထည့်ရန်
    'If CreateTBL(d) Then
    '    DgvRow.Rows.Remove(DgvRow.CurrentRow)
    '    MsgBox("Delete complete!")
    'End If

    'Private Sub Edit()
    '    MenuStrip1.Hide()
    '    Try

    '        Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
    '        Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
    '        Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
    '        Dim cb As String = "CASH"
    '        Dim qy_ As String = "OutAmt"
    '        If aid <> "" Then
    '            With FrmEditInCashAccount
    '                If bank > 0 Then
    '                    cb = "BANK"
    '                    qy_ = "OutAmt_b"
    '                    .txtAmt.Text = Tp(bank)
    '                Else
    '                    .txtAmt.Text = Tp(cash)
    '                End If
    '                .ShowDialog()
    '                Dim eAmt As Double = ChangeNumber(.txtAmt.Text)
    '                Dim ed_ As String = "Update TblBalance Set " & qy_ & " = '" & eAmt & "' Where AID = '" & aid & "' and rKey = '" & RegKey & "';"
    '                ed_ = ed_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & " / Edit',N'" & RegAcNo & "','" & RegKey & "',N'" & cb & " / Amount: " & Tp(eAmt) & "');"
    '                If CreateTBL(ed_) Then
    '                    loadToday()
    '                    MsgBox("Update complete!")
    '                    txtClrs()
    '                    cboCashBank.SelectedText = 0
    '                End If
    '            End With
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub loadToday()
        Try
            'Dim LDate = LoginDate.ToString("yyyy-MM-dd")
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("isBankLone") = "0"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("UCFix/loadToday_FixedOpening", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            ' Abt,FixNetAmount,FixAmount,AID 
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False ' "N'စားရင်းဖွင့် ပုံသေပိုင်'
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Abt"
                    .Columns(1).DataPropertyName = "FixNetAmount"
                    .Columns(2).DataPropertyName = "FixAmount"
                    .Columns(3).DataPropertyName = "AID"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(FixNetAmount)", "")
                    Dim r2 As Double = dt.Compute("SUM(FixAmount)", "")
                    R("Abt") = "Total"
                    R("FixNetAmount") = r1
                    R("FixAmount") = r2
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
    'Private Sub cboOAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboCashBank.DropDownClosed
    '    LoadAmount()
    'End Sub
    'Private Sub LoadAmount()
    '    If cboCashBank.Text <> "" Then
    '        Dim getBalance As Double = (From r In CashAccount_Table.AsEnumerable()
    '                                    Where r.Field(Of String)("Account") = cboCashBank.Text
    '                                    Select r.Field(Of Double)("Amt")).FirstOrDefault()
    '        txtOBalance.Text = Tp(getBalance)
    '    Else
    '        txtOBalance.Text = "0"
    '    End If
    'End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        DoAction()
    End Sub
    Private Sub DoAction()
        'Dim isNotOpening As Boolean = True
        'If chkOpening.Checked = True Then
        '    isNotOpening = False
        'End If
        If OAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ")
            Exit Sub
        End If
        Dim NetAmt As String = ChangeNumber(txtNetAmt.Text)
        If NetAmt < 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(cboAbout.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)
        'Dim qy_ As String = "OutAmt"
        ''Dim qy_in As String = "InAmt"
        'If cboCashBank.Text <> "CASH" Then
        '    qy_ = "OutAmt_b"
        '    'qy_in = "InAmt_b"
        'End If

        Dim PerMonth As Integer = ChangeNumber(txtFixedMonth.Text)
        If PerMonth <= 0 Then
            MsgBox("ငွေ Amount မှားနေသည်။")
            Exit Sub
        End If
        If PerMonth <= 0 Then
            MsgBox("သက်တမ်း မှားနေသည်။")
            Exit Sub
        End If
        'New
        Dim Dt_e As String = pikEDate.Value.ToString("yyyy-MM-dd")
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("Amt") = ChangeNumber(txtAmount.Text).ToString
        jsonObjectnew("NetAmt") = NetAmt.ToString
        jsonObjectnew("PerMonth") = PerMonth.ToString
        jsonObjectnew("Dt_e") = Dt_e
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("isCondsign") = ChkIsConsign.Checked
        jsonObjectnew("OAID") = OAID.ToString
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/FixedOpening", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtClrs()
                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    '        Dim EDate As Date = Dt_e.AddMonths(PerMonth)
    '        EDate = EDate.AddDays(-1)
    '        Dim NetAmt As Double = (TranAmt / PerMonth) ' / 30.41666
    '        'Select Title,ISNULL(PerAmt,0) As InAmt,AID,Store,Remark From TbFixedAccess Where LstDate >='" & SDt & "' and IDate <= '" & SDt & "'" & StoStr
    '        'Select Abt,PerAmt From TblBalance  Where LstDate >='" & SDt & "' and fixStDate <= '" & SDt & "'" & StoStr

    '        Dim op_clm As String = ""
    '        Dim op_dta As String = ""
    '        If isAppInRealWorkflow = False Then
    '            op_clm = ",isOpening"
    '            op_dta = ",(SELECT TOP 1 isAppStarting FROM TblAppSett WHERE rKey = '" & RegKey & "')"
    '        End If
    '        Dim sq As String = "INSERT INTO TblBalance (VNo," & qy_ & ",Abt,rKey,Store,bankName,CashAccount,Type,Remark,PrdMonth,LstDate,PerAmt,SY_AID_Fixed,fixStDate" & op_clm & ") values (" &
    '  "N'ပုံသေပိုင်ဝယ် (fixed assets)','" & TranAmt & "',N'" & abt & "','" & RegKey & "',N'" & LoginStore & "',N'" & cboCashBank.Text &
    '"',N'" & txtCashAccount.Text & "','OutFxAsst',N'" & rmk & "','" & PerMonth & "','" & EDate.Date & "','" & NetAmt & "','" & FrmSaYanForFixed.SY_AID & "','" & Dt_e & "'" & op_dta & ");"

    '        sq = sq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & "',N'" & RegAcNo & "','" & RegKey & "',N'" & cboCashBank.Text & " / Amount: " & Tp(TranAmt) & "');"
    '        If CreateTBL(sq & FrmSaYanForFixed.SY_Qry) = True Then

    '            cboCashBank.SelectedIndex = 0
    '            txtClrs()
    '            MsgBox("Save complete!")
    '            loadToday()
    '        End If

    'Private Sub LoadAbt()
    '    Dim rows() As DataRow = ExpenseTitle_Table.Select("Type = 'OutFxAsst'")
    '    Dim New_Dt As DataTable
    '    If rows.Length > 0 Then
    '        New_Dt = rows.CopyToDataTable()
    '        cboAbout.DataSource = New_Dt
    '        cboAbout.DisplayMember = "Abt"
    '    End If
    'End Sub
    Private Sub txtClrs()
        txtNetAmt.Text = ""
        txtRemark.Text = ""
        txtAmount.Text = ""
        txtFixedMonth.Text = "1"

        txtOName.Text = ""
        txtAmtIn.Text = ""
        OName = ""
        OAID = 0
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub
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
                        MenuStrip1.Location = New Point(e.X, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged, txtFixedMonth.TextChanged
        CalAmount()
        'txtNetAmt.Text = ChangeNumber(txtAmount.Text) - ChangeNumber(txtSaYanAmt.Text)
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles pikEDate.ValueChanged
        CalAmount()
        'TextBox1.Text = DateTimePicker1.Value.ToString("dd/MM/yyyy")
    End Sub

    Private Sub CalAmount()
        Dim amt As Double = ChangeNumber(txtAmount.Text)
        Dim mth As Integer = ChangeNumber(txtFixedMonth.Text)
        If amt > 0 And mth > 0 Then
            Dim dt As Date = pikEDate.Value
            Dim today As Date = Date.Today
            Dim diffMonth As Integer = DateDiff(DateInterval.Month, dt, today)

            Dim PeMth As Double = amt / mth
            Dim net As Double = (mth - diffMonth) * PeMth
            txtNetAmt.Text = CInt(net)
            'MessageBox.Show("Month Difference = " & diffMonth)

        Else
            txtNetAmt.Text = "0"
        End If
    End Sub
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        OAID = 0
        OName = ""
        FrmOtherUserList.isFixed = 1
        FrmOtherUserList.ShowDialog()
        txtOName.Text = OName
        If OAID > 0 Then
            CalculateB()
        End If
    End Sub
    Private Sub CalculateB()
        'Dim Q As String = "(Select Sum((OutAmt + OutAmt_b) - (InAmt  + InAmt_b)) from TblBalance As D1 where D1.OAID = S.AID and rKey = '" + RegKey + "' Group By D1.OAID) As Balance"
        'Dim qry As String = "Select " + Q + " from TblOProfile As S Where rKey = '" & RegKey & "' and AID = '" & OAID & "'"
        'Dim Amt As Double = GetString_to_Double(qry)
        Dim Amt As Double = 0 'GetDataFromApi("http://" & ApiUrl & "/api/Cash/CalculateB/" & DbName & "/" & RegKey & "/" & OAID)
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("OAID") = OAID.ToString
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Cash/CalculateB_2", jsonToSend)
        If api.Success Then
            Amt = ChangeNumber(api.val_1)
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        If Amt > 0 Then
            txtAmtIn.Text = Tp(Amt)
            Label9.Text = "စုစုပေါင်းရရန်ကျန်"
        Else
            txtAmtIn.Text = Tp((-1) * Amt)
            Label9.Text = "စုစုပေါင်းပေးရန်ကျန်"
        End If
    End Sub
End Class


