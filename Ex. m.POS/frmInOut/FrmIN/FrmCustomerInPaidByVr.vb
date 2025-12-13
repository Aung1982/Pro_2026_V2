
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmCustomerInPaidByVr

    Public sdte As String
    Public edte As String
    Public CID As Integer

    Public MeText As String
    Public findString As String
    Public findString_Deli As Boolean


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
    Private Sub FrmCustomerInPaidByVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ဘောက်ချာလိုက်ငွေချေရန်", Nothing, New EventHandler(AddressOf PaidByVr))
        MenuStrip2.Items.Add("ဘောက်ချာလိုက် ပေးငွေစာရင်းပြင်ရန်", Nothing, New EventHandler(AddressOf EditByVr))
        MenuStrip2.Hide()
        AddHandler DGVVr.MouseClick, AddressOf DataGridView2_MouseClick
        DgvDesign2(DGVVr)

        PaidByVouchercusp(sdte, edte, CID, findString, MeText, findString_Deli)
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub PaidByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(10).Value.ToString)
            Dim pQty As Double = ChangeNumber(DGVVr.CurrentRow.Cells(14).Value.ToString)
            'Dim RtnQty As Double = GetString_to_Double("Select Sum(ISNULL(RQty,0)) as OQty From TblSale Where VNo = N'" &
            '                                           DGVVr.CurrentRow.Cells(2).Value & "'  and isReturn = '1' and CID = '" & CAID_ & "' Group By VNo")
            Dim Vno As String = (DGVVr.CurrentRow.Cells(2).Value.ToString)
            Dim RtnQty As Double = 0 ' GetDataFromApi("http://" & ApiUrl & "/api/Cash/Cash_RtnQty/" & DbName & "/" & Vno & "/" & CAID_ & "/" & RegKey)
            'New
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            jsonObject("CAID_") = CAID_.ToString
            Dim jsonToSend As String = jsonObject.ToString()
            'Dim dt As DataTable = PostJsonToApi_DT("Cash/Cash_RtnQty_2", jsonToSend)
            Dim api As ApiResult = PostJsonToApi_DT("Cash/Cash_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            'New End
            If pQty <= RtnQty Then
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အကြွေးဆပ်မရပါ!")
                Exit Sub
            End If

            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            If DGVVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If
            Dim DliName As String = DGVVr.CurrentRow.Cells(11).Value.ToString
            Dim CAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(6).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(7).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmCPaidByVr
                    .Text = FrmCustomerIn.Text
                    .txtCash.Text = "0"
                    .txtRAmt.Text = BAmt
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtSDt.Text = DGVVr.CurrentRow.Cells(1).Value
                    .txtRemark.Text = "" ' Dgv_ByVr.CurrentRow.Cells(8).Value
                    '.cboStation.Text = DGVVr.CurrentRow.Cells(9).Value
                    .txtVr.Text = DGVVr.CurrentRow.Cells(2).Value
                    .txtCName.Text = DGVVr.CurrentRow.Cells(3).Value
                    Dim v_() As String = Find_CustData(CAID_)
                    .txtAddress.Text = v_(1)
                    .txtPh.Text = v_(0)

                    .DAID.Text = DGVVr.CurrentRow.Cells(12).Value.ToString
                    .DmAID.Text = DGVVr.CurrentRow.Cells(13).Value.ToString
                    .txtDName.Text = DliName

                    .CAID.Text = CAID_
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Function Find_CustData(ByVal aid As Integer) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim sLite As String = "Select PhNo,Address From TblCProfile Where AID = '" & aid & "' LIMIT 1"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sLite, con_off)
            da.Fill(ds, "A")
            Dim dt As DataTable
            dt = ds.Tables("A")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Rtn(0) = dt.Rows(0).Item("PhNo").ToString
                Rtn(1) = dt.Rows(0).Item("Address").ToString
            Else
                Rtn(0) = ""
                Rtn(1) = ""
            End If
        Catch ex As Exception
            Rtn(0) = ""
            Rtn(1) = ""
        End Try
        Return Rtn
    End Function
    Private Sub EditByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(10).Value.ToString)
            If CAID_ = 0 Then
                MsgBox("Invalid Customer!")
                Exit Sub
            End If
            If DGVVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If

            Dim pQty As Double = ChangeNumber(DGVVr.CurrentRow.Cells(14).Value.ToString)
            'Dim RtnQty As Double = GetString_to_Double("Select Sum(ISNULL(RQty,0)) as OQty From TblSale Where VNo = N'" &
            '                                           DGVVr.CurrentRow.Cells(2).Value & "'  and isReturn = '1' and CID = '" & CAID_ & "' Group By VNo")
            Dim Vno As String = (DGVVr.CurrentRow.Cells(2).Value.ToString)
            Dim RtnQty As Double = 0 ' GetDataFromApi("http://" & ApiUrl & "/api/Cash/Cash_RtnQty/" & DbName & "/" & Vno & "/" & CAID_ & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            jsonObject("CAID_") = CAID_.ToString
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Cash/Cash_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If pQty <= RtnQty Then
                MsgBox("အရောင်းပြန်အမ်းပြီးဖြစ်ပါတယ်။ အကြွေးဆပ်မရပါ!")
                Exit Sub
            End If
            Dim Deli As String = DGVVr.CurrentRow.Cells(11).Value.ToString
            Dim CAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(6).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(7).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmCEditByVr
                    .Text = "ပြင်ရန် " & FrmCustomerIn.Text
                    If Deli <> "" Then .Text = "ပြင်ရန် " & FrmCustomerIn.Text & " (" & Deli & ")"
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtOrgPaidAmt.Text = PAmt
                    .txtVr.Text = DGVVr.CurrentRow.Cells(2).Value
                    .txtSDt.Text = DGVVr.CurrentRow.Cells(1).Value

                    .CAID.Text = CAID_
                    .DAID.Text = DGVVr.CurrentRow.Cells(12).Value.ToString
                    .DmAID.Text = DGVVr.CurrentRow.Cells(13).Value.ToString
                    .txtDName.Text = Deli

                    Dim Name_ As String = "" 'GetDataFromApi("http://" & ApiUrl & "/api/Cash/EditByVr_Name/" & DbName & "/" & RegKey & "/" & CAID_)
                    'Dim Name_ As String = GetID_to_String("Select Top(1) CName from TblCProfile Where rKey = '" & RegKey & "' and AID = N'" & CAID_ & "'")
                    Dim jsonObj As New JObject()
                    jsonObj("RegKey") = RegKey
                    jsonObj("CAID_") = CAID_.ToString
                    Dim jsonSend As String = jsonObj.ToString()
                    Dim ai As ApiResult = PostJsonToApi_DT("Cash/EditByVr_Name_2", jsonSend)
                    If ai.Success Then
                        Name_ = ai.val_1
                    Else
                        MsgBox("Error: " & ai.Message & " (Code: " & ai.ErrorCode & ")")
                        Exit Sub
                    End If

                    If Name_ <> "" Then
                        .txtCName.Text = Name_
                    Else
                        .CAID.Text = ""
                        .txtCName.Text = ""
                        MsgBox("Invalid Customer!")
                        Exit Sub
                    End If

                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub DataGridView2_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Try
            If DGVVr.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGVVr.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGVVr.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGVVr.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X, e.Y + 0)
                        MenuStrip2.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            'MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    'Public Sub PaidByVoucher(ByVal dt_f As String, ByVal isDeli As Boolean)
    '    Try
    '        Dim CashType As String = ""
    '        If isDeli = False Then
    '            CashType = " and DliCashType != N'COD' and S.CID > 0 and isCrdSale = 1"
    '            DGVVr.Columns(11).Visible = False
    '        Else
    '            CashType = " and DliCashType = N'COD' and S.DliAID > 0  and isCrdSale = 0"
    '            DGVVr.Columns(11).Visible = True
    '        End If

    '        'Dim A0 As String = "(Select Top(1) D.DName from TblDProfile As D where D.AID = S.DliAID and rKey = '" & RegKey & "') As DName,"
    '        'Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo and D.CID = S.CID and D.rKey = '" & RegKey & "') As IDate,"
    '        'Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo and D.CID = S.CID and D.rKey = '" & RegKey & "') As Store,"
    '        'Dim A3 As String = "(Select Top(1) D.CName from TblCProfile As D where D.AID = S.CID and rKey = '" & RegKey & "') As CName,"
    '        'Dim sq As String = "Select " + A1 + A2 + A3 + A0 + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,DliAID,DMenAID,CID,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total,"
    '        'sq = sq + "ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal,SUM(ISNULL(VrPaid,0)) as paidAmt,ROUND(SUM((Qty * (Price - Discount))) -SUM(ISNULL(VrPaid,0))  ,2)  as BlcAmt from TblSale As S " +
    '        '    dt_f + " and Qty <> 0 " & CashType & " Group By VNo,CID,DliAID,DMenAID Order by Max(AID) ASC"

    '        'TblSale AID, IDate, VNo, Barcode, StockName, Catg, Qty, Discount, Price, Store, CID, rKey, SaleType, AvAID, PPrice, UName, Tax, isReturn, Counter,
    '        'Cashier, uFormula, duPriceName, dQty, pQty, sUName, SaveSuName, SaveSuQtyFList,
    '        'SaveSuQty, ExpDate, VrPaid, Remark, bankName, Staff, ITime, SubCatg, BrdnName, DliAID, DMenAID, DliCashType,
    '        'dliRmk, pDate, pTime, isPick, isCrdSale, Device, dueDay, RQty, RDate, RRemark

    '        Dim A0 As String = "(Select Top(1) D.DName from TblDProfile As D where D.AID = S.DliAID and rKey = '" & RegKey & "') As DName,"
    '        Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As IDate,"
    '        Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As Store,"
    '        Dim A3 As String = "(Select Top(1) D.CName from TblCProfile As D where D.AID = S.CID and rKey = '" & RegKey & "') As CName,"
    '        Dim sq As String = "Select " + A1 + A2 + A3 + A0 + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,DliAID,DMenAID,CID,Sum(Qty) As Qty,ROUND(SUM((Qty * ((Price + Tax) - Discount))),2) as Total,Sum(pQty) As pQty,"
    '        sq = sq + "ROUND(SUM((Qty * Discount)),2) as DisTotal,ROUND(SUM((Qty * Tax)),2) as TaxTotal,SUM(VrPaid) as paidAmt,ROUND(  SUM((Qty * ((Price + Tax) - Discount))) - SUM(VrPaid)  ,2)  as BlcAmt from TblSale As S " +
    '            dt_f + " and Qty <> 0 " & CashType & " Group By VNo,CID,DliAID,DMenAID Order by Max(AID) ASC"
    '        Dim dt As DataTable
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(sq, conn)
    '        da.Fill(ds, "E")
    '        dt = ds.Tables("E")
    '        With DGVVr
    '            .Visible = True
    '            .DataSource = Nothing
    '            If dt.Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 15
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "CName"
    '                .Columns(4).DataPropertyName = "Qty"
    '                .Columns(5).DataPropertyName = "DisTotal"
    '                .Columns(6).DataPropertyName = "Total"
    '                .Columns(7).DataPropertyName = "paidAmt"
    '                .Columns(8).DataPropertyName = "BlcAmt"
    '                .Columns(9).DataPropertyName = "Store"
    '                .Columns(10).DataPropertyName = "CID"
    '                .Columns(11).DataPropertyName = "DName"
    '                .Columns(12).DataPropertyName = "DliAID"
    '                .Columns(13).DataPropertyName = "DMenAID"
    '                .Columns(14).DataPropertyName = "pQty"

    '                'Dim R As DataRow = dt.NewRow
    '                'Dim r1 As Double = dt.Compute("SUM(Qty)", "")
    '                'Dim r2 As Double = dt.Compute("SUM(Total)", "")
    '                'Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
    '                'Dim r30 As Double = dt.Compute("SUM(TaxTotal)", "")
    '                'Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
    '                'Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
    '                'R("VNo") = "Total"
    '                'R("Qty") = r1
    '                'R("Total") = r2
    '                'R("DisTotal") = r3
    '                'R("paidAmt") = r4
    '                'R("BlcAmt") = r5
    '                'dt.Rows.Add(R)

    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                .Columns(5).Visible = False
    '                'lbl_YaAmt.Text = Tp(CStr(r2))
    '                'lblTotal.Text = Tp(CStr(r2))
    '            End If
    '        End With
    '        Me.Cursor = Cursors.Arrow
    '        'PnlSupCust.Visible = False
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    'End Sub

    Public Sub PaidByVouchercusp(ByVal sdt As String, ByVal edt As String, ByVal ID As Integer, ByVal findtype As String, ByVal meText As String, ByVal isDeli As Boolean)
        Try
            'Dim CashType As String = ""
            If isDeli = False Then
                '    CashType = " and DliCashType != N'COD' and S.CID > 0 and isCrdSale = 1"
                DGVVr.Columns(11).Visible = False
            Else
                '    CashType = " and DliCashType = N'COD' and S.DliAID > 0  and isCrdSale = 0"
                DGVVr.Columns(11).Visible = True
            End If

            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/PaidByVouchercusp/" & DbName & "/" & RegKey & "/" & LoginStore & "/" & ID & "/" & meText.Replace("/", "^") & "/" & sdt & "/" & edt & "/" & findtype.Replace("/", "^") & "/" & findString_Deli)

            'New
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sdt") = sdt
            jsonObject("edt") = edt
            jsonObject("LoginStore") = LoginStore
            jsonObject("findString") = findtype
            jsonObject("MeText") = meText
            jsonObject("CID") = ID.ToString
            jsonObject("isDeli") = findString_Deli
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable ' = PostJsonToApi_DT("Cash/PaidByVouchercusp_2", jsonToSend)
            Dim api As ApiResult = PostJsonToApi_DT("Cash/PaidByVouchercusp_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                Me.Cursor = Cursors.Arrow
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'New End

            'Dim A0 As String = "(Select Top(1) D.DName from TblDProfile As D where D.AID = S.DliAID and rKey = '" & RegKey & "') As DName,"
            'Dim A1 As String = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As IDate,"
            'Dim A2 As String = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As Store,"
            'Dim A3 As String = "(Select Top(1) D.CName from TblCProfile As D where D.AID = S.CID and rKey = '" & RegKey & "') As CName,"
            'Dim sq As String = "Select " + A1 + A2 + A3 + A0 + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,DliAID,DMenAID,CID,Sum(Qty) As Qty,ROUND(SUM((Qty * ((Price + Tax) - Discount))),2) as Total,Sum(pQty) As pQty,"
            'sq = sq + "ROUND(SUM((Qty * Discount)),2) as DisTotal,ROUND(SUM((Qty * Tax)),2) as TaxTotal,SUM(VrPaid) as paidAmt,ROUND(  SUM((Qty * ((Price + Tax) - Discount))) - SUM(VrPaid)  ,2)  as BlcAmt from TblSale As S " +
            '    dt_f + " and Qty <> 0 " & CashType & " Group By VNo,CID,DliAID,DMenAID Order by Max(AID) ASC"
            'Dim dt As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(sq, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            With DGVVr
                .Visible = True
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "paidAmt"
                    .Columns(8).DataPropertyName = "BlcAmt"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "CID"
                    .Columns(11).DataPropertyName = "DName"
                    .Columns(12).DataPropertyName = "DliAID"
                    .Columns(13).DataPropertyName = "DMenAID"
                    .Columns(14).DataPropertyName = "pQty"

                    'Dim R As DataRow = dt.NewRow
                    'Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    'Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    'Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    'Dim r30 As Double = dt.Compute("SUM(TaxTotal)", "")
                    'Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    'Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    'R("VNo") = "Total"
                    'R("Qty") = r1
                    'R("Total") = r2
                    'R("DisTotal") = r3
                    'R("paidAmt") = r4
                    'R("BlcAmt") = r5
                    'dt.Rows.Add(R)

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    .Columns(5).Visible = False
                    'lbl_YaAmt.Text = Tp(CStr(r2))
                    'lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Me.Cursor = Cursors.Arrow
            'PnlSupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
End Class