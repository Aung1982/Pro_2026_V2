Public Class FrmFindSaleInVou

    Private Sub FrmFindSVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        IniLoadData()
    End Sub

    Private Sub IniLoadData()
        Dim dt As New DataTable
        dt.Columns.Add("AID", GetType(Integer))
        dt.Columns.Add("ShopName", GetType(String))
        dt.Rows.Add(1, "All")
        dt.Rows.Add(2, "ရန်ကုန်")
        dt.Rows.Add(3, "မန္တလေး")
        dt.Rows.Add(4, "ပြည်")

        LoadShop(dt)
        'LoadShop(Store_Table)

        BtnDtBackColor()
        btnDtToday.BackColor = Color.FromArgb(255, 102, 0)
        btnDtToday.ForeColor = Color.White

        cboSearchType.SelectedIndex = 0
    End Sub

    Private Sub BtnDtBackColor()
        btnDtToday.BackColor = Color.FromArgb(230, 230, 230)
        btnDtToday.ForeColor = Color.Black

        btnDtWeek.BackColor = Color.FromArgb(230, 230, 230)
        btnDtWeek.ForeColor = Color.Black

        btnDtMonth.BackColor = Color.FromArgb(230, 230, 230)
        btnDtMonth.ForeColor = Color.Black

        btnDtCustom.BackColor = Color.FromArgb(230, 230, 230)
        btnDtCustom.ForeColor = Color.Black
    End Sub
    Private Sub LoadShop(dt As DataTable)
        pnlShop.Controls.Clear()
        pnlShop.AutoScroll = True

        Dim TopPos As Integer = 21
        Dim i As Integer = 1
        For Each dr As DataRow In dt.Rows
            Dim lbl As New Label
            With lbl
                .Name = "Slt" + i.ToString()
                .Text = dr("ShopName").ToString() 'Store
                .Tag = i.ToString
                .AutoSize = False
                .Width = 129 ' pnlShop.ClientSize.Width - 25
                .Height = 33
                .Left = 6
                'If i <> 1 Then
                .Top = TopPos
                'Else
                '.Top = 3
                'End If
                .TextAlign = ContentAlignment.MiddleCenter
                If i <> 1 Then
                    .BackColor = Color.FromArgb(230, 230, 230)
                    .ForeColor = Color.Black
                Else
                    .BackColor = Color.FromArgb(255, 102, 0)
                    .ForeColor = Color.White
                End If

                .Cursor = Cursors.Hand
                .Margin = New Padding(3)
                i += 1
            End With
            AddHandler lbl.Click, AddressOf Shop_Click
            pnlShop.Controls.Add(lbl)
            TopPos += 54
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
        lbl.BackColor = Color.FromArgb(255, 102, 0)
        lbl.ForeColor = Color.White
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'Dim ShopID As Integer = 0
        Dim ShopName As String = ""
        For Each ctl As Control In pnlShop.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(255, 102, 0) Then
                    'ShopID = CInt(ctl.Tag)
                    ShopName = ctl.Text
                    Exit For
                End If
            End If
        Next
        If ShopName = "" Then ShopName = "All"
        MsgBox("Shop = " & ShopName)
        '==============================

    End Sub

    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles btnDtToday.Click, btnDtWeek.Click, btnDtMonth.Click, btnDtCustom.Click
        BtnDtBackColor()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(255, 102, 0)
        lbl.ForeColor = Color.White
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        IniLoadData()
    End Sub
End Class