Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCItemHistory
    Dim U As UCItemHistory
    Dim Dgv_history As DataGridView
    'Dim Dgv_RptStkAdj, Dgv_Conv, Dgv_IMEI As DataGridView
    Dim Sr_Type As String
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me

        'InitializeComponent()
        'U = Me
    End Sub
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247)  ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DesignDGV_Bw(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.Fixed3D
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            '.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            '.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            '.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            '.ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White '  Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White '  Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247)  ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Public Sub LoadIni()
        Dgv_history = Me.DgvHistory
        LoadShop()
        CboHistoryStore.Text = LoginStore
        AddComboNormal()
    End Sub


    Private Sub UCItemHistory_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV_Bw(DgvHistory)
        DgvDesign2(DgvHis2)
        LoadIni()

    End Sub

    Private Sub cboDoTypeHistory_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoTypeHistory.TextChanged
        Select Case cboDoTypeHistory.Text
            Case "Barcode"
                'Dim qy As String = " Where Store = N'" & LoginStore & "'"
                Dim qyLite As String = " Where Store = '" & CboHistoryStore.Text & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerchHistory.DataSource = ds.Tables("A")
                CboSerchHistory.DisplayMember = "Barcode"
            Case "အမည်"
                Dim qy As String = ""
                Dim qyLite As String = ""
                'qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & CboHistoryStore.Text & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock  " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerchHistory.DataSource = ds.Tables("A")
                CboSerchHistory.DisplayMember = "StockName"
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Catg From TblCatg Group By Catg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerchHistory.DataSource = ds.Tables("A")
                CboSerchHistory.DisplayMember = "Catg"
            Case "အမျိုးအစားခွဲ"
                Dim qy As String = ""
                Dim qyLite As String = ""
                'qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & CboHistoryStore.Text & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SubCatg From TblStock  " & qyLite & " Group By SubCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("SubCatg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerchHistory.DataSource = ds.Tables("A")
                CboSerchHistory.DisplayMember = "SubCatg"
            Case "Brand"
                Dim qy As String = ""
                Dim qyLite As String = ""
                'qy = " Where Store = N'" & LoginStore & "'"
                qyLite = " Where Store = '" & CboHistoryStore.Text & "'"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select BrdnName From TblStock  " & qyLite & " Group By BrdnName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("BrdnName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerchHistory.DataSource = ds.Tables("A")
                CboSerchHistory.DisplayMember = "BrdnName"
        End Select
    End Sub
    Public Sub AddComboNormal()
        AllStoreLoad()

    End Sub

    Private Sub LoadShop()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
        da.Fill(ds, "A")
        CboHistoryStore.DataSource = ds.Tables("A")
        CboHistoryStore.DisplayMember = "Store"
    End Sub
    'Private Sub Load_Store()
    '    Dim ds As New DataSet
    '    ds = New DataSet()
    '    Dim da As SQLiteDataAdapter
    '    da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
    '    da.Fill(ds, "A")
    '    cboDoType.Items.Clear()
    '    For i As Integer = 0 To ds.Tables("A").Rows.Count - 1
    '        If ds.Tables("A").Rows(i).Item("Store").ToString <> "" Then cboDoType.Items.Add(ds.Tables("A").Rows(i).Item("Store").ToString)
    '    Next
    'End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If cboDoTypeHistory.Text = "" Then
            MsgBox("Select barcode!")
            Exit Sub
        End If
        If CboSerchHistory.Text = "" Then
            MsgBox("Select Data!")
            Exit Sub
        End If
        StockHistoryForFind()
    End Sub

    Public Async Sub StockHistoryForFind()
        Me.Cursor = Cursors.WaitCursor
        Try
            DgvHis2.Rows.Clear()
            'Dim bc_ As String = CboSerchHistory.Text
            'Dim st_ As String = cboDoTypeHistory.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = CboHistoryStore.Text
            jsonObject("cboDoType") = cboDoTypeHistory.Text
            jsonObject("CboBlcSerch") = CboSerchHistory.Text

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/SearchStk_For_History", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'Barcode,StockName,Catg,SubCatg,BrdnName,Store,UName,AID
            If dt.Rows.Count > 0 Then
                With DgvHis2
                    For j As Integer = 0 To dt.Rows().Count - 1
                        .Rows.Add()
                        .Rows(j).Cells(0).Value = j + 1
                        .Rows(j).Cells(1).Value = dt.Rows(j).Item("Barcode").ToString
                        .Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
                        .Rows(j).Cells(3).Value = dt.Rows(j).Item("Catg")
                        .Rows(j).Cells(4).Value = dt.Rows(j).Item("SubCatg")
                        .Rows(j).Cells(5).Value = dt.Rows(j).Item("BrdnName").ToString
                        .Rows(j).Cells(6).Value = dt.Rows(j).Item("Store").ToString
                        .Rows(j).Cells(7).Value = dt.Rows(j).Item("UName").ToString
                        .Rows(j).Cells(8).Value = dt.Rows(j).Item("AID").ToString
                    Next

                End With
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Async Sub StockHistory(ByVal bcode As String, ByVal store As String)

        Try
            Dgv_history.Rows.Clear()
            Dim InQty As Double = 0
            Dim OutQty As Double = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = store
            jsonObject("Barcode") = bcode
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/StockHistory_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt.Rows.Count > 0 Then
                Dim dv As New DataView(dt)
                dv.Sort = "IDate  DESC"   ' Column နာမည်
                Dim sortedDt As DataTable = dv.ToTable()
                With Dgv_history
                    .Rows.Clear()
                    If sortedDt IsNot Nothing AndAlso sortedDt.Rows.Count > 0 Then
                        For j As Integer = 0 To sortedDt.Rows().Count - 1
                            Dgv_history.Rows.Add()
                            With sortedDt.Rows(j)
                                Dgv_history.Rows(j).Cells(0).Value = j + 1
                                Dgv_history.Rows(j).Cells(1).Value = .Item("IDate").ToString
                                Dgv_history.Rows(j).Cells(2).Value = .Item("TranType").ToString
                                Dgv_history.Rows(j).Cells(3).Value = .Item("InQty")
                                Dgv_history.Rows(j).Cells(4).Value = .Item("OutQty")
                                Dgv_history.Rows(j).Cells(5).Value = .Item("UName").ToString
                                InQty += .Item("InQty")
                                OutQty += .Item("OutQty")
                            End With
                        Next
                        Dgv_history.Rows.Add()
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(2).Value = "Total"
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Value = InQty
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Value = OutQty
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Style.Font = Ft11b
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Style.Font = Ft11b

                        Dim rQty As Double = 0

                        Dim jsonObj As New JObject()
                        jsonObj("RegKey") = RegKey
                        jsonObj("Store") = store
                        jsonObj("Barcode") = bcode
                        Dim jsonSend As String = jsonObj.ToString()
                        Dim ai As ApiResult = Await PostJsonToApi_DT("Stock/StockHistoryGetQty_2", jsonSend)
                        If ai.Success Then
                            rQty = ChangeNumber(ai.val_1)
                        Else
                            MsgBox("Error: " & ai.Message & " (Code: " & ai.ErrorCode & ")")
                            'Exit Sub
                        End If
                        Dgv_history.Rows.Add()
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(2).Value = "ဆိုင်လက်ကျန်"
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Value = rQty
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(4).Value = 0
                        Dgv_history.Rows(Dgv_history.Rows.Count - 1).Cells(3).Style.Font = Ft13b

                        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        Rpt_Print_Label = "Stock Hstory"
                        Rpt_Print_Dgv = Dgv_history
                    End If
                End With
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub DgvHis2_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvHis2.CellDoubleClick
        Try
            If DgvHis2.CurrentRow.Cells(1).Value.ToString <> "" And DgvHis2.CurrentRow.Cells(6).Value.ToString <> "" Then
                StockHistory(DgvHis2.CurrentRow.Cells(1).Value.ToString, DgvHis2.CurrentRow.Cells(6).Value.ToString)
            Else
                MsgBox("Select data first!")
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
