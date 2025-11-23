Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCSet_ULog
    Dim U As UCSet_ULog
    Dim Dgv_Log As DataGridView
    Dim Dgv_Topup As DataGridView
    'Public Shared DoSle As String

    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        cboSearchType.SelectedIndex = 1
        Dgv_Topup.Visible = False
        Dgv_Log.Visible = True
        Try
            If LogActionTitle_Table.Rows.Count = 0 Then
                Get_LogTitle()
            End If
        Catch ex As Exception
            Get_LogTitle()
        End Try
        CboAction.DataSource = LogActionTitle_Table
        CboAction.DisplayMember = "Action"

        If x_VrInPoint = True Then
            Dgv_Topup.Columns(2).DefaultCellStyle.Format = "N2"
            Dgv_Topup.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Topup.Columns(2).DefaultCellStyle.Format = "N0"
            Dgv_Topup.Columns(3).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Private Sub UCSet_ULog_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvLog)
        DesignDGV(DgvTopup)

        Dgv_Log = Me.DgvLog

        Dgv_Log.Location = New Point(1, 98)
        Dgv_Log.Width = 1091
        Dgv_Log.Height = 511

        Dgv_Topup = Me.DgvTopup
        Dgv_Topup.Location = New Point(1, 98)
        Dgv_Topup.Width = 1091
        Dgv_Topup.Height = 511
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Select Case cboSearchType.Text
            Case "မှတ်တမ်း"
                'Dim sq_ As String = ""
                'If CboAction.Text <> "" Then
                '    sq_ = " and Action = N'" & CboAction.Text & "'"
                'End If
                'LoadLog(" Where Date BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'" & sq_)
                LoadLog()
            Case "Server Fee"
                'LoadServerFee(" and IDate Between '" & txtSDate.Text & "'  and '" & txtEDate.Text & "'")
                LoadServerFee()
        End Select
    End Sub

    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Action,Date,DTime,Remark,Usr from TblLog " & v1 & " Order By AID DESC"
    'da = New SqlDataAdapter(Sq_, conn)
    'da.Fill(ds, "E")

    'Dim SDate As String = ConvertandSplit(txtSDate.Text)
    'Dim EDate As String = ConvertandSplit(txtEDate.Text)
    Public Sub LoadLog()
        Try
            Dim oaction As String = "All"
            Dim SDate As String = txtSDate.Value.ToString("yyyy-MM-dd")
            Dim EDate As String = txtEDate.Value.ToString("yyyy-MM-dd")
            If CboAction.Text <> "" Then oaction = CboAction.Text
            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/LoadLog/" & DbName & "/" & oaction & "/" & SDate & "/" & EDate & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("CboAction") = oaction
            jsonObject("txtSDate") = SDate
            jsonObject("txtEDate") = EDate
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Setting/LoadLog_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Log
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Date"
                    .Columns(2).DataPropertyName = "DTime"
                    .Columns(3).DataPropertyName = "Action"
                    .Columns(4).DataPropertyName = "Usr"
                    .Columns(5).DataPropertyName = "Remark"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    Rpt_Print_Label = CboAction.Text
                    Rpt_Print_Dgv = Dgv_Log
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        Select Case cboSearchType.Text
            Case "Server Fee"
                Dgv_Log.Visible = False
                Dgv_Topup.Visible = True
                CboAction.DataSource = Nothing

            Case "မှတ်တမ်း"
                CboAction.DataSource = LogActionTitle_Table
                CboAction.DisplayMember = "Action"
                Dgv_Log.Visible = True
                Dgv_Topup.Visible = False
        End Select
    End Sub

    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID DESC) AS Row,IDate,InAmt,OutAmt,AccNo,Remark,Abt,rKey from TblTopup" &
    '    " Where rKey = '" & RegKey & "'" & sq & " and OutAmt > 0 Order By AID DESC"
    'da = New SqlDataAdapter(Sq_, conn)
    'da.Fill(ds, "E")
    'Dim SDate As String = ConvertandSplit(txtSDate.Text)
    'Dim EDate As String = ConvertandSplit(txtEDate.Text)

    Public Sub LoadServerFee()
        Try
            Dim SDate As String = txtSDate.Value.ToString("yyyy-MM-dd")
            Dim EDate As String = txtEDate.Value.ToString("yyyy-MM-dd")
            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/LoadServerFee/" & DbName & "/" & SDate & "/" & EDate & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtSDate") = SDate
            jsonObject("txtEDate") = EDate
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Setting/LoadServerFee_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Topup
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "InAmt"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "AccNo"
                    .Columns(5).DataPropertyName = "Abt"
                    .Columns(6).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt)", "")
                    'R("Address") = "Total"
                    R("InAmt") = r0
                    R("OutAmt") = r2
                    dt.Rows.Add(R)

                    'Dim Topup As Double = GetString_to_Double("Select (Sum(InAmt) - Sum(OutAmt)) As Blc from TblTopup Where rKey = '" & RegKey & "' Group By rKey")
                    Dim Topup As Double = GetDataFromApi("http://" & ApiUrl & "/api/Setting/Topup_Amount/" & DbName & "/" & RegKey)
                    Dim R1 As DataRow = dt.NewRow
                    R1("AccNo") = "Total"
                    R1("InAmt") = Topup

                    dt.Rows.Add(R1)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    'lblTotal.Text = Tp(r0 - r2)
                    Rpt_Print_Label = CboAction.Text
                    Rpt_Print_Dgv = Dgv_Topup
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
End Class
