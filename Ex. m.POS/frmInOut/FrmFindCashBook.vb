Imports System.Data.SQLite

Public Class FrmFindCashBook
    Dim UC_CashBook As UCCashBook = New UCCashBook
    Private Sub FrmFindSVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        IniLoadData()
    End Sub
    Private Sub IniLoadData()
        LoadShop(Store_Table)

        btnDtToday.BackColor = Color.FromArgb(26, 92, 107)
        btnDtToday.ForeColor = Color.White
        txtEDate.Enabled = False
    End Sub
    'Private Sub BtnDtBackColor()
    '    btnDtToday.BackColor = Color.FromArgb(230, 230, 230)
    '    btnDtToday.ForeColor = Color.Black
    'End Sub
    Private Sub LoadShop(dt As DataTable)

        pnlShop.Controls.Clear()
        pnlShop.AutoScroll = True

        Const ItemWidth As Integer = 110
        Const ItemHeight As Integer = 44
        Const MarginX As Integer = 8
        Const MarginY As Integer = 8
        Const StartLeft As Integer = 27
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

    Private Sub Shop_Click(sender As Object, e As EventArgs)
        'အားလုံးကို Normal ပြန်လုပ်
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.FromArgb(230, 230, 230)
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

    Private Async Sub btnSearch_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'data_ As String, ByVal store_ As String, ByVal serData As String, ByVal dte1 As String, ByVal dte2 As String)
        Dim ShopName As String = getStore()
        '        UCPVr.FindVrNo(cboSearchType.Text, ShopName, Sdt, Edt, txtData.Text)
        '    Public Sub FindVrNo(ByVal data_ As String, ByVal store_ As String, ByVal serData As String, ByVal dte1 As String, ByVal dte2 As String)

        If btnDtToday.BackColor = Color.FromArgb(26, 92, 107) Then
            UC_CashBook.DataSetFrom_(ShopName)
        Else
            UC_CashBook.Prv_rcd_Search(txtEDate.Value.ToString("yyyy-MM-dd"), ShopName)
        End If
        'If txtSDate.Value.Date = Today.Date Then

        'Else

        'End If
        Me.Close()
    End Sub
    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles btnDtToday.Click
        If btnDtToday.BackColor = Color.FromArgb(26, 92, 107) Then
            btnDtToday.BackColor = Color.FromArgb(230, 230, 230)
            btnDtToday.ForeColor = Color.Black
            txtEDate.Enabled = True
        Else
            btnDtToday.BackColor = Color.FromArgb(26, 92, 107)
            btnDtToday.ForeColor = Color.White
            txtEDate.Enabled = False
        End If

    End Sub
    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        IniLoadData()
    End Sub

End Class