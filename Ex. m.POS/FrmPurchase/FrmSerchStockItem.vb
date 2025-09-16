Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmSerchStockItem
    Dim Cls As UCSale = New UCSale
    Public SelectBCode As String
    Public StName As String
    Private _toolTip As New ToolTip()
    Private dt As DataTable
    Private SLiteQry As String
    Private Sub LoadDGV(ByVal v1 As String)
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "f" Then
                Dim QQ As String = ",(Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode  Order By AID DESC) As Price,"
                QQ = QQ + "(Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode   Order By AID DESC) As FPrice"
                Dim jDta As String = "D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty,'' As uSaleUnit"
                Dim StQry As String = "Select  Top(5) ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS AID,S.Barcode,S.StockName,S.Catg,ROUND(Qty,5) As Qt,Qty As Qty,S.Reorder,S.Store,S.UName,S.sUName,S.D1,S.D2,S.D3,"
                StQry = StQry & "S.SPrice1,S.SPrice2,S.SPrice3,S.Su2Price1,S.Su2Price2,S.Su2Price3,S.Su3Price1,S.Su3Price2,S.Su3Price3,S.Su4Price1,S.Su4Price2,S.Su4Price3,"
                StQry = StQry & "S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1,S.FSu2Price2,S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3," + jDta + QQ + " From TblStock As S "
                StQry = StQry + " Left Join TblSaleUnit As D On S.sUName = D.sUName "
                StQry = StQry + v1

                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(StQry, conn)
                da.Fill(ds, "A")
                dt = ds.Tables("A")
            Else
                Dim jDta As String = "D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty,'' As uSaleUnit"
                Dim StQry As String = "Select  Price,FPrice,ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS AID,S.Barcode,S.StockName,S.Catg,ROUND(Qty,5) As Qt,Qty As Qty,S.Reorder,S.Store,S.UName,S.sUName,S.D1,S.D2,S.D3,"
                StQry = StQry & "S.SPrice1,S.SPrice2,S.SPrice3,S.Su2Price1,S.Su2Price2,S.Su2Price3,S.Su3Price1,S.Su3Price2,S.Su3Price3,S.Su4Price1,S.Su4Price2,S.Su4Price3,"
                StQry = StQry & "S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1,S.FSu2Price2,S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3," + jDta + " From TblStock As S "
                StQry = StQry + " Left Join TblSaleUnit As D On S.sUName = D.sUName "
                StQry = StQry + v1

                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(StQry & " LIMIT 50", con_off)
                da.Fill(ds, "A")
                dt = ds.Tables("A")
            End If

            With DGVStock
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    If chkStockSUnit.Checked = True Then
                        DGVStock.Columns(7).Visible = True
                        For j As Integer = 0 To dt.Rows.Count - 1
                            With dt.Rows(j)
                                If .Item("StockName").ToString <> "" Then
                                    Dim CalDta As String = Cal_USaleUnit(.Item("Qty"), .Item("u1Name").ToString, .Item("u2Name").ToString, .Item("u3Name").ToString, .Item("u4Name").ToString, .Item("u1Qty"), .Item("u2Qty"), .Item("u3Qty"), .Item("u4Qty"))
                                    .Item("uSaleUnit") = CalDta
                                End If
                            End With
                        Next
                    Else
                        DGVStock.Columns(7).Visible = False
                    End If
                    .AutoGenerateColumns = False
                    .ColumnCount = 39
                    .Columns(0).DataPropertyName = "AID"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qty"
                    .Columns(6).DataPropertyName = "UName"
                    .Columns(7).DataPropertyName = "uSaleUnit"
                    .Columns(8).DataPropertyName = "Reorder"
                    .Columns(9).DataPropertyName = "sUName"

                    .Columns(10).DataPropertyName = "SPrice1"
                    .Columns(11).DataPropertyName = "Su2Price1"
                    .Columns(12).DataPropertyName = "Su3Price1"
                    .Columns(13).DataPropertyName = "Su4Price1"

                    .Columns(14).DataPropertyName = "D1"
                    .Columns(15).DataPropertyName = "D2"
                    .Columns(16).DataPropertyName = "D3"

                    .Columns(17).DataPropertyName = "SPrice2"
                    .Columns(18).DataPropertyName = "Su2Price2"
                    .Columns(19).DataPropertyName = "Su3Price2"
                    .Columns(20).DataPropertyName = "Su4Price2"

                    .Columns(21).DataPropertyName = "SPrice3"
                    .Columns(22).DataPropertyName = "Su2Price3"
                    .Columns(23).DataPropertyName = "Su3Price3"
                    .Columns(24).DataPropertyName = "Su4Price3"

                    .Columns(25).DataPropertyName = "FSPrice1"
                    .Columns(26).DataPropertyName = "FSu2Price1"
                    .Columns(27).DataPropertyName = "FSu3Price1"
                    .Columns(28).DataPropertyName = "FSu4Price1"

                    .Columns(29).DataPropertyName = "FSPrice2"
                    .Columns(30).DataPropertyName = "FSu2Price2"
                    .Columns(31).DataPropertyName = "FSu3Price2"
                    .Columns(32).DataPropertyName = "FSu4Price2"

                    .Columns(33).DataPropertyName = "FSPrice3"
                    .Columns(34).DataPropertyName = "FSu2Price3"
                    .Columns(35).DataPropertyName = "FSu3Price3"
                    .Columns(36).DataPropertyName = "FSu4Price3"

                    .Columns(37).DataPropertyName = "Price"
                    .Columns(38).DataPropertyName = "FPrice"

                    'If isSalePPrice = 1 Then
                    DGVStock.Columns(37).Visible = is_SalePPrice
                    If Std_Currency <> "" Then
                        DGVStock.Columns(38).Visible = is_SalePPrice
                    Else
                        DGVStock.Columns(38).Visible = is_SalePPrice
                    End If
                        'Else
                        '    DGVStock.Columns(37).Visible = False
                        '    DGVStock.Columns(38).Visible = False
                        'End If

                        Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(SPrice1)", "")

                    R("Store") = "Total"
                    R("Qty") = Math.Round(r1, 2)
                    dt.Rows.Add(R)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
            If chkStock.Checked = False Then
                ChkVisi(False)
            Else
                ChkVisi(True)
                Visi_Std()
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub FrmSerchStockItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SelectBCode = ""
        TxtName.Text = ""
        DesignDGV(DGVStock)
        DGVStock.Columns(25).HeaderText = "Unit 1 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(26).HeaderText = "Unit 2 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(27).HeaderText = "Unit 3 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(28).HeaderText = "Unit 4 လက်လီ (" & Std_Currency & ")"

        DGVStock.Columns(29).HeaderText = "Unit 1 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(30).HeaderText = "Unit 2 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(31).HeaderText = "Unit 3 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(32).HeaderText = "Unit 4 လက်ကား ၁ (" & Std_Currency & ")"

        DGVStock.Columns(33).HeaderText = "Unit 1 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(34).HeaderText = "Unit 2 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(35).HeaderText = "Unit 3 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(36).HeaderText = "Unit 4 လက်ကား ၂ (" & Std_Currency & ")"

        DGVStock.Columns(38).HeaderText = "ဝယ်ဈေးနှုန်း (" & Std_Currency & ")"
        'If Intr_Condi = True Then
        '    'GetStockUpdateApi()
        '    'LinkLabel1.Visible = True
        '    'Label1.Visible = True
        'Else
        '    'LinkLabel1.Visible = False
        '    'Label1.Visible = False
        'End If
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
    End Sub
    Private Sub TxtName_TextChanged(sender As Object, e As EventArgs) Handles TxtName.TextChanged
        Dim Sq_ As String = ""
        Select Case True
            Case Rad1.Checked
                If SrvCloud = "f" Then
                    Sq_ = " Where StockName like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                Else
                    Sq_ = " Where UPPER(StockName) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                End If
            Case Rad1_S.Checked
                If SrvCloud = "c" Then
                    Sq_ = "Where UPPER(SrtSName) like UPPER('%" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                Else
                    Sq_ = " Where SrtSName like N'%" & TxtName.Text & "%' and Store = N'" & StName & "'"
                End If
            Case Rad2.Checked
                If SrvCloud = "f" Then
                    Sq_ = " Where Barcode like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                Else
                    Sq_ = " Where UPPER(Barcode) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                End If

            Case Rad3.Checked
                If SrvCloud = "f" Then
                    Sq_ = " Where Catg like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                Else
                    Sq_ = " Where UPPER(Catg) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                End If

        End Select
        LoadDGV(Sq_)
    End Sub
    'Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs)
    '    Dim Sq As String = " Where Store = N'" & LoginStore & "'"
    '    Dim SqLite_ As String = " Where Store = '" & LoginStore & "'"
    '    Select Case cboDoType.Text
    '        Case "အမျိုးအစား"
    '            Dim ds As New DataSet
    '            ds = New DataSet()
    '            If SrvCloud = "f" Then
    '                Dim da As SqlDataAdapter
    '                da = New SqlDataAdapter("Select Catg From TblCatg" & Sq, conn)
    '                da.Fill(ds, "A")
    '            Else
    '                Dim da As SQLiteDataAdapter
    '                da = New SQLiteDataAdapter("Select Catg From TblCatg" & SqLite_, con_off)
    '                da.Fill(ds, "A")
    '            End If
    '            Dim R As DataRow = ds.Tables("A").NewRow
    '            R("Catg") = ""
    '            ds.Tables("A").Rows.InsertAt(R, 0)
    '            cboSearch.DataSource = ds.Tables("A")
    '            cboSearch.DisplayMember = "Catg"

    '        Case "အမည်"
    '            Dim ds As New DataSet
    '            ds = New DataSet()
    '            If SrvCloud = "f" Then
    '                Dim da As SqlDataAdapter
    '                da = New SqlDataAdapter("Select StockName From TblStock " & Sq & " Group By StockName", conn)
    '                da.Fill(ds, "A")
    '            Else
    '                Dim da As SQLiteDataAdapter
    '                da = New SQLiteDataAdapter("Select StockName From TblStock " & SqLite_ & " Group By StockName", con_off)
    '                da.Fill(ds, "A")
    '            End If
    '            Dim R As DataRow = ds.Tables("A").NewRow
    '            R("StockName") = ""
    '            ds.Tables("A").Rows.InsertAt(R, 0)
    '            cboSearch.DataSource = ds.Tables("A")
    '            cboSearch.DisplayMember = "StockName"

    '        Case "Barcode"
    '            Dim ds As New DataSet
    '            ds = New DataSet()
    '            If SrvCloud = "f" Then
    '                Dim da As SqlDataAdapter
    '                da = New SqlDataAdapter("Select Barcode From TblStock " & Sq & "  Group By Barcode", conn)
    '                da.Fill(ds, "A")
    '            Else
    '                Dim da As SQLiteDataAdapter
    '                da = New SQLiteDataAdapter("Select Barcode From TblStock " & SqLite_ & " Group By Barcode", con_off)
    '                da.Fill(ds, "A")
    '            End If
    '            Dim R As DataRow = ds.Tables("A").NewRow
    '            R("Barcode") = ""
    '            ds.Tables("A").Rows.InsertAt(R, 0)
    '            cboSearch.DataSource = ds.Tables("A")
    '            cboSearch.DisplayMember = "Barcode"
    '    End Select
    'End Sub
    Private Sub ChkVisi(ByVal Std As Boolean)
        With DGVStock
            For i = 13 + 1 To 35 + 1
                .Columns(i).Visible = Std
            Next
        End With
    End Sub
    Public Sub Visi_Std()
        With DGVStock
            Select Case St_NumSalePrice
                Case 2
                    ' .Columns(1).Visible = False
                    .Columns(15 + 1).Visible = False

                    .Columns(20 + 1).Visible = False
                    .Columns(21 + 1).Visible = False
                    .Columns(22 + 1).Visible = False
                    .Columns(23 + 1).Visible = False
                Case 1
                    For i = 14 + 1 To 23 + 1
                        .Columns(i).Visible = False
                    Next
            End Select

            If Std_Currency <> "" Then
                Select Case St_NumSalePrice
                    Case 2
                        For r As Integer = 32 + 1 To 35 + 1
                            .Columns(r).Visible = False
                        Next
                    Case 1
                        For r As Integer = 28 + 1 To 35 + 1
                            .Columns(r).Visible = False
                        Next
                End Select
            Else
                For r As Integer = 24 + 1 To 35 + 1
                    .Columns(r).Visible = False
                Next
            End If
        End With
    End Sub
    Private Sub TxtName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtName.KeyDown
        Try
            Select Case e.KeyData
                Case Keys.F1 ' = (Keys.Enter Or Keys.Control) 'e.KeyCode = Keys.Enter AndAlso e.Control
                    If Intr_Condi = True And lblF1.Visible = True Then
                        SLiteQry = "Delete From TblStock"
                        Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
                        Select Case True
                            Case Rad2.Checked
                                If TxtName.Text <> "" Then
                                    Sq = Sq & " and S.Barcode = N'" & TxtName.Text & "' and S.Store = N'" & LoginStore & "'"
                                    SLiteQry = SLiteQry & " Where Upper(Barcode) = Upper('" & TxtName.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                                End If
                            Case Rad1.Checked
                                If TxtName.Text <> "" Then
                                    Sq = Sq & " and S.StockName = N'" & TxtName.Text & "' and S.Store = N'" & LoginStore & "'"
                                    SLiteQry = SLiteQry & " Where Upper(StockName) = Upper('" & TxtName.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                                End If
                            Case Rad3.Checked
                                If TxtName.Text <> "" Then
                                    Sq = Sq & " and S.Catg = N'" & TxtName.Text & "' and S.Store = N'" & LoginStore & "'"
                                    SLiteQry = SLiteQry & " Where Upper(Catg) = Upper('" & TxtName.Text & "') and Upper(Store) = Upper('" & LoginStore & "')"
                                End If
                        End Select
                        If Sq <> "" Then Load_to_SqLite(Sq)
                    End If
                Case Keys.Enter
                    SelectBCode = DGVStock.CurrentRow.Cells(1).Value.ToString
                    Me.Close()
                Case Keys.Tab
                    DGVStock.Focus()
                Case Keys.Down
                    If DGVStock.RowCount > 1 Then
                        DGVStock.Focus()
                        DGVStock.Rows(0).Selected = True
                    End If
            End Select
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGVStock.CellDoubleClick
        Try
            SelectBCode = DGVStock.CurrentRow.Cells(1).Value.ToString
            Me.Close()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub DataGridView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DGVStock.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SelectBCode = DGVStock.CurrentRow.Cells(1).Value.ToString
                Me.Close()
            Case Keys.Up
                If DGVStock.RowCount > 1 And DGVStock.CurrentRow.Index = 0 Then
                    TxtName.Focus()
                End If
        End Select
    End Sub


    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub Load_to_SqLite(ByVal v1 As String)
        Me.Cursor = Cursors.WaitCursor
        If BackgroundWorker1.IsBusy = False Then
            Dim CtoL As Boolean = True
            Try
                Dim pName As String = "Cloud_Sqlite_DefineStore"
                Dim psList() As Process
                psList = Process.GetProcesses()
                For Each p As Process In psList
                    If (pName = p.ProcessName) Then
                        CtoL = False
                        Exit Sub
                    End If
                Next p
            Catch ex As Exception
            End Try
            If CtoL = False Then
                MsgBox("Try, again!")
                Me.Cursor = Cursors.Arrow
                Exit Sub
            End If
        Else
            Me.Cursor = Cursors.Arrow
            MsgBox("Busy, Try again!")
            Exit Sub
        End If

        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,sUName,Store,PackSize,CrStd,"
            QQ = QQ + "D1,D2,D3,"
            QQ = QQ + "S.SPrice1,S.SPrice2,S.SPrice3,S.Su2Price1,S.Su2Price2,S.Su2Price3,S.Su3Price1,S.Su3Price2,S.Su3Price3,S.Su4Price1,S.Su4Price2,S.Su4Price3,"
            QQ = QQ + "S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1,S.FSu2Price2,S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3,"
            QQ = QQ + "(Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + RegKey + "' Order By AID DESC) As FPrice,"
            QQ = QQ + "(Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + RegKey + "' Order By AID DESC) As Price"
            Dim str As String = "Select " + QQ + " From TblStock As S " + v1
            '####
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(str, conn)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
            If dt.Rows().Count > 0 Then
                BackgroundWorker1.RunWorkerAsync()
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("er. " & ex.Message)
        End Try
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        FillCopy_SqLite_()
    End Sub
    Private Sub FillCopy_SqLite_()
        If CreateTBL_Off(SLiteQry) = True Then
            Try
                If dt.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    ClmName = ClmName & ",SrtSName"
                    Dim Ins_1 As String = "Insert Into TblStock (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "','" & MMWords(.Rows(k).Item("StockName")) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                End If
                            End With
                        Next
                        If k = dt.Rows.Count - 1 Then
                            Add_Dta = Add_Dta & ");"
                        Else
                            Add_Dta = Add_Dta & "),"
                        End If
                        Ins_1 = Ins_1 & Add_Dta
                    Next
                    CreateTBL_Off(Ins_1)
                End If

            Catch Ex As Exception
                MsgBox("Copy TblStock Data to offline datebase error, Error Details: " & Ex.Message)
            End Try
        End If
        'End If
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        reFind()
    End Sub
    Private Sub reFind()
        Dim Sq_ As String = ""
        Select Case True
            Case Rad1.Checked
                If SrvCloud = "c" Then
                    Sq_ = " Where UPPER(StockName) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                Else
                    Sq_ = " Where  StockName like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                End If

            Case Rad2.Checked
                If SrvCloud = "c" Then
                    Sq_ = " Where UPPER(Barcode) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                Else
                    Sq_ = " Where  Barcode like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                End If

            Case Rad3.Checked
                If SrvCloud = "c" Then
                    Sq_ = " Where UPPER(Catg) like UPPER('" & TxtName.Text & "%') and UPPER(Store) = UPPER('" & StName & "')"
                Else
                    Sq_ = " Where Catg like N'" & TxtName.Text & "%' and Store = N'" & StName & "'"
                End If
        End Select
        LoadDGV(Sq_)
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblAll.LinkClicked
        If Intr_Condi = True And lblAll.Visible = True Then
            With Form1
                If .bgWorker.IsBusy = True Then
                    MsgBox("Busy, Try Again!")
                Else
                    .lblDfStore.Text = "Download data from cloud....."
                    .bgWorker.RunWorkerAsync()
                End If
            End With
        End If
    End Sub
End Class