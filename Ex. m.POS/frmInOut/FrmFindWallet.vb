Imports Newtonsoft.Json.Linq

Public Class FrmFindWallet
    Dim UC_LedgerRecord As UCLedgerRecord = New UCLedgerRecord
    Private Sub LoadCashAccount(dt As DataTable)
        pnlShop.Controls.Clear()
        pnlShop.AutoScroll = True

        Const ItemWidth As Integer = 110
        Const ItemHeight As Integer = 44
        Const MarginX As Integer = 8
        Const MarginY As Integer = 8
        Const StartLeft As Integer = 19
        Const StartTop As Integer = 8
        Dim Col As Integer = 0
        Dim Row As Integer = 0
        Dim i As Integer = 1

        For Each dr As DataRow In dt.Rows
            Dim lbl As New Label
            With lbl
                .Name = "Slt" & i
                'If dr("Store").ToString = "" Then
                '    .Text = "All"
                'Else
                .Text = dr("CashAccount").ToString
                'End If
                .Tag = dr("CashAccount").ToString

                .Width = ItemWidth
                .Height = ItemHeight
                .AutoSize = False
                '==========================
                .Left = StartLeft + (Col * (ItemWidth + MarginX))
                .Top = StartTop + (Row * (ItemHeight + MarginY))
                .TextAlign = ContentAlignment.MiddleCenter
                .Cursor = Cursors.Hand
                If LoginCashAccount = dr("CashAccount").ToString Then
                    .BackColor = Color.FromArgb(26, 92, 107)
                    .ForeColor = Color.White
                Else
                    .BackColor = Color.White ' FromArgb(230, 230, 230)
                    .ForeColor = Color.Black
                End If
                .BorderStyle = BorderStyle.None
                .Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
            End With
            AddHandler lbl.Click, AddressOf CA_Click
            pnlShop.Controls.Add(lbl)
            i += 1
            '==========================
            ' Next Column
            '==========================
            Col += 1
            If Col = 4 Then
                Col = 0
                Row += 1
            End If
        Next

    End Sub
    Private Sub CA_Click(sender As Object, e As EventArgs)
        'အားလုံးကို Normal ပြန်လုပ်
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White 'FromArgb(230, 230, 230)
                ctl.ForeColor = Color.Black
            End If
        Next
        'Click လုပ်ထားတာကို Selected
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White

        SelectCA()
    End Sub
    Private Function getCA() As String
        Dim ShopName As String = ""
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    ShopName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return ShopName
    End Function
    Private Function getDateString() As String
        Dim dtName As String = ""
        For Each ctl As Control In pnlDate.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    dtName = ctl.Text
                    Exit For
                End If
            End If
        Next
        If dtName = "" Then dtName = "Today"
        Return dtName
    End Function
    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles btnDtToday.Click, btnDtWeek.Click, btnDtMonth.Click, btnDtAllRecord.Click, btnDtCustom.Click
        BtnDtBackColor()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White

        If lbl.Text = "Custom" Then
            txtSDate.Enabled = True
            txtEDate.Enabled = True
        Else
            txtSDate.Enabled = False
            txtEDate.Enabled = False
        End If
    End Sub
    Private Sub BtnDtBackColor()
        btnDtToday.BackColor = Color.White ' FromArgb(230, 230, 230)
        btnDtToday.ForeColor = Color.Black

        btnDtWeek.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtWeek.ForeColor = Color.Black

        btnDtMonth.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtMonth.ForeColor = Color.Black

        btnDtAllRecord.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtAllRecord.ForeColor = Color.Black

        btnDtCustom.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtCustom.ForeColor = Color.Black
    End Sub

    Private Sub FrmFindWallet_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadCashAccount(Get_CashAccountDataTable(""))

        BtnDtBackColor()

        btnDtToday.BackColor = Color.FromArgb(26, 92, 107)
        btnDtToday.ForeColor = Color.White
        txtSDate.Enabled = False
        txtEDate.Enabled = False

        SelectCA()
    End Sub
    'Private Async Sub cboCashAccount_TextChanged(sender As Object, e As EventArgs) Handles cboCashAccount.TextChanged
    Private Sub SelectCA()
        Try
            Dim CAcc As String = getCA()
            If CAcc <> "" Then
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("LoginCashAccount") = CAcc ' LoginCashAccount
                jsonObject("LoginStore") = LoginStore
                Dim jsonToSend As String = jsonObject.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
                Me.Cursor = Cursors.Arrow
                If api.Success Then
                    cboCashBank.DataSource = api.Table
                    cboCashBank.DisplayMember = "Account"
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                End If

            Else
                cboCashBank.DataSource = Nothing
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim stDate As String = "All" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
        Dim edDate As String = "All" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်
        Select Case getDateString()
            Case "Today"
                stDate = Today.ToString("yyyy-MM-dd")
                edDate = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today

                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))

                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)

                ' ဒီလထဲမှာ Clamp လုပ်ချင်ရင်
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)

                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                stDate = startOfWeek.ToString("yyyy-MM-dd")
                edDate = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                stDate = mth.ToString("yyyy-MM-dd")
                edDate = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                stDate = txtSDate.Value.ToString("yyyy-MM-dd")
                edDate = txtEDate.Value.ToString("yyyy-MM-dd")
            Case "All Record"
                Dim sth As Date = New Date(2010, Today.Month, 1)
                stDate = sth.ToString("yyyy-MM-dd")

                'Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                edDate = Today.Date.ToString("yyyy-MM-dd")
        End Select

        'Private Sub FindWallet(ByVal CAcc As String, ByVal CB As String, ByVal stDate As String, ByVal edDate As String)
        Dim CAcc As String = getCA()

        UC_LedgerRecord.FindWallet(CAcc, cboCashBank.Text, stDate, edDate)
        Me.Close()
    End Sub
End Class