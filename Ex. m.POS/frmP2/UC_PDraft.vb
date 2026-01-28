Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UC_PDraft
    Public Shared U As UC_PDraft
    Dim UC_Purchase As UC_P2 = New UC_P2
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
    'Dim q_ As String = "CASE WHEN Max(SelectedCurrency) != '' THEN Max(SelectedCurrency) ELSE 'Ks' END AS Cry"
    'Dim S_SName As String = "Max(Time) As Tim,Max(IDate) As Dt,Max(SID) As S_AID,Max(SName) as CName,"
    'Dim sq As String = "SELECT " & S_SName & "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo," &
    '    "Sum(Qty * (BPrice - ((BDisPer * BDisPer) / 100))) as total," & q_ & ","
    'sq = sq & "Sum(Qty) As Qt FROM TblPSaveDraft As S Where rKey = '" & RegKey & "' and Station = N'" & LoginStore &
    '    "' group by VrNo"
    'da = New SqlDataAdapter(sq, conn)
    'da.Fill(ds, "E")
    'dt = ds.Tables("E")
    Public Sub CallDraft()
        Try
            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/CallDraft/" & DbName & "/" & RegKey & "/" & LoginStore.Replace("/", "^"))

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Purchase/CallDraft_2", jsonToSend)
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
                    .Columns(7).Visible = False
                    .Columns(8).DataPropertyName = "Cry"

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Rpt_Print_Label = cboSearchType.Text
            Rpt_Print_Dgv = Dgv_Draft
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
    Private Sub DgvMoneyColumn()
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
        DgvMoneyColumn()
        Dgv_Draft.Visible = True
        Dgv_All.Visible = True
        Dgv_Item.Visible = False

        cboSearchType.SelectedIndex = 0

        CallDraft()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အဝယ်စာရင်းသွင်းရန်", Nothing, New EventHandler(AddressOf SetToSale))
        MenuStrip1.Items.Add("အသေးစိတ် ကြည့်ရန်", Nothing, New EventHandler(AddressOf ViewDetails))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()
        Dgv_All.Rows.Clear()
        Label1.Text = ""
        lblAmount.Text = ""
        Label2.Text = ""
        lblName.Text = ""

        If Currency_Rate > 0 Then
            If Std_Currency = "" Then
                Dgv_Draft.Columns(8).Visible = False
            Else
                Dgv_Draft.Columns(8).Visible = True
            End If
        Else
            Dgv_Draft.Columns(8).Visible = False
        End If
        If x_VrInPoint = True Then
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Draft.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Draft.Columns(7).DefaultCellStyle.Format = "N0"
        End If
        If is_ImeiUsed = True Then
            Dgv_All.Columns(9).Visible = True
            Dgv_All.Columns(10).Visible = True
        Else
            Dgv_All.Columns(9).Visible = False
            Dgv_All.Columns(10).Visible = False
        End If
        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("အဝယ်ဆိုင်းငံ့ / Preorder")
        cboSearchType.Items.Add("အဝယ်ဆိုင်းငံ့ ကုန်ပစ္စည်းစာရင်း")
        cboSearchType.SelectedIndex = 0
    End Sub
    Public Sub CtrlAdd()
        AddCtrlStd = True

        Dgv_Draft = Me.DGV_AllList
        Dgv_All = Me.DetailsDgv
        Dgv_Item = Me.DGVStock

        AddHandler Dgv_Draft.MouseClick, AddressOf Dgv_Draft_MouseClick
        AddHandler Dgv_All.CellContentClick, AddressOf Dgv_All_CellContentClick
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
        RemoveHandler Dgv_All.CellContentClick, AddressOf Dgv_All_CellContentClick
        Dgv_Draft.Controls.Clear()
        Dgv_All.Controls.Clear()
        Dgv_Item.Controls.Clear()

    End Sub
    Private Sub Dgv_All_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) ' Handles DataGridView1.CellContentClick
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Dim imei_ As String = Dgv_All.CurrentRow.Cells(9).Value.ToString
            Try
                Dim b_ As String = Dgv_All.CurrentRow.Cells(10).Value.ToString
                'Dim s_ As String = Dgv_All.CurrentRow.Cells(9).Value.ToString
                Dim q_ As String = Dgv_All.CurrentRow.Cells(3).Value.ToString
                If e.ColumnIndex = 9 Then
                    If imei_ = "None" Then
                        MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ImeiClick(b_, q_) ', LoginStore, q_)
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
    Public Sub ImeiClick(ByVal i_ As String, ByVal pQty As String) ', ByVal S_ As String, ByVal pQty As String)
        Try
            FrmPurchaseIMEI.isEditType = 3
            FrmPurchaseIMEI.lblQty.Text = "Qty: " & pQty
            FrmPurchaseIMEI.PurchasedIMEI = i_
            FrmPurchaseIMEI.ShowDialog()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub SetToSale()
        If DGV_AllList.CurrentRow.Cells(1).Value.ToString <> "" Then
            FrmDeshboard.UCFormPanel(UC_Purchase, FrmDeshboard.Panel_Main)
            UC_Purchase.LoadIni()
            UC_Purchase.CallSaveDraft(DGV_AllList.CurrentRow.Cells(1).Value.ToString, DGV_AllList.CurrentRow.Cells(8).Value.ToString)
            'UC_POut2.U.OthClick(True)
            UC_POut2.btn_Purchase.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
            UC_POut2.U.InClr()
            UC_POut2.U.IniLoad()
            FrmDeshboard.Option_Select = "Purchase"
            FrmDeshboard.btnOption.Visible = True
        Else
            MsgBox("Not aviliable!")
        End If
    End Sub
    Private Sub ViewDetails()
        MenuStrip1.Hide()
        Try
            'LoadAllDraft(" Where VrNo = N'" & Dgv_Draft.CurrentRow.Cells(1).Value.ToString & "' and rKey = '" & RegKey & "'")
            LoadAllDraft(RegKey, Dgv_Draft.CurrentRow.Cells(1).Value.ToString)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Vno As String = (DGV_AllList.CurrentRow.Cells(1).Value.ToString)
                Dim std As Boolean ' = PostMethodToAPISimple("http://" & ApiUrl & "/api/Purchase/DeleteCallSaveDraft/" & DbName & "/" & RegKey & "/" & Vno)
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("vrNo") = Vno
                Dim jsonToSend As String = jsonObject.ToString()
                Dim api As ApiResult = PostJsonToApi_DT("Purchase/DeleteCallSaveDraft_2", jsonToSend)
                If api.Success Then
                    If api.val_1 = "0" Then
                        std = True
                    Else
                        std = False
                    End If
                Else
                    std = False
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If

                If std = True Then
                    DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                    MsgBox("Delete Complete")
                Else
                    MsgBox("Delete Fail!")
                End If
            Else
                Exit Sub
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub UC_PDraft2_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGV_AllList)
        DesignDGV(DetailsDgv)
        DesignDGV(DGVStock)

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
    'Public Sub LoadAllDraft(ByVal nSq As String)
    '    Try
    '        Label2.Text = "အမည်"
    '        Dim dt As DataTable
    '        Dim q_ As String = ",CASE WHEN SelectedCurrency != '' THEN SelectedCurrency ELSE 'Ks' END AS Cry"
    '        Dim i_ As String = ",CASE WHEN IMEI_List != '' THEN 'IMEI' ELSE 'None' END AS im_"
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter("SELECT IMEI_List,Barcode,StockName,Qty,BPrice,BDis,SName" & q_ & i_ & " FROM TblPSaveDraft As S " & nSq & " Order by VrNo", conn)
    '        da.Fill(ds, "E")
    '        dt = ds.Tables("E")
    '        Dim total As Double = 0
    '        If dt.Rows().Count > 0 Then
    '            Dgv_All.Rows.Clear()
    '            If dt.Rows().Count > 0 Then
    '                For j = 0 To dt.Rows.Count - 1
    '                    'BCode,StockName,Qty,
    '                    Dgv_All.Rows.Add()
    '                    Dgv_All.Rows(j).DefaultCellStyle.Font = Ft11
    '                    Dgv_All.Rows(j).Cells(0).Value = j + 1
    '                    Dgv_All.Rows(j).Cells(1).Value = dt.Rows(j).Item("Barcode").ToString
    '                    Dgv_All.Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
    '                    Dgv_All.Rows(j).Cells(3).Value = dt.Rows(j).Item("Qty").ToString

    '                    Dgv_All.Rows(j).Cells(4).Value = dt.Rows(j).Item("Qty").ToString & " " &
    '                        dt.Rows(j).Item("SName").ToString & " x " & dt.Rows(j).Item("BPrice").ToString & " " &
    '                        dt.Rows(j).Item("Cry").ToString
    '                    Dgv_All.Rows(j).Cells(5).Value = dt.Rows(j).Item("BPrice").ToString

    '                    Dim DRate As Double = ((ds.Tables("E").Rows(j).Item("BPrice") * ChangeNumber(ds.Tables("E").Rows(j).Item("BDis").ToString)) / 100) 'Item("Discount")
    '                    Dgv_All.Rows(j).Cells(6).Value = DRate * ds.Tables("E").Rows(j).Item("Qty")
    '                    Dgv_All.Rows(j).Cells(7).Value = CStr((ds.Tables("E").Rows(j).Item("Qty") * dt.Rows(j).Item("BPrice")) - (DRate * ds.Tables("E").Rows(j).Item("Qty"))) & " " & dt.Rows(j).Item("Cry").ToString

    '                    Dgv_All.Rows(j).Cells(8).Value = dt.Rows(j).Item("SName").ToString

    '                    Dgv_All.Rows(j).Cells(9).Value = dt.Rows(j).Item("im_").ToString
    '                    Dgv_All.Rows(j).Cells(10).Value = dt.Rows(j).Item("IMEI_List").ToString
    '                    Dgv_All.Rows(j).Height = 40

    '                    total += (ds.Tables("E").Rows(j).Item("Qty") * dt.Rows(j).Item("BPrice"))
    '                Next
    '                Dgv_All.Columns(1).Visible = False
    '                Dgv_All.Columns(2).Width = 280
    '                lblAmount.Text = Tp(total)
    '                lblName.Text = dt.Rows(0).Item("SName").ToString
    '                Label1.Text = dt.Rows(0).Item("Cry").ToString
    '            End If
    '        End If
    '    Catch ex As Exception
    '    End Try
    'End Sub
    Public Sub LoadAllDraft(ByVal rkey As String, ByVal Vno As String)
        Try
            Label2.Text = "အမည်"
            'Dim dt As DataTable
            'Dim no As String = Vno.Replace("/", "^")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/LoadAllDraft/" & DbName & "/" & rkey & "/" & no)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Vno") = Vno
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Purchase/LoadAllDraft_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            Dim total As Double = 0
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dgv_All.Rows.Clear()

                For j = 0 To dt.Rows.Count - 1
                    'BCode,StockName,Qty,
                    Dgv_All.Rows.Add()
                    Dgv_All.Rows(j).DefaultCellStyle.Font = Ft11
                    Dgv_All.Rows(j).Cells(0).Value = j + 1
                    Dgv_All.Rows(j).Cells(1).Value = dt.Rows(j).Item("Barcode").ToString
                    Dgv_All.Rows(j).Cells(2).Value = dt.Rows(j).Item("StockName").ToString
                    Dgv_All.Rows(j).Cells(3).Value = dt.Rows(j).Item("Qty").ToString

                    Dgv_All.Rows(j).Cells(4).Value = dt.Rows(j).Item("Qty").ToString & " " &
                            dt.Rows(j).Item("SName").ToString & " x " & dt.Rows(j).Item("BPrice").ToString & " " &
                            dt.Rows(j).Item("Cry").ToString
                    Dgv_All.Rows(j).Cells(5).Value = dt.Rows(j).Item("BPrice").ToString

                    Dim DRate As Double = ((dt.Rows(j).Item("BPrice") * ChangeNumber(dt.Rows(j).Item("BDis").ToString)) / 100) 'Item("Discount")
                    Dgv_All.Rows(j).Cells(6).Value = DRate * dt.Rows(j).Item("Qty")
                    Dgv_All.Rows(j).Cells(7).Value = CStr((dt.Rows(j).Item("Qty") * dt.Rows(j).Item("BPrice")) - (DRate * dt.Rows(j).Item("Qty"))) & " " & dt.Rows(j).Item("Cry").ToString

                    Dgv_All.Rows(j).Cells(8).Value = dt.Rows(j).Item("SName").ToString

                    Dgv_All.Rows(j).Cells(9).Value = dt.Rows(j).Item("im_").ToString
                    Dgv_All.Rows(j).Cells(10).Value = dt.Rows(j).Item("IMEI_List").ToString
                    Dgv_All.Rows(j).Height = 40

                    total += (dt.Rows(j).Item("Qty") * dt.Rows(j).Item("BPrice"))
                Next
                Dgv_All.Columns(1).Visible = False
                Dgv_All.Columns(2).Width = 280
                lblAmount.Text = Tp(total)
                lblName.Text = dt.Rows(0).Item("SName").ToString
                Label1.Text = dt.Rows(0).Item("Cry").ToString
            End If
            Rpt_Print_Label = cboSearchType.Text
            Rpt_Print_Dgv = Dgv_All
        Catch ex As Exception
        End Try
    End Sub
    Private Sub cboSearchType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSearchType.DropDownClosed
        Select Case cboSearchType.Text
            Case "အဝယ်ဆိုင်းငံ့ / Preorder"
                Dgv_Draft.Visible = True
                DGV_AllList.Visible = True
                Dgv_Item.Visible = False
                CallDraft()
                'FrmPDraftOption.Do_Dgv = "All"

            Case "အဝယ်ဆိုင်းငံ့ ကုန်ပစ္စည်းစာရင်း"
                Dgv_Draft.Visible = False
                DGV_AllList.Visible = False
                Dgv_Item.Visible = True
                CallDraftByItem()
                'FrmPDraftOption.Do_Dgv = "Details"
        End Select
    End Sub
    Public Sub CallDraftByItem()
        Try
            'Dim dt As DataTable
            'Dim S_SName As String = "StockName,Catg,UName,"
            'Dim Sq As String = "SELECT " + S_SName + "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,"
            'Sq = Sq + "Qty,Barcode,(Qty * BPrice) As Total FROM TblPSaveDraft As S Where rKey = '" +
            '    RegKey + "' and Station = N'" + LoginStore + "'"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Purchase/CallDraftByItem/" & DbName & "/" & RegKey & "/" & LoginStore.Replace("/", "^"))

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Purchase/CallDraftByItem_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Item
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "UName"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Rpt_Print_Label = cboSearchType.Text
            Rpt_Print_Dgv = Dgv_Item
        Catch ex As Exception
        End Try
    End Sub
End Class



