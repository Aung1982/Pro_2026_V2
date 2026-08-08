Imports System.Net.Sockets
Imports System.Runtime.Remoting.Metadata.W3cXsd2001
Imports System.Security.Cryptography
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ListView
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.Exporting.XPS.Schema

Public Class UCGenrealLedger
    Public Shared U As UCGenrealLedger
    Public Shared dt_ As DataTable = New DataTable()
    Public Shared Dgv_Row As DataGridView
    Public Shared txt_TotalDebit, txt_TotalCredit As Label
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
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
            .RowTemplate.Height = 45
        End With
    End Sub
    Public Sub LoadIni()

        If dt_.Columns.Count = 0 Then
            dt_.Columns.AddRange(New DataColumn() {
          New DataColumn("Title", GetType(String)),
          New DataColumn("Plus", GetType(String)),
           New DataColumn("Minus", GetType(String)),
            New DataColumn("Action", GetType(String)),
               New DataColumn("Color", GetType(Font)),
               New DataColumn("AID", GetType(Integer)),
                 New DataColumn("No", GetType(String))
          })
        End If
        loadData()
        txt_TotalDebit.Text = "0"
        txt_TotalCredit.Text = "0"

        If x_VrInPoint = True Then
            Dgv_Row.Columns(1).DefaultCellStyle.Format = "N2"
            Dgv_Row.Columns(2).DefaultCellStyle.Format = "N2"

            DgvDetails.Columns(1).DefaultCellStyle.Format = "N2"
            DgvDetails.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Row.Columns(1).DefaultCellStyle.Format = "N0"
            Dgv_Row.Columns(2).DefaultCellStyle.Format = "N0"

            DgvDetails.Columns(1).DefaultCellStyle.Format = "N0"
            DgvDetails.Columns(2).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub loadData()
        DesignDGV(DgvRow)
        DesignDGV_Details(DgvDetails)

        Dgv_Row = Me.DgvRow
        txt_TotalDebit = Me.txtTotalDebit
        txt_TotalCredit = Me.txtTotalCredit

    End Sub
    Private Sub DesignDGV_Details(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14

            .ColumnHeadersDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(125, 125, 125) ' Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.FromArgb(125, 125, 125) ' Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Public Sub AddRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font, ByVal aid As Integer, ByVal no As String)
        dt_.Rows.Add(New Object() {Acc, plus, minus, act, f1, aid, no})
    End Sub
    Public Sub AssignToRow(ByVal Acc As String, ByVal plus As String, ByVal minus As String, ByVal act As String, ByVal f1 As Font, ByVal dte As String, ByVal aid_ As Integer, ByVal no_ As String)
        Dgv_Row.Rows.Add()
        Dim rw As Integer = Dgv_Row.Rows.Count - 1
        Dgv_Row.Rows(rw).Cells(0).Value = no_
        Dgv_Row.Rows(rw).Cells(1).Value = Acc
        Dgv_Row.Rows(rw).Cells(2).Value = plus
        Dgv_Row.Rows(rw).Cells(3).Value = minus
        Dgv_Row.Rows(rw).Cells(4).Value = act
        Dgv_Row.Rows(rw).Cells(5).Value = dte
        Dgv_Row.Rows(rw).Cells(6).Value = aid_
        Dgv_Row.Rows(rw).Cells(1).Style.Font = f1
    End Sub


    Private Sub LoadToDgv(ByVal d As String)
        If dt_.Rows().Count > 0 Then
            For i As Integer = 0 To dt_.Rows().Count - 1
                Dim clr As Font = dt_.Rows(i).Item("Color")
                AssignToRow(dt_.Rows(i).Item("Title"), dt_.Rows(i).Item("Plus"), dt_.Rows(i).Item("Minus"), dt_.Rows(i).Item("Action"), clr, d, dt_.Rows(i).Item("AID"), dt_.Rows(i).Item("No"))
            Next
        End If
    End Sub
    'ယခင် version မှာ သုံးတယ် / လိုအပ်ရင်ပြန်သုံးရန်
    'Private Sub DetailClick(ByVal cName As String, ByVal title_ As String, ByVal CurrentAmount As Double, ByVal aid_ As Integer)
    '    Try
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        'jsonObject("cboDate") = get_d
    '        jsonObject("Type") = cName
    '        jsonObject("CurrentAmount") = CurrentAmount
    '        jsonObject("year_") = CInt(ChangeNumber(cboBSYear.Text))
    '        jsonObject("month_") = cboBSMonth.SelectedIndex
    '        'jsonObject("Store") = cboStore.Text
    '        jsonObject("Title") = title_
    '        jsonObject("AID") = aid_
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/getLedger_DetailClick_3", jsonToSend)
    '        Me.Cursor = Cursors.Arrow
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If

    '        With DgvDetails
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 3
    '                .Columns(0).DataPropertyName = "Description"
    '                .Columns(1).DataPropertyName = "Amt_m"
    '                .Columns(2).DataPropertyName = "Amt_p"
    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                .Columns(0).HeaderText = title_ & " Ledger"
    '            End If
    '        End With

    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    Public Sub DataSetFrom_(ByVal yr As String, ByVal mth As String)
        '  Dim q As String = "Select IDate,Store,rKey,Description,Amt,Amt_b From dbo.fn_CashBookSummaryToday(NULL, N'mPosReg7764');" -- NULL ထည့်ရင် Store အားလုံး
        Try
            Dgv_Row.Rows.Clear()
            dt_.Rows.Clear()
            Dim st = ""
            'If (cboStore.Text <> "") Then st = cboStore.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = st
            jsonObject("year_") = CInt(yr) ' CInt(ChangeNumber(cboBSYear.Text))
            jsonObject("month_") = CInt(mth)
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/TriToLedger", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim AmtIn As Double = dt.Compute("SUM(Amt_p)", "")
                Dim AmtOut As Double = dt.Compute("SUM(Amt_m)", "")
                txt_TotalDebit.Text = Tp(AmtIn)
                txt_TotalCredit.Text = Tp(AmtOut)
                Dim rw As Integer = 1
                For i As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(i)
                        If .Item("ft") = 0 Then
                            AddRow(.Item("Description"), Tp(.Item("Amt_m")), Tp(.Item("Amt_p")), .Item("Type"), Ft14, .Item("IOs"), rw)
                        ElseIf .Item("ft") = 1 Then
                            AddRow(.Item("Description"), "", "", "", Ft14b, 0, "")
                        End If
                    End With
                Next
                AddRow("TOTAL", Tp(AmtOut), Tp(AmtIn), "", Ft14b, 0, "")
            End If

            LoadToDgv(yr & "/" & mth)
            Rpt_Print_Label = "Ledger (" & yr & " - " & mth & ")"
            Rpt_Print_Dgv = Dgv_Row
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
        Dgv_Row.Cursor = Cursors.Arrow
        DgvDetails.Cursor = Cursors.Arrow
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FrmFindTrilBalance.ShowDialog()
    End Sub


End Class
