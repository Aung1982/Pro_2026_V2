
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Drawing.Printing
Imports System.Management
Imports Newtonsoft.Json.Linq
Public Class UCRtnRcd
    Public Shared U As UCRtnRcd
    Private GridPrinter As DataGridPrinter
    Public Shared Dgv_Rpt As DataGridView
    Public Shared Sr_Type As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        cboStation.DataSource = Store_Table
        cboStation.DisplayMember = "Store"
        Dgv_Rpt = Me.DataGridView1
        Sr_Type = ""
        cboStation.Text = LoginStore

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အပျက်စာရင်း (or) ဆိုင်သုံးစာရင်း ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Dmg_Usage))
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DataGridView1.MouseClick
        Try
            Dim Qty As Double = ChangeNumber(DataGridView1.CurrentRow.Cells(14).Value.ToString)
            If Qty <= 0 Then
                'MsgBox("Invalid Delete!")
                Exit Sub
            End If
            If DataGridView1.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DataGridView1.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DataGridView1.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DataGridView1.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 120)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Public Sub ReportSellByDate(ByVal FindType As String)
        Try

            Dim Station As String = "All"

            If cboStation.Text <> "" Then Station = cboStation.Text


            Dim SDate As String = ConvertandSplit(txtSDate.Text)
            Dim EDate As String = ConvertandSplit(txtEDate.Text)
            Dim dt As DataTable
            dt = Api_DtTable("http://150.95.89.109:8090/api/Sale/ReportSellByDate_FindSVrNo/" & Station & "/" & cboDoType.Text & "/" & RegKey & "/" & SDate & "/" & EDate)

            With Dgv_Rpt
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 18
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "RDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "Qt"
                    .Columns(8).DataPropertyName = "Total"
                    .Columns(9).DataPropertyName = "TotalF"
                    .Columns(6).HeaderText = "ဆိုင်"
                    .Columns(2).Visible = False
                    .Columns(8).Visible = False
                    .Columns(9).Visible = False
                    .Columns(10).Visible = False
                    .Columns(11).Visible = False
                    .Columns(12).Visible = False

                    .Columns(11).HeaderText = "Record Date"
                    .Columns(12).HeaderText = "Record Qty"
                    .Columns(10).DataPropertyName = "SC_Name"
                    .Columns(11).DataPropertyName = "RDateRcd"
                    .Columns(12).DataPropertyName = "RQtyRcd"
                    .Columns(13).DataPropertyName = "Rmk"

                    .Columns(14).DataPropertyName = "U_Std"
                    .Columns(15).DataPropertyName = "PPrice"
                    .Columns(16).DataPropertyName = "AID"
                    .Columns(17).DataPropertyName = "pQty"
                    .Columns(14).Visible = False
                    .Columns(15).Visible = False
                    .Columns(16).Visible = False
                    .Columns(17).Visible = False

                    Select Case FindType
                        Case "0"
                            .Columns(2).Visible = True
                            .Columns(8).Visible = True
                            .Columns(10).Visible = True
                            .Columns(10).HeaderText = "ဖေါက်သည်"
                        Case "1"
                            .Columns(2).Visible = True
                            .Columns(8).Visible = True
                            .Columns(9).Visible = True
                            .Columns(10).Visible = True
                            .Columns(10).HeaderText = "ကုန်သွင်းသူ"
                            .Columns(11).Visible = True
                            .Columns(12).Visible = True
                        Case "2"
                            .Columns(1).HeaderText = "ရက်စွဲ"
                            .Columns(6).HeaderText = "Unit"
                            .Columns(10).HeaderText = "ဆိုင်မှ"
                            .Columns(11).HeaderText = "ဆိုင်သို့"
                            .Columns(12).HeaderText = "မှတ်ချက်"
                            .Columns(8).HeaderText = "Total (ဝယ်ဈေး)"
                            .Columns(8).Visible = True
                            .Columns(10).Visible = True
                            .Columns(11).Visible = True
                            .Columns(12).Visible = True
                        Case "3", "4"
                            .Columns(1).HeaderText = "ရက်စွဲ"
                            .Columns(12).HeaderText = "မှတ်ချက်"
                            .Columns(8).Visible = True
                            .Columns(12).Visible = True
                    End Select
                    If FindType = "1" Or FindType = "0" Then
                        .Columns(13).Visible = True
                    Else
                        .Columns(13).Visible = False
                    End If
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    If FindType = "1" Then
                        Dim r3 As Double = dt.Compute("SUM(TotalF)", "")
                        R("TotalF") = r3
                    End If
                    R("Store") = "Total"
                    R("Total") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    'Public Sub ReportSellByDate(ByVal v1 As String, ByVal FindType As String)
    '    Try

    '       
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(v1, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_Rpt
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 18
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "RDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Store"
    '                .Columns(7).DataPropertyName = "Qt"
    '                .Columns(8).DataPropertyName = "Total"
    '                .Columns(9).DataPropertyName = "TotalF"
    '                .Columns(6).HeaderText = "ဆိုင်"
    '                .Columns(2).Visible = False
    '                .Columns(8).Visible = False
    '                .Columns(9).Visible = False
    '                .Columns(10).Visible = False
    '                .Columns(11).Visible = False
    '                .Columns(12).Visible = False

    '                .Columns(11).HeaderText = "Record Date"
    '                .Columns(12).HeaderText = "Record Qty"
    '                .Columns(10).DataPropertyName = "SC_Name"
    '                .Columns(11).DataPropertyName = "RDateRcd"
    '                .Columns(12).DataPropertyName = "RQtyRcd"
    '                .Columns(13).DataPropertyName = "Rmk"

    '                .Columns(14).DataPropertyName = "U_Std"
    '                .Columns(15).DataPropertyName = "PPrice"
    '                .Columns(16).DataPropertyName = "AID"
    '                .Columns(17).DataPropertyName = "pQty"
    '                .Columns(14).Visible = False
    '                .Columns(15).Visible = False
    '                .Columns(16).Visible = False
    '                .Columns(17).Visible = False

    '                Select Case FindType
    '                    Case "0"
    '                        .Columns(2).Visible = True
    '                        .Columns(8).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(10).HeaderText = "ဖေါက်သည်"
    '                    Case "1"
    '                        .Columns(2).Visible = True
    '                        .Columns(8).Visible = True
    '                        .Columns(9).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(10).HeaderText = "ကုန်သွင်းသူ"
    '                        .Columns(11).Visible = True
    '                        .Columns(12).Visible = True
    '                    Case "2"
    '                        .Columns(1).HeaderText = "ရက်စွဲ"
    '                        .Columns(6).HeaderText = "Unit"
    '                        .Columns(10).HeaderText = "ဆိုင်မှ"
    '                        .Columns(11).HeaderText = "ဆိုင်သို့"
    '                        .Columns(12).HeaderText = "မှတ်ချက်"
    '                        .Columns(8).HeaderText = "Total (ဝယ်ဈေး)"
    '                        .Columns(8).Visible = True
    '                        .Columns(10).Visible = True
    '                        .Columns(11).Visible = True
    '                        .Columns(12).Visible = True
    '                    Case "3", "4"
    '                        .Columns(1).HeaderText = "ရက်စွဲ"
    '                        .Columns(12).HeaderText = "မှတ်ချက်"
    '                        .Columns(8).Visible = True
    '                        .Columns(12).Visible = True
    '                End Select
    '                If FindType = "1" Or FindType = "0" Then
    '                    .Columns(13).Visible = True
    '                Else
    '                    .Columns(13).Visible = False
    '                End If
    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
    '                If FindType = "1" Then
    '                    Dim r3 As Double = ds.Tables("E").Compute("SUM(TotalF)", "")
    '                    R("TotalF") = r3
    '                End If
    '                R("Store") = "Total"
    '                R("Total") = r2
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Private Sub Dele_Dmg_Usage()
        MenuStrip1.Hide()
        Try
            Dim str As String = ""
            Dim std As Double = ChangeNumber(Dgv_Rpt.CurrentRow.Cells(14).Value.ToString)
            Select Case std
                Case 1
                    str = "ဆိုင်သုံးစာရင်း"
                Case 2
                    str = "အပျက်စာရင်း"
                Case Else
                    Exit Sub
            End Select
            Dim d2 As Integer = MessageBox.Show(str + " ဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(Dgv_Rpt.CurrentRow.Cells(7).Value.ToString)
                If Qty > 0 Then
                    Delete_(str)
                Else
                    MsgBox("Invalid Qty!")
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Function GetTbl() As String
        Dim Rnt As String = "" '"TblSale"

        Dim Sq As String = ""
        'If cboStation.Text <> "" Then
        '    Sq = Sq & " and Store = N'" & cboStation.Text & "'"
        'End If

        Select Case cboDoType.Text
            Case "အရောင်းပြန်ပို့"
                'Dim SupName As String = "(Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID  and rKey = '" & RegKey & "')  As SC_Name,"
                'Dim Stro As String = "Catg,duPriceName as UName,RQtyRcd,RDateRcd,Barcode,Barcode,0 as U_Std,0 as PPrice,AID,"
                'Dim Sq_ As String = "Select " & SupName & Stro & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQtyRcd) As Qt,(RQty * (Price - Discount)) as Total,Remark  as Rmk"
                'Sq_ = Sq_ & ",0 as pQty from TblSale As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order by AID"
                'Rnt = Sq_
                Dgv_Rpt.Columns(9).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
            Case "အဝယ်ပြန်ပို့"
                'Dim SupName As String = "(Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "')  As SC_Name,"
                'Dim P_Std As String = "(RQty * Price)  As Total,"
                'Dim P_StdF As String = "(RQty * FPrice)  As TotalF,"
                'Dim Stro As String = "Catg,UName,RQtyRcd,RDateRcd,Barcode,Barcode,0 as U_Std,0 as PPrice,AID,"

                'Dim Sq_ As String = "Select " & SupName & Stro & P_Std & P_StdF & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQty) As Qt,rRemark  as Rmk,0 as pQty"
                'Sq_ = Sq_ & " from TblPurchase As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                'Rnt = Sq_
            Case "အပြောင်းအရွှေ့"
                'Dim Sq_Tran As String = ""
                'If cboStation.Text <> "" Then
                '    Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStation.Text & "'"
                'End If
                'Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' as  VNo,Barcode,StockName,Catg,(UName) as Store,ROUND(Qty,5) as Qt,"
                'Sq_ = Sq_ & "FrmStore as SC_Name,ToStore as RDateRcd,(Remark) as RQtyRcd,(Qty * PPrice) as Total,0  as TotalF,Barcode,0 as U_Std,0 as PPrice,AID,0 as pQty From TblStockTranfer  Where rKey = '" &
                '    RegKey & "'" & Sq_Tran & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                'Rnt = Sq_
            Case "အပျက်စာရင်း"
                '    Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(dQty) as Qt,"
                '    Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(sUName) as SC_Name,(Remark) as RQtyRcd,0  As TotalF,U_Std,PPrice,AID,pQty From TblUsgDmg Where U_Std = 2 and rKey = '" &
                '        RegKey & "'" & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                '    Rnt = Sq_
                'Case "ဆိုင်သုံးစာရင်း"
                '    Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(dQty) as Qt,"
                '    Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(sUName) as SC_Name,(Remark) as RQtyRcd,0  As TotalF,U_Std,PPrice,AID,pQty From TblUsgDmg Where U_Std = 1 and rKey = '" &
                '        RegKey & "'" & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
                '    Rnt = Sq_
        End Select
        Sr_Type = cboDoType.Text
        Return Rnt
    End Function
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboDoType.Text = "" Then
            MsgBox("Select ရှာဖွေမှုပုံစံ")
            Exit Sub
        End If
        Label1.Text = cboDoType.Text & " မှတ်တမ်း"
        GetTbl()
        ReportSellByDate(cboDoType.SelectedIndex.ToString)
        'ReportSellByDate(GetTbl(), cboDoType.SelectedIndex.ToString)
    End Sub

    Private Sub UCRtnRcd_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DataGridView1)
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

    'Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    '    If l_RtnRcd <> "" Then NavigateWebURL(l_RtnRcd, l_Browser)
    'End Sub

    Public Sub Delete_(ByVal Del_Section As String)
        Try
            Dim StUpdSqLiteOth As String = ""
            Dim ExSq As String = ""
            Dim Ex_Sqlite As String = ""

            Dim jsonObjectnew As New JObject()



            'For i As Integer = 0 To Dgv_Rpt.Rows.Count - 3
            With Dgv_Rpt.CurrentRow
                Dim DefQty As Double = .Cells(17).Value
                Dim K_Bcode As String = .Cells(3).Value
                Dim K_Store As String = .Cells(6).Value
                Dim K_Date As Date = .Cells(1).Value
                Dim K_BPrice As Double = .Cells(15).Value
                Dim AID As Integer = .Cells(16).Value

                jsonObjectnew("DefQty") = DefQty.ToString
                jsonObjectnew("AID") = AID.ToString
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("K_Bcode") = K_Bcode
                jsonObjectnew("K_Store") = K_Store
                jsonObjectnew("K_BPrice") = K_BPrice
                jsonObjectnew("Del_Section") = Del_Section
                jsonObjectnew("LoginUser") = LoginUser
                jsonObjectnew("RegAcNo") = RegAcNo
                'If DefQty <> 0 Then
                '    ExSq = ExSq & "Delete From TblUsgDmg  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
                '    If K_Bcode <> "" Then
                '        ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where Barcode = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
                '        Ex_Sqlite = Ex_Sqlite & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
                '        StUpdSqLiteOth = StUpdSqLiteOth & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
                '        ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
                '        ExSq = ExSq & K_Bcode & "','" & DefQty & "','" & K_BPrice & "',N'" & K_Store & "','" & RegKey & "');"
                '    End If
                'End If
            End With
            'Next
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Delete_UCRtnRcd", jsonToSendnew)
            If responseDictnew.ContainsKey("sqlite") Then
                Dim Sqlite_Qry As String = responseDictnew("sqlite").ToString
                If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
                Dgv_Rpt.Rows.Remove(Dgv_Rpt.CurrentRow)
            End If
            MsgBox(responseDictnew("message").ToString)

            'If ExSq <> "" Then
            '    ExSq = ExSq & "INSERT INTO TblLog (Action,Usr,rKey) values (N'" + Del_Section + " ဖျက်ခြင်း',N'" & LoginUser & "','" & RegKey & "');"
            '    If Intr_Condi = True Then
            '        ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
            '    End If
            '    If ExSq <> "" Then
            '        If CreateTBL(ExSq) = True Then
            '            If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
            '            Dgv_Rpt.Rows.Remove(Dgv_Rpt.CurrentRow)
            '            MsgBox(Del_Section + " ဖျက်ပြီးပါပြီ။")
            '        Else
            '            MsgBox("Error")
            '        End If
            '    End If
            'End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
