Public Class frmFindPL

    Private ReadOnly _ucReportAccount As UCReportAccount
    Public Sub New(parentUC As UCReportAccount)
        InitializeComponent()
        _ucReportAccount = parentUC
    End Sub

    Private Sub LoadShop()
        pnlYear.Controls.Clear()
        pnlYear.AutoScroll = True
        Const ItemWidth As Integer = 110
        Const ItemHeight As Integer = 44
        Const MarginX As Integer = 4
        Const MarginY As Integer = 4
        Const StartLeft As Integer = 20
        Const StartTop As Integer = 8
        Dim Col As Integer = 0
        Dim Row As Integer = 0
        Dim i As Integer = 1

        For k As Integer = Today.Year - 2 To Today.Year + 1
            'Next
            'For Each dr As DataRow In dt.Rows
            Dim lbl As New Label
            With lbl
                .Name = "Slt" & i
                .Text = k.ToString ' dr("Store").ToString
                .Tag = k.ToString 'dr("Store").ToString

                .Width = ItemWidth
                .Height = ItemHeight
                .AutoSize = False
                '==========================
                .Left = StartLeft + (Col * (ItemWidth + MarginX))
                .Top = StartTop + (Row * (ItemHeight + MarginY))
                .TextAlign = ContentAlignment.MiddleCenter
                .Cursor = Cursors.Hand
                'If LoginStore = dr("Store").ToString Then
                If k = Today.Year Then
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
            pnlYear.Controls.Add(lbl)
            i += 1
            Col += 1
            If Col = 4 Then
                Col = 0
                Row += 1
            End If
        Next

    End Sub
    Private Sub Shop_Click(sender As Object, e As EventArgs)
        'အားလုံးကို Normal ပြန်လုပ်
        For Each ctl As Control In pnlYear.Controls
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
    Private Sub setThisMonthClr()
        For Each ctl As Control In pnlMonth.Controls
            If TypeOf ctl Is Label Then
                'If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                If ctl.Name = "lblM_" & Today.Month.ToString Then
                    ctl.BackColor = Color.FromArgb(26, 92, 107)
                    ctl.ForeColor = Color.White
                End If
            End If
        Next
    End Sub
    Private Sub reSetMClr()
        Dim dtName As String = ""
        For Each ctl As Control In pnlMonth.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White ' Color.FromArgb(230, 230, 230)
                ctl.ForeColor = Color.Black
            End If
        Next
    End Sub
    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles lblM_1.Click, lblM_2.Click, lblM_3.Click, lblM_4.Click,
            lblM_5.Click, lblM_6.Click, lblM_7.Click, lblM_8.Click,
            lblM_9.Click, lblM_10.Click, lblM_11.Click, lblM_12.Click
        reSetMClr()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub
    Private Function getYearString() As String
        Dim dtName As String = ""
        For Each ctl As Control In pnlYear.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    dtName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return dtName
    End Function
    Private Function getMonthString() As String
        Dim dtName As String = ""
        For Each ctl As Control In pnlMonth.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    dtName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return dtName
    End Function

    Private Sub AddPL(ByVal cbo As ComboBox)
        cbo.Items.Clear()
        cbo.Items.Add("January")
        cbo.Items.Add("February")
        cbo.Items.Add("March")
        cbo.Items.Add("April")
        cbo.Items.Add("May")
        cbo.Items.Add("June")
        cbo.Items.Add("July")
        cbo.Items.Add("August")
        cbo.Items.Add("September")
        cbo.Items.Add("October")
        cbo.Items.Add("November")
        cbo.Items.Add("December")
    End Sub

    Private Sub FrmFindTrilBalance_Load(sender As Object, e As EventArgs) Handles Me.Load
        IniLoadData()
    End Sub
    Private Sub IniLoadData()
        reSetMClr()
        LoadShop()
        setThisMonthClr()

        Load_Store(Store_Table_with_All)

        AddPL(cboFrmMonth)
        AddPL(cboToMonth)
        cboFrmMonth.SelectedIndex = 0
        cboToMonth.SelectedIndex = cboToMonth.Items.Count - 1

        chkRange.Checked = False
        cboFrmMonth.Enabled = False
        cboToMonth.Enabled = False
    End Sub
    Private Function getMonthNum(ByVal Month_Char As String) As String
        Dim rtn As String = "1"
        Select Case Month_Char
            Case "Jan"
                rtn = "1"
            Case "Feb"
                rtn = "2"
            Case "Mar"
                rtn = "3"
            Case "Apr"
                rtn = "4"
            Case "May"
                rtn = "5"
            Case "Jun"
                rtn = "6"
            Case "Jul"
                rtn = "7"
            Case "Aug"
                rtn = "8"
            Case "Sep"
                rtn = "9"
            Case "Oct"
                rtn = "10"
            Case "Nov"
                rtn = "11"
            Case "Dec"
                rtn = "12"
        End Select
        Return rtn
    End Function

    Private Sub chkRange_CheckedChanged(sender As Object, e As EventArgs) Handles chkRange.CheckedChanged
        cboFrmMonth.Enabled = chkRange.Checked
        cboToMonth.Enabled = chkRange.Checked
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim SerInfo_ As String = ""
        Dim St_Mth As String = ""
        Dim Ed_Mth As String = ""
        Dim y_ As String = getYearString()
        Dim yr_ As Integer = ChangeNumber(y_)
        Dim stMth_m As Date
        Dim edMth_m As Date

        If chkRange.Checked Then
            If cboFrmMonth.Text = "" Then
                MsgBox("Select from month!")
                Exit Sub
            End If
            If cboToMonth.Text = "" Then
                MsgBox("Select from month!")
                Exit Sub
            End If
            Dim frm_m As Integer = cboFrmMonth.SelectedIndex + 1
            Dim to_m As Integer = cboToMonth.SelectedIndex + 1

            stMth_m = New Date(yr_, frm_m, 1)
            edMth_m = New Date(yr_, to_m, Date.DaysInMonth(y_, to_m))
            SerInfo_ = y_ & " - " & cboFrmMonth.Text & " to " & cboToMonth.Text & " Proft & Loss"
        Else
            Dim m_ As String = getMonthNum(getMonthString())
            Dim mth_ As Integer = ChangeNumber(m_)
            stMth_m = New Date(yr_, mth_, 1)
            edMth_m = New Date(yr_, mth_, Date.DaysInMonth(y_, mth_))
            SerInfo_ = getMonthString() & " " & y_ & " Proft & Loss"
        End If
        St_Mth = stMth_m.ToString("yyyy-MM-dd")
        Ed_Mth = edMth_m.ToString("yyyy-MM-dd")
        '==============================
        Dim store_ As String = getStore()
        _ucReportAccount.ProfitLoss(St_Mth, Ed_Mth, store_, SerInfo_)
        Me.Close()
    End Sub
    '================================================================================
    Private Sub Load_Store(dt As DataTable)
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
            AddHandler lbl.Click, AddressOf Store_Click
            pnlShop.Controls.Add(lbl)
            i += 1
            '==========================
            Col += 1
            If Col = 4 Then
                Col = 0
                Row += 1
            End If
        Next
    End Sub
    Private Sub Store_Click(sender As Object, e As EventArgs)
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

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        IniLoadData()
    End Sub


End Class

