Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCRegisterItem
    Public Shared U As UCRegisterItem
    'Public Shared UC_ItemOut As UCItemOut
    Public Dgv_Row As DataGridView
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    'Public Sub New()
    '    InitializeComponent()
    '    U = Me
    'End Sub
    Private Sub DgvDesign(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft10
            .ColumnHeadersDefaultCellStyle.Font = Ft10
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke
            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Public Sub LoadIni()
        If P_stk_Stock = 0 Then
            MsgBox("Not Allowed!")
            txtBarcode.Enabled = False
            lblSaveUpdate.Enabled = False
        Else
            txtBarcode.Enabled = True
            lblSaveUpdate.Enabled = True
        End If

        Dgv_Row = Me.DgvRow
        Panel3.Visible = False
        LoadCatg()
        LoadUnit()
        LoadSaleUnit()
        LoadStore()
        LoadSubCatg()
        LoadBrdName()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf EditStock))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf DeleteStock))
        MenuStrip1.Hide()

        If is_Consigment Then
            chkConsig.Visible = True
            DgvColumn.Columns(0).HeaderText = "Consign"
            DgvRow.Columns.RemoveAt(0)
            Dim oldColumnName As String = DgvRow.Columns(0).Name
            Dim newCol As New DataGridViewCheckBoxColumn()
            newCol.Name = oldColumnName
            newCol.HeaderText = "Conv"
            DgvRow.Columns.Insert(0, newCol)
            DgvRow.Columns(0).Width = 50
        Else
            chkConsig.Visible = False
            DgvColumn.Columns(0).HeaderText = "စဉ်"

            DgvRow.Columns.RemoveAt(0)
            Dim oldColumnName As String = DgvRow.Columns(0).Name
            Dim newCol As New DataGridViewTextBoxColumn()
            newCol.Name = oldColumnName
            newCol.HeaderText = "No."
            DgvRow.Columns.Insert(0, newCol)
            DgvRow.Columns(0).Width = 50
        End If
        cboStore.Text = LoginStore
        AddHandler DgvRow.CellMouseClick, AddressOf DataGridView1_MouseClick
        DgvColumn.Columns(10).HeaderText = Std_Currency
        If Currency_Rate > 0 Then
            If Std_Currency = "" Then
                chkSaleCury.Visible = False
                DgvRow.Columns(11).Visible = False
                Dgv_Row.Columns(11).Visible = False
                DgvColumn.Columns(10).Visible = False
            Else
                chkSaleCury.Visible = True
                DgvRow.Columns(11).Visible = True
                Dgv_Row.Columns(11).Visible = True
                DgvColumn.Columns(10).Visible = True
            End If
        Else
            chkSaleCury.Visible = False
            DgvRow.Columns(11).Visible = False
            Dgv_Row.Columns(11).Visible = False
            DgvColumn.Columns(10).Visible = False
        End If
        Dim Scro As Integer = 0
        Dim hasScroll As Boolean = Dgv_Row.Controls.OfType(Of VScrollBar)().Any(Function(sb) sb.Visible)
        Dim rw As Integer = DgvColumn.Width
        If hasScroll Then
            Dgv_Row.Width = rw + 14
        Else
            Dgv_Row.Width = rw
        End If
        Dim StNameClmW As Integer = DgvColumn.Columns(3).Width + (Scro - 1)
        txtStName.Width = StNameClmW
        cboCatg.Location = New Point(txtStName.Location.X + StNameClmW + 0, 147)
        cboSubCatg.Location = New Point(cboCatg.Location.X + cboCatg.Width + 0, 147)
        cboBrdName.Location = New Point(cboSubCatg.Location.X + cboSubCatg.Width + 0, 147)
        cboPUnit.Location = New Point(cboBrdName.Location.X + cboBrdName.Width + 1, 147)
        cboSUnit.Location = New Point(cboPUnit.Location.X + cboPUnit.Width + 1, 147)
        txtReorder.Location = New Point(cboSUnit.Location.X + cboSUnit.Width + 1, 147)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If DgvRow.Rows.Count > 0 Then
                'Dim hitTestInfo As DataGridView.HitTestInfo
                'Dim RIndex As Integer = DataGridView1.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                'Dim IndexRow As Integer
                'If RIndex > 0 Then
                '    For i As Integer = 0 To RIndex - 1
                '        IndexRow = DataGridView1.CurrentRow.Index
                '    Next
                'End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    'hitTestInfo = DataGridView1.HitTest(e.X, e.Y)
                    'If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                    Dim mx As Integer = MousePosition.X
                    Dim my As Integer = MousePosition.Y
                    MenuStrip1.Location = New Point(mx - 200, my - 50)
                    MenuStrip1.Show()
                    'End If
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    'Private Sub Del()
    '    MenuStrip1.Hide()
    '    Try

    '        Dim aid_ As Integer = ChangeNumber(Dgv_Row.CurrentRow.Cells(10).Value.ToString)
    '        If aid_ = 0 Then
    '            MsgBox("Can't Delete!")
    '            Exit Sub
    '        End If
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete Stock?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then

    '            Dim jsonObjectnew As New JObject()
    '            jsonObjectnew("isConvert") = Dgv_Row.CurrentRow.Cells(12).Value.ToString
    '            jsonObjectnew("Qty_") = Dgv_Row.CurrentRow.Cells(13).Value.ToString

    '            jsonObjectnew("Store") = LoginStore
    '            jsonObjectnew("Barcode") = Dgv_Row.CurrentRow.Cells(2).Value.ToString
    '            jsonObjectnew("RegAcNo") = RegAcNo

    '            jsonObjectnew("RegKey") = RegKey
    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/DeleteStock", jsonToSendnew)
    '            If responseDictnew.ContainsKey("message") Then
    '                If responseDictnew("std") = 0 Then
    '                    Dim delStr As String = responseDictnew("delStr").ToString
    '                    CreateTBL_Off(delStr)
    '                    Dgv_Row.Rows.Remove(Dgv_Row.CurrentRow)
    '                End If
    '                MsgBox(responseDictnew("message").ToString)
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    '           ALTER PROCEDURE [dbo].[sp_DeleteConversionItem]
    '   @Barcode NVARCHAR(500),
    '   @Store NVARCHAR(100),
    '   @rKey NVARCHAR(50),
    '   @Usr NVARCHAR(50),
    '@isConvert INT,
    '@StockName NVARCHAR(MAX)

    'Dim rtn As String = sp_DeleteConversionItem_dt(Dgv_Row.CurrentRow.Cells(2).Value.ToString, Dgv_Row.CurrentRow.Cells(1).Value.ToString, RegAcNo, isConvert, Dgv_Row.CurrentRow.Cells(3).Value.ToString)
    'Dim rtn As String = GetDataFromApi("http://" & ApiUrl & "/api/Stock/sp_DeleteConversionItemdt/" & DbName & "/" & RegKey & "/" & Dgv_Row.CurrentRow.Cells(2).Value.ToString & "/" & Dgv_Row.CurrentRow.Cells(1).Value.ToString & "/" & RegAcNo & "/" & isConvert & "/" & Dgv_Row.CurrentRow.Cells(3).Value.ToString)
    'Dim rtn As String = GetDataFromApi("http://" & ApiUrl & "/api/Stock/sp_DeleteConversionItemdt/" & RegKey & "/" & Dgv_Row.CurrentRow.Cells(2).Value.ToString & "/" & Dgv_Row.CurrentRow.Cells(1).Value.ToString & "/" & RegAcNo & "/" & isConvert & "/" & Dgv_Row.CurrentRow.Cells(3).Value.ToString)
    'MsgBox(rtn)
    'Dim Del_Srv As String = ""
    ''Dim StUpdSqLiteOth As String = ""
    ''Dim ExcuteSLite As String = ""
    'If isConvert = 1 And Qty_ > 0 Then
    '    Dim UpdSqlite As String = DelConvertItem(Qty_, Dgv_Row.CurrentRow.Cells(2).Value.ToString, Dgv_Row.CurrentRow.Cells(1).Value.ToString) ' ဖျက်ပြီးသွားတဲ့ item တွေ အတွက် create new ကျန်
    '    Del_Srv = Del_Srv & UpdSqlite
    '    'StUpdSqLiteOth = StUpdSqLiteOth & UpdSqlite(1)
    '    'ExcuteSLite = ExcuteSLite & UpdSqlite(1)
    'End If

    'Dim Qy As String = "Barcode = N'" & Dgv_Row.CurrentRow.Cells(2).Value.ToString & "'"
    'Del_Srv = Del_Srv & "Delete From TblStock Where " & Qy & " and Store = N'" & Dgv_Row.CurrentRow.Cells(1).Value.ToString & "' and rKey = '" & RegKey & "';"

    'Del_Srv = Del_Srv & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Delete Stock',N'" &
    'RegAcNo & "','" & RegKey & "',N'Stock Name: " & Dgv_Row.CurrentRow.Cells(2).Value.ToString & "');"
    Private Sub DeleteStock() 'DEL()
        MenuStrip1.Hide()
        Try
            Dim isConvert As Integer = ChangeNumber(Dgv_Row.CurrentRow.Cells(12).Value.ToString)
            Dim Qty_ As Double = ChangeNumber(Dgv_Row.CurrentRow.Cells(13).Value)
            If isConvert = 0 Then
                If Qty_ > 0.0001 Or Qty_ < 0 Then
                    MsgBox("ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။")
                    Exit Sub
                End If
            End If
            Dim rtn As String = "" 'GetDataFromApi("http://" & ApiUrl & "/api/Stock/sp_DeleteConversionItemdt/" & DbName & "/" & RegKey & "/" & Dgv_Row.CurrentRow.Cells(2).Value.ToString & "/" & Dgv_Row.CurrentRow.Cells(1).Value.ToString &
            '"/" & RegAcNo & "/" & isConvert & "/" & Dgv_Row.CurrentRow.Cells(3).Value.ToString)

            Dim jsonObject As New JObject()
            jsonObject("Rkey") = RegKey
            jsonObject("bcode") = Dgv_Row.CurrentRow.Cells(2).Value.ToString
            jsonObject("store") = Dgv_Row.CurrentRow.Cells(1).Value.ToString
            jsonObject("user") = RegAcNo
            jsonObject("isconver") = isConvert
            jsonObject("stkname") = Dgv_Row.CurrentRow.Cells(3).Value.ToString
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Stock/sp_DeleteConversionItemdt_2", jsonToSend)
            If api.Success Then
                rtn = api.val_1
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If rtn = "Success" Then
                MsgBox("Delete Complete!")
                Dgv_Row.Rows.Remove(Dgv_Row.CurrentRow)
            Else
                MsgBox(rtn)
            End If

        Catch Ex As Exception

        End Try
    End Sub
    'Private Function DelConvertItem(ByVal dQty As Double, ByVal cBcode As String, ByVal cStore As String) As String
    '    Dim Rtn As String = "Delete From TblConversion Where CBarcode = N'" & cBcode & "' and CStore = N'" & cStore & "' and rKey = '" & RegKey & "'"
    '    'ReDim RtnLst(1)
    '    'RtnLst(0) = "Delete From TblConversion Where CBarcode = N'" & cBcode & "' and CStore = N'" & cStore & "' and rKey = '" & RegKey & "'"
    '    Dim StQry As String = "Select * From TblConversion Where CBarcode = N'" & cBcode & "' and CStore = N'" & cStore & "' and rKey = '" & RegKey & "'"
    '    Dim dt As DataTable
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter(StQry, conn)
    '    da.Fill(ds, "E")
    '    dt = ds.Tables("E")
    '    If dt.Rows().Count > 0 Then
    '        For j As Integer = 0 To dt.Rows.Count - 1
    '            With dt.Rows(j)
    '                Dim cQty As Double = ChangeNumber(.Item("Qty").ToString)
    '                Dim updQty As Double = cQty * dQty
    '                'Dim UpdSqlite() As String
    '                'UpdSqlite = UpdStock(.Item("Barcode").ToString, .Item("Store").ToString, updQty) 'Adding Qty to Stock
    '                Rtn = Rtn & "UPDATE TblStock SET Qty= Round(Qty + '" & updQty & "',5) WHERE Barcode = N'" & .Item("Barcode").ToString &
    '                    "' and Store = N'" & .Item("Store").ToString & "' and rKey = '" & RegKey & "';" ' UpdSqlite(0)
    '                'RtnLst(1) = RtnLst(1) & ""
    '                ' "UPDATE TblStock SET Qty= Round(Qty + '" & updQty & "',5) WHERE UPPER(Barcode) = UPPER('" & .Item("Barcode").ToString &
    '                '"') and UPPER(Store) = UPPER('" & .Item("Store").ToString & "');"
    '                'UpdSqlite(1)

    '                'Dim PPrice As Double = 0
    '                '  Dim Get_PPrice() As String
    '                '  Get_PPrice = GetPPrice_Exp(.Item("CBarcode").ToString, dQty, .Item("CStore").ToString, "") 'Conversion ထဲ က နုတ်
    '                '  RtnLst(0) = RtnLst(0) & Get_PPrice(1)
    '                'Dim Rtn As String = "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
    '                'Rtn = Rtn & .Item("Barcode").ToString & "','" & updQty & "','" & ChangeNumber(Get_PPrice(0)) & "',N'" & .Item("Store").ToString & "','" & RegKey & "');" 'Conversion မှာ ပါဝင်တဲ့ item တွေထဲကနုတ်
    '                'RtnLst(0) = RtnLst(0) & Rtn
    '                Rtn = Rtn & DelConvCreate(.Item("Barcode").ToString, updQty, .Item("Store").ToString)
    '            End With
    '        Next
    '    End If
    '    Return Rtn

    'End Function
    'Public Function DelConvCreate(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String) As String
    '    Try
    '        Dim Rtn As String = "Delete From TblConversionCreate Where Qty <= 0 and rKey = '" & RegKey & "';"
    '        Dim LoopCount As Double = 0
    '        Dim dt As DataTable
    '        Dim OQty As Double = Qty
    '        Dim da1 As SqlDataAdapter
    '        Dim ds1 As New DataSet
    '        Dim Sq_ As String = "Select Qty,AID from TblConversionCreate Where Barcode = N'" & SName &
    '            "' and rKey = '" & RegKey & "' and Store = N'" & Sro & "' Order By AID ASC"
    '        da1 = New SqlDataAdapter(Sq_, conn)
    '        da1.Fill(ds1, "F")
    '        dt = ds1.Tables("F")
    '        If dt.Rows().Count > 0 Then
    '            For i As Integer = 0 To dt.Rows().Count - 1
    '                If OQty > 0 Then
    '                    If dt.Rows(i).Item("Qty") >= OQty Then
    '                        LoopCount += OQty
    '                        If dt.Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblConversionCreate  WHERE AID = '" & dt.Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                        If dt.Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblConversionCreate SET Qty = Round(Qty - '" & OQty & "',5) WHERE AID = '" & dt.Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                        Return Rtn
    '                    Else
    '                        LoopCount += dt.Rows(i).Item("Qty")
    '                        OQty = OQty - dt.Rows(i).Item("Qty")
    '                        Rtn = Rtn & "Delete From TblConversionCreate  WHERE AID = '" & dt.Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    End If
    '                Else
    '                    Return Rtn
    '                End If
    '            Next
    '        Else
    '            Return Rtn
    '        End If
    '        Return Rtn
    '    Catch ex As Exception
    '        Return ""
    '    End Try
    'End Function
    '    Public Function GetPPrice_Exp(ByVal SName As String, ByVal Qty As Double, ByVal Sro As String, ByVal expDt As String) As Array
    '        Dim qry As String = ""
    '        Dim RtnLst() As String
    '        Try
    '            ReDim RtnLst(1)
    '            Dim Rtn As String = "Delete From TblPurchasePrice Where Qty <= 0 and rKey = '" & RegKey & "';"
    '            Dim RtnPrice As Double = 0
    '            Dim LoopCount As Double = 0
    '            Dim ExpDo As Integer = 0
    '            Dim dt As DataTable
    '            Dim OQty As Double = Qty
    '            Dim da1 As SqlDataAdapter
    '            Dim ds1 As New DataSet
    '            Dim Stro As String = "CASE WHEN ExpDate IS NULL THEN ''  ELSE CONVERT(VARCHAR(10), ExpDate, 103) END as ExpDate"
    '            Dim Sq_ As String = "Select  Qty,AID,Price," & Stro & " from TblPurchasePrice Where SName = N'" & SName &
    '                "' and rKey = '" & RegKey & "' and Store = N'" & Sro & "' Order By AID ASC"
    '            da1 = New SqlDataAdapter(Sq_, conn)
    '            da1.Fill(ds1, "F")
    '            dt = ds1.Tables("F")
    '            If dt.Rows().Count > 0 Then
    '                '####
    'AA:             qry = " AID > '0'"
    '                Dim expClm As String = ""
    '                If IsDate(expDt) = True Then
    '                    Try
    '                        Dim dtd() As String = expDt.Split("/")
    '                        Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
    '                        expClm = xmlDate_0.ToString("dd/MM/yyyy")

    '                    Catch ex As Exception
    '                        expClm = expDt
    '                    End Try
    '                End If
    '                If expDt <> "" Then
    '                    If ExpDo = 0 Then
    '                        qry = " ExpDate = '" & expClm & "'"
    '                    Else
    '                        qry = " ExpDate <> '" & expClm & "'"
    '                    End If
    '                End If
    '                Dim rows As DataRow() = dt.Select(qry)
    '                For i As Integer = 0 To rows.Count - 1
    '                    If OQty > 0 Then
    '                        If rows(i).Item("Qty") >= OQty Then
    '                            RtnPrice += rows(i).Item("Price") * OQty
    '                            LoopCount += OQty
    '                            If rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                            If rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Round(Qty - '" & OQty & "',5) WHERE AID = '" & rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                            If LoopCount <> 0 Then
    '                                RtnLst(0) = RtnPrice / LoopCount
    '                            Else
    '                                RtnLst(0) = RtnPrice
    '                            End If
    '                            RtnLst(1) = Rtn
    '                            Return RtnLst
    '                        Else
    '                            RtnPrice += rows(i).Item("Price") * rows(i).Item("Qty")
    '                            LoopCount += rows(i).Item("Qty")
    '                            OQty = OQty - rows(i).Item("Qty")
    '                            Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                        End If
    '                    Else
    '                        If LoopCount <> 0 Then
    '                            RtnLst(0) = RtnPrice / LoopCount
    '                        Else
    '                            RtnLst(0) = RtnPrice
    '                        End If
    '                        Return RtnLst
    '                    End If
    '                Next
    '                '###           
    '            Else
    '                RtnLst(0) = GetString_to_Double("Select Top(1) Price From TblPurchase Where  Barcode = N'" & SName & "' and rKey = '" & RegKey & "' and Price > 0 Order By AID DESC")
    '                RtnLst(1) = Rtn
    '                Return RtnLst
    '            End If

    '            If OQty > 0 Then
    '                If ExpDo = 0 Then 'IsDate(expDt) = True And
    '                    ' t_expDt = ""
    '                    ExpDo = 1
    '                    GoTo AA
    '                Else
    '                    If RtnPrice = 0 Then RtnPrice = GetString_to_Double("Select Top(1) Price From TblPurchase Where  Barcode = N'" & SName & "' and rKey = '" & RegKey & "' and Price > 0 Order By AID DESC")
    '                    If LoopCount <> 0 Then
    '                        RtnLst(0) = RtnPrice / LoopCount
    '                    Else
    '                        RtnLst(0) = RtnPrice
    '                    End If
    '                    RtnLst(1) = Rtn
    '                End If
    '            End If
    '            Return RtnLst
    '        Catch ex As Exception
    '            RtnLst(0) = 0
    '            RtnLst(1) = ""
    '            Return RtnLst
    '        End Try
    '    End Function
    'Private Function UpdStock(ByVal BCode As String, ByVal St As String, ByVal Qty As Double) As Array
    '    Dim RtnLst() As String
    '    ReDim RtnLst(2)
    '    Dim Sq_ As String = "Select Top(1) Qty,AID from TblStock Where Barcode = N'" & BCode & "' and Store = N'" & St & "' and rKey = '" & RegKey & "' Order By AID ASC"
    '    RtnLst(0) = "UPDATE TblStock SET Qty= Round(Qty + '" & Qty & "',5) WHERE Barcode = N'" & BCode & "' and Store = N'" & St & "' and rKey = '" & RegKey & "';"
    '    RtnLst(1) = "UPDATE TblStock SET Qty= Round(Qty + '" & Qty & "',5) WHERE UPPER(Barcode) = UPPER('" & BCode & "') and UPPER(Store) = UPPER('" & St & "');"
    '    RtnLst(2) = Sq_
    '    Return RtnLst
    'End Function
    Private Sub EditStock()
        MenuStrip1.Hide()
        Try
            Dim aid_ As Integer = ChangeNumber(Dgv_Row.CurrentRow.Cells(10).Value.ToString)
            If aid_ = 0 Then
                MsgBox("Find data again!")
                Exit Sub
            End If

            lblCancel.Visible = True
            lblSaveUpdate.Text = "Update"
            txtBarcode.Enabled = False
            cboStore.Text = Dgv_Row.CurrentRow.Cells(1).Value.ToString
            txtBarcode.Text = Dgv_Row.CurrentRow.Cells(2).Value.ToString
            txtStName.Text = Dgv_Row.CurrentRow.Cells(3).Value.ToString
            cboCatg.Text = Dgv_Row.CurrentRow.Cells(4).Value.ToString
            cboSubCatg.Text = Dgv_Row.CurrentRow.Cells(5).Value.ToString
            cboBrdName.Text = Dgv_Row.CurrentRow.Cells(6).Value.ToString
            cboPUnit.Text = Dgv_Row.CurrentRow.Cells(7).Value.ToString
            cboSUnit.Text = Dgv_Row.CurrentRow.Cells(8).Value.ToString
            txtReorder.Text = Dgv_Row.CurrentRow.Cells(9).Value.ToString
            txtAID.Text = Dgv_Row.CurrentRow.Cells(10).Value.ToString
            If Dgv_Row.CurrentRow.Cells(11).Value.ToString = "False" Then
                chkSaleCury.Checked = False
            Else
                chkSaleCury.Checked = True
            End If
            chkConsig.Enabled = False
            'If Dgv_Row.CurrentRow.Cells(0).Value.ToString = "False" Then
            '    chkConsig.Checked = False
            'Else
            '    If is_Consigment Then chkConsig.Checked = True
            'End If
            txtStName.Focus()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub UCItemRegister_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign2(DgvRow)
        DgvDesign(DgvColumn)
    End Sub
    Private Sub LoadStore()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
        da.Fill(ds, "A")
        cboStore.DataSource = ds.Tables("A")
        cboStore.DisplayMember = "Store"
    End Sub
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off) 'Group By Catg
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCatg.DataSource = ds.Tables("A")
        cboCatg.DisplayMember = "Catg"
    End Sub
    Private Sub LoadSubCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select SubCatg From TblSubCatg", con_off) 'Group By Catg
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("SubCatg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboSubCatg.DataSource = ds.Tables("A")
        cboSubCatg.DisplayMember = "SubCatg"
    End Sub
    Private Sub LoadBrdName()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select BrdnName From TblBrdnName", con_off) 'Group By Catg
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("BrdnName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboBrdName.DataSource = ds.Tables("A")
        cboBrdName.DisplayMember = "BrdnName"
    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboPUnit.DataSource = ds.Tables("A")
        cboPUnit.DisplayMember = "UName"
    End Sub
    Private Sub LoadSaleUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select sUName From TblSaleUnit", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("sUName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboSUnit.DataSource = ds.Tables("A")
        cboSUnit.DisplayMember = "sUName"

        'FrmPQtyBySQty.cboSaleUnit.DataSource = ds.Tables("A")
        'FrmPQtyBySQty.cboSaleUnit.DisplayMember = "sUName"
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblSaveUpdate.LinkClicked
        DoSU()
    End Sub
    Private Sub DoSU()
        txtBarcode.Text = UnUsedRemove(txtBarcode.Text)
        txtStName.Text = UnUsedRemove(txtStName.Text)
        cboCatg.Text = UnUsedRemove(cboCatg.Text)
        cboSubCatg.Text = UnUsedRemove(cboSubCatg.Text)
        cboBrdName.Text = UnUsedRemove(cboBrdName.Text)

        txtReorder.Text = ChangeNumber(txtReorder.Text)
        If cboStore.Text = "" Then
            MsgBox("ဆိုင် / ဆိုင်ခွဲ ရွေးချယ်ပါ")
            cboStore.Focus()
            Exit Sub
        End If
        If txtBarcode.Text = "" Then
            MsgBox("Barcode ထည့်ပါ။")
            txtBarcode.Focus()
            Exit Sub
        End If

        If txtStName.Text = "" Then
            MsgBox("အမည်ထည့်ပါ ထည့်ပါ။")
            txtStName.Focus()
            Exit Sub
        End If
        'Dim dd As String = cboCatg.Text
        If cboCatg.Text = "" Then
            MsgBox("အမျိုးအစား ထည့်ပါ။")
            cboCatg.Focus()
            Exit Sub
        End If

        If cboSubCatg.Text = "" Then
            MsgBox("အမျိုးအစားခွဲ ထည့်ပါ။")
            cboSubCatg.Focus()
            Exit Sub
        End If

        If cboPUnit.Text = "" Then
            MsgBox("အဝယ် unit ထည့်ပါ။")
            cboPUnit.Focus()
            Exit Sub
        End If
        If cboSUnit.Text = "" Then
            MsgBox("အရောင်း unit ထည့်ပါ။")
            cboSUnit.Focus()
            Exit Sub
        End If

        If ChangeNumber(txtAID.Text) > 0 Then
            UpdItem()
        Else
            SaveItem()
        End If
        lblSaveUpdate.Text = "Save"
        lblCancel.Visible = False
        txtBarcode.Enabled = True
    End Sub

    'Dim cStd As Integer = 0
    'If chkSaleCury.Checked Then cStd = 1
    'Dim S_AID As Integer = GetString_to_ID("Select Top(1) AID From TblStock Where Barcode = N'" & txtBarcode.Text &
    '                                           "' and Store = N'" & cboStore.Text & "' and rKey = '" & RegKey & "'")
    'If S_AID = 0 Then
    '    MsgBox(txtBarcode.Text & " ကို " & cboStore.Text & " တွင် Register လုပ်ထားခြင်း မရှိပါ။ ပြင်ဆင်၍မရပါ။")
    '    Exit Sub
    'End If

    ''TblStockIMEI  AID, Barcode, Store, IMEI, rKey
    'If is_ImeiUsed = True Then
    '    Dim isImeiStock As String = GetID_to_String("Select Top(1) IMEI From TblPurchaseIMEI Where rKey = '" & RegKey & "' and Barcode = N'" &
    '                                                 txtBarcode.Text & "' and Store = N'" & cboStore.Text & "'")
    '    If isImeiStock <> "" Then
    '        Dim SecondUnit As Double = GetString_to_Double("Select Top(1) u2Qty From TblSaleUnit Where rKey = '" & RegKey & "' and sUName = N'" & cboSUnit.Text & "'")
    '        If SecondUnit > 0 Then
    '            MsgBox("IMEI အသုံးပြုရာတွင် အရောင်း Unit ကို  ၁ ခု ဝင် ၁ ထွက် Unit ကို အသုံးပြုရမည်")
    '            Exit Sub
    '        End If
    '    End If
    'End If

    'Dim isConsig As Integer = 0
    'If chkConsig.Checked And is_Consigment Then isConsig = 1

    'Dim StQry As String = "Update TblStock Set StockName = N'" & txtStName.Text & "',Catg = N'" & cboCatg.Text &
    '    "',Reorder = '" & txtReorder.Text & "',UName =N'" & cboPUnit.Text & "',sUName = N'" & cboSUnit.Text &
    '    "',SubCatg = N'" & cboSubCatg.Text & "',BrdnName =N'" & cboBrdName.Text & "',CrStd = '" & cStd &
    '    "' Where Barcode = N'" & txtBarcode.Text & "' and Store = N'" & cboStore.Text & "' and rKey = '" & RegKey & "';"
    '',isConsign = '" & isConsig & "'

    'Dim SLite As String = "Update TblStock Set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
    '    "',Reorder = '" & txtReorder.Text & "',UName ='" & cboPUnit.Text & "',sUName = '" & cboSUnit.Text &
    '    "',SubCatg = '" & cboSubCatg.Text & "',BrdnName ='" & cboBrdName.Text & "',SrtSName ='" &
    '    MMWords(txtStName.Text) & "',CrStd = '" & cStd & "' Where Barcode = '" & txtBarcode.Text & "' and Store = '" & cboStore.Text & "';"
    '',isConsign = '" & isConsig & "'
    'If SrvCloud = "c" Then
    '    StQry = StQry & SqLiteUpdateStock(SLite, "TblStockUpd")
    'End If

    'If CreateTBL(StQry) = True Then
    '    Dim ExcuteSLite As String = SLite

    '    Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & cboCatg.Text & "' LIMIT 1")
    '    If StdCatg = "" Then
    '        ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg) values ('" & cboCatg.Text & "');"
    '    End If
    '    Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboPUnit.Text & "' LIMIT 1")
    '    If StdUnit = "" Then
    '        ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboPUnit.Text & "');"
    '    End If

    '    Dim StdSubCatg As String = GetID_to_String_off("SELECT SubCatg FROM TblSubCatg  WHERE SubCatg = '" & cboSubCatg.Text & "' LIMIT 1")
    '    If StdSubCatg = "" Then
    '        ExcuteSLite = ExcuteSLite & "INSERT INTO TblSubCatg (SubCatg) values ('" & cboSubCatg.Text & "');"
    '    End If

    '    Dim StdBrdName As String = GetID_to_String_off("SELECT BrdnName FROM TblBrdnName  WHERE BrdnName = '" & cboBrdName.Text & "' LIMIT 1")
    '    If StdBrdName = "" Then
    '        ExcuteSLite = ExcuteSLite & "INSERT INTO TblBrdnName (BrdnName) values ('" & cboBrdName.Text & "');"
    '    End If

    '    If SrvCloud = "c" And ExcuteSLite <> "" Then
    '        CreateTBL_Off(ExcuteSLite)
    '    End If

    '    If ExcuteSLite <> "" Then
    '        LoadCatg()
    '        LoadUnit()
    '        LoadSaleUnit()
    '        LoadStore()
    '        LoadSubCatg()
    '        LoadBrdName()
    '    End If
    '    With Dgv_Row.CurrentRow
    '        If is_Consigment Then .Cells(0).Value = chkConsig.Checked
    '        .Cells(1).Value = cboStore.Text
    '        .Cells(2).Value = txtBarcode.Text
    '        .Cells(3).Value = txtStName.Text
    '        .Cells(4).Value = cboCatg.Text
    '        .Cells(5).Value = cboSubCatg.Text
    '        .Cells(6).Value = cboBrdName.Text
    '        .Cells(7).Value = cboPUnit.Text
    '        .Cells(8).Value = cboSUnit.Text
    '        .Cells(9).Value = txtReorder.Text
    '        .Cells(11).Value = chkSaleCury.CheckState
    '        '.Cells(10).Value = Dis
    '    End With
    '    txtAID.Text = ""
    '    txtBarcode.Text = ""
    '    txtStName.Text = ""
    '    txtReorder.Text = "0"
    '    cboBrdName.Text = ""
    '    cboCatg.Text = ""
    '    cboSubCatg.Text = ""
    '    chkConsig.Enabled = True
    '    chkConsig.Checked = False
    '    MsgBox("Update Complete!")
    '    txtBarcode.Focus()
    'End If
    Private Sub UpdItem()
        Dim cStd As Integer = 0
        If chkSaleCury.Checked Then cStd = 1
        Dim isConsig As Integer = 0
        If chkConsig.Checked And is_Consigment Then isConsig = 1
        Dim jsonObject As New JObject()
        jsonObject("rkey") = RegKey
        jsonObject("Store") = cboStore.Text
        jsonObject("Barcode") = txtBarcode.Text
        jsonObject("RegAcNo") = RegAcNo
        jsonObject("cStd") = cStd
        jsonObject("is_ImeiUsed") = is_ImeiUsed

        jsonObject("txtStName") = txtStName.Text
        jsonObject("STName") = txtStName.Text
        jsonObject("cboCatg") = cboCatg.Text
        jsonObject("txtReorder") = txtReorder.Text
        jsonObject("cboPUnit") = cboPUnit.Text
        jsonObject("cboSUnit") = cboSUnit.Text
        jsonObject("cboSubCatg") = cboSubCatg.Text
        jsonObject("cboBrdName") = cboBrdName.Text
        jsonObject("shortName") = MMWords(txtStName.Text)
        Dim orderList As New List(Of Dictionary(Of String, String))()
        Dim jsonToSend As String = jsonObject.ToString()
        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdItem", jsonToSend)
        If responseDict.ContainsKey("message") Then
            If responseDict("std") = 0 Then
                Dim ExcuteSLite As String = responseDict("sliite").ToString
                Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & cboCatg.Text & "' LIMIT 1")
                If StdCatg = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg) values ('" & cboCatg.Text & "')«"
                End If
                Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboPUnit.Text & "' LIMIT 1")
                If StdUnit = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboPUnit.Text & "')«"
                End If

                Dim StdSubCatg As String = GetID_to_String_off("SELECT SubCatg FROM TblSubCatg  WHERE SubCatg = '" & cboSubCatg.Text & "' LIMIT 1")
                If StdSubCatg = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblSubCatg (SubCatg) values ('" & cboSubCatg.Text & "')«"
                End If

                Dim StdBrdName As String = GetID_to_String_off("SELECT BrdnName FROM TblBrdnName  WHERE BrdnName = '" & cboBrdName.Text & "' LIMIT 1")
                If StdBrdName = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblBrdnName (BrdnName) values ('" & cboBrdName.Text & "')«"
                End If
                If ExcuteSLite <> "" Then
                    CreateTBL_Off(ExcuteSLite.Replace("«", ";"))
                    SendNoti("", ExcuteSLite)
                End If
                If ExcuteSLite <> "" Then
                    LoadCatg()
                    LoadUnit()
                    LoadSaleUnit()
                    LoadStore()
                    LoadSubCatg()
                    LoadBrdName()
                End If
                With Dgv_Row.CurrentRow
                    If is_Consigment Then .Cells(0).Value = chkConsig.Checked
                    .Cells(1).Value = cboStore.Text
                    .Cells(2).Value = txtBarcode.Text
                    .Cells(3).Value = txtStName.Text
                    .Cells(4).Value = cboCatg.Text
                    .Cells(5).Value = cboSubCatg.Text
                    .Cells(6).Value = cboBrdName.Text
                    .Cells(7).Value = cboPUnit.Text
                    .Cells(8).Value = cboSUnit.Text
                    .Cells(9).Value = txtReorder.Text
                    .Cells(11).Value = chkSaleCury.CheckState
                    '.Cells(10).Value = Dis
                End With
                txtAID.Text = ""
                txtBarcode.Text = ""
                txtStName.Text = ""
                txtReorder.Text = "0"
                cboBrdName.Text = ""
                cboCatg.Text = ""
                cboSubCatg.Text = ""
                chkConsig.Enabled = True
                chkConsig.Checked = False

                txtBarcode.Focus()
            End If
            MsgBox(responseDict("message").ToString)
        End If
    End Sub

    'CrStd
    ' Dim S_AID As Integer = GetString_to_ID("Select Top(1) AID From TblStock Where Barcode = N'" & txtBarcode.Text &
    '                                            "' and Store = N'" & cboStore.Text & "' and rKey = '" & RegKey & "'")
    ' If S_AID > 0 Then
    '     MsgBox(txtBarcode.Text & " ကို " & cboStore.Text & " တွင် Register လုပ်ထားပြီးဖြစ်ပါသည်။ ထပ်မံ ထည့်သွင်းမရပါ။")
    '     Exit Sub
    ' End If
    ' Dim cStd As Integer = 0
    ' If chkSaleCury.Checked Then cStd = 1

    ' Dim isConsig As Integer = 0
    ' If chkConsig.Checked And is_Consigment Then isConsig = 1

    ' Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,rKey,sUName,D1,D2,D3," &
    ' "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," &
    '  "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3,SubCatg,BrdnName,isConsign) values (N'" &
    ' txtBarcode.Text & "',N'" & txtStName.Text & "',N'" & cboCatg.Text & "','0','" & txtReorder.Text & "',N'" & cboStore.Text & "',N'" & cboPUnit.Text &
    ' "','" & cStd & "','" & RegKey & "',N'" & cboSUnit.Text & "','0','0','0','0','0','0','0','0','0','0','" &
    '  "0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0',N'" & cboSubCatg.Text & "',N'" & cboBrdName.Text & "','" & isConsig & "');"

    ' Dim SLite As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,sUName,D1,D2,D3," &
    '"SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," &
    ' "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1," &
    ' "FSu4Price2,FSu4Price3,SubCatg,BrdnName,SrtSName,isConsign) values ('" & txtBarcode.Text & "','" & txtStName.Text &
    ' "','" & cboCatg.Text & "','0','" & txtReorder.Text & "','" & cboStore.Text & "','" & cboPUnit.Text & "','" & cStd & "','" &
    ' cboSUnit.Text & "','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0'," &
    ' "'0','0','0','0','0','0','" & cboSubCatg.Text & "','" & cboBrdName.Text & "','" & MMWords(txtStName.Text) & "','" & isConsig & "');"

    ' If SrvCloud = "c" Then
    '     StQry = StQry & SqLiteUpdateStock(SLite, "TblStockUpd")
    ' End If
    ' If CreateTBL(StQry) = True Then
    '     Dim OffChk As Integer = GetString_to_ID_off("Select  AID From TblStock Where Barcode = '" & txtBarcode.Text &
    '                                         "' and Store = '" & cboStore.Text & "' LIMIT 1")
    '     Dim ExcuteSLite As String = ""
    '     If OffChk = 0 Then
    '         ExcuteSLite = ExcuteSLite & SLite
    '     Else
    '         ExcuteSLite = ExcuteSLite & "Update TblStock set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
    '         "',UName = '" & cboPUnit.Text & "',sUName = '" & cboSUnit.Text & "',SubCatg = '" & cboSubCatg.Text & "',BrdnName = '" &
    '         cboBrdName.Text & "',SrtSName = '" & MMWords(txtStName.Text) & "',Reorder = '" & txtReorder.Text &
    '         "',CrStd = '" & cStd & "',isConsign = '" & isConsig & "' Where Barcode = '" & txtBarcode.Text & "' and Store = '" & cboStore.Text & "'"
    '     End If

    '     Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & cboCatg.Text & "' LIMIT 1")
    '     If StdCatg = "" Then
    '         ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg) values ('" & cboCatg.Text & "');"
    '     End If
    '     Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboPUnit.Text & "' LIMIT 1")
    '     If StdUnit = "" Then
    '         ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboPUnit.Text & "');"
    '     End If

    '     Dim StdSubCatg As String = GetID_to_String_off("SELECT SubCatg FROM TblSubCatg  WHERE SubCatg = '" & cboSubCatg.Text & "' LIMIT 1")
    '     If StdSubCatg = "" Then
    '         ExcuteSLite = ExcuteSLite & "INSERT INTO TblSubCatg (SubCatg) values ('" & cboSubCatg.Text & "');"
    '     End If

    '     Dim StdBrdName As String = GetID_to_String_off("SELECT BrdnName FROM TblBrdnName  WHERE BrdnName = '" & cboBrdName.Text & "' LIMIT 1")
    '     If StdBrdName = "" Then
    '         ExcuteSLite = ExcuteSLite & "INSERT INTO TblBrdnName (BrdnName) values ('" & cboBrdName.Text & "');"
    '     End If

    '     If SrvCloud = "c" And ExcuteSLite <> "" Then
    '         CreateTBL_Off(ExcuteSLite)
    '     End If

    '     If SrvCloud = "c" And ExcuteSLite <> "" Then
    '         LoadCatg()
    '         LoadUnit()
    '         LoadSaleUnit()
    '         LoadStore()
    '         LoadSubCatg()
    '         LoadBrdName()
    '     End If
    '     Add_Dgv()
    '     txtAID.Text = ""
    '     txtBarcode.Text = ""
    '     txtStName.Text = ""
    '     txtReorder.Text = "0"
    '     chkConsig.Enabled = True
    '     chkConsig.Checked = False
    '     chkSaleCury.Checked = False
    '     MsgBox("Save Complete!")
    '     txtBarcode.Focus()
    ' End If
    Private Sub SaveItem()
        Dim cStd As Integer = 0
        If chkSaleCury.Checked Then cStd = 1

        Dim isConsig As Integer = 0
        If chkConsig.Checked And is_Consigment Then isConsig = 1

        Dim jsonObject As New JObject()
        jsonObject("rkey") = RegKey
        jsonObject("Store") = cboStore.Text
        jsonObject("Barcode") = txtBarcode.Text
        jsonObject("RegAcNo") = RegAcNo
        jsonObject("cStd") = cStd
        jsonObject("isConsig") = isConsig
        jsonObject("txtStName") = txtStName.Text
        jsonObject("STName") = txtStName.Text
        jsonObject("cboCatg") = cboCatg.Text
        jsonObject("txtReorder") = txtReorder.Text
        jsonObject("cboPUnit") = cboPUnit.Text
        jsonObject("cboSUnit") = cboSUnit.Text
        jsonObject("cboSubCatg") = cboSubCatg.Text
        jsonObject("cboBrdName") = cboBrdName.Text
        jsonObject("shortName") = MMWords(txtStName.Text)
        Dim orderList As New List(Of Dictionary(Of String, String))()
        Dim jsonToSend As String = jsonObject.ToString()
        Dim responseDict As Dictionary(Of String, Object) = PostJsonToApi("Stock/SaveItem", jsonToSend)
        If responseDict.ContainsKey("message") Then
            If responseDict("std") = 0 Then
                Dim OffChk As Integer = GetString_to_ID_off("Select  AID From TblStock Where Barcode = '" & txtBarcode.Text &
                                                "' and Store = '" & cboStore.Text & "' LIMIT 1")
                Dim ExcuteSLite As String = ""
                Dim SLite As String = responseDict("sliite").ToString
                If OffChk = 0 Then
                    ExcuteSLite = ExcuteSLite & SLite
                Else
                    ExcuteSLite = ExcuteSLite & "Update TblStock set StockName = '" & txtStName.Text & "',Catg = '" & cboCatg.Text &
                    "',UName = '" & cboPUnit.Text & "',sUName = '" & cboSUnit.Text & "',SubCatg = '" & cboSubCatg.Text & "',BrdnName = '" &
                    cboBrdName.Text & "',SrtSName = '" & MMWords(txtStName.Text) & "',Reorder = '" & txtReorder.Text &
                    "',CrStd = '" & cStd & "',isConsign = '" & isConsig & "' Where Barcode = '" & txtBarcode.Text & "' and Store = '" & cboStore.Text & "'«"
                End If

                Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & cboCatg.Text & "' LIMIT 1")
                If StdCatg = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg) values ('" & cboCatg.Text & "')«"
                End If
                Dim StdUnit As String = GetID_to_String_off("SELECT UName FROM TblUnit  WHERE UName = '" & cboPUnit.Text & "' LIMIT 1")
                If StdUnit = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblUnit (UName) values ('" & cboPUnit.Text & "')«"
                End If

                Dim StdSubCatg As String = GetID_to_String_off("SELECT SubCatg FROM TblSubCatg  WHERE SubCatg = '" & cboSubCatg.Text & "' LIMIT 1")
                If StdSubCatg = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblSubCatg (SubCatg) values ('" & cboSubCatg.Text & "')«"
                End If

                Dim StdBrdName As String = GetID_to_String_off("SELECT BrdnName FROM TblBrdnName  WHERE BrdnName = '" & cboBrdName.Text & "' LIMIT 1")
                If StdBrdName = "" Then
                    ExcuteSLite = ExcuteSLite & "INSERT INTO TblBrdnName (BrdnName) values ('" & cboBrdName.Text & "')«"
                End If
                If ExcuteSLite <> "" Then
                    CreateTBL_Off(ExcuteSLite.Replace("«", ";"))
                    SendNoti("", ExcuteSLite)
                End If
                Add_Dgv()
                If ExcuteSLite <> "" Then
                    LoadCatg()
                    LoadUnit()
                    LoadSaleUnit()
                    LoadStore()
                    LoadSubCatg()
                    LoadBrdName()
                End If

                txtAID.Text = ""
                txtBarcode.Text = ""
                txtStName.Text = ""
                txtReorder.Text = "0"
                chkConsig.Enabled = True
                chkConsig.Checked = False
                chkSaleCury.Checked = False

                txtBarcode.Focus()
            End If
            MsgBox(responseDict("message").ToString)
        End If

    End Sub
    Private Sub Add_Dgv()
        Dim j As Integer = Dgv_Row.Rows.Count '- 1
        If is_Consigment Then
            Dgv_Row.Rows.Insert(j, New String() {chkConsig.Checked, cboStore.Text, txtBarcode.Text, txtStName.Text, cboCatg.Text,
                              cboSubCatg.Text, cboBrdName.Text, cboPUnit.Text, cboSUnit.Text,
                            txtReorder.Text, 0, chkSaleCury.Checked, False, 0})
        Else
            Dgv_Row.Rows.Insert(j, New String() {j + 1, cboStore.Text, txtBarcode.Text, cboCatg.Text,
                  cboSubCatg.Text, cboBrdName.Text, cboPUnit.Text, cboSUnit.Text,
                txtReorder.Text, 0, chkSaleCury.Checked, False, 0})
        End If
        Dgv_Row.Rows(j).Height = 38

    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        FrmFindStockItem.SearchFrom = "1"
        FrmFindStockItem.ShowDialog()
    End Sub
    'Public Sub ReportSellByDate(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet

    '        '     INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,rKey,sUName,D1,D2,D3," &
    '        '"SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," &
    '        ' "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1," &
    '        ' "FSu4Price2,FSu4Price3,SubCatg,BrdnName,SrtSName)

    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,Qty," &
    '            "Catg,Store,Barcode,UName,sUName,SubCatg,Reorder,AID,BrdnName,CrStd,isConversion,isConsign from TblStock As S " & v1
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")

    '        If ds.Tables("E").Rows().Count > 0 Then
    '            Dgv_Row.Rows.Clear()
    '            For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '                Dgv_Row.Rows.Add()
    '                With Dgv_Row.Rows(i)
    '                    If is_Consigment Then
    '                        If ds.Tables("E").Rows(i).Item("isConsign") = 0 Then
    '                            .Cells(0).Value = False
    '                        Else
    '                            .Cells(0).Value = True
    '                        End If
    '                    Else
    '                        .Cells(0).Value = ds.Tables("E").Rows(i).Item("Row").ToString
    '                    End If
    '                    .Cells(1).Value = ds.Tables("E").Rows(i).Item("Store").ToString
    '                    .Cells(2).Value = ds.Tables("E").Rows(i).Item("Barcode").ToString
    '                    .Cells(3).Value = ds.Tables("E").Rows(i).Item("StockName").ToString
    '                    .Cells(4).Value = ds.Tables("E").Rows(i).Item("Catg").ToString
    '                    .Cells(5).Value = ds.Tables("E").Rows(i).Item("SubCatg").ToString
    '                    .Cells(6).Value = ds.Tables("E").Rows(i).Item("BrdnName").ToString
    '                    .Cells(7).Value = ds.Tables("E").Rows(i).Item("UName").ToString
    '                    .Cells(8).Value = ds.Tables("E").Rows(i).Item("sUName").ToString
    '                    .Cells(9).Value = ds.Tables("E").Rows(i).Item("Reorder").ToString
    '                    .Cells(10).Value = ds.Tables("E").Rows(i).Item("AID").ToString
    '                    If ds.Tables("E").Rows(i).Item("CrStd") = 0 Then
    '                        .Cells(11).Value = False
    '                    Else
    '                        .Cells(11).Value = True
    '                    End If
    '                    .Cells(12).Value = ds.Tables("E").Rows(i).Item("isConversion").ToString
    '                    .Cells(13).Value = ds.Tables("E").Rows(i).Item("Qty")
    '                    .Height = 38
    '                End With
    '            Next
    '        End If
    '        'Dim hasScroll As Boolean = Dgv_Row.Controls.OfType(Of VScrollBar)().Any(Function(sb) sb.Visible)
    '        'Dim rw As Integer = DgvColumn.Width
    '        'If hasScroll Then
    '        '    Dgv_Row.Width = rw + 14
    '        'Else
    '        '    Dgv_Row.Width = rw
    '        'End If
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub ReportSellByDateItemRegister(ByVal cboDoType As String, ByVal CboSerch As String)
        Try

            'Dim dt As System.Data.DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Stock/ReportSellByDateItemRegister/" & DbName & "/" & RegKey & "/" & store_ & "/" & cboDoType & "/" & CboSerch)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            jsonObject("cboDoType") = cboDoType
            jsonObject("CboBlcSerch") = CboSerch
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Stock/ReportSellByDateItemRegister_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dgv_Row.Rows.Clear()
                For i As Integer = 0 To dt.Rows().Count - 1
                    Dgv_Row.Rows.Add()
                    With Dgv_Row.Rows(i)
                        If is_Consigment Then
                            If dt.Rows(i).Item("isConsign") = 0 Then
                                .Cells(0).Value = False
                            Else
                                .Cells(0).Value = True
                            End If
                        Else
                            .Cells(0).Value = dt.Rows(i).Item("Row").ToString
                        End If
                        .Cells(1).Value = dt.Rows(i).Item("Store").ToString
                        .Cells(2).Value = dt.Rows(i).Item("Barcode").ToString
                        .Cells(3).Value = dt.Rows(i).Item("StockName").ToString
                        .Cells(4).Value = dt.Rows(i).Item("Catg").ToString
                        .Cells(5).Value = dt.Rows(i).Item("SubCatg").ToString
                        .Cells(6).Value = dt.Rows(i).Item("BrdnName").ToString
                        .Cells(7).Value = dt.Rows(i).Item("UName").ToString
                        .Cells(8).Value = dt.Rows(i).Item("sUName").ToString
                        .Cells(9).Value = dt.Rows(i).Item("Reorder").ToString
                        .Cells(10).Value = dt.Rows(i).Item("AID").ToString
                        If dt.Rows(i).Item("CrStd") = 0 Then
                            .Cells(11).Value = False
                        Else
                            .Cells(11).Value = True
                        End If
                        .Cells(12).Value = dt.Rows(i).Item("isConversion").ToString
                        .Cells(13).Value = dt.Rows(i).Item("Qty")
                        .Height = 38
                    End With
                Next
            End If
            Rpt_Print_Label = "Item Register"
            Rpt_Print_Dgv = Dgv_Row
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub LinkLabel1_LinkClicked_1(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        frmPurchaseUnit.ShowDialog()
        LoadUnit()
    End Sub

    Private Sub LinkLabel3_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        FrmSaleUnitFormula.ShowDialog()
        LoadSaleUnit()

    End Sub

    Private Sub txtReorder_KeyDown(sender As Object, e As KeyEventArgs) Handles txtReorder.KeyDown, chkSaleCury.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoSU()
        End Select
    End Sub

    Private Sub LinkLabel4_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel4.LinkClicked
        FrmEditCatgBrdN.ShowDialog()
        LoadCatg()
        LoadSubCatg()
        LoadBrdName()
    End Sub

    Private Sub lblCancel_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblCancel.LinkClicked
        lblSaveUpdate.Text = "Save"
        txtBarcode.Enabled = True
        lblCancel.Visible = False
        txtAID.Text = ""
        txtBarcode.Text = ""
        txtStName.Text = ""
        txtReorder.Text = "0"
        cboSubCatg.Text = ""
        cboBrdName.Text = ""
        cboPUnit.Text = ""
        cboSUnit.SelectedIndex = 0
        chkConsig.Enabled = True
        chkConsig.Checked = False
        chkSaleCury.Checked = False
        txtBarcode.Focus()
    End Sub

    Private Sub txtBarcode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBarcode.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If Panel3.Visible = True And DataGridView2.RowCount > 1 Then
                    DataGridView2.Focus()
                    DataGridView2.Rows(0).Selected = True
                End If
            Case Keys.Enter
                Panel3.Visible = False
        End Select
    End Sub
    Private Sub txtBarCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBarcode.TextChanged
        If txtBarcode.Text <> "" Then
            Panel3.Visible = True
            Find_List("UPPER(Barcode) like UPPER('" & txtBarcode.Text & "%') and UPPER(Store) = UPPER('" & LoginStore & "')  order by Barcode")
        Else
            Panel3.Visible = False
        End If
    End Sub
    Private Sub Find_List(ByVal v1 As String)
        Try
            DataGridView2.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblStock Where " & v1 & " LIMIT 100", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView2.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView2.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                        DataGridView2.Rows(j).Cells(1).Value = .Item("StockName").ToString
                        DataGridView2.Rows(j).Height = 25
                        'j += 1
                    End With
                Next
            Else
                Panel3.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        'Try
        '    txtBarcode.Text = DataGridView2.CurrentRow.Cells(0).Value
        '    txtBarcode.Focus()
        'Catch ex As Exception
        'End Try
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView2.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                'Try
                '    txtBarcode.Text = DataGridView2.CurrentRow.Cells(0).Value
                '    txtBarcode.Focus()
                'Catch ex As Exception
                'End Try
                Panel3.Visible = False
            Case Keys.Up
                If Panel3.Visible = True And DataGridView2.RowCount > 1 And DataGridView2.CurrentRow.Index = 0 Then
                    txtBarcode.Focus()
                End If
        End Select
    End Sub

    Private Sub LinkLabel5_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel5.LinkClicked
        FrmRegisterBCode.ShowDialog()
    End Sub
End Class

