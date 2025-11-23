Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCDraft
    Public Shared U As UCDraft
    Dim UC_Sale As UCSale = New UCSale
    Public Shared Dgv_Draft As DataGridView
    Public Shared Dgv_All As DataGridView
    Public Shared Dgv_Item As DataGridView
    Public Shared AddCtrlStd As Boolean
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub

    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'Dim S_SName As String = "Max(Time) As Tim,Max(IDate) As Dt,Max(CID) As S_AID,Max(CName) as CName,Max(OdType) as OdType,"
    'Dim sq As String = "SELECT " & S_SName & "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo,Sum(sQty * (Price - ((Discount * Price) / 100))) as total,"
    'sq = sq & "Sum(sQty) As Qt FROM TblSSaveDraft As S Where rKey = '" & RegKey & "' and Store = N'" & LoginStore &
    '    "' and OdType = '" & val & "' group by VrNo"
    'da = New SqlDataAdapter(sq, conn)
    'da.Fill(ds, "E")
    'dt = ds.Tables("E")
    Public Sub CallDraft(ByVal val As String)
        Try
            'Dim dt As DataTable
            'Dim type As String = val.Replace("+", "§")
            'type = type.Replace("/", "^")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/CallDraft/" & DbName & "/" & type & "/" & LoginStore.Replace("/", "^") & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("type") = val
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/CallDraft_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            Dgv_Draft.DataSource = Nothing
            With Dgv_Draft
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "VrNo"
                    .Columns(2).DataPropertyName = "Dt"
                    .Columns(3).DataPropertyName = "Tim"
                    .Columns(4).DataPropertyName = "Qt"
                    .Columns(5).DataPropertyName = "total"
                    .Columns(6).DataPropertyName = "CName"
                    .Columns(7).DataPropertyName = "S_AID"
                    .Columns(8).DataPropertyName = "OdType"
                    .Columns(7).Visible = False
                    .Columns(8).Visible = False
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    Rpt_Print_Label = cboSearchType.Text
                    Rpt_Print_Dgv = Dgv_Draft
                End If
            End With
        Catch ex As Exception
        End Try
    End Sub

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_Draft_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DGV_AllList.MouseClick
        Try
            If Dgv_Draft.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Draft.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Draft.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Draft.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 0)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DgvMoney()
        If x_VrInPoint = True Then
            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(7).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Public Sub LoadIni()
        CtrlAdd()

        Dgv_Draft.Visible = True
        DGV_AllList.Visible = True
        Dgv_Item.Visible = False

        cboSearchType.SelectedIndex = 0
        CallDraft("0")
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အရောင်းစာရင်းသွင်းရန်", Nothing, New EventHandler(AddressOf SetToSale))
        MenuStrip1.Items.Add("အသေးစိတ် ကြည့်ရန်", Nothing, New EventHandler(AddressOf ViewDetails))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()
        Dgv_All.Rows.Clear()
        Label1.Text = ""
        lblAmount.Text = ""
        Label2.Text = ""
        lblName.Text = ""

        If x_VrInPoint = True Then
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Draft.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Draft.Columns(7).DefaultCellStyle.Format = "N0"
        End If

        If is_ImeiUsed = True Then
            Dgv_All.Columns(9).Visible = True
        Else
            Dgv_All.Columns(9).Visible = False
        End If

        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("ခဏသိမ်း / Preorder")
        cboSearchType.Items.Add("အော်ဒါကောက်")

        cboSearchType.Items.Add("ခဏသိမ်း ကုန်ပစ္စည်းစာရင်း")
        cboSearchType.Items.Add("အော်ဒါ ကုန်ပစ္စည်းစာရင်း")
        cboSearchType.SelectedIndex = 0

        AddHandler Dgv_Draft.MouseClick, AddressOf Dgv_Draft_MouseClick
        DgvMoney()
    End Sub
    Public Sub CtrlAdd()
        AddCtrlStd = True
        Dgv_Draft = Me.DGV_AllList
        Dgv_All = Me.DetailsDgv
        Dgv_Item = Me.DGVStock

        AddHandler Dgv_Draft.MouseClick, AddressOf Dgv_Draft_MouseClick
        'AddHandler Dgv_All.CellContentClick, AddressOf Dgv_All_CellContentClick
    End Sub
    Private Sub UC_P2_Enter(sender As Object, e As EventArgs) Handles Me.Enter
        If AddCtrlStd = False Then
            CtrlAdd()
        End If
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = False AndAlso AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        If AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Public Sub CtrlRemove()
        AddCtrlStd = False
        RemoveHandler Dgv_Draft.MouseClick, AddressOf Dgv_Draft_MouseClick
        'RemoveHandler Dgv_All.CellContentClick, AddressOf Dgv_All_CellContentClick
        Dgv_Draft.Controls.Clear()
        Dgv_All.Controls.Clear()
        Dgv_Item.Controls.Clear()
    End Sub

    'Private Sub Dgv_All_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) ' Handles DataGridView1.CellContentClick
    '    Dim senderGrid = DirectCast(sender, DataGridView)
    '    If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
    '    e.RowIndex >= 0 Then
    '        Dim imei_ As String = Dgv_All.CurrentRow.Cells(9).Value.ToString
    '        Try
    '            Dim b_ As String = Dgv_All.CurrentRow.Cells(10).Value.ToString
    '            'Dim s_ As String = Dgv_All.CurrentRow.Cells(9).Value.ToString
    '            Dim q_ As String = Dgv_All.CurrentRow.Cells(3).Value.ToString
    '            If e.ColumnIndex = 9 Then
    '                If imei_ = "None" Then
    '                    MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
    '                Else
    '                    ImeiClick(b_, q_) ', LoginStore, q_)
    '                End If
    '            End If
    '        Catch ex As Exception
    '            MsgBox("error: " & ex.Message)
    '        End Try
    '    End If
    'End Sub
    'Public Sub ImeiClick(ByVal i_ As String, ByVal pQty As String) ', ByVal S_ As String, ByVal pQty As String)
    '    Try
    '        FrmPurchaseIMEI.isEditType = 3
    '        FrmPurchaseIMEI.lblQty.Text = "Qty: " & pQty
    '        FrmPurchaseIMEI.PurchasedIMEI = i_
    '        FrmPurchaseIMEI.ShowDialog()
    '    Catch ex As Exception
    '        MsgBox("error: " & ex.Message)
    '    End Try
    'End Sub
    Private Sub SetToSale()
        If Dgv_Draft.CurrentRow.Cells(1).Value.ToString <> "" Then
            Dim rDix As Integer = Dgv_Draft.CurrentRow.Index
            Dim VNo_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString

            Dim VNo8_ As String = Dgv_Draft.CurrentRow.Cells(8).Value.ToString
            Dim VNo7_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString

            FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
            UC_Sale.LoadSaleSetting()
            UC_Sale.CallSaveDraft(VNo_, VNo8_, VNo7_)
            UCSaleOut.U.InClr()
            UCSaleOut.U.LoadIni()
            UCSaleOut.U.btnOption.Visible = True
            UCSaleOut.Sl_Type = "Sale"
        Else
            MsgBox("Not aviliable!")
        End If
    End Sub

    Private Sub ViewDetails()
        MenuStrip1.Hide()
        Try
            'LoadAllDraft(" Where VrNo = N'" & Dgv_Draft.CurrentRow.Cells(1).Value.ToString & "' and rKey = '" & RegKey & "'")
            LoadAllDraft(Dgv_Draft.CurrentRow.Cells(1).Value.ToString)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim vno As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
                Dim rtn As String = ""
                Dim Val As String = Dgv_Draft.CurrentRow.Cells(8).Value.ToString

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("rkey") = RegKey
                jsonObjectnew("Val") = Val
                jsonObjectnew("vno") = vno

                jsonObjectnew("isStockQtyNoSale") = is_StockQtyNoSale
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UCDraft_Delete", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Dgv_Draft.Rows.Remove(Dgv_Draft.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                    'Dim Sqlite_Qry As String = responseDictnew("sqlite").ToString
                    'If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub
    '    If Val = "1" Then
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        'TblSSaveDraft (IDate,VrNo,StockName,Qty,BCode,Catg,Discount,Price,Store,Time,CID,Total,CName,rKey,Order
    '        Dim Sq_ As String = "Select BCode,Qty,Store  from TblSSaveDraft Where rKey = '" & RegKey & "' and VrNo = N'" & vno & "' and OdType = '1'"
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        If ds.Tables("E").Rows().Count > 0 Then
    '            For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '                Dim UpdSqlite() As String
    'UpdSqlite = UpdStock(ds.Tables("E").Rows(i).Item("BCode").ToString, ds.Tables("E").Rows(i).Item("Store").ToString, ds.Tables("E").Rows(i).Item("Qty"))
    '                StUpdSqLiteOth = StUpdSqLiteOth & UpdSqlite(1)
    '                off_m = off_m & UpdSqlite(0)
    '                Sqlite_Qry = Sqlite_Qry & UpdSqlite(1)
    '            Next
    '            off_m = off_m & "DELETE From TblSSaveDraft Where VrNo = N'" & vno & "' and rKey = '" & RegKey & "';"
    '            off_m = off_m & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '            If off_m <> "" Then
    '                If CreateTBL(off_m) = True Then
    '                    If Sqlite_Qry <> "" Then CreateTBL_Off(Sqlite_Qry)
    '                    Dgv_Draft.Rows.Remove(Dgv_Draft.CurrentRow)
    '                    MsgBox("Delete Complete")
    '                End If
    '            End If
    '        End If
    '    Else
    '        'Dim Acc_ As String = vno.Replace("+", "§")
    '        'Acc_ = Acc_.Replace("/", "^")
    '        'Dim url_ As String = "http://" & SrvIPAddress & ":8015/api/MiniPosGet/GetDeleteDraft/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & Acc_
    '        'rtn = Api_String(url_)
    '        Dim q_ As String = "DELETE From TblSSaveDraft Where VrNo = N'" + vno + "' and rKey = '" + RegKey + "';"
    '        If CreateTBL(q_) Then
    '            Dgv_Draft.Rows.Remove(Dgv_Draft.CurrentRow)
    '            MsgBox("Delete Complete")
    '        Else
    '            MsgBox("Delete Fail!")
    '        End If
    '    End If
    'Else
    '    Exit Sub
    'End If
    Private Sub UC_PDraft_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGV_AllList)
        DesignDGV(DGVStock)
        DesignDGV(DetailsDgv)
        'btnChat.BackgroundImage = img_Chat

        lblAmount.Text = "0"
        lblName.Text = ""
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    'Private Sub PictureBox1_Click(sender As Object, e As EventArgs)
    '    If l_SellDraft <> "" Then NavigateWebURL(l_SellDraft, l_Browser)
    'End Sub

    Public Sub LoadAllDraft(ByVal nSq As String)
        Try
            Label1.Text = "Ks"
            Label2.Text = "အမည်"
            'Dim dt As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter("SELECT * FROM TblSSaveDraft As S " & nSq & " Order by VrNo", conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/LoadAllDraft/" & DbName & "/" & nSq & "/" & RegKey)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = nSq
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/LoadAllDraft_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            Dim total As Double = 0
            Dgv_All.Rows.Clear()
            If dt.Rows().Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    'BCode,StockName,Qty,
                    Dgv_All.Rows.Add()
                    Dgv_All.Rows(j).DefaultCellStyle.Font = Ft11
                    Dgv_All.Rows(j).Cells(0).Value = j + 1
                    Dgv_All.Rows(j).Cells(1).Value = dt.Rows(j).Item("BCode").ToString
                    Dgv_All.Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
                    Dgv_All.Rows(j).Cells(3).Value = dt.Rows(j).Item("dQty").ToString
                    Dgv_All.Rows(j).Cells(4).Value = dt.Rows(j).Item("dQty").ToString & " x " & dt.Rows(j).Item("DpyPrice").ToString
                    Dgv_All.Rows(j).Cells(5).Value = dt.Rows(j).Item("DpyPrice").ToString

                    Dim DRate As Double = ((dt.Rows(j).Item("DpyPrice") * ChangeNumber(dt.Rows(j).Item("Discount").ToString)) / 100) 'Item("Discount")
                    Dgv_All.Rows(j).Cells(6).Value = DRate * dt.Rows(j).Item("sQty")
                    Dgv_All.Rows(j).Cells(7).Value = CStr(dt.Rows(j).Item("Total") - (DRate * dt.Rows(j).Item("sQty"))) & " ks"
                    Dgv_All.Rows(j).Cells(8).Value = dt.Rows(j).Item("CName").ToString
                    Dgv_All.Rows(j).Cells(9).Value = dt.Rows(j).Item("ExpDate").ToString '
                    Dgv_All.Rows(j).Height = 40
                    total += dt.Rows(j).Item("Total")
                Next
                Dgv_All.Columns(1).Visible = False
                Dgv_All.Columns(2).Width = 280
                lblAmount.Text = Tp(total)
                lblName.Text = dt.Rows(0).Item("CName").ToString

                Rpt_Print_Label = nSq 'cboSearchType.Text
                Rpt_Print_Dgv = Dgv_All
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        Select Case cboSearchType.Text
            Case "ခဏသိမ်း / Preorder"
                Dgv_Draft.Visible = True
                DGV_AllList.Visible = True
                Dgv_Item.Visible = False

                CallDraft("0")
            Case "အော်ဒါကောက်"
                Dgv_Draft.Visible = True
                DGV_AllList.Visible = True
                Dgv_Item.Visible = False
                CallDraft("1")
            'Case "Distribution Order"
            '    Dgv_Draft.Visible = True
            '    DGV_AllList.Visible = True
            '    Dgv_Item.Visible = False
            '    CallDraft("2")
            Case "အော်ဒါ ကုန်ပစ္စည်းစာရင်း"
                Dgv_Draft.Visible = False
                DGV_AllList.Visible = False
                Dgv_Item.Visible = True
                CallDraftByItem("1")
            Case "ခဏသိမ်း ကုန်ပစ္စည်းစာရင်း"
                Dgv_Draft.Visible = False
                DGV_AllList.Visible = False
                Dgv_Item.Visible = True
                CallDraftByItem("0")
        End Select
    End Sub

    'Dim S_SName As String = "StockName,Catg,UName,"
    'Dim Sq As String = "SELECT " + S_SName + "ROW_NUMBER() OVER(ORDER BY S.BCode ASC) AS Row,"
    'Sq = Sq + "sQty,BCode FROM TblSSaveDraft As S Where rKey = '" + RegKey + "' and Store = N'" + LoginStore +
    '"' and OdType = '" + val + "'"
    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'da = New SqlDataAdapter(Sq, conn)
    'da.Fill(ds, "E")
    'dt = ds.Tables("E")
    Public Sub CallDraftByItem(ByVal val As String)
        Try
            'Dim dt As DataTable
            'Dim type As String = val.Replace("+", "§")
            'type = type.Replace("/", "^")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Sale/CallDraftByItem/" & DbName & "/" & type & "/" & LoginStore & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("type") = val
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Sale/CallDraftByItem_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Item
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "BCode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "sQty"
                    .Columns(5).DataPropertyName = "UName"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    Rpt_Print_Label = val 'cboSearchType.Text
                    Rpt_Print_Dgv = Dgv_Item
                End If
            End With
        Catch ex As Exception
        End Try
    End Sub

End Class



