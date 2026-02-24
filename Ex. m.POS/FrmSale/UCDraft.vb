Imports System.Data.SQLite
Imports System.Net
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCDraft
    Public Shared U As UCDraft
    Dim UC_Sale As UCSale = New UCSale
    Public Shared Dgv_Draft As DataGridView
    Public Shared Dgv_All As DataGridView
    Public Shared Dgv_Item As DataGridView
    Public Shared AddCtrlStd As Boolean
    Private d_vrNo As String
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DesignDGV_bg_w(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Public Sub CallDraft(ByVal val As String)
        Try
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
            Dgv_Draft.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    Dgv_Draft.Rows.Add()
                    With dt.Rows(j)
                        Dgv_Draft.Rows(j).Cells(0).Value = .Item("Row").ToString
                        Dgv_Draft.Rows(j).Cells(1).Value = .Item("VrNo").ToString
                        Dgv_Draft.Rows(j).Cells(2).Value = .Item("dt").ToString
                        Dgv_Draft.Rows(j).Cells(3).Value = .Item("Tim").ToString
                        Dgv_Draft.Rows(j).Cells(4).Value = .Item("Qt").ToString
                        Dgv_Draft.Rows(j).Cells(5).Value = .Item("total").ToString
                        Dgv_Draft.Rows(j).Cells(6).Value = .Item("CName").ToString
                        Dgv_Draft.Rows(j).Cells(7).Value = .Item("S_AID").ToString
                        Dgv_Draft.Rows(j).Cells(8).Value = .Item("OdType").ToString

                        If .Item("LinkItem").ToString = "" Then
                            Dgv_Draft.Rows(j).Cells(9).Value = "Sale"
                        Else
                            Dgv_Draft.Rows(j).Cells(9).Value = "Services"
                        End If

                        Dgv_Draft.Rows(j).Cells(10).Value = .Item("LinkItem").ToString
                        Dgv_Draft.Rows(j).Cells(11).Value = .Item("LinkQty").ToString
                        Dgv_Draft.Rows(j).Cells(12).Value = .Item("LinkRemark").ToString
                        Dgv_Draft.Rows(j).Cells(13).Value = .Item("LinkStaff").ToString
                    End With
                Next
                Rpt_Print_Label = cboSearchType.Text
                Rpt_Print_Dgv = Dgv_Draft
            End If

        Catch ex As Exception
        End Try
    End Sub
    Private Sub Dgv_Purchase_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Try
                Dim imei_ As String = Dgv_Draft.CurrentRow.Cells(9).Value.ToString
                Dim v_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
                Dim cName_ As String = Dgv_Draft.CurrentRow.Cells(6).Value.ToString
                Dim cAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString
                Dim i_ As String = Dgv_Draft.CurrentRow.Cells(10).Value.ToString
                Dim q_ As String = Dgv_Draft.CurrentRow.Cells(11).Value.ToString
                If e.ColumnIndex = 9 Then
                    If imei_ = "Sale" And i_ = "" Then
                        MsgBox("လက်ခံပစ္စည်းမရှိပါ။")
                    Else
                        getServiceItem(v_, cName_, cAID_, i_, q_)
                    End If
                End If
            Catch Ex As Exception
                MsgBox(Ex.Message)
            End Try
        End If
    End Sub
    Public Sub getServiceItem(ByVal DrfNo As String, ByVal N_ As String, ByVal id_ As String, ByVal itm As String, ByVal qty As String)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            If itm <> "" Then
                With FrmAddServiceItem
                    .DraftNo = DrfNo
                    .txtCName.Text = N_
                    .CAID = ChangeNumber(id_)
                    LoadCustomer(id_)
                    .SaleDgv.Rows.Clear()
                    Dim Qty_() As String = qty.Split("§")
                    Dim IMEI() As String = itm.Split("§")
                    If IMEI.Count > 0 Then
                        For j As Integer = 0 To IMEI.Count - 2
                            If IMEI(j).ToString <> "" Then
                                .SaleDgv.Rows.Add()
                                .SaleDgv.Rows(j).Cells(0).Value = j + 1
                                .SaleDgv.Rows(j).Cells(1).Value = IMEI(j).ToString
                                .SaleDgv.Rows(j).Cells(2).Value = Qty_(j).ToString
                            End If
                        Next
                    End If
                    .ShowDialog()
                End With
            Else
                MsgBox("Service ပစ္စည်းမရှိပါ")
                Exit Sub
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LoadCustomer(ByVal id_ As String)
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select  AID,CName,PhNo,Address,Town From TblCProfile Where AID = '" & id_ & "' LIMIT 1", con_off)
        da.Fill(ds, "A")
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            FrmAddServiceItem.CPh = ds.Tables("A").Rows(0).Item("PhNo").ToString
            FrmAddServiceItem.CAddress = ds.Tables("A").Rows(0).Item("Address").ToString
        End If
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
        d_vrNo = ""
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
        lblAmount.Text = ""
        Label2.Text = ""
        lblName.Text = ""
        Label3.Visible = False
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
        cboSearchType.Items.Add("အရောင်းဆိုင်ငံ့ / Preorder")
        cboSearchType.Items.Add("အော်ဒါကောက် / Service")
        cboSearchType.Items.Add("အရောင်းဆိုင်ငံ့ စာရင်းများ")
        cboSearchType.Items.Add("အော်ဒါကောက် စာရင်းများ")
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
        AddHandler Dgv_Draft.CellContentClick, AddressOf Dgv_Purchase_CellContentClick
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
        RemoveHandler Dgv_Draft.CellContentClick, AddressOf Dgv_Purchase_CellContentClick
        Dgv_Draft.Controls.Clear()
        Dgv_All.Controls.Clear()
        Dgv_Item.Controls.Clear()
    End Sub
    Private Sub SetToSale()
        If Dgv_Draft.CurrentRow.Cells(1).Value.ToString <> "" Then
            Dim rDix As Integer = Dgv_Draft.CurrentRow.Index
            Dim VNo_ As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
            Dim OdType As String = Dgv_Draft.CurrentRow.Cells(8).Value.ToString
            Dim CAID_ As String = Dgv_Draft.CurrentRow.Cells(7).Value.ToString

            FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
            UC_Sale.LoadSaleSetting()
            UC_Sale.CallSaveDraft(VNo_, OdType, CAID_)
            UCSaleOut.U.InClr()
            UCSaleOut.U.LoadIni()

            FrmDeshboard.Option_Select = "Sale"
            FrmDeshboard.btnOption.Visible = True
        Else
            MsgBox("Not aviliable!")
        End If
    End Sub

    Private Sub ViewDetails()
        MenuStrip1.Hide()
        Try
            LoadAllDraft(Dgv_Draft.CurrentRow.Cells(1).Value.ToString)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        'MenuStrip1.Hide()
        If d_vrNo = "" Then
            MsgBox("Select voucher first!")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                'Dim vno As String = Dgv_Draft.CurrentRow.Cells(1).Value.ToString
                Dim rtn As String = ""
                Dim Val As String = Dgv_Draft.CurrentRow.Cells(8).Value.ToString
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("rkey") = RegKey
                jsonObjectnew("Val") = Val
                jsonObjectnew("vno") = d_vrNo ' vno
                jsonObjectnew("isStockQtyNoSale") = is_StockQtyNoSale
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UCDraft_Delete", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Dgv_Draft.Rows.Remove(Dgv_Draft.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
        End Try
        d_vrNo = ""
    End Sub
    Private Sub UC_PDraft_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGV_AllList)
        DesignDGV(DGVStock)
        DesignDGV(DetailsDgv)
        'btnChat.BackgroundImage = img_Chat

        lblAmount.Text = "0"
        lblName.Text = ""
    End Sub

    Public Sub LoadAllDraft(ByVal nSq As String)
        Try
            Label2.Text = "အမည်"
            Label3.Visible = True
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
            Case "အရောင်းဆိုင်ငံ့ / Preorder" '"အရောင်းဆိုင်းငံ့ / Preorder"
                Dgv_Draft.Visible = True
                DGV_AllList.Visible = True
                Dgv_Item.Visible = False

                CallDraft("0")
            Case "အော်ဒါကောက် / Service" '"အော်ဒါကောက်"
                Dgv_Draft.Visible = True
                DGV_AllList.Visible = True
                Dgv_Item.Visible = False
                CallDraft("1")
            'Case "Distribution Order"
            '    Dgv_Draft.Visible = True
            '    DGV_AllList.Visible = True
            '    Dgv_Item.Visible = False
            '    CallDraft("2")
            Case "အော်ဒါကောက် စာရင်းများ" '"အော်ဒါ ကုန်ပစ္စည်းစာရင်း"
                Dgv_Draft.Visible = False
                DGV_AllList.Visible = False
                Dgv_Item.Visible = True
                CallDraftByItem("1")
            Case "အရောင်းဆိုင်ငံ့ စာရင်းများ" '"အရောင်းဆိုင်းငံ့ ကုန်ပစ္စည်းစာရင်း"
                Dgv_Draft.Visible = False
                DGV_AllList.Visible = False
                Dgv_Item.Visible = True
                CallDraftByItem("0")
        End Select
    End Sub

    Public Sub CallDraftByItem(ByVal val As String)
        Try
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

    Private Sub DGV_AllList_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
        Try
            d_vrNo = DGV_AllList.CurrentRow.Cells(1).Value.ToString
            LoadAllDraft(d_vrNo)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click, Label4.Click
        Dele()
    End Sub

    Private Sub SetToSale_By_VrNo()
        If d_vrNo = "" Then
            MsgBox("Select voucher first!")
            Exit Sub
        End If
        Dim pos As Integer = 0
        For i = 0 To Dgv_Draft.Rows.Count - 1
            If Dgv_Draft.Rows(i).Cells(1).Value.ToString = d_vrNo Then
                pos = i
                Exit For
            End If
        Next
        If pos >= 0 Then
            'Dim VNo_ As String = Dgv_Draft.Rows(pos).Cells(1).Value.ToString
            Dim OdType As String = Dgv_Draft.Rows(pos).Cells(8).Value.ToString
            Dim CAID_ As String = Dgv_Draft.Rows(pos).Cells(7).Value.ToString

            FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
            UC_Sale.LoadSaleSetting()
            UC_Sale.CallSaveDraft(d_vrNo, OdType, CAID_)
            UCSaleOut.U.InClr()
            UCSaleOut.U.LoadIni()

            FrmDeshboard.Option_Select = "Sale"
            FrmDeshboard.btnOption.Visible = True
            d_vrNo = ""
        Else
            MsgBox("No voucher in DGV!")
            Exit Sub
        End If
        'Dim rDix As Integer = Dgv_Draft.CurrentRow.Index


    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click, Label1.Click
        SetToSale_By_VrNo()
    End Sub
End Class



