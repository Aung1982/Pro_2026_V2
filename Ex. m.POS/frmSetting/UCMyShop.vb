Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCMyShop
    Dim U As UCMyShop
    Dim Dgv_Log As DataGridView
    Dim Dgv_Topup As DataGridView
    Public Shared txt_Total As Label
    Public Shared lbl_TopupAmt, lbl_Date, lbl_Remark As Label
    Public Shared pnl_Total, pnl_TopUp, pnl_Log As Panel
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        lblServerFee.ForeColor = Color.FromArgb(188, 188, 188)
        lblLog.ForeColor = Color.FromArgb(188, 188, 188)

        lblServerFee.Font = Ft14
        lblLog.Font = Ft14
    End Sub

    Public Sub LoadIni()
        pnl_Total.Visible = False

        pnl_TopUp.Visible = False
        pnl_Log.Visible = True

        InClr()
        lblLog.ForeColor = Color.White
        lblLog.Font = Ft14b

        If x_VrInPoint = True Then
            Dgv_Topup.Columns(2).DefaultCellStyle.Format = "N2"
            Dgv_Topup.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Topup.Columns(2).DefaultCellStyle.Format = "N0"
            Dgv_Topup.Columns(3).DefaultCellStyle.Format = "N0"
        End If
        pnlTotal.Visible = False
    End Sub

    Private Sub UCSet_ULog_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvLog)
        DesignDGV(DgvTopup)

        Dgv_Log = Me.DgvLog
        Dgv_Topup = Me.DgvTopup

        txt_Total = Me.txtTotal
        pnl_Total = Me.pnlTopUp
        pnl_TopUp = Me.pnlTopUp
        pnl_Log = Me.pnlLog

        lbl_TopupAmt = Me.lblTopupAmt
        lbl_Date = Me.lblDate
        lbl_Remark = Me.lblRemark
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub

    Public Async Function LoadLog(ByVal sdt As String, ByVal edt As String, ByVal actionName As String) As Task
        Me.Cursor = Cursors.WaitCursor
        Try
            'အရင် Result ကို ရှင်းမယ်
            Dgv_Log.DataSource = Nothing
            Rpt_Print_Label = String.Empty
            Rpt_Print_Dgv = Nothing

            Dim jsonObject As New JObject From {
            {"RegKey", RegKey},
            {"CboAction", actionName},
            {"txtSDate", sdt},
            {"txtEDate", edt}}
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Setting/LoadLog_2", jsonToSend)

            If api Is Nothing Then
                MessageBox.Show("API မှ Result ပြန်မရပါ။", "Load User Log", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If

            If Not api.Success Then
                MessageBox.Show("Error: " & api.Message & " (Code: " & api.ErrorCode & ")", "Load User Log", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If

            Dim dt As DataTable = api.Table
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                Exit Function
            End If

            With Dgv_Log
                .AutoGenerateColumns = False
                'Columns မရှိသေးမှ ဖန်တီးမယ်
                If .Columns.Count = 0 Then
                    .ColumnCount = 6
                ElseIf .Columns.Count < 6 Then
                    Throw New InvalidOperationException("Dgv_Log တွင် Column 6 ခု မပြည့်ပါ။")
                End If

                .Columns(0).DataPropertyName = "Row"
                .Columns(1).DataPropertyName = "Date"
                .Columns(2).DataPropertyName = "DTime"
                .Columns(3).DataPropertyName = "Action"
                .Columns(4).DataPropertyName = "Usr"
                .Columns(5).DataPropertyName = "Remark"
                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                .DataSource = dt
            End With

            Rpt_Print_Label = "User Log"
            Rpt_Print_Dgv = Dgv_Log

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Load User Log", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try

    End Function
    'Public Async Sub LoadLog(ByVal Sdt As String, ByVal Edt As String, ByVal Action_ As String)
    '    Try
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("CboAction") = Action_
    '        jsonObject("txtSDate") = Sdt
    '        jsonObject("txtEDate") = Edt
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim api As ApiResult = Await PostJsonToApi_DT("Setting/LoadLog_2", jsonToSend)
    '        Me.Cursor = Cursors.Arrow
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If
    '        With Dgv_Log
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 6
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "Date"
    '                .Columns(2).DataPropertyName = "DTime"
    '                .Columns(3).DataPropertyName = "Action"
    '                .Columns(4).DataPropertyName = "Usr"
    '                .Columns(5).DataPropertyName = "Remark"
    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

    '                Rpt_Print_Label = "User Log"
    '                Rpt_Print_Dgv = Dgv_Log
    '            End If
    '        End With
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    'Public Sub LoadServerFee()
    '    Try
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Setting/LoadServerFee_2", jsonToSend)
    '        Me.Cursor = Cursors.Arrow
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If
    '        Dim r0 As Double = 0
    '        Dim r2 As Double = 0
    '        Dgv_Topup.Rows.Clear()
    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '            For j As Integer = 0 To dt.Rows().Count - 1
    '                Dgv_Topup.Rows.Add()
    '                With dt.Rows(j)
    '                    Dgv_Topup.Rows(j).Cells(0).Value = .Item("Row").ToString
    '                    Dgv_Topup.Rows(j).Cells(1).Value = .Item("IDate").ToString
    '                    Dgv_Topup.Rows(j).Cells(2).Value = .Item("InAmt")
    '                    Dgv_Topup.Rows(j).Cells(3).Value = .Item("OutAmt")
    '                    Dgv_Topup.Rows(j).Cells(4).Value = .Item("AccNo").ToString
    '                    Dgv_Topup.Rows(j).Cells(5).Value = .Item("Abt").ToString
    '                    Dgv_Topup.Rows(j).Cells(6).Value = .Item("Remark").ToString
    '                    r0 += .Item("InAmt")
    '                    r2 += .Item("OutAmt")
    '                End With
    '            Next
    '            pnl_Total.Visible = True
    '            txt_Total.Text = Tp(r0 - r2)

    '            Rpt_Print_Label = "Topup"
    '            Rpt_Print_Dgv = Dgv_Topup
    '        End If

    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try

    'End Sub
    Public Async Sub LoadServerFee()
        Me.Cursor = Cursors.WaitCursor
        Try
            'အရင် Data များကို ရှင်းမယ်
            Dgv_Topup.Rows.Clear()
            pnl_Total.Visible = False
            txt_Total.Text = Tp(0)

            Rpt_Print_Label = String.Empty
            Rpt_Print_Dgv = Nothing

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Setting/LoadServerFee_2", jsonToSend)

            If api Is Nothing Then
                MessageBox.Show("API မှ Result ပြန်မရပါ။", "Load Server Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If Not api.Success Then
                MessageBox.Show("Error: " & api.Message & " (Code: " & api.ErrorCode & ")", "Load Server Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            Dim dt As DataTable = api.Table
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                Exit Sub
            End If

            Dim totalIn As Double = 0
            Dim totalOut As Double = 0
            For Each dr As DataRow In dt.Rows
                Dim rowIndex As Integer = Dgv_Topup.Rows.Add()
                With Dgv_Topup.Rows(rowIndex)
                    .Cells(0).Value = GetStringValue(dr, "Row")
                    .Cells(1).Value = GetStringValue(dr, "IDate")
                    .Cells(2).Value = GetDoubleValue(dr, "InAmt")
                    .Cells(3).Value = GetDoubleValue(dr, "OutAmt")
                    .Cells(4).Value = GetStringValue(dr, "AccNo")
                    .Cells(5).Value = GetStringValue(dr, "Abt")
                    .Cells(6).Value = GetStringValue(dr, "Remark")
                End With

                totalIn += GetDoubleValue(dr, "InAmt")
                totalOut += GetDoubleValue(dr, "OutAmt")
            Next
            pnl_Total.Visible = True
            txt_Total.Text = Tp(totalIn - totalOut)

            Rpt_Print_Label = "Topup"
            Rpt_Print_Dgv = Dgv_Topup

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Load Server Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub
    Private Sub DgvTopup_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvTopup.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvTopup.Columns(e.ColumnIndex).Name = "Column2" Then
            e.Value = My.Resources.Resources.details_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvTopup_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvTopup.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvTopup.Columns(e.ColumnIndex).Name = "Column2" Then
            GetDetails()
        End If
    End Sub
    Private Sub GetDetails()
        Try
            With DgvTopup.CurrentRow
                Dim InAmt As Double = ChangeNumber(.Cells(2).Value.ToString)
                Dim OutAmt As Double = ChangeNumber(.Cells(3).Value.ToString)
                If InAmt > 0 Then
                    lbl_TopupAmt.Text = Tp(InAmt)
                    Label1.Text = "သွင်းငွေ"
                Else
                    lbl_TopupAmt.Text = Tp(OutAmt)
                    Label1.Text = "ထွက်ငွေ"
                End If
                lbl_Date.Text = .Cells(1).Value.ToString
                lbl_Remark.Text = .Cells(6).Value.ToString
            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Sub lblLog_Click(sender As Object, e As EventArgs) Handles lblLog.Click, picFind.Click
        pnl_Log.Visible = True
        pnl_TopUp.Visible = False
        InClr()
        lblLog.ForeColor = Color.White
        lblLog.Font = Ft14b
        FrmFindLog.ShowDialog()
    End Sub
    Private Sub lblInOutRcd_Click(sender As Object, e As EventArgs) Handles lblServerFee.Click
        pnl_TopUp.Visible = True
        pnl_Log.Visible = False
        LoadServerFee()
        InClr()
        lblServerFee.ForeColor = Color.White
        lblServerFee.Font = Ft14b
    End Sub
End Class

