Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class UCRtnEdit
    Public Shared U As UCRtnEdit
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        DataGridView1.DefaultCellStyle.Font = Ft9b
        DataGridView1.ColumnHeadersDefaultCellStyle.Font = Ft9b

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ရောင်းဈေး ပြင်ရန်", Nothing, New EventHandler(AddressOf EditSalePrice))
        MenuStrip1.Items.Add("အမည်၊ အမျိုးအစား၊ Unit, Reorder ပြင်ရန်", Nothing, New EventHandler(AddressOf EditStock))
        MenuStrip1.Items.Add("Discount ပေးရန်", Nothing, New EventHandler(AddressOf SetDiscount))
        MenuStrip1.Items.Add("Delete Stock", Nothing, New EventHandler(AddressOf DeleteStock))
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DataGridView1.MouseClick
        Try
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

        End Try
    End Sub

    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Stro As String = "Catg,Reorder,SPrice1,SPrice2,SPrice3,SPrice4,UName,"
            Stro = Stro & "FSPrice1,FSPrice2,FSPrice3,FSPrice4,"
            Stro = Stro & "D1,D2,D3,D4,"
            Stro = Stro & "ISNULL((PkSale1),0) As PkSale1,ISNULL((PkSale2),0) As PkSale2,ISNULL((PkSale3),0) As PkSale3,ISNULL((PkSale4),0) As PkSale4,"
            Stro = Stro & "ISNULL((FPkSale1),0) As FPkSale1,ISNULL((FPkSale2),0) As FPkSale2,ISNULL((FPkSale3),0) As FPkSale3,ISNULL((FPkSale4),0) As FPkSale4,ISNULL((PackSize),0) As PackSize,"
            Dim Sq_ As String = "Select " & Stro & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,Store,Barcode from TblStock As S " & v1

            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With DataGridView1
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 29
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qt"
                    .Columns(6).DataPropertyName = "UName"
                    .Columns(7).DataPropertyName = "Reorder"
                    .Columns(8).DataPropertyName = "SPrice1"
                    .Columns(9).DataPropertyName = "SPrice2"
                    .Columns(10).DataPropertyName = "SPrice3"
                    .Columns(11).DataPropertyName = "SPrice4"

                    .Columns(12).DataPropertyName = "D1"
                    .Columns(13).DataPropertyName = "D2"
                    .Columns(14).DataPropertyName = "D3"
                    .Columns(15).DataPropertyName = "D4"

                    .Columns(16).DataPropertyName = "FSPrice1"
                    .Columns(17).DataPropertyName = "FSPrice2"
                    .Columns(18).DataPropertyName = "FSPrice3"
                    .Columns(19).DataPropertyName = "FSPrice4"

                    .Columns(20).DataPropertyName = "PackSize"

                    .Columns(21).DataPropertyName = "PkSale1"
                    .Columns(22).DataPropertyName = "PkSale2"
                    .Columns(23).DataPropertyName = "PkSale3"
                    .Columns(24).DataPropertyName = "PkSale4"

                    .Columns(25).DataPropertyName = "FPkSale1"
                    .Columns(26).DataPropertyName = "FPkSale2"
                    .Columns(27).DataPropertyName = "FPkSale3"
                    .Columns(28).DataPropertyName = "FPkSale4"

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(SPrice1)", "")
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(SPrice2)", "")
                    Dim r4 As Double = ds.Tables("E").Compute("SUM(SPrice3)", "")
                    Dim r5 As Double = ds.Tables("E").Compute("SUM(SPrice4)", "")

                    R("Store") = "Total"
                    R("Qt") = r1
                    R("SPrice1") = r2
                    R("SPrice2") = r3
                    R("SPrice3") = r4
                    R("SPrice4") = r5

                    Dim r12 As Double = ds.Tables("E").Compute("SUM(FSPrice1)", "")
                    Dim r13 As Double = ds.Tables("E").Compute("SUM(FSPrice2)", "")
                    Dim r14 As Double = ds.Tables("E").Compute("SUM(FSPrice3)", "")
                    Dim r15 As Double = ds.Tables("E").Compute("SUM(FSPrice4)", "")
                    R("FSPrice1") = r12
                    R("FSPrice2") = r13
                    R("FSPrice3") = r14
                    R("FSPrice4") = r15
                    ' End If

                    Dim ar12 As Double = ds.Tables("E").Compute("SUM(PkSale1)", "")
                    Dim ar13 As Double = ds.Tables("E").Compute("SUM(PkSale2)", "")
                    Dim ar14 As Double = ds.Tables("E").Compute("SUM(PkSale3)", "")
                    Dim ar15 As Double = ds.Tables("E").Compute("SUM(PkSale4)", "")
                    R("PkSale1") = ar12
                    R("PkSale2") = ar13
                    R("PkSale3") = ar14
                    R("PkSale4") = ar15

                    Dim br12 As Double = ds.Tables("E").Compute("SUM(FPkSale1)", "")
                    Dim br13 As Double = ds.Tables("E").Compute("SUM(FPkSale2)", "")
                    Dim br14 As Double = ds.Tables("E").Compute("SUM(FPkSale3)", "")
                    Dim br15 As Double = ds.Tables("E").Compute("SUM(FPkSale4)", "")
                    R("FPkSale1") = br12
                    R("FPkSale2") = br13
                    R("FPkSale3") = br14
                    R("FPkSale4") = br15

                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Public Sub Visi_Std()
        With DataGridView1
            Select Case St_NumSalePrice
                Case 3
                    .Columns(11).Visible = False
                Case 2
                    .Columns(11).Visible = False
                    .Columns(10).Visible = False
                Case 1
                    .Columns(11).Visible = False
                    .Columns(10).Visible = False
                    .Columns(9).Visible = False
            End Select

            If Std_Currency <> "" Then
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(19).Visible = False
                    Case 2
                        .Columns(19).Visible = False
                        .Columns(18).Visible = False
                    Case 1
                        .Columns(19).Visible = False
                        .Columns(18).Visible = False
                        .Columns(17).Visible = False
                End Select
            Else
                .Columns(19).Visible = False
                .Columns(18).Visible = False
                .Columns(17).Visible = False
                .Columns(16).Visible = False
            End If
            If St_itmPackSize = 0 Then
                For r As Integer = 20 To 28
                    .Columns(r).Visible = False
                Next
            Else
                Select Case St_NumSalePrice
                    Case 3
                        .Columns(24).Visible = False
                    Case 2
                        .Columns(24).Visible = False
                        .Columns(23).Visible = False
                    Case 1
                        .Columns(24).Visible = False
                        .Columns(23).Visible = False
                        .Columns(22).Visible = False
                End Select
                If Std_Currency <> "" Then
                    Select Case St_NumSalePrice
                        Case 3
                            .Columns(28).Visible = False
                        Case 2
                            .Columns(28).Visible = False
                            .Columns(27).Visible = False
                        Case 1
                            .Columns(28).Visible = False
                            .Columns(27).Visible = False
                            .Columns(26).Visible = False
                    End Select
                Else
                    .Columns(25).Visible = False
                    .Columns(26).Visible = False
                    .Columns(27).Visible = False
                    .Columns(28).Visible = False
                End If
            End If
        End With
    End Sub

    Private Sub DeleteStock()
        MenuStrip1.Hide()
        Try
            If DataGridView1.CurrentRow.Cells(2).Value.ToString = "" Or DataGridView1.CurrentRow.Cells(4).Value.ToString = "" Then
                MsgBox("Can't Delete!")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete Stock?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty_ As Double = ChangeNumber(DataGridView1.CurrentRow.Cells(5).Value)
                If Qty_ <> 0 Then
                    MsgBox("ဖျက်မရပါ၊ လက်ကျန်အရေအတွက်ရှိနေပါသည်။")
                    Exit Sub
                End If
                Dim Qy As String = "Barcode = N'" & DataGridView1.CurrentRow.Cells(1).Value.ToString & "'"
                If CreateTBL("Delete From TblStock Where " & Qy & " and Store = N'" & DataGridView1.CurrentRow.Cells(4).Value.ToString & "' and rKey = '" & RegKey & "';") = True Then
                    MsgBox("Delete Complete!")
                    DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub EditStock()
        MenuStrip1.Hide()
        Try
            With FrmEditStock
                .txtBarcode.Text = DataGridView1.CurrentRow.Cells(1).Value
                .txtName.Text = DataGridView1.CurrentRow.Cells(2).Value
                .txtStore.Text = DataGridView1.CurrentRow.Cells(4).Value
                .CboItCatg.Text = DataGridView1.CurrentRow.Cells(3).Value
                .cboUnit.Text = DataGridView1.CurrentRow.Cells(6).Value
                .txtReorder.Text = DataGridView1.CurrentRow.Cells(7).Value
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub
    Public Sub EditStock_(ByVal Store As String, ByVal StName As String, ByVal Catg As String, ByVal Unit As String, ByVal ROrder As Double, ByVal BCode As String)
        Dim Qy As String = "Barcode = N'" & BCode & "'"
        Dim Str As String = "Update TblStock set Catg = N'" & Catg & "',UName = N'" & Unit & "',Reorder = '" & ROrder & "',StockName = N'" & StName & "' Where " & Qy & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"
        If CreateTBL(Str) = True Then
            With DataGridView1.CurrentRow
                .Cells(2).Value = StName
                .Cells(3).Value = Catg
                .Cells(6).Value = Unit
                .Cells(7).Value = ROrder
            End With
            MsgBox("Update Complete")
        End If
    End Sub
    Private Sub EditSalePrice()
        MenuStrip1.Hide()
        Try
            With FrmEditSalePrice
                .txtBCode.Text = DataGridView1.CurrentRow.Cells(1).Value
                .txtName.Text = DataGridView1.CurrentRow.Cells(2).Value
                .txtCatg.Text = DataGridView1.CurrentRow.Cells(3).Value
                .txtStore.Text = DataGridView1.CurrentRow.Cells(4).Value
                .txtPrc1.Text = DataGridView1.CurrentRow.Cells(8).Value
                .txtPrc2.Text = DataGridView1.CurrentRow.Cells(9).Value
                .txtPrc3.Text = DataGridView1.CurrentRow.Cells(10).Value
                .txtPrc4.Text = DataGridView1.CurrentRow.Cells(11).Value

                .txtPrcC1.Text = DataGridView1.CurrentRow.Cells(16).Value
                .txtPrcC2.Text = DataGridView1.CurrentRow.Cells(17).Value
                .txtPrcC3.Text = DataGridView1.CurrentRow.Cells(18).Value
                .txtPrcC4.Text = DataGridView1.CurrentRow.Cells(19).Value

                .txtpkPrice1.Text = DataGridView1.CurrentRow.Cells(21).Value
                .txtpkPrice2.Text = DataGridView1.CurrentRow.Cells(22).Value
                .txtpkPrice3.Text = DataGridView1.CurrentRow.Cells(23).Value
                .txtpkPrice4.Text = DataGridView1.CurrentRow.Cells(24).Value

                .txtFpkPrice1.Text = DataGridView1.CurrentRow.Cells(25).Value
                .txtFpkPrice2.Text = DataGridView1.CurrentRow.Cells(26).Value
                .txtFpkPrice3.Text = DataGridView1.CurrentRow.Cells(27).Value
                .txtFpkPrice4.Text = DataGridView1.CurrentRow.Cells(28).Value
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub
    Public Sub EditSalePrice(ByVal P1 As Double, ByVal P2 As Double, ByVal P3 As Double, ByVal P4 As Double, ByVal PC1 As Double, ByVal PC2 As Double, ByVal PC3 As Double, ByVal PC4 As Double, ByVal StName As String, ByVal Store As String,
                             ByVal Bcode As String, ByVal pk1 As Double, ByVal pk2 As Double, ByVal pk3 As Double, ByVal pk4 As Double, ByVal fpk1 As Double, ByVal fpk2 As Double, ByVal fpk3 As Double, ByVal fpk4 As Double)
        Dim Qy As String = "Barcode = N'" & Bcode & "'"
        Dim Str As String = "Update TblStock set SPrice1 = '" & P1 & "',SPrice2 = '" & P2 & "',SPrice3 = '" & P3 & "',SPrice4 = '" & P4 & "',FSPrice1 = '" & PC1 & "',FSPrice2 = '" & PC2 & "',FSPrice3 = '" & PC3 & "',FSPrice4 = '" & PC4
        Str = Str & "',PkSale1 = '" & pk1 & "',PkSale2 = '" & pk2 & "',PkSale3 = '" & pk3 & "',PkSale4 = '" & pk4 & "',FPkSale1 = '" & fpk1 & "',FPkSale2 = '" & fpk2 & "',FPkSale3 = '" & fpk3 & "',FPkSale4 = '" & fpk4 & "' Where " & Qy & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"
        If CreateTBL(Str) = True Then
            With DataGridView1.CurrentRow
                .Cells(8).Value = P1
                .Cells(9).Value = P2
                .Cells(10).Value = P3
                .Cells(11).Value = P4

                .Cells(16).Value = PC1
                .Cells(17).Value = PC2
                .Cells(18).Value = PC3
                .Cells(19).Value = PC4

                .Cells(21).Value = pk1
                .Cells(22).Value = pk2
                .Cells(23).Value = pk3
                .Cells(24).Value = pk4

                .Cells(25).Value = fpk1
                .Cells(26).Value = fpk2
                .Cells(27).Value = fpk3
                .Cells(28).Value = fpk4
            End With
            MsgBox("Updaate Complete")
        End If
        'End If
    End Sub
    Private Sub SetDiscount()
        MenuStrip1.Hide()
        Try
            With FrmSetDiscount
                .txtBCode.Text = DataGridView1.CurrentRow.Cells(1).Value.ToString
                .txtName.Text = DataGridView1.CurrentRow.Cells(2).Value.ToString
                .txtCatg.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString
                .txtStore.Text = DataGridView1.CurrentRow.Cells(4).Value.ToString
                .txtPrc1.Text = DataGridView1.CurrentRow.Cells(12).Value.ToString
                .txtPrc2.Text = DataGridView1.CurrentRow.Cells(13).Value.ToString
                .txtPrc3.Text = DataGridView1.CurrentRow.Cells(14).Value.ToString
                .txtPrc4.Text = DataGridView1.CurrentRow.Cells(15).Value.ToString
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub
    Public Sub SetDiscount_(ByVal StName As String, ByVal Store As String, ByVal D1 As Double, ByVal D2 As Double, ByVal D3 As Double, ByVal D4 As Double, ByVal BCode As String)
        Dim Qy As String = "Barcode = N'" & BCode & "'"
        Dim Str As String = "Update TblStock set D1 = '" & D1 & "',D2 = '" & D2 & "',D3 = '" & D3 & "',D4 = '" & D4 & "' Where " & Qy & " and Store = N'" & Store & "' and rKey = '" & RegKey & "';"
        If CreateTBL(Str) = True Then
            With DataGridView1.CurrentRow
                .Cells(11).Value = D1
                .Cells(12).Value = D2
                .Cells(13).Value = D3
                .Cells(14).Value = D4
            End With
            MsgBox("Updaate Complete")
        End If
    End Sub

    Private Sub CboSerch_KeyDown(sender As Object, e As KeyEventArgs) Handles CboSerch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If CboSerch.Text <> "" And cboDoType.Text = "Barcode" Then
                    Dim Sq As String = " Where rKey = '" & RegKey & "'"
                    Sq = Sq & " and Barcode = N'" & CboSerch.Text & "'"
                    'If cboStation.Text <> "" Then
                    '    Sq = " and Store = N'" & cboStation.Text & "'"
                    'End If
                    'If CboItCatg.Text <> "" Then
                    '    Sq = Sq & " and Catg = N'" & CboItCatg.Text & "'"
                    'End If
                    Visi_Std()
                    ReportSellByDate(Sq)
                End If

        End Select

    End Sub

    Private Sub CboSerch_TextChanged(sender As Object, e As EventArgs) Handles CboSerch.TextChanged
        If cboDoType.Text <> "Barcode" And cboDoType.Text <> "" Then
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            Select Case cboDoType.Text
                Case "အမျိုးအစား"
                    Sq = Sq & " and Catg = N'" & CboSerch.Text & "'"
                Case "နေရာ"
                    Sq = Sq & " and  Store = N'" & CboSerch.Text & "'"
                Case "အမည်"
                    Sq = Sq & " and  StockName = N'" & CboSerch.Text & "'"
            End Select
            Visi_Std()
            ReportSellByDate(Sq)
        End If
    End Sub

    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        CboSerch.Items.Clear()
        Select Case cboDoType.Text
            Case "အမျိုးအစား"
                'Dim CatgKey = Lite_Stock_Table.AsEnumerable().GroupBy(Function(row) row.Field(Of String)("Catg"))
                'For Each grp In CatgKey
                '    CboSerch.Items.Add(grp.Key)
                'Next
                Dim da As SQLiteDataAdapter
                Dim ds As New DataSet
                da = New SQLiteDataAdapter("Select Catg From TblStock Group By Catg", con_off)
                ds = New DataSet()
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Catg"

            Case "နေရာ"
                Dim da As SQLiteDataAdapter
                Dim ds As New DataSet
                da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
                ds = New DataSet()
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Store") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)

                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "Store"

            Case "အမည်"
                'Sq = Sq & " and  StockName = N'" & CboSerch.Text & "'"
                Dim da As SQLiteDataAdapter
                Dim ds As New DataSet
                da = New SQLiteDataAdapter("Select StockName From TblStock Group By StockName", con_off)
                ds = New DataSet()
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                CboSerch.DataSource = ds.Tables("A")
                CboSerch.DisplayMember = "StockName"
        End Select

    End Sub
End Class
