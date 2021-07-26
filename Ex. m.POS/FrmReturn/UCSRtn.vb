Imports System.Data.SqlClient
Public Class UCSRtn
    Public Shared U As UCSRtn
    Public Shared Dgv As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        DataGridView1.DefaultCellStyle.Font = Ft9b
        DataGridView1.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv = Me.DataGridView1
        AddHandler Dgv.MouseClick, AddressOf Dgv_MouseClick

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အရောင်း အရေအတွက်ပြင်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Items.Add("အရောင်းဖျက်ရန်", Nothing, New EventHandler(AddressOf DelSale))
        MenuStrip1.Hide()

        Button1.Enabled = False
        Button2.Enabled = False
        cboDoType.SelectedIndex = 0
    End Sub
    Public Shared Function ReportSellByDate(ByVal v1 As String) As Boolean
        Try
            Dgv = U.DataGridView1
        Catch ex As Exception

        End Try
        Try
            'TblSale AID, IDate, VNo, Barcode, StockName, Catg, Qty, Discount, Price, Store, CID, rKey, SaleType, AvAID, PPrice, UName, Tax
            'TblCProfile AID, CName, PhNo, Address, OAmt, rKey
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" & RegKey & "'),'') As CName,"
            Dim Stro As String = "PPrice,Catg,UName,SaleType,(Qty) as OrgQt,(CID) As C_AID,'' as BList,'' as BQty,'0' as EditStd,"
            Dim Sq_ As String = "Select " & SupName & Stro & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,AID,Barcode,StockName,Store,IDate,VNo,(Qty) As Qt,(Qty * (Price - ISNULL(Discount,0))) as Total,"
            Sq_ = Sq_ & "(Price - ISNULL(Discount,0) + ISNULL(Tax,0)) As SRate from TblSale As S " & v1
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 20
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qt"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "SRate"
                    .Columns(9).DataPropertyName = "Total"
                    .Columns(10).DataPropertyName = "SaleType"
                    .Columns(11).DataPropertyName = "Store"
                    .Columns(12).DataPropertyName = "CName"

                    .Columns(13).DataPropertyName = "OrgQt"
                    .Columns(14).DataPropertyName = "C_AID"
                    .Columns(15).DataPropertyName = "EditStd"
                    .Columns(16).DataPropertyName = "BList"
                    .Columns(17).DataPropertyName = "BQty"
                    .Columns(18).DataPropertyName = "PPrice"
                    .Columns(19).DataPropertyName = "AID"
                    .Columns(19).Visible = False
                    .Columns(18).Visible = False
                    .Columns(17).Visible = False
                    .Columns(16).Visible = False
                    .Columns(15).Visible = False
                    .Columns(14).Visible = False
                    .Columns(13).Visible = False

                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")

                    R("Catg") = "Total"
                    R("Qt") = r1
                    R("Total") = r2

                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    Return True
                Else
                    Return False
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return False
        End Try
    End Function
    Private Sub DelSale()
        With Dgv.CurrentRow
            .Cells(6).Value = 0
            .Cells(9).Value = 0
            .Cells(15).Value = "1"
            .Cells(16).Value = ""
            .Cells(17).Value = ""
            Button1.Enabled = True
            Button2.Enabled = False
        End With
    End Sub

    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Sale Return?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(13).Value.ToString)
                If Qty > 0 Then
                    With FrmSaleEdit
                        .txtQty.Text = Dgv.CurrentRow.Cells(6).Value
                        .OrgQty.Text = Dgv.CurrentRow.Cells(13).Value
                        .txtPrice.Text = Tp(Dgv.CurrentRow.Cells(8).Value)
                        .ShowDialog()
                    End With
                Else
                    MsgBox("Invalid Qty!")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(13).Value.ToString)
            If Qty <= 0 Then
                MsgBox("Invalid Edit!")
            End If
            If Dgv.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv.HitTest(e.X, e.Y)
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
    Public Sub EditPurchase(ByVal Qt As Double)
        With Dgv.CurrentRow
            .Cells(6).Value = Qt
            .Cells(15).Value = "1"
            .Cells(16).Value = ""
            .Cells(17).Value = ""
            Button1.Enabled = True
            Button2.Enabled = False
        End With
    End Sub
    Public Function ChkDelVr() As Boolean
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                Dim O_Qty As Double = .Cells(6).Value
                Dim S_Qty As Double = .Cells(13).Value
                If O_Qty > S_Qty Then
                    MsgBox("အရောင်းအရေအတွက်ထက် ပြင်သောအရေးအတွက်ကများနေသည်။(" & .Cells(4).Value & ")")
                    Return False
                End If
            End With
        Next

        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                .Cells(15).Value = "1"
                .Cells(6).Value = 0
            End With
        Next

        Return True
    End Function
    Public Sub Edit_Purchaseing(ByVal DelStd As Boolean)
        Dim DefAmt As Double = 0
        Dim ExSq As String = ""
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                If .Cells(15).Value = "1" Then
                    Dim DefQty As Double = .Cells(13).Value - .Cells(6).Value
                    Dim K_Bcode As String = .Cells(3).Value
                    'Dim K_StName As String = .Cells(4).Value
                    Dim K_Store As String = .Cells(11).Value
                    Dim K_Date As Date = .Cells(1).Value
                    Dim K_VNo As String = .Cells(2).Value
                    Dim K_BPrice As Double = .Cells(18).Value
                    Dim AID As Integer = .Cells(19).Value
                    If DefQty > 0 Then
                        Dim E_Price As Double = .Cells(8).Value
                        Dim EQty As Double = .Cells(6).Value
                        If DelStd = False Then
                            DefAmt += (.Cells(13).Value * .Cells(8).Value) - (EQty * E_Price)
                            Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
                            ExSq = ExSq & "UPDATE TblSale SET RQtyRcd = RQtyRcd + '/" & DefQty & "',RQty = RQty + '" & DefQty & "',Qty = Qty - '" & DefQty & "'" & UpdSq & " WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
                            ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where Barcode = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
                        Else
                            DefAmt += (EQty * E_Price)
                            Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
                            ExSq = ExSq & "UPDATE TblSale SET RQtyRcd = RQtyRcd + '/" & DefQty & "',RQty = RQty + '" & DefQty & "',Qty = '0'" & UpdSq & " WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
                            ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where Barcode = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
                        End If
                        ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
                        ExSq = ExSq & K_Bcode & "','" & DefQty & "','" & K_BPrice & "',N'" & K_Store & "','" & RegKey & "');"
                    End If
                End If
            End With
        Next
        If ExSq <> "" Then
            Dim B_Upd As String = ""
            Dim b_Date As Date = Dgv.Rows(0).Cells(1).Value
            Dim b_VNo As String = Dgv.Rows(0).Cells(2).Value
            Dim b_SAID As Integer = Dgv.Rows(0).Cells(14).Value

            If DelStd = False Then
                B_Upd = "InAmt =  InAmt - '" & DefAmt & "'"
            Else
                B_Upd = "InAmt =   '0'"
            End If
            Dim CashAmt As Double = GetString_to_Double("Select Top(1) InAmt From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
            Dim d2 As Integer = MessageBox.Show("အရောင်းဘောက်ချာအတွက် သွင်းထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု Cancel အတွက် Amount: " & DefAmt & " ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "';"
            End If
            ExSq = ExSq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Sale Return','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "','" & RegKey & "');"
            If ExSq <> "" Then
                If CreateTBL(ExSq) = True Then
                    Dgv.DataSource = Nothing
                    MsgBox("အရောင်းပြင်ပြီးပါပြီ။")
                    Button1.Enabled = False
                    Button2.Enabled = False
                    txtSearch.Text = ""
                Else
                    MsgBox("Error")
                End If
            End If
        End If

    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtSearch.Text <> "" Then
                    Dim Sq As String = " Where rKey = '" & RegKey & "'"
                    If ReportSellByDate(Sq & " and VNo = N'" & txtSearch.Text & "' and Qty > 0") = True Then
                        Button2.Enabled = True
                    Else
                        Button2.Enabled = False
                    End If
                End If
        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                .Cells(6).Value = 0
                .Cells(15).Value = "1"
                .Cells(16).Value = ""
                .Cells(17).Value = ""
            End With
        Next


        Edit_Purchaseing(True)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Edit_Purchaseing(False)
    End Sub
End Class
