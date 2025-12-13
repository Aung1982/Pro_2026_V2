Imports System.Data.Entity.Migrations
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSupplierOutPaidByVr

    Public sdte As String
    Public edte As String
    Public CID As Integer

    Public MeText As String
    Public findString As String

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
        'PaidByVoucher(findString)
        PaidByVoucher(sdte, edte, CID, findString)

        If x_VrInPoint = True Then
            DGVVr.Columns(5).DefaultCellStyle.Format = "N2"
            DGVVr.Columns(6).DefaultCellStyle.Format = "N2"
            DGVVr.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            DGVVr.Columns(5).DefaultCellStyle.Format = "N0"
            DGVVr.Columns(6).DefaultCellStyle.Format = "N0"
            DGVVr.Columns(7).DefaultCellStyle.Format = "N0"
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub PaidByVr()
        MenuStrip2.Hide()
        Try
            Dim CAID_ As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(10).Value.ToString)
            If CAID_ = 0 Then
                MsgBox("Invalid Supplier!")
                Exit Sub
            End If
            If DGVVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If
            Dim cSign As String = DGVVr.CurrentRow.Cells(8).Value.ToString
            Dim CAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(5).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(6).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmSupplierPaidByVr
                    .isCurrency = False
                    If (cSign <> "Ks" And cSign <> "") Then
                        .isCurrency = True
                    End If
                    .txtCash.Text = "0"
                    .txtRAmt.Text = BAmt
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtSDt.Text = DGVVr.CurrentRow.Cells(1).Value
                    .txtRemark.Text = ""
                    '.cboStation.Text = DGVVr.CurrentRow.Cells(9).Value
                    .txtVr.Text = DGVVr.CurrentRow.Cells(2).Value
                    .txtCName.Text = DGVVr.CurrentRow.Cells(3).Value
                    'Find_SupData(CAID_)
                    Dim v_() As String = Find_CustData(CAID_)
                    .txtAddress.Text = v_(1)
                    .txtPh.Text = v_(0)
                    .CAID.Text = CAID_
                    .ShowDialog()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub

    Private Function Find_CustData(ByVal aid As Integer) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim sLite As String = "Select  AID,CName,PhNo,Address From TblCProfile Where  AID = '" & aid & "'"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sLite, con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                Rtn(0) = ds.Tables("A").Rows(0).Item("PhNo").ToString
                Rtn(1) = ds.Tables("A").Rows(0).Item("Address").ToString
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
                MsgBox("Invalid Supplier!")
                Exit Sub
            End If
            If DGVVr.CurrentRow.Cells(2).Value.ToString = "" Then
                MsgBox("Invalid Vr No.!")
                Exit Sub
            End If
            Dim CAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(5).Value.ToString)
            Dim PAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(6).Value.ToString)
            Dim BAmt As Double = CAmt - PAmt
            If BAmt > 0 Then
                With FrmSupplierEditByVr
                    .txtTotal.Text = CAmt
                    .txtPaidAmt.Text = PAmt
                    .txtOrgPaidAmt.Text = PAmt
                    .txtVr.Text = DGVVr.CurrentRow.Cells(2).Value
                    .txtSDt.Text = DGVVr.CurrentRow.Cells(1).Value
                    .CAID.Text = CAID_
                    'Dim Name_ As String = GetID_to_String("Select Top(1) SName from TblSProfile Where rKey = '" & RegKey & "' and AID = N'" & CAID_ & "'")
                    Dim Name_ As String = "" ' GetDataFromApi("http://" & ApiUrl & "/api/Cash/SupplierEditByVr_Name/" & DbName & "/" & RegKey & "/" & CAID_)

                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("CAID_") = CAID_.ToString
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim api As ApiResult = PostJsonToApi_DT("Cash/SupplierEditByVr_Name_2", jsonToSend)
                    If api.Success Then
                        Name_ = api.val_1
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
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
            MsgBox("message: " & ex.Message)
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
    'Public Sub PaidByVoucher(ByVal dt_f As String)
    '    Try
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim dt As DataTable

    '        Dim CSign As String = "'' as CSign,"
    '        Dim Price_ As String = "S.Price"
    '        If Std_Currency <> "" Then
    '            CSign = "CASE WHEN MAX(S.FPrice) > 0 THEN N'" & Std_Currency & "' ELSE 'Ks' END as CSign,"
    '            Price_ = "(CASE WHEN  S.FPrice > 0 THEN S.FPrice ELSE S.Price END)"
    '            DGVVr.Columns(8).Visible = True
    '        Else
    '            DGVVr.Columns(8).Visible = False
    '        End If

    '        Dim A1 As String = "(Select Top(1) D.IDate from TblPurchase As D where D.VNo = S.VNo and D.SID = S.SID) As IDate,"
    '        Dim A2 As String = "(Select Top(1) D.Store from TblPurchase As D where D.VNo = S.VNo and D.SID = S.SID) As Store,"
    '        Dim A3 As String = "(Select Top(1) D.SName from TblSProfile As D where D.AID = S.SID and rKey = '" & RegKey & "') As CName,"
    '        Dim sq As String = "Select " + A1 + A2 + A3 + CSign & "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,SID,Sum(Qty) As Qty,ROUND(SUM((Qty *  " & Price_ & ")),2) as Total,"
    '        sq = sq + "SUM(VrPaid) as paidAmt,ROUND(SUM((Qty * " & Price_ & ")) -SUM(VrPaid),2)  as BlcAmt from TblPurchase As S " +
    '            dt_f + " and Qty <> 0 and isCreditPurchase = 1 and isFOC = 0  Group By VNo,SID Order by Max(AID) ASC"

    '        'Dim s_ As String = "SName = N'" & sName & "'"
    '        'If sid > 0 Then s_ = "AID = '" & sid & "'"
    '        'Dim q_ As String = "WITH SupplierInfo AS (SELECT AID FROM TblSProfile WHERE " & s_ & " AND rKey = '" & RegKey & "')," &
    '        '    "PurchaseData AS (SELECT  S.VNo,S.SID,MAX(S.IDate) AS IDate,MAX(S.Store) AS Store,SUM(S.Qty) AS Qty,SUM(S.VrPaid) AS paidAmt," &
    '        '    "ROUND(SUM(S.Qty * " & Price_ & "), 2) AS Total," &
    '        '    "ROUND(SUM(S.Qty * " & Price_ & ") - SUM(S.VrPaid), 2) AS BlcAmt," & CSign & 'CASE WHEN MAX(S.FPrice) > 0 THEN N'EUB' ELSE 'Ks' END AS CSign
    '        '" From TblPurchase AS S " & dt_f & ") SELECT  ROW_NUMBER() OVER (ORDER BY VNo ASC) AS Row,P.IDate," &
    '        '"P.Store,SProf.SName AS CName,P.CSign,P.VNo,P.SID,P.Qty,P.Total,P.paidAmt,P.BlcAmt FROM PurchaseData AS P LEFT JOIN TblSProfile AS SProf ON" &
    '        '" SProf.AID = P.SID AND SProf.rKey = ''  ORDER BY VNo ASC;"
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(sq, conn)
    '        da.Fill(ds, "E")
    '        dt = ds.Tables("E")
    '        With DGVVr
    '            .DataSource = Nothing
    '            If dt.Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 11
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "CName"
    '                .Columns(4).DataPropertyName = "Qty"
    '                .Columns(5).DataPropertyName = "Total"
    '                .Columns(6).DataPropertyName = "paidAmt"
    '                .Columns(7).DataPropertyName = "BlcAmt"
    '                .Columns(8).DataPropertyName = "CSign"
    '                .Columns(9).DataPropertyName = "Store"
    '                .Columns(10).DataPropertyName = "SID"

    '                'Dim R As DataRow = dt.NewRow
    '                'Dim r1 As Double = dt.Compute("SUM(Qty)", "")
    '                'Dim r2 As Double = dt.Compute("SUM(Total)", "")
    '                'Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
    '                'Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
    '                'R("VNo") = "Total"
    '                'R("Qty") = r1
    '                'R("Total") = r2
    '                'R("paidAmt") = r4
    '                'R("BlcAmt") = r5

    '                'dt.Rows.Add(R)
    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                'lbl_YaAmt.Text = Tp(CStr(r2))
    '                'lblTotal.Text = Tp(CStr(r2))
    '                'If Std_Currency <> "" Then
    '                '    lbl_TotalKs.Text = ""
    '                '    .Columns(8).Visible = True
    '                'Else
    '                '    .Columns(8).Visible = False
    '                '    lbl_TotalKs.Text = "Ks"
    '                'End If
    '            End If
    '        End With

    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)

    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub
    Public Sub PaidByVoucher(ByVal sdt As String, ByVal edt As String, ByVal ID As Integer, ByVal findtype As String)
        Try
            Me.Cursor = Cursors.WaitCursor
            'Dim dt As DataTable

            Dim Currency As String = ""
            If Std_Currency <> "" Then
                'CSign = "CASE WHEN MAX(S.FPrice) > 0 THEN N'" & Std_Currency & "' ELSE 'Ks' END as CSign,"
                'Price_ = "(CASE WHEN  S.FPrice > 0 THEN S.FPrice ELSE S.Price END)"
                DGVVr.Columns(8).Visible = True
                Currency = Std_Currency
            Else
                Currency = "Nothing"
                DGVVr.Columns(8).Visible = False
            End If

            Dim dt_s As DateTime = DateTime.Parse(sdt)
            Dim stde As String = dt_s.ToString("yyyy-MM-dd")

            Dim dt_e As DateTime = DateTime.Parse(edt)
            Dim etde As String = dt_e.ToString("yyyy-MM-dd")

            'dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/PaidByVouchersupplier/" & DbName & "/" & RegKey & "/" & LoginStore.Replace("/", "^") & "/" & ID & "/" & stde & "/" & etde & "/" & findtype.Replace("/", "^") & "/" & Currency)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Currency") = Currency
            jsonObject("LoginStore") = LoginStore
            jsonObject("CID") = ID.ToString
            jsonObject("sdt") = stde
            jsonObject("edt") = etde
            jsonObject("findString") = findtype

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/PaidByVouchersupplier_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            'Dim A1 As String = "(Select Top(1) D.IDate from TblPurchase As D where D.VNo = S.VNo and D.SID = S.SID) As IDate,"
            'Dim A2 As String = "(Select Top(1) D.Store from TblPurchase As D where D.VNo = S.VNo and D.SID = S.SID) As Store,"
            'Dim A3 As String = "(Select Top(1) D.SName from TblSProfile As D where D.AID = S.SID and rKey = '" & RegKey & "') As CName,"
            'Dim sq As String = "Select " + A1 + A2 + A3 + CSign & "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,SID,Sum(Qty) As Qty,ROUND(SUM((Qty *  " & Price_ & ")),2) as Total,"
            'sq = sq + "SUM(VrPaid) as paidAmt,ROUND(SUM((Qty * " & Price_ & ")) -SUM(VrPaid),2)  as BlcAmt from TblPurchase As S " +
            '    dt_f + " and Qty <> 0 and isCreditPurchase = 1 and isFOC = 0  Group By VNo,SID Order by Max(AID) ASC"

            ''Dim s_ As String = "SName = N'" & sName & "'"
            ''If sid > 0 Then s_ = "AID = '" & sid & "'"
            ''Dim q_ As String = "WITH SupplierInfo AS (SELECT AID FROM TblSProfile WHERE " & s_ & " AND rKey = '" & RegKey & "')," &
            ''    "PurchaseData AS (SELECT  S.VNo,S.SID,MAX(S.IDate) AS IDate,MAX(S.Store) AS Store,SUM(S.Qty) AS Qty,SUM(S.VrPaid) AS paidAmt," &
            ''    "ROUND(SUM(S.Qty * " & Price_ & "), 2) AS Total," &
            ''    "ROUND(SUM(S.Qty * " & Price_ & ") - SUM(S.VrPaid), 2) AS BlcAmt," & CSign & 'CASE WHEN MAX(S.FPrice) > 0 THEN N'EUB' ELSE 'Ks' END AS CSign
            ''" From TblPurchase AS S " & dt_f & ") SELECT  ROW_NUMBER() OVER (ORDER BY VNo ASC) AS Row,P.IDate," &
            ''"P.Store,SProf.SName AS CName,P.CSign,P.VNo,P.SID,P.Qty,P.Total,P.paidAmt,P.BlcAmt FROM PurchaseData AS P LEFT JOIN TblSProfile AS SProf ON" &
            ''" SProf.AID = P.SID AND SProf.rKey = ''  ORDER BY VNo ASC;"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(sq, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            With DGVVr
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "Total"
                    .Columns(6).DataPropertyName = "paidAmt"
                    .Columns(7).DataPropertyName = "BlcAmt"
                    .Columns(8).DataPropertyName = "CSign"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "SID"

                    'Dim R As DataRow = dt.NewRow
                    'Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    'Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    'Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    'Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    'R("VNo") = "Total"
                    'R("Qty") = r1
                    'R("Total") = r2
                    'R("paidAmt") = r4
                    'R("BlcAmt") = r5

                    'dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'lbl_YaAmt.Text = Tp(CStr(r2))
                    'lblTotal.Text = Tp(CStr(r2))
                    'If Std_Currency <> "" Then
                    '    lbl_TotalKs.Text = ""
                    '    .Columns(8).Visible = True
                    'Else
                    '    .Columns(8).Visible = False
                    '    lbl_TotalKs.Text = "Ks"
                    'End If
                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

End Class