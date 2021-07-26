Imports System.Data.SqlClient
Public Class UCPRtn
    Public Shared U As UCPRtn
    Public Shared Dgv As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        DataGridView1.DefaultCellStyle.Font = Ft9b
        DataGridView1.ColumnHeadersDefaultCellStyle.Font = Ft9b

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အဝယ်အရေအတွက်", Nothing, New EventHandler(AddressOf Edit_PQty))
        MenuStrip1.Items.Add("ဝယ်ဈေးပြင်ရန်", Nothing, New EventHandler(AddressOf EdiPPrice))
        MenuStrip1.Items.Add("အဝယ်ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Purchase))
        MenuStrip1.Hide()

        Dgv = Me.DataGridView1
        AddHandler Dgv.MouseClick, AddressOf Dgv_MouseClick
        Button1.Enabled = False
        Button2.Enabled = False
        cboDoType.SelectedIndex = 0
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
    Private Sub Dele_Purchase()
        MenuStrip1.Hide()
        Dim d2 As Integer = MessageBox.Show("You want to purchase delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 = 6 Then
            With Dgv.CurrentRow
                .Cells(6).Value = 0
                .Cells(10).Value = 0
                .Cells(9).Value = 0
                .Cells(21).Value = ""
                .Cells(22).Value = ""
                .Cells(17).Value = "1"
                Button1.Enabled = True
                Button2.Enabled = False
            End With
        End If

    End Sub
    Private Sub EdiPPrice()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to purchase return and edit?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                'Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(14).Value.ToString)
                'If Qty > 0 Then
                With frmPPriceEdit
                        .txtQty.Text = Dgv.CurrentRow.Cells(6).Value
                        .OrgQty.Text = Dgv.CurrentRow.Cells(14).Value
                        .txtPrice.Text = Dgv.CurrentRow.Cells(8).Value
                        .txtCurStd.Text = Dgv.CurrentRow.Cells(16).Value
                        .txtStockQty.Text = Dgv.CurrentRow.Cells(6).Value
                        .AID.Text = Dgv.CurrentRow.Cells(18).Value
                        .ShowDialog()
                    End With
                'Else
                '    MsgBox("Invalid Qty!")
                'End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_PQty()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to purchase return and edit?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(14).Value.ToString)
                If Qty > 0 Then
                    With FrmPurchaseEdit
                        .txtQty.Text = Dgv.CurrentRow.Cells(6).Value
                        .OrgQty.Text = Dgv.CurrentRow.Cells(14).Value
                        .txtPrice.Text = Dgv.CurrentRow.Cells(8).Value
                        .txtCurStd.Text = Dgv.CurrentRow.Cells(16).Value
                        .txtStockQty.Text = Dgv.CurrentRow.Cells(6).Value
                        .AID.Text = Dgv.CurrentRow.Cells(18).Value
                        .ShowDialog()
                    End With
                Else
                    MsgBox("Invalid Qty!")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub EditPurchase(ByVal Qt As Double, ByVal Price As Double, ByVal CStd As Integer)
        With Dgv.CurrentRow
            .Cells(6).Value = Qt
            .Cells(8).Value = Price
            If CStd > 0 Then
                .Cells(10).Value = Qt * Price
            Else
                .Cells(9).Value = Qt * Price
            End If
            .Cells(21).Value = ""
            .Cells(22).Value = ""
            .Cells(17).Value = "1"
            Button1.Enabled = True
            Button2.Enabled = False

        End With
    End Sub
    Public Function ChkDelVr() As Boolean
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                Dim O_Qty As Double = .Cells(6).Value
                Dim S_Qty As Double = .Cells(18).Value
                If O_Qty > S_Qty Then
                    MsgBox("ဆိုင်လက်ကျန်အရေအတွက်ထက် အဝယ်ပြင်သောအရေးအတွက်ကများနေသည်။(" & .Cells(4).Value & ")")
                    Return False
                End If
            End With
        Next

        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                .Cells(17).Value = "1"
                .Cells(6).Value = 0
            End With
        Next

        Return True
    End Function
    Public Sub Edit_Purchaseing(ByVal DelStd As Boolean)
        Dim DefAmt As Double = 0
        Dim DefAmtF As Double = 0
        Dim ExSq As String = ""
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                If .Cells(17).Value = "1" Then
                    Dim DefQty As Double = .Cells(14).Value - .Cells(6).Value
                    Dim CurStd As Integer = .Cells(16).Value
                    'StockName,Store,IDate,VNo,Price,FPrice,CrAID
                    Dim K_BCode As String = .Cells(3).Value
                    'Dim K_StName As String = .Cells(4).Value
                    Dim K_Store As String = .Cells(11).Value
                    Dim K_Date As Date = .Cells(1).Value
                    Dim K_VNo As String = .Cells(2).Value
                    Dim K_Price As Double = .Cells(19).Value
                    Dim K_FPrice As Double = .Cells(20).Value
                    Dim AID As Integer = .Cells(23).Value
                    If DefQty > 0 Then
                        Dim E_Price As Double = .Cells(8).Value
                        Dim EQty As Double = .Cells(6).Value

                        'TblPurchase RQty,RDate
                        ''TblPurchase AID, IDate, VNo, Barcode, StockName, Catg, Qty, Price, Store, SID, rKey, Remark, AVrID, UName, FPrice, CrAID, CrRate
                        ' TblStock AID, Barcode, StockName, Catg, Qty, SPrice1, SPrice2, Reorder, Store, rKey, SPrice3, SPrice4, DSP1, DSP2, DSP3, DSP4, UName, FSPrice1, FSPrice2, FSPrice3, FSPrice4
                        If DelStd = False Then
                            Dim TmpSq As String = " Where AID = N'" & AID & "' and rKey = '" & RegKey & "';"
                            'Dim BCodeList As String = .Cells(21).Value.ToString
                            'Dim BCodeQty As String = .Cells(22).Value.ToString
                            Dim ExtSql As String = ""
                            If CurStd = 0 Then
                                DefAmt += (.Cells(14).Value * .Cells(19).Value) - (EQty * E_Price)
                                Dim UpdSq As String = ",Price = '" & E_Price & "',RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
                                ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = Qty - '" & DefQty & "'" & UpdSq & " WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
                            Else
                                DefAmtF += (.Cells(14).Value * .Cells(20).Value) - (EQty * E_Price)
                                Dim UpdSq As String = ",FPrice = '" & E_Price & "',RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
                                ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = Qty - '" & DefQty & "'" & UpdSq & " WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
                            End If
                        Else
                            If CurStd = 0 Then
                                DefAmt += (EQty * .Cells(19).Value) '- (EQty * E_Price)
                                Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
                                ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = '0'" & UpdSq & " WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
                            Else
                                DefAmtF += (EQty * .Cells(20).Value) '- (EQty * E_Price)
                                Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
                                ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = '0'" & UpdSq & " WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
                            End If
                        End If
                    Else
                        ExSq = ExSq & "Update TblPurchase set Qty = '0',RQty =  RQty + '" & DefQty & "',RDate = '" & LoginDate & "',RQtyRcd = RQtyRcd + '" & DefQty & "/',RDateRcd = RDateRcd + '" & LoginDate & ",'"
                        ExSq = ExSq & " Where AID = N'" & AID & "' and rKey = '" & RegKey & "';"
                    End If
                    ExSq = ExSq & "UPDATE TblStock SET Qty = Qty - '" & DefQty & "' WHERE Barcode = N'" & K_BCode & "' and rKey = '" & RegKey & "' and Store = N'" & K_Store & "';"
                    ExSq = ExSq & GetPPrice(K_BCode, DefQty, K_Store)
                End If
                'End If
            End With
        Next
        If ExSq <> "" Then
            Dim B_Upd As String = ""
            Dim b_Date As Date = Dgv.Rows(0).Cells(1).Value
            Dim b_VNo As String = Dgv.Rows(0).Cells(2).Value
            Dim b_CurStd As Integer = Dgv.Rows(0).Cells(16).Value
            Dim b_SAID As Integer = Dgv.Rows(0).Cells(15).Value

            If b_CurStd = 0 Then
                If DelStd = False Then
                    B_Upd = "OutAmt =  OutAmt - '" & DefAmt & "'"
                Else
                    B_Upd = "OutAmt =   '0'"
                End If
            Else
                If DelStd = False Then
                    B_Upd = "OutAmtC =  OutAmtC - '" & DefAmtF & "'"
                Else
                    B_Upd = "OutAmtC =   '0'"
                End If
                'M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,rKey) values ('"
                'M_ = M_ & Today.Date & "',N'" & txtVrNo.Text & "','0','0','0','" & OutAmount & "','0','0','" & CrdPurchase & "','0','" & Abt & "','','" & Currency_AID & "','" & Currency_Rate & "','" & RegKey & "');"
            End If
            Dim CashAmt As Double = GetString_to_Double("Select Top(1) OutAmtC From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
            Dim d2 As Integer = MessageBox.Show("အဝယ်ဘောက်ချာအတွက် ပေးထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု Cancel အတွက် Amount: " & DefAmt & " ကိုပေါင်းထည့်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and CrAID = '" & b_CurStd & "' and rKey = '" & RegKey & "';"
            End If
            ExSq = ExSq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Purchase Return','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "','" & RegKey & "');"
            If ExSq <> "" Then
                If CreateTBL(ExSq) = True Then
                    Dgv.DataSource = Nothing
                    MsgBox("အဝယ်ပြင်ပြီးပါပြီ။")
                    Button1.Enabled = False
                    Button2.Enabled = False
                    txtSearch.Text = ""
                Else
                    MsgBox("Error")
                End If
            End If
        End If
    End Sub

    Private Function GetPPrice(ByVal SName As String, ByVal Qty As Double, ByVal BStore As String) As String
        Dim Rtn As String = ""
        Dim OQty As Double = Qty
        Dim da1 As SqlDataAdapter
        Dim ds1 As New DataSet
        da1 = New SqlDataAdapter("Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty > 0 Order By AID ASC", conn) ' and Store = N'" & St & "'
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                        If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Qty - '" & OQty & "' WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                        Return Rtn
                    Else
                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
                    End If
                Else
                    Return Rtn
                End If
            Next
        End If

        Return Rtn
    End Function
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(14).Value.ToString)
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
    Public Shared Function ReportSellByDate(ByVal v1 As String) As Boolean
        Try
            Dgv = U.DataGridView1
        Catch ex As Exception

        End Try
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "'),'') As SName,"
            Dim P_Std As String = "CASE WHEN ISNULL(CrAID,0) > 0 THEN ISNULL(FPrice,0) ELSE Price END As BPrice,"
            Dim Stro As String = "Catg,UName,Remark,ISNULL((SID),0) as SID,ISNULL(CrAID,0) As CrAID,'0' as EditStd,"
            Dim Sq_ As String = ""
            Dim RemQty As String = "(Select (Qty) From TblStock As D Where D.Barcode = S.Barcode and rKey = '" & RegKey & "' and D.Store = S.Store) As RQty,"
            Sq_ = "Select " & SupName & Stro & P_Std & RemQty & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,Price,FPrice,Barcode,StockName,Store,IDate,VNo,(Qty) As Qt,(Qty) As OrgQt,"
            Sq_ = Sq_ & "(Qty * Price) as Total,(Qty * ISNULL(FPrice,0)) as FTotal,'' As BList,'' As BQty,AID from TblPurchase As S " & v1

            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 24
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qt"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "BPrice"
                    .Columns(9).DataPropertyName = "Total"
                    .Columns(10).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(10).Visible = True
                    Else
                        .Columns(10).Visible = False
                    End If
                    .Columns(11).DataPropertyName = "Store"
                    .Columns(12).DataPropertyName = "SName"
                    .Columns(13).DataPropertyName = "Remark"

                    .Columns(14).DataPropertyName = "OrgQt"
                    .Columns(15).DataPropertyName = "SID"
                    .Columns(16).DataPropertyName = "CrAID"
                    .Columns(17).DataPropertyName = "EditStd"
                    .Columns(18).DataPropertyName = "RQty"
                    .Columns(19).DataPropertyName = "Price"
                    .Columns(20).DataPropertyName = "FPrice"
                    .Columns(14).Visible = False
                    .Columns(15).Visible = False
                    .Columns(16).Visible = False
                    .Columns(17).Visible = False
                    .Columns(18).Visible = False
                    .Columns(19).Visible = False
                    .Columns(20).Visible = False

                    .Columns(21).DataPropertyName = "BList"
                    .Columns(22).DataPropertyName = "BQty"
                    .Columns(21).Visible = False
                    .Columns(22).Visible = False
                    .Columns(23).DataPropertyName = "AID"
                    .Columns(23).Visible = False
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
                    Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
                    R("Catg") = "Total"
                    R("Qt") = r1
                    R("Total") = r2
                    Dim r3 As Double = ds.Tables("E").Compute("SUM(FTotal)", "")
                    R("FTotal") = r3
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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ChkDelVr() = True Then
            Edit_Purchaseing(True)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Edit_Purchaseing(False)
    End Sub
End Class
