Imports System.Data.SQLite

Public Class frmFindSVr
    Dim UCSVr As UC_SVr = New UC_SVr
    Private Sub FrmFindSVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        IniLoadData()
    End Sub
    Private Sub IniLoadData()
        LoadShop(Store_Table)
        BtnDtBackColor()
        btnDtToday.BackColor = Color.FromArgb(26, 92, 107)
        btnDtToday.ForeColor = Color.White
        cboSearchType.SelectedIndex = 0

        Panel2.Visible = False
        Label2.Visible = False
    End Sub
    Private Sub BtnDtBackColor()
        btnDtToday.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnDtToday.ForeColor = Color.Black

        btnDtWeek.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnDtWeek.ForeColor = Color.Black

        btnDtMonth.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnDtMonth.ForeColor = Color.Black

        btnDtCustom.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
        btnDtCustom.ForeColor = Color.Black

    End Sub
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
                .Font = New Font("Pyidaungsu", 11, FontStyle.Regular)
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
    'Private Sub LoadShop(dt As DataTable)
    '    pnlShop.Controls.Clear()
    '    pnlShop.AutoScroll = True
    '    Dim TopPos As Integer = 21
    '    Dim i As Integer = 1
    '    For Each dr As DataRow In dt.Rows
    '        Dim lbl As New Label
    '        With lbl
    '            .Name = "Slt" + i.ToString()
    '            If dr("Store").ToString() = "" Then
    '                .Text = "All"
    '            Else
    '                .Text = dr("Store").ToString()
    '            End If
    '            .Tag = i.ToString
    '            .AutoSize = False
    '            .Width = 129
    '            .Height = 33
    '            .Left = 6
    '            .Top = TopPos
    '            .TextAlign = ContentAlignment.MiddleCenter
    '            If LoginStore = dr("Store").ToString() Then
    '                .BackColor = Color.FromArgb(26, 92, 107)
    '                .ForeColor = Color.White
    '            Else
    '                .BackColor =Color.White '  Color.FromArgb(230, 230, 230)
    '                .ForeColor = Color.Black
    '            End If
    '            .Cursor = Cursors.Hand
    '            .Margin = New Padding(3)
    '            i += 1
    '        End With
    '        AddHandler lbl.Click, AddressOf Shop_Click
    '        pnlShop.Controls.Add(lbl)
    '        TopPos += 54
    '    Next
    'End Sub
    Private Sub Shop_Click(sender As Object, e As EventArgs)
        'အားလုံးကို Normal ပြန်လုပ်
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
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
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Dim Sdt As String = ""
        Dim Edt As String = ""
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

        'data_ As String, ByVal store_ As String, ByVal serData As String, ByVal dte1 As String, ByVal dte2 As String)
        Dim ShopName As String = getStore()
        '        UCPVr.FindVrNo(cboSearchType.Text, ShopName, Sdt, Edt, txtData.Text)
        '    Public Sub FindVrNo(ByVal data_ As String, ByVal store_ As String, ByVal serData As String, ByVal dte1 As String, ByVal dte2 As String)
        UCSVr.FindVrNo(txtData.Text, ShopName, cboSearchType.Text, Sdt, Edt)
        Me.Close()
    End Sub
    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles btnDtToday.Click, btnDtWeek.Click, btnDtMonth.Click, btnDtCustom.Click
        BtnDtBackColor()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White

        If lbl.Text = "Custom" Then

            Panel2.Visible = True
            Label2.Visible = True
        Else
            Panel2.Visible = False
            Label2.Visible = False
            'txtSDate.Enabled = False
            'txtEDate.Enabled = False
        End If

    End Sub
    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        IniLoadData()
    End Sub
    Private Sub cboSearchType_TextChanged(sender As Object, e As EventArgs) Handles cboSearchType.TextChanged
        If cboSearchType.Text = "Customer" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
            da.Fill(ds, "E")
            Dim R As DataRow = ds.Tables("E").NewRow
            R("CName") = ""
            ds.Tables("E").Rows.InsertAt(R, 0)
            txtData.DataSource = ds.Tables("E")
            txtData.DisplayMember = "CName"
        Else
            txtData.DataSource = Nothing
        End If
    End Sub
End Class