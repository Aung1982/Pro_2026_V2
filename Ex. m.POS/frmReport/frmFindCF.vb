Public Class frmFindCF
    Private ReadOnly _ucReportAccount As UCReportAccount
    Public Sub New(parentUC As UCReportAccount)
        InitializeComponent()
        _ucReportAccount = parentUC
    End Sub
    Private Sub LoadYear(ByVal pnl As Panel)
        pnl.Controls.Clear()
        pnl.AutoScroll = True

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
                If k = Today.Year Then
                    .BackColor = Color.FromArgb(26, 92, 107)
                    .ForeColor = Color.White
                Else
                    .BackColor = Color.White ' FromArgb(230, 230, 230)
                    .ForeColor = Color.Black
                End If
                .BorderStyle = BorderStyle.None
                .Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
            End With
            AddHandler lbl.Click, AddressOf Year_Click
            pnl.Controls.Add(lbl)
            i += 1
            Col += 1
            If Col = 4 Then
                Col = 0
                Row += 1
            End If
        Next

    End Sub
    Private Sub Year_Click(sender As Object, e As EventArgs)
        'အားလုံးကို Normal ပြန်လုပ်
        Dim isTouch As Boolean = False
        For Each ctl As Control In pnlYear.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
                ctl.ForeColor = Color.Black
                isTouch = True
            End If
        Next
        If isTouch = False Then
            For Each ctl As Control In pnlMonth_2.Controls
                If TypeOf ctl Is Label Then
                    ctl.BackColor = Color.White '  Color.FromArgb(230, 230, 230)
                    ctl.ForeColor = Color.Black
                    isTouch = True
                End If
            Next
        End If
        'Click လုပ်ထားတာကို Selected
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub
    '========================
    Private Sub setThisMonthClr(ByVal pnl As Panel, ByVal pre_ As String)
        For Each ctl As Control In pnl.Controls
            If TypeOf ctl Is Label Then
                If ctl.Name = pre_ & Today.Month.ToString Then
                    ctl.BackColor = Color.FromArgb(26, 92, 107)
                    ctl.ForeColor = Color.White
                End If
            End If
        Next
    End Sub
    Private Sub reSetMClr(ByVal pnl As Panel)
        Dim dtName As String = ""
        For Each ctl As Control In pnl.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White ' Color.FromArgb(230, 230, 230)
                ctl.ForeColor = Color.Black
            End If
        Next
    End Sub

    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles lblM_1.Click, lblM_2.Click, lblM_3.Click, lblM_4.Click,
        lblM_5.Click, lblM_6.Click, lblM_7.Click, lblM_8.Click,
        lblM_9.Click, lblM_10.Click, lblM_11.Click, lblM_12.Click
        reSetMClr(pnlMonth)
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub

    Private Function getYearString(ByVal pnl As Panel) As String
        Dim dtName As String = ""
        For Each ctl As Control In pnl.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    dtName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return dtName
    End Function
    Private Function getMonthString(ByVal pnl As Panel) As String
        Dim dtName As String = ""
        For Each ctl As Control In pnl.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    dtName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return dtName
    End Function

    Private Sub FrmFindTrilBalance_Load(sender As Object, e As EventArgs) Handles Me.Load
        loadIni()
    End Sub
    Private Sub loadIni()
        LoadYear(pnlYear)
        LoadYear(pnlYear_2)

        reSetMClr(pnlMonth)
        setThisMonthClr(pnlMonth, "lblM_")
        reSetMClr(pnlMonth_2)
        setThisMonthClr(pnlMonth_2, "lblM_t_")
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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        '   Public Async Sub FindCashFlow(ByVal fYear As Integer, ByVal fMonth As Integer, ByVal tYear As Integer, ByVal tMonth As Integer, ByVal fInfo As String)
        Dim frm_m_ As String = getMonthNum(getMonthString(pnlMonth))
        Dim frm_y As String = getYearString(pnlYear)

        Dim to_m_ As String = getMonthNum(getMonthString(pnlMonth_2))
        Dim to_y As String = getYearString(pnlYear_2)

        If frm_m_ = "" Or frm_y = "" Or to_m_ = "" Or to_y = "" Then
            MsgBox("Invalid date!")
            Exit Sub
        End If
        Dim info_ As String = getMonthString(pnlMonth) & " " & frm_y & " to " & getMonthString(pnlMonth_2) & " " & to_y
        _ucReportAccount.FindCashFlow(ChangeNumber(frm_y), ChangeNumber(frm_m_), ChangeNumber(to_y), ChangeNumber(to_m_), info_)
        Me.Close()
    End Sub
    '===========================

    Private Sub lblM_t_1_Click(sender As Object, e As EventArgs) Handles lblM_t_1.Click, lblM_t_2.Click, lblM_t_3.Click, lblM_t_4.Click,
        lblM_t_5.Click, lblM_t_6.Click, lblM_t_7.Click, lblM_t_8.Click,
        lblM_t_9.Click, lblM_t_10.Click, lblM_t_11.Click, lblM_t_12.Click
        reSetMClr(pnlMonth_2)
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        loadIni()
    End Sub
End Class