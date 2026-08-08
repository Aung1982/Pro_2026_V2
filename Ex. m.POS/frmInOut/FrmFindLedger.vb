Imports System.Data.SQLite

Public Class FrmFindLedger
    Dim UC_LedgerRecord As UCLedgerRecord = New UCLedgerRecord
    Private Sub LoadShop(dt As DataTable)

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
                If dr("Store").ToString = "" Then
                    .Text = "All"
                Else
                    .Text = dr("Store").ToString
                End If
                .Tag = dr("Store").ToString

                .Width = ItemWidth
                .Height = ItemHeight
                .AutoSize = False
                '==========================
                .Left = StartLeft + (Col * (ItemWidth + MarginX))
                .Top = StartTop + (Row * (ItemHeight + MarginY))
                .TextAlign = ContentAlignment.MiddleCenter
                .Cursor = Cursors.Hand
                If LoginStore = dr("Store").ToString Then
                    .BackColor = Color.FromArgb(26, 92, 107)
                    .ForeColor = Color.White
                Else
                    .BackColor = Color.White ' FromArgb(230, 230, 230)
                    .ForeColor = Color.Black
                End If
                .BorderStyle = BorderStyle.None
                'Pyidaungsu, 11.25pt
                .Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
            End With
            AddHandler lbl.Click, AddressOf Shop_Click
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
    Private Sub Shop_Click(sender As Object, e As EventArgs)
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
    End Sub
    Private Function getStore() As String
        Dim ShopName As String = ""
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    ShopName = ctl.Text
                    Exit For
                End If
            End If
        Next
        If ShopName = "" Then ShopName = "All"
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
    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles btnDtToday.Click, btnDtWeek.Click, btnDtMonth.Click, btnDtCustom.Click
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

        btnDtCustom.BackColor = Color.White 'FromArgb(230, 230, 230)
        btnDtCustom.ForeColor = Color.Black
    End Sub

    Private Sub FrmFindLedger_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadShop(Store_Table)
        BtnDtBackColor()

        btnDtToday.BackColor = Color.FromArgb(26, 92, 107)
        btnDtToday.ForeColor = Color.White
        txtSDate.Enabled = False
        txtEDate.Enabled = False

        LoadTitle()
    End Sub
    Private Sub LoadTitle()
        cboTitle.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select tName From TblCashBookTitle", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("tName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboTitle.DataSource = ds.Tables("A")
        cboTitle.DisplayMember = "tName"
    End Sub
    Private Sub cboTitle_DropDownClosed(sender As Object, e As EventArgs) Handles cboTitle.DropDownClosed
        If cboTitle.Text <> "" Then
            cboSubTitle.DataSource = Nothing
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select SubName From TblCashBookSubTitle where tName =   '" & cboTitle.Text & "'", con_off)
            da.Fill(ds, "A")
            Dim R As DataRow = ds.Tables("A").NewRow
            R("SubName") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            cboSubTitle.DataSource = ds.Tables("A")
            cboSubTitle.DisplayMember = "SubName"
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Sdt As String = "All" ' New Date(Today.Year, Today.Month, 1)   ' လ current ရဲ့ 1ရက်
        Dim Edt As String = "All" 'Today.ToString("yyyy-MM-dd")         ' လက်ရှိ Date အပြည့်

        Select Case getDateString()
            Case "Today"
                Sdt = Today.ToString("yyyy-MM-dd")
                Edt = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today
                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                Sdt = startOfWeek.ToString("yyyy-MM-dd")
                Edt = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                Sdt = mth.ToString("yyyy-MM-dd")
                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                Sdt = txtSDate.Value.ToString("yyyy-MM-dd")
                Edt = txtEDate.Value.ToString("yyyy-MM-dd")
        End Select
        Dim ShopName As String = getStore()
        'ByVal stDate As String, ByVal edDate As String, ByVal store_ As String, ByVal title_ As String, ByVal subTitle_ As String)
        UC_LedgerRecord.FindLedger(Sdt, Edt, ShopName, cboTitle.Text, cboSubTitle.Text)
        Me.Close()
    End Sub
End Class