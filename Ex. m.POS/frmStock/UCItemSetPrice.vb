Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCItemSetPrice
    Public Shared U As UCItemSetPrice
    Public Shared Dgv_Row As DataGridView
    Private isUpdatingPrice As Boolean = False
    Public Shared grpUpdatePriceData, DoType, SerchData, FindStore As String
    Dim sAID As Integer
    Dim CrStd_, Barcode_, StockName_, Store_ As String
    'Dim isByOne As Boolean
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
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub
    Public Sub LoadIni()
        'If isOwnerAccount(RegAcNo) = False Then
        '    lblAll.Visible = False
        '    btnAll.Visible = False
        'Else
        '    lblAll.Visible = True
        '    btnAll.Visible = True
        'End If

        Dgv_Row = Me.DgvRow
        grpUpdatePriceData = ""
        DoType = ""
        SerchData = ""
        FindStore = ""
        SalePrice_3_UI(True)
        SalePrice_2_UI(True)
        Select Case St_NumSalePrice
            Case 1 'လက်လီ တစ်ခုပဲသုံး
                SalePrice_3_UI(False)
                SalePrice_2_UI(False)
            Case 2 'လက်လီ / လက်ကား ၂ ခုပဲသုံး
                SalePrice_3_UI(False)
        End Select
        Ctrl_Add()
        txtClrs()
    End Sub
    Private Sub Ctrl_Add()
        RemoveHandler Dgv_Row.CellFormatting, AddressOf Dgv_His2_CellFormatting
        RemoveHandler Dgv_Row.CellClick, AddressOf Dgv_His2_CellClick

        AddHandler Dgv_Row.CellFormatting, AddressOf Dgv_His2_CellFormatting
        AddHandler Dgv_Row.CellClick, AddressOf Dgv_His2_CellClick

        AddPriceHandler(txtSPrice1_U1_Per, txtSPrice1_U1_Amt, lblSaleU1_PPrice)
        AddPriceHandler(txtSPrice2_U1_Per, txtSPrice2_U1_Amt, lblSaleU1_PPrice)
        AddPriceHandler(txtSPrice3_U1_Per, txtSPrice3_U1_Amt, lblSaleU1_PPrice)

        AddPriceHandler(txtSPrice1_U2_Per, txtSPrice1_U2_Amt, lblSaleU2_PPrice)
        AddPriceHandler(txtSPrice2_U2_Per, txtSPrice2_U2_Amt, lblSaleU2_PPrice)
        AddPriceHandler(txtSPrice3_U2_Per, txtSPrice3_U2_Amt, lblSaleU2_PPrice)

        AddPriceHandler(txtSPrice1_U3_Per, txtSPrice1_U3_Amt, lblSaleU3_PPrice)
        AddPriceHandler(txtSPrice2_U3_Per, txtSPrice2_U3_Amt, lblSaleU3_PPrice)
        AddPriceHandler(txtSPrice3_U3_Per, txtSPrice3_U3_Amt, lblSaleU3_PPrice)
    End Sub
    Private Sub SalePrice_3_UI(ByVal v As Boolean)
        Label15.Visible = v
        txtSPrice3_U1_Per.Visible = v
        txtSPrice3_U1_Amt.Visible = v
        lblKsSale3_U1.Visible = v

        Label17.Visible = v
        txtSPrice3_U2_Per.Visible = v
        txtSPrice3_U2_Amt.Visible = v
        lblKsSale3_U2.Visible = v

        Label6.Visible = v
        txtSPrice3_U3_Per.Visible = v
        txtSPrice3_U3_Amt.Visible = v
        lblKsSale3_U3.Visible = v
    End Sub
    Private Sub SalePrice_2_UI(ByVal v As Boolean)
        Label13.Visible = v
        txtSPrice2_U1_Per.Visible = v
        txtSPrice2_U1_Amt.Visible = v
        lblKsSale2_U1.Visible = v

        Label19.Visible = v
        txtSPrice2_U2_Per.Visible = v
        txtSPrice2_U2_Amt.Visible = v
        lblKsSale2_U2.Visible = v

        Label26.Visible = v
        txtSPrice2_U3_Per.Visible = v
        txtSPrice2_U3_Amt.Visible = v
        lblKsSale2_U3.Visible = v
    End Sub

    Private Sub SaleUnit_3_UI(ByVal v As Boolean)
        lblSaleU3.Visible = v
        Label32.Visible = v
        lblSaleU3_PPrice.Visible = v
        lblKsPurchaeU3.Visible = v
        Label30.Visible = v
        txtSPrice1_U3_Per.Visible = v
        txtSPrice1_U3_Amt.Visible = v
        lblKsSale1_U3.Visible = v
        Label26.Visible = v
        txtSPrice2_U3_Per.Visible = v
        txtSPrice2_U3_Amt.Visible = v
        lblKsSale2_U3.Visible = v
        Label6.Visible = v
        txtSPrice3_U3_Per.Visible = v
        txtSPrice3_U3_Amt.Visible = v
        lblKsSale3_U3.Visible = v
    End Sub
    Private Sub SaleUnit_2_UI(ByVal v As Boolean)
        lblSaleU2.Visible = v
        Label25.Visible = v
        lblSaleU2_PPrice.Visible = v
        lblKsPurchaeU2.Visible = v
        Label23.Visible = v
        txtSPrice1_U2_Per.Visible = v
        txtSPrice1_U2_Amt.Visible = v
        lblKsSale1_U2.Visible = v
        Label19.Visible = v
        txtSPrice2_U2_Per.Visible = v
        txtSPrice2_U2_Amt.Visible = v
        lblKsSale2_U2.Visible = v
        Label17.Visible = v
        txtSPrice3_U2_Per.Visible = v
        txtSPrice3_U2_Amt.Visible = v
        lblKsSale3_U2.Visible = v
    End Sub
    Private Sub txtClrs()
        lblSaleU1_PPrice.Text = "0"
        txtSPrice1_U1_Per.Text = "0"
        txtSPrice1_U1_Amt.Text = "0"

        txtSPrice1_U2_Per.Text = "0"
        txtSPrice1_U2_Amt.Text = "0"

        txtSPrice1_U3_Per.Text = "0"
        txtSPrice1_U3_Amt.Text = "0"
        '+++++++++++++++
        lblSaleU2_PPrice.Text = "0"
        txtSPrice2_U1_Per.Text = "0"
        txtSPrice2_U1_Amt.Text = "0"

        txtSPrice2_U2_Per.Text = "0"
        txtSPrice2_U2_Amt.Text = "0"

        txtSPrice2_U3_Per.Text = "0"
        txtSPrice2_U3_Amt.Text = "0"
        '+++++++++++++++
        lblSaleU3_PPrice.Text = "0"
        txtSPrice3_U1_Per.Text = "0"
        txtSPrice3_U1_Amt.Text = "0"

        txtSPrice3_U2_Per.Text = "0"
        txtSPrice3_U2_Amt.Text = "0"

        txtSPrice3_U3_Per.Text = "0"
        txtSPrice3_U3_Amt.Text = "0"

        chkActionAllStore.Checked = False

        sAID = 0
        Barcode_ = ""
        StockName_ = ""
        Store_ = ""
        CrStd_ = ""
    End Sub
    Private Sub UCItemSetPrice_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvRow)
    End Sub

    'Private Sub Find_SaleUnit_PPrice(ByVal v1 As String)
    '    Try
    '        DgvPriceByPer.Rows.Clear()
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SQLiteDataAdapter
    '        da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & v1 & "' LIMIT 1", con_off)
    '        da.Fill(ds, "A")
    '        If ds.Tables("A").Rows().Count > 0 Then
    '            With ds.Tables("A").Rows(0)
    '                With DgvPriceByPer
    '                    .Rows.Add()
    '                    .Rows(0).Cells(0).Value = ds.Tables("A").Rows(0).Item("u1Name")
    '                    .Rows(0).Height = 38
    '                    .Rows(0).Cells(0).ReadOnly = True
    '                    .Rows(0).Cells(1).ReadOnly = False
    '                    .Rows(0).Cells(2).ReadOnly = False
    '                    .Rows(0).Cells(3).ReadOnly = False
    '                    .Rows(0).Cells(4).ReadOnly = True

    '                    .Rows.Add()
    '                    .Rows(1).Cells(0).Value = ds.Tables("A").Rows(0).Item("u2Name")
    '                    .Rows(1).Height = 38
    '                    .Rows(1).Cells(0).ReadOnly = True
    '                    .Rows(1).Cells(1).ReadOnly = False
    '                    .Rows(1).Cells(2).ReadOnly = False
    '                    .Rows(1).Cells(3).ReadOnly = False
    '                    .Rows(1).Cells(4).ReadOnly = True
    '                    If ds.Tables("A").Rows(0).Item("u2Name").ToString = "" Then .Rows(1).Visible = False

    '                    .Rows.Add()
    '                    .Rows(2).Cells(0).Value = ds.Tables("A").Rows(0).Item("u3Name")
    '                    .Rows(2).Height = 38
    '                    .Rows(2).Cells(0).ReadOnly = True
    '                    .Rows(2).Cells(1).ReadOnly = False
    '                    .Rows(2).Cells(2).ReadOnly = False
    '                    .Rows(2).Cells(3).ReadOnly = False
    '                    .Rows(2).Cells(4).ReadOnly = True
    '                    If ds.Tables("A").Rows(0).Item("u3Name").ToString = "" Then .Rows(2).Visible = False

    '                    .Rows.Add()
    '                    .Rows(3).Cells(0).Value = ds.Tables("A").Rows(0).Item("u4Name")
    '                    .Rows(3).Height = 38
    '                    .Rows(3).Cells(0).ReadOnly = True
    '                    .Rows(3).Cells(1).ReadOnly = False
    '                    .Rows(3).Cells(2).ReadOnly = False
    '                    .Rows(3).Cells(3).ReadOnly = False
    '                    .Rows(3).Cells(4).ReadOnly = True
    '                    If ds.Tables("A").Rows(0).Item("u4Name").ToString = "" Then .Rows(3).Visible = False
    '                End With
    '            End With

    '        Else
    '            DgvPriceByPer.Rows.Clear()
    '        End If

    '    Catch ex As Exception
    '        MsgBox("Error : " & ex.Message)
    '    End Try
    'End Sub


    'Private Sub EditByAllPercent(ByVal isAll As Integer)
    '    If chkDoActionByPPrice.Checked = False Then
    '        MsgBox("Check      ရာခိုင်နှုန်းဖြင့် သတ်မှတ်မည်!")
    '        Exit Sub
    '    End If
    '    If cboDoType.Text = "" Or CboSerch.Text = "" Then
    '        MsgBox("ရှာဖွေပုံစံမရှိပါ, ပြန်လည်ရှာဖွေပါ။")
    '        Exit Sub
    '    End If

    '    Dim upd As String = ""
    '    Dim jsonObjectnew As New JObject()
    '    jsonObjectnew("rkey") = RegKey
    '    jsonObjectnew("DoType") = cboDoType.Text
    '    jsonObjectnew("CboSerch") = CboSerch.Text
    '    jsonObjectnew("RegAcNo") = RegAcNo
    '    jsonObjectnew("isAll") = isAll
    '    With DgvPriceByPer
    '        jsonObjectnew("SPrice1") = ChangeNumber(.Rows(0).Cells(1).Value.ToString).ToString
    '        jsonObjectnew("SPrice2") = ChangeNumber(.Rows(0).Cells(2).Value.ToString).ToString
    '        jsonObjectnew("SPrice3") = ChangeNumber(.Rows(0).Cells(3).Value.ToString).ToString

    '        jsonObjectnew("Su2Price1") = ChangeNumber(.Rows(1).Cells(1).Value.ToString).ToString
    '        jsonObjectnew("Su2Price2") = ChangeNumber(.Rows(1).Cells(2).Value.ToString).ToString
    '        jsonObjectnew("Su2Price3") = ChangeNumber(.Rows(1).Cells(3).Value.ToString).ToString

    '        jsonObjectnew("Su3Price1") = ChangeNumber(.Rows(2).Cells(1).Value.ToString).ToString
    '        jsonObjectnew("Su3Price2") = ChangeNumber(.Rows(2).Cells(2).Value.ToString).ToString
    '        jsonObjectnew("Su3Price3") = ChangeNumber(.Rows(2).Cells(3).Value.ToString).ToString

    '        jsonObjectnew("Su4Price1") = ChangeNumber(.Rows(3).Cells(1).Value.ToString).ToString
    '        jsonObjectnew("Su4Price2") = ChangeNumber(.Rows(3).Cells(2).Value.ToString).ToString
    '        jsonObjectnew("Su4Price3") = ChangeNumber(.Rows(3).Cells(3).Value.ToString).ToString
    '    End With

    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchaseListByPer", jsonToSendnew)
    '    If responseDictnew.ContainsKey("message") Then
    '        If responseDictnew("std") = 0 Then
    '            'Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
    '            'CreateTBL_Off(upd_SLite)
    '        End If
    '        MsgBox(responseDictnew("message").ToString)
    '    End If

    '    Dgv_Row.Rows.Clear()
    '    DgvPrice.Rows.Clear()
    '    DgvPriceByPer.Rows.Clear()

    '    sAID = 0
    '    isByOne = False
    'End Sub

    'Private Sub EditByAll(ByVal isAll As Integer)
    '    If chkDoAction.Checked = False Then
    '        MsgBox("Check confirm!")
    '        Exit Sub
    '    End If
    '    If cboDoType.Text = "" Or CboSerch.Text = "" Then
    '        MsgBox("ရှာဖွေပုံစံမရှိပါ, ပြန်လည်ရှာဖွေပါ။")
    '        Exit Sub
    '    End If
    '    Dim UpDownAmt As Double = ChangeNumber(txtAmount.Text).ToString()
    '    If UpDownAmt = 0 Then
    '        MsgBox("Empty Amount!")
    '        Exit Sub
    '    End If
    '    Dim upd As String = ""
    '    Dim jsonObjectnew As New JObject()
    '    jsonObjectnew("rkey") = RegKey
    '    Dim Act As String = "Amt"
    '    If ChkPercent.Checked Then Act = "%"
    '    jsonObjectnew("Action") = Act
    '    jsonObjectnew("Amount") = ChangeNumber(txtAmount.Text).ToString
    '    jsonObjectnew("DoType") = cboDoType.Text
    '    jsonObjectnew("CboSerch") = CboSerch.Text
    '    jsonObjectnew("isAll") = isAll
    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchase_ByList", jsonToSendnew)
    '    If responseDictnew.ContainsKey("message") Then
    '        If responseDictnew("std") = 0 Then
    '            'Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
    '            'CreateTBL_Off(upd_SLite)
    '        End If
    '        MsgBox(responseDictnew("message").ToString)
    '    End If

    '    ChkPercent.Checked = False
    '    txtAmount.Text = "0"
    '    Dgv_Row.Rows.Clear()
    '    DgvPrice.Rows.Clear()
    '    sAID = 0
    '    isByOne = False
    'End Sub
    'Private Async Sub DeleteStock()
    '    Try
    '        Dim b_ As String = Dgv_Row.Rows(0).Cells(2).Value.ToString
    '        Dim s_ As String = Dgv_Row.Rows(0).Cells(3).Value.ToString

    '        Dim d2 As Integer = MessageBox.Show("Barcode: " & b_ & ", Stock Name: " & s_ & " ကိုဖျက်မည်", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 <> 6 Then
    '            Exit Sub
    '        End If
    '        Dim rtn As String = ""
    '        Dim jsonObject As New JObject()
    '        jsonObject("Rkey") = RegKey
    '        jsonObject("bcode") = b_
    '        jsonObject("store") = Dgv_Row.Rows(0).Cells(1).Value.ToString
    '        jsonObject("user") = RegAcNo
    '        'jsonObject("isconver") = isConvert
    '        jsonObject("stkname") = s_
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        'Dim dt As DataTable
    '        Dim api As ApiResult = Await PostJsonToApi_DT("Stock/sp_DeleteConversionItemdt_2", jsonToSend)
    '        If api.Success Then
    '            rtn = api.val_1
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If
    '        If rtn = "Success" Then
    '            MsgBox("Delete Complete!")
    '            Dgv_Row.Rows.Remove(Dgv_Row.CurrentRow)
    '        Else
    '            MsgBox(rtn)
    '        End If
    '    Catch Ex As Exception
    '        MsgBox(Ex.Message)
    '    End Try
    'End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FrmFindSetPrice2.ShowDialog()
    End Sub

    Private Sub txtSPrice1_U1_Per_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice1_U1_Per.TextChanged
        Try
            Dim BPrice As Double = ChangeNumber(lblSaleU1_PPrice.Text)
            Dim U_Per As Double = ChangeNumber(txtSPrice1_U1_Per.Text)
            Dim dAmt As Double = (BPrice * U_Per) / 100
            txtSPrice1_U1_Amt.Text = Tp(dAmt + BPrice)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    'Private Sub txtSPrice1_U1_Per_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice1_U1_Per.TextChanged
    '    If isUpdatingPrice Then Exit Sub
    '    Try
    '        isUpdatingPrice = True
    '        Dim BPrice As Double = ChangeNumber(lblSaleU1_PPrice.Text)
    '        Dim U_Per As Double = ChangeNumber(txtSPrice1_U1_Per.Text)

    '        Dim SaleAmt As Double = BPrice + ((BPrice * U_Per) / 100)
    '        txtSPrice1_U1_Amt.Text = Tp(SaleAmt)
    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message)
    '    Finally
    '        isUpdatingPrice = False
    '    End Try
    'End Sub
    'Private Sub txtSPrice1_U1_Amt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSPrice1_U1_Amt.KeyDown

    '    If e.KeyCode <> Keys.Enter Then Exit Sub

    '    Try
    '        isUpdatingPrice = True

    '        Dim BPrice As Double = ChangeNumber(lblSaleU1_PPrice.Text)
    '        Dim SaleAmt As Double = ChangeNumber(txtSPrice1_U1_Amt.Text)

    '        If BPrice <= 0 Then
    '            txtSPrice1_U1_Per.Text = "0"
    '            Exit Sub
    '        End If

    '        Dim U_Per As Double = ((SaleAmt - BPrice) / BPrice) * 100

    '        txtSPrice1_U1_Per.Text = Tp(U_Per)

    '        e.SuppressKeyPress = True

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message)
    '    Finally
    '        isUpdatingPrice = False
    '    End Try

    'End Sub
    Private Sub AddPriceHandler(perBox As TextBox, amtBox As TextBox, baseLabel As Label)

        perBox.Tag = New Object() {amtBox, baseLabel}
        amtBox.Tag = New Object() {perBox, baseLabel}

        RemoveHandler perBox.TextChanged, AddressOf PricePercent_TextChanged
        RemoveHandler amtBox.Leave, AddressOf PriceAmount_Leave

        AddHandler perBox.TextChanged, AddressOf PricePercent_TextChanged
        AddHandler amtBox.Leave, AddressOf PriceAmount_Leave

    End Sub
    Private Sub PricePercent_TextChanged(sender As Object, e As EventArgs)
        If isUpdatingPrice Then Exit Sub

        Try
            isUpdatingPrice = True

            Dim perBox As TextBox = DirectCast(sender, TextBox)
            'If perBox.Text = "0" Then Exit Sub
            Dim Per_ As Double = ChangeNumber(perBox.Text)
            If Per_ = 0 Then Exit Sub

            Dim arr As Object() = DirectCast(perBox.Tag, Object())

            Dim amtBox As TextBox = DirectCast(arr(0), TextBox)
            Dim baseLabel As Label = DirectCast(arr(1), Label)

            Dim BPrice As Double = ChangeNumber(baseLabel.Text)
            Dim Per As Double = ChangeNumber(perBox.Text)

            Dim SaleAmt As Double = BPrice + ((BPrice * Per) / 100)

            amtBox.Text = Tp(SaleAmt)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            isUpdatingPrice = False
        End Try

    End Sub
    Private Sub PriceAmount_Leave(sender As Object, e As EventArgs)
        If isUpdatingPrice Then Exit Sub
        Try
            isUpdatingPrice = True
            Dim amtBox As TextBox = DirectCast(sender, TextBox)
            Dim arr As Object() = DirectCast(amtBox.Tag, Object())
            Dim Per_ As Double = ChangeNumber(amtBox.Text)
            If Per_ = 0 Then Exit Sub
            Dim perBox As TextBox = DirectCast(arr(0), TextBox)
            Dim baseLabel As Label = DirectCast(arr(1), Label)

            Dim BPrice As Double = ChangeNumber(baseLabel.Text)
            Dim SaleAmt As Double = ChangeNumber(amtBox.Text)

            If BPrice <= 0 Then
                perBox.Text = "0"
                Exit Sub
            End If
            Dim Per As Double = ((SaleAmt - BPrice) / BPrice) * 100

            perBox.Text = Tp(Per)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            isUpdatingPrice = False
        End Try
    End Sub

    Private Sub Dgv_His2_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Row.Columns(e.ColumnIndex).Name = "Column2" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub Dgv_His2_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If Dgv_Row.Columns(e.ColumnIndex).Name = "Column2" Then
            sAID = 0
            Barcode_ = ""
            StockName_ = ""
            Store_ = ""
            CrStd_ = ""
            Dim aid As String = Dgv_Row.CurrentRow.Cells(6).Value.ToString
            If aid <> "" Then getDetails(aid)
        End If
    End Sub

    Private Sub getDetails(ByVal AID As String)
        sAID = ChangeNumber(AID)
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("AID") = sAID.ToString
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/GetDetailForItemInSetSalePrice", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Barcode_ = dt.Rows(0).Item("Barcode").ToString
            StockName_ = dt.Rows(0).Item("StockName").ToString
            Store_ = dt.Rows(0).Item("Store").ToString
            CrStd_ = dt.Rows(0).Item("CrStd").ToString

            Dim CrStd As Integer = dt.Rows(0).Item("CrStd")

            Dim P_Price As Double = dt.Rows(0).Item("PPrice")
            Dim U1Qty As String = dt.Rows(0).Item("u1Qty")
            Dim U2Qty As String = dt.Rows(0).Item("u2Qty")
            Dim U3Qty As String = dt.Rows(0).Item("u3Qty")
            '     With DgvPrice 'FrmPurchaseInSalePriceShow.DgvRow
            If CrStd = 0 Then
                SetCurrency("Ks")
                lblSaleU1.Text = U1Qty & " " & dt.Rows(0).Item("u1Name").ToString
                lblSaleU1_PPrice.Text = Tp(P_Price / U1Qty)

                txtSPrice1_U1_Per.Text = "0"
                txtSPrice1_U1_Amt.Text = dt.Rows(0).Item("SPrice1")

                txtSPrice2_U1_Per.Text = "0"
                txtSPrice2_U1_Amt.Text = dt.Rows(0).Item("SPrice2")

                txtSPrice3_U1_Per.Text = "0"
                txtSPrice3_U1_Amt.Text = dt.Rows(0).Item("SPrice3")
                '============================================
                If dt.Rows(0).Item("u2Name").ToString = "" Then
                    SaleUnit_2_UI(False)
                    txtSPrice1_U2_Amt.Text = "0"
                    txtSPrice2_U2_Amt.Text = "0"
                    txtSPrice3_U2_Amt.Text = "0"
                Else
                    SaleUnit_2_UI(True)
                    lblSaleU2.Text = U2Qty & " " & dt.Rows(0).Item("u2Name").ToString
                    lblSaleU2_PPrice.Text = Tp((P_Price / U1Qty) / U2Qty)

                    txtSPrice1_U2_Per.Text = "0"
                    txtSPrice1_U2_Amt.Text = dt.Rows(0).Item("Su2Price1")

                    txtSPrice2_U2_Per.Text = "0"
                    txtSPrice2_U2_Amt.Text = dt.Rows(0).Item("Su2Price2")

                    txtSPrice3_U2_Per.Text = "0"
                    txtSPrice3_U2_Amt.Text = dt.Rows(0).Item("Su2Price3") 'txtSPrice3_U2_Amt
                End If
                '============================================
                If dt.Rows(0).Item("u3Name").ToString = "" Then
                    SaleUnit_3_UI(False)
                    txtSPrice1_U3_Amt.Text = "0"
                    txtSPrice2_U3_Amt.Text = "0"
                    txtSPrice3_U3_Amt.Text = "0"
                Else
                    SaleUnit_3_UI(True)
                    lblSaleU3.Text = U3Qty & " " & dt.Rows(0).Item("u3Name").ToString
                    lblSaleU3_PPrice.Text = Tp(((P_Price / U1Qty) / U2Qty) / U3Qty)

                    txtSPrice1_U3_Per.Text = "0"
                    txtSPrice1_U3_Amt.Text = dt.Rows(0).Item("Su3Price1")

                    txtSPrice2_U3_Per.Text = "0"
                    txtSPrice2_U3_Amt.Text = dt.Rows(0).Item("Su3Price2")

                    txtSPrice3_U3_Per.Text = "0"
                    txtSPrice3_U3_Amt.Text = dt.Rows(0).Item("Su3Price3")
                End If
                '============================================
            Else
                SetCurrency(Std_Currency)

                lblSaleU1.Text = U1Qty & " " & dt.Rows(0).Item("u1Name").ToString
                lblSaleU1_PPrice.Text = Tp(P_Price / U1Qty)

                txtSPrice1_U1_Per.Text = "0"
                txtSPrice1_U1_Amt.Text = dt.Rows(0).Item("FSPrice1")

                txtSPrice2_U1_Per.Text = "0"
                txtSPrice2_U1_Amt.Text = dt.Rows(0).Item("FSPrice2")

                txtSPrice3_U1_Per.Text = "0"
                txtSPrice3_U1_Amt.Text = dt.Rows(0).Item("FSPrice3")
                '============================================
                If dt.Rows(0).Item("u2Name").ToString = "" Then
                    SaleUnit_2_UI(False)
                    txtSPrice1_U2_Amt.Text = "0"
                    txtSPrice2_U2_Amt.Text = "0"
                    txtSPrice3_U2_Amt.Text = "0"
                Else
                    SaleUnit_2_UI(True)

                    lblSaleU2.Text = U2Qty & " " & dt.Rows(0).Item("u2Name").ToString
                    lblSaleU2_PPrice.Text = Tp((P_Price / U1Qty) / U2Qty)

                    txtSPrice1_U2_Per.Text = "0"
                    txtSPrice1_U2_Amt.Text = dt.Rows(0).Item("FSu2Price1")

                    txtSPrice2_U2_Per.Text = "0"
                    txtSPrice2_U2_Amt.Text = dt.Rows(0).Item("FSu2Price2")

                    txtSPrice3_U2_Per.Text = "0"
                    txtSPrice3_U2_Amt.Text = dt.Rows(0).Item("FSu2Price3") 'txtSPrice3_U2_Amt
                End If

                '============================================
                If dt.Rows(0).Item("u3Name").ToString = "" Then
                    SaleUnit_3_UI(False)
                    txtSPrice1_U3_Amt.Text = "0"
                    txtSPrice2_U3_Amt.Text = "0"
                    txtSPrice3_U3_Amt.Text = "0"
                Else
                    SaleUnit_3_UI(True)
                    lblSaleU3.Text = U3Qty & " " & dt.Rows(0).Item("u3Name").ToString
                    lblSaleU3_PPrice.Text = Tp(((P_Price / U1Qty) / U2Qty) / U3Qty)

                    txtSPrice1_U3_Per.Text = "0"
                    txtSPrice1_U3_Amt.Text = dt.Rows(0).Item("FSu3Price1")

                    txtSPrice2_U3_Per.Text = "0"
                    txtSPrice2_U3_Amt.Text = dt.Rows(0).Item("FSu3Price2")

                    txtSPrice3_U3_Per.Text = "0"
                    txtSPrice3_U3_Amt.Text = dt.Rows(0).Item("FSu3Price3")
                End If
            End If

        End If
    End Sub

    'Private Sub Find_SaleUnit(ByVal v1 As String)
    '    Try
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SQLiteDataAdapter
    '        da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & v1 & "' LIMIT 1", con_off)
    '        da.Fill(ds, "A")
    '        If ds.Tables("A").Rows().Count > 0 Then
    '            With ds.Tables("A").Rows(0)
    '                'Dim s_ As String = .Item("u1Qty") & " - " & .Item("u1Name")
    '                'If .Item("u2Name") <> "" Then s_ = s_ & ", " & .Item("u2Qty") & " - " & .Item("u2Name")
    '                'If .Item("u3Name") <> "" Then s_ = s_ & ", " & .Item("u3Qty") & " - " & .Item("u3Name")
    '                'If .Item("u4Name") <> "" Then s_ = s_ & ", " & .Item("u4Qty") & " - " & .Item("u4Name")
    '                'sUAID.Text = .Item("sUName").ToString
    '                With DgvPrice
    '                    'For Discount
    '                    '.Rows.Add()
    '                    '.Rows(0).Cells(0).Value = "ဝယ်ဈေး"
    '                    '.Rows(0).Height = 38
    '                    '.Rows(0).Cells(0).ReadOnly = True
    '                    '.Rows(0).Cells(1).ReadOnly = True
    '                    '.Rows(0).Cells(2).ReadOnly = True
    '                    '.Rows(0).Cells(3).ReadOnly = True

    '                    .Rows.Add()
    '                    .Rows(0).Cells(0).Value = "Discount %"
    '                    .Rows(0).Height = 38
    '                    .Rows(0).Cells(0).ReadOnly = True
    '                    .Rows(0).Cells(1).ReadOnly = True
    '                    .Rows(0).Cells(2).ReadOnly = False
    '                    .Rows(0).Cells(3).ReadOnly = False
    '                    .Rows(0).Cells(4).ReadOnly = False

    '                    .Rows.Add()
    '                    .Rows(1).Cells(0).Value = ds.Tables("A").Rows(0).Item("u1Name")
    '                    .Rows(1).Height = 38
    '                    .Rows(1).Cells(0).ReadOnly = True
    '                    .Rows(1).Cells(1).ReadOnly = True
    '                    .Rows(1).Cells(2).ReadOnly = False
    '                    .Rows(1).Cells(3).ReadOnly = False
    '                    .Rows(1).Cells(4).ReadOnly = False
    '                    .Rows(1).Cells(5).Value = ds.Tables("A").Rows(0).Item("u1Qty")

    '                    .Rows.Add()
    '                    .Rows(2).Cells(0).Value = ds.Tables("A").Rows(0).Item("u2Name")
    '                    .Rows(2).Height = 38
    '                    .Rows(2).Cells(0).ReadOnly = True
    '                    .Rows(2).Cells(1).ReadOnly = True
    '                    .Rows(2).Cells(2).ReadOnly = False
    '                    .Rows(2).Cells(3).ReadOnly = False
    '                    .Rows(2).Cells(4).ReadOnly = False
    '                    .Rows(2).Cells(5).Value = ds.Tables("A").Rows(0).Item("u2Qty")
    '                    If ds.Tables("A").Rows(0).Item("u2Name").ToString = "" Then .Rows(2).Visible = False

    '                    .Rows.Add()
    '                    .Rows(3).Cells(0).Value = ds.Tables("A").Rows(0).Item("u3Name")
    '                    .Rows(3).Height = 38
    '                    .Rows(3).Cells(0).ReadOnly = True
    '                    .Rows(3).Cells(1).ReadOnly = True
    '                    .Rows(3).Cells(2).ReadOnly = False
    '                    .Rows(3).Cells(3).ReadOnly = False
    '                    .Rows(3).Cells(4).ReadOnly = False
    '                    .Rows(3).Cells(5).Value = ds.Tables("A").Rows(0).Item("u3Qty")
    '                    If ds.Tables("A").Rows(0).Item("u3Name").ToString = "" Then .Rows(3).Visible = False

    '                    .Rows.Add()
    '                    .Rows(4).Cells(0).Value = ds.Tables("A").Rows(0).Item("u4Name")
    '                    .Rows(4).Height = 38
    '                    .Rows(4).Cells(0).ReadOnly = True
    '                    .Rows(4).Cells(1).ReadOnly = True
    '                    .Rows(4).Cells(2).ReadOnly = False
    '                    .Rows(4).Cells(3).ReadOnly = False
    '                    .Rows(4).Cells(4).ReadOnly = False
    '                    .Rows(4).Cells(5).Value = ds.Tables("A").Rows(0).Item("u4Qty")
    '                    If ds.Tables("A").Rows(0).Item("u4Name").ToString = "" Then .Rows(4).Visible = False
    '                End With

    '                'lblSaleUnit.Text = "အရောင်း Unit (" & s_ & ")"
    '                'lblU1Sale.Text = .Item("u1Name")
    '                'lblU2Sale.Text = .Item("u2Name")
    '                'lblU3Sale.Text = .Item("u3Name")
    '                'lblU4Sale.Text = .Item("u4Name")
    '                'Visi_SUnit()
    '            End With

    '        Else
    '            DgvPrice.Rows.Clear()
    '            'sUAID.Text = ""
    '            'lblSaleUnit.Text = ""
    '            'LbluPrc()
    '        End If

    '    Catch ex As Exception
    '        MsgBox("Error : " & ex.Message)
    '    End Try
    'End Sub
    Private Sub SetCurrency(ByVal s As String)
        lblKsSale1_U1.Text = s
        lblKsSale2_U1.Text = s
        lblKsSale3_U1.Text = s
        lblKsSale1_U2.Text = s
        lblKsSale2_U2.Text = s
        lblKsSale3_U2.Text = s
        lblKsSale1_U3.Text = s
        lblKsSale2_U3.Text = s
        lblKsSale3_U3.Text = s
    End Sub
    Public Async Sub ReportSellByDate(ByVal cboDoType As String, ByVal CboSerch As String, ByVal Store As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = Store 'LoginStore
            jsonObject("cboDoType") = cboDoType
            jsonObject("CboBlcSerch") = CboSerch
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/ReportSellByDateSetPrice_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmWarrningDialog
                    .lblData.Text = ("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    .ShowDialog()
                End With
                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dgv_Row.Rows.Clear()
                For i As Integer = 0 To dt.Rows().Count - 1
                    Dgv_Row.Rows.Add()
                    With Dgv_Row.Rows(i)
                        .Cells(0).Value = i + 1
                        .Cells(1).Value = dt.Rows(i).Item("Store").ToString
                        .Cells(2).Value = dt.Rows(i).Item("Barcode").ToString
                        .Cells(3).Value = dt.Rows(i).Item("StockName").ToString
                        .Cells(4).Value = dt.Rows(i).Item("Catg").ToString
                        .Cells(5).Value = dt.Rows(i).Item("SubCatg").ToString
                        .Cells(6).Value = dt.Rows(i).Item("AID")
                        .Cells(7).Value = dt.Rows(i).Item("CrStd")
                        .Cells(8).Value = dt.Rows(i).Item("BrdnName").ToString
                        .Height = 38
                    End With
                Next
                Rpt_Print_Label = "Sale Price"
                Rpt_Print_Dgv = Dgv_Row
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If sAID = 0 Then
            With FrmNoData
                .data_ = ("Select Data First!")
                .ShowDialog()
            End With
            Exit Sub
        End If

        With FrmYesNoDiaglo
            .lblStatus.Text = "Save new price?"
            .ShowDialog()
            If .isYes Then
                EditByOne()
            End If
        End With
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Dgv_Row.Rows.Count > 0 Then
            If grpUpdatePriceData <> "" Then
                FrmUpdatePriceByList.lblInfo.Text = grpUpdatePriceData
                FrmUpdatePriceByList.ShowDialog()
                Dgv_Row.Rows.Clear()
                txtClrs()
            Else
                With FrmNoData
                    .data_ = "အမျိုးအစား, အမျိုးအစားခွဲ, Brand အလိုက်ရှာထားသောပစ္စည်းများကိုသာ ပြင်နိုင်ပါသည်"
                    .ShowDialog()
                End With
            End If

        Else
            With FrmNoData
                .data_ = "Select Data First!"
                .ShowDialog()
            End With
        End If
    End Sub

    Private Async Sub EditByOne()
        Dim upd As String = ""
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("CrStd") = CrStd_
        If chkActionAllStore.Checked = False Then
            jsonObjectnew("Store") = Store_ '
        Else
            jsonObjectnew("Store") = ""
        End If

        jsonObjectnew("Barcode") = Barcode_
        jsonObjectnew("RegAcNo") = RegAcNo
        'jsonObjectnew("AID") = sAID.ToString
        jsonObjectnew("StockName") = StockName_
        'jsonObjectnew("D1") = ChangeNumber(.Rows(0).Cells(2).Value.ToString).ToString
        '    jsonObjectnew("D2") = ChangeNumber(.Rows(0).Cells(3).Value.ToString).ToString
        '    jsonObjectnew("D3") = ChangeNumber(.Rows(0).Cells(4).Value.ToString).ToString

        jsonObjectnew("SPrice1") = ChangeNumber(txtSPrice1_U1_Amt.Text).ToString
        jsonObjectnew("SPrice2") = ChangeNumber(txtSPrice2_U1_Amt.Text).ToString
        jsonObjectnew("SPrice3") = ChangeNumber(txtSPrice3_U1_Amt.Text).ToString

        jsonObjectnew("Su2Price1") = ChangeNumber(txtSPrice1_U2_Amt.Text).ToString
        jsonObjectnew("Su2Price2") = ChangeNumber(txtSPrice2_U2_Amt.Text).ToString
        jsonObjectnew("Su2Price3") = ChangeNumber(txtSPrice3_U2_Amt.Text).ToString

        jsonObjectnew("Su3Price1") = ChangeNumber(txtSPrice1_U3_Amt.Text).ToString
        jsonObjectnew("Su3Price2") = ChangeNumber(txtSPrice2_U3_Amt.Text).ToString
        jsonObjectnew("Su3Price3") = ChangeNumber(txtSPrice3_U3_Amt.Text).ToString

        'jsonObjectnew("Su4Price1") = ChangeNumber(.Rows(4).Cells(2).Value.ToString).ToString
        '    jsonObjectnew("Su4Price2") = ChangeNumber(.Rows(4).Cells(3).Value.ToString).ToString
        '    jsonObjectnew("Su4Price3") = ChangeNumber(.Rows(4).Cells(4).Value.ToString).ToString
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdateStockPrice_UpDown_Amount_ByOne", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                'SQL 018 mirrors legacy price columns into ItemUnitPriceV2. Pull only
                'the changed V2 rows and notify the other POS terminals to do the same.
                Await Get_CloudUnitConversionV2()
                SendNoti("UnitV2", "")
            End If
            With FrmNoData
                .data_ = responseDictnew("message").ToString
                .ShowDialog()
            End With
        End If
        'Dgv_Row.Rows.Clear()
        txtClrs()

    End Sub

    Private isChanging As Boolean = False
    Private Sub chkActionAllStore_CheckedChanged(sender As Object, e As EventArgs) Handles chkActionAllStore.CheckedChanged

        If isChanging Then Exit Sub
        If chkActionAllStore.Checked Then
            With FrmNoData
                .data_ = "ရောင်းဈေးအသစ်ကို ဆိုင်အားလုံးတွင် သတ်မှတ်မည်?"
                .ShowDialog()
            End With
            'isChanging = False
            'Dim Result As DialogResult = MessageBox.Show("Store အားလုံး၏ Price ကို Update ပြုလုပ်မည်ဖြစ်ပါသည်။" & vbCrLf & vbCrLf &
            '"ဆက်လက်လုပ်ဆောင်လိုပါသလား?",
            '"Warning",
            'MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            'If Result = DialogResult.No Then
            '    isChanging = True
            '    chkActionAllStore.Checked = False
            '    isChanging = False
            '    Exit Sub
            'End If
        End If
    End Sub

End Class

'Imports System.Data.SQLite
'Imports System.Threading
'Imports Newtonsoft.Json.Linq

'Public Class UCItemSetPrice
'    Public Shared U As UCItemSetPrice
'    Public Shared Dgv_Row As DataGridView
'    Private isUpdatingPrice As Boolean = False
'    Public Shared grpUpdatePriceData, DoType, SerchData, FindStore As String
'    Dim sAID As Integer
'    Dim CrStd_, Barcode_, StockName_, Store_ As String
'    'Dim isByOne As Boolean
'    Public Sub New()
'        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
'            'Throw New Exception("UCRegisterItem must be created on STA thread")
'            Exit Sub
'        End If
'        InitializeComponent()
'        U = Me
'    End Sub
'    Private Sub DesignDGV(ByVal dgv As DataGridView)
'        With dgv
'            .BorderStyle = BorderStyle.None
'            .DefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.Font = Ft14
'            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

'            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

'            .GridColor = Color.FromArgb(190, 190, 190)
'            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.ForeColor = Color.Black
'            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
'            .DefaultCellStyle.SelectionForeColor = Color.Black
'            .RowTemplate.Height = 60
'        End With
'    End Sub
'    Public Sub LoadIni()
'        'If isOwnerAccount(RegAcNo) = False Then
'        '    lblAll.Visible = False
'        '    btnAll.Visible = False
'        'Else
'        '    lblAll.Visible = True
'        '    btnAll.Visible = True
'        'End If
'        Dgv_Row = Me.DgvRow
'        grpUpdatePriceData = ""
'        DoType = ""
'        SerchData = ""
'        FindStore = ""
'        SalePrice_3_UI(True)
'        SalePrice_2_UI(True)
'        Select Case St_NumSalePrice
'            Case 1 'လက်လီ တစ်ခုပဲသုံး
'                SalePrice_3_UI(False)
'                SalePrice_2_UI(False)
'            Case 2 'လက်လီ / လက်ကား ၂ ခုပဲသုံး
'                SalePrice_3_UI(False)
'        End Select
'        Ctrl_Add()
'        txtClrs()
'    End Sub
'    Private Sub Ctrl_Add()
'        RemoveHandler Dgv_Row.CellFormatting, AddressOf Dgv_His2_CellFormatting
'        RemoveHandler Dgv_Row.CellClick, AddressOf Dgv_His2_CellClick

'        AddHandler Dgv_Row.CellFormatting, AddressOf Dgv_His2_CellFormatting
'        AddHandler Dgv_Row.CellClick, AddressOf Dgv_His2_CellClick

'        AddPriceHandler(txtSPrice1_U1_Per, txtSPrice1_U1_Amt, lblSaleU1_PPrice)
'        AddPriceHandler(txtSPrice2_U1_Per, txtSPrice2_U1_Amt, lblSaleU1_PPrice)
'        AddPriceHandler(txtSPrice3_U1_Per, txtSPrice3_U1_Amt, lblSaleU1_PPrice)

'        AddPriceHandler(txtSPrice1_U2_Per, txtSPrice1_U2_Amt, lblSaleU2_PPrice)
'        AddPriceHandler(txtSPrice2_U2_Per, txtSPrice2_U2_Amt, lblSaleU2_PPrice)
'        AddPriceHandler(txtSPrice3_U2_Per, txtSPrice3_U2_Amt, lblSaleU2_PPrice)

'        AddPriceHandler(txtSPrice1_U3_Per, txtSPrice1_U3_Amt, lblSaleU3_PPrice)
'        AddPriceHandler(txtSPrice2_U3_Per, txtSPrice2_U3_Amt, lblSaleU3_PPrice)
'        AddPriceHandler(txtSPrice3_U3_Per, txtSPrice3_U3_Amt, lblSaleU3_PPrice)
'    End Sub
'    Private Sub SalePrice_3_UI(ByVal v As Boolean)
'        Label15.Visible = v
'        txtSPrice3_U1_Per.Visible = v
'        txtSPrice3_U1_Amt.Visible = v
'        lblKsSale3_U1.Visible = v

'        Label17.Visible = v
'        txtSPrice3_U2_Per.Visible = v
'        txtSPrice3_U2_Amt.Visible = v
'        lblKsSale3_U2.Visible = v

'        Label6.Visible = v
'        txtSPrice3_U3_Per.Visible = v
'        txtSPrice3_U3_Amt.Visible = v
'        lblKsSale3_U3.Visible = v
'    End Sub
'    Private Sub SalePrice_2_UI(ByVal v As Boolean)
'        Label13.Visible = v
'        txtSPrice2_U1_Per.Visible = v
'        txtSPrice2_U1_Amt.Visible = v
'        lblKsSale2_U1.Visible = v

'        Label19.Visible = v
'        txtSPrice2_U2_Per.Visible = v
'        txtSPrice2_U2_Amt.Visible = v
'        lblKsSale2_U2.Visible = v

'        Label26.Visible = v
'        txtSPrice2_U3_Per.Visible = v
'        txtSPrice2_U3_Amt.Visible = v
'        lblKsSale2_U3.Visible = v
'    End Sub

'    Private Sub SaleUnit_3_UI(ByVal v As Boolean)
'        lblSaleU3.Visible = v
'        Label32.Visible = v
'        lblSaleU3_PPrice.Visible = v
'        lblKsPurchaeU3.Visible = v
'        Label30.Visible = v
'        txtSPrice1_U3_Per.Visible = v
'        txtSPrice1_U3_Amt.Visible = v
'        lblKsSale1_U3.Visible = v
'        Label26.Visible = v
'        txtSPrice2_U3_Per.Visible = v
'        txtSPrice2_U3_Amt.Visible = v
'        lblKsSale2_U3.Visible = v
'        Label6.Visible = v
'        txtSPrice3_U3_Per.Visible = v
'        txtSPrice3_U3_Amt.Visible = v
'        lblKsSale3_U3.Visible = v
'    End Sub
'    Private Sub SaleUnit_2_UI(ByVal v As Boolean)
'        lblSaleU2.Visible = v
'        Label25.Visible = v
'        lblSaleU2_PPrice.Visible = v
'        lblKsPurchaeU2.Visible = v
'        Label23.Visible = v
'        txtSPrice1_U2_Per.Visible = v
'        txtSPrice1_U2_Amt.Visible = v
'        lblKsSale1_U2.Visible = v
'        Label19.Visible = v
'        txtSPrice2_U2_Per.Visible = v
'        txtSPrice2_U2_Amt.Visible = v
'        lblKsSale2_U2.Visible = v
'        Label17.Visible = v
'        txtSPrice3_U2_Per.Visible = v
'        txtSPrice3_U2_Amt.Visible = v
'        lblKsSale3_U2.Visible = v
'    End Sub
'    Private Sub txtClrs()
'        lblSaleU1_PPrice.Text = "0"
'        txtSPrice1_U1_Per.Text = "0"
'        txtSPrice1_U1_Amt.Text = "0"

'        txtSPrice1_U2_Per.Text = "0"
'        txtSPrice1_U2_Amt.Text = "0"

'        txtSPrice1_U3_Per.Text = "0"
'        txtSPrice1_U3_Amt.Text = "0"
'        '+++++++++++++++
'        lblSaleU2_PPrice.Text = "0"
'        txtSPrice2_U1_Per.Text = "0"
'        txtSPrice2_U1_Amt.Text = "0"

'        txtSPrice2_U2_Per.Text = "0"
'        txtSPrice2_U2_Amt.Text = "0"

'        txtSPrice2_U3_Per.Text = "0"
'        txtSPrice2_U3_Amt.Text = "0"
'        '+++++++++++++++
'        lblSaleU3_PPrice.Text = "0"
'        txtSPrice3_U1_Per.Text = "0"
'        txtSPrice3_U1_Amt.Text = "0"

'        txtSPrice3_U2_Per.Text = "0"
'        txtSPrice3_U2_Amt.Text = "0"

'        txtSPrice3_U3_Per.Text = "0"
'        txtSPrice3_U3_Amt.Text = "0"

'        chkActionAllStore.Checked = False

'        sAID = 0
'        Barcode_ = ""
'        StockName_ = ""
'        Store_ = ""
'        CrStd_ = ""
'    End Sub
'    Private Sub UCItemSetPrice_Load(sender As Object, e As EventArgs) Handles Me.Load
'        DesignDGV(DgvRow)
'    End Sub

'    'Private Sub Find_SaleUnit_PPrice(ByVal v1 As String)
'    '    Try
'    '        DgvPriceByPer.Rows.Clear()
'    '        Dim ds As New DataSet
'    '        ds = New DataSet()
'    '        Dim da As SQLiteDataAdapter
'    '        da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & v1 & "' LIMIT 1", con_off)
'    '        da.Fill(ds, "A")
'    '        If ds.Tables("A").Rows().Count > 0 Then
'    '            With ds.Tables("A").Rows(0)
'    '                With DgvPriceByPer
'    '                    .Rows.Add()
'    '                    .Rows(0).Cells(0).Value = ds.Tables("A").Rows(0).Item("u1Name")
'    '                    .Rows(0).Height = 38
'    '                    .Rows(0).Cells(0).ReadOnly = True
'    '                    .Rows(0).Cells(1).ReadOnly = False
'    '                    .Rows(0).Cells(2).ReadOnly = False
'    '                    .Rows(0).Cells(3).ReadOnly = False
'    '                    .Rows(0).Cells(4).ReadOnly = True

'    '                    .Rows.Add()
'    '                    .Rows(1).Cells(0).Value = ds.Tables("A").Rows(0).Item("u2Name")
'    '                    .Rows(1).Height = 38
'    '                    .Rows(1).Cells(0).ReadOnly = True
'    '                    .Rows(1).Cells(1).ReadOnly = False
'    '                    .Rows(1).Cells(2).ReadOnly = False
'    '                    .Rows(1).Cells(3).ReadOnly = False
'    '                    .Rows(1).Cells(4).ReadOnly = True
'    '                    If ds.Tables("A").Rows(0).Item("u2Name").ToString = "" Then .Rows(1).Visible = False

'    '                    .Rows.Add()
'    '                    .Rows(2).Cells(0).Value = ds.Tables("A").Rows(0).Item("u3Name")
'    '                    .Rows(2).Height = 38
'    '                    .Rows(2).Cells(0).ReadOnly = True
'    '                    .Rows(2).Cells(1).ReadOnly = False
'    '                    .Rows(2).Cells(2).ReadOnly = False
'    '                    .Rows(2).Cells(3).ReadOnly = False
'    '                    .Rows(2).Cells(4).ReadOnly = True
'    '                    If ds.Tables("A").Rows(0).Item("u3Name").ToString = "" Then .Rows(2).Visible = False

'    '                    .Rows.Add()
'    '                    .Rows(3).Cells(0).Value = ds.Tables("A").Rows(0).Item("u4Name")
'    '                    .Rows(3).Height = 38
'    '                    .Rows(3).Cells(0).ReadOnly = True
'    '                    .Rows(3).Cells(1).ReadOnly = False
'    '                    .Rows(3).Cells(2).ReadOnly = False
'    '                    .Rows(3).Cells(3).ReadOnly = False
'    '                    .Rows(3).Cells(4).ReadOnly = True
'    '                    If ds.Tables("A").Rows(0).Item("u4Name").ToString = "" Then .Rows(3).Visible = False
'    '                End With
'    '            End With

'    '        Else
'    '            DgvPriceByPer.Rows.Clear()
'    '        End If

'    '    Catch ex As Exception
'    '        MsgBox("Error : " & ex.Message)
'    '    End Try
'    'End Sub


'    'Private Sub EditByAllPercent(ByVal isAll As Integer)
'    '    If chkDoActionByPPrice.Checked = False Then
'    '        MsgBox("Check      ရာခိုင်နှုန်းဖြင့် သတ်မှတ်မည်!")
'    '        Exit Sub
'    '    End If
'    '    If cboDoType.Text = "" Or CboSerch.Text = "" Then
'    '        MsgBox("ရှာဖွေပုံစံမရှိပါ, ပြန်လည်ရှာဖွေပါ။")
'    '        Exit Sub
'    '    End If

'    '    Dim upd As String = ""
'    '    Dim jsonObjectnew As New JObject()
'    '    jsonObjectnew("rkey") = RegKey
'    '    jsonObjectnew("DoType") = cboDoType.Text
'    '    jsonObjectnew("CboSerch") = CboSerch.Text
'    '    jsonObjectnew("RegAcNo") = RegAcNo
'    '    jsonObjectnew("isAll") = isAll
'    '    With DgvPriceByPer
'    '        jsonObjectnew("SPrice1") = ChangeNumber(.Rows(0).Cells(1).Value.ToString).ToString
'    '        jsonObjectnew("SPrice2") = ChangeNumber(.Rows(0).Cells(2).Value.ToString).ToString
'    '        jsonObjectnew("SPrice3") = ChangeNumber(.Rows(0).Cells(3).Value.ToString).ToString

'    '        jsonObjectnew("Su2Price1") = ChangeNumber(.Rows(1).Cells(1).Value.ToString).ToString
'    '        jsonObjectnew("Su2Price2") = ChangeNumber(.Rows(1).Cells(2).Value.ToString).ToString
'    '        jsonObjectnew("Su2Price3") = ChangeNumber(.Rows(1).Cells(3).Value.ToString).ToString

'    '        jsonObjectnew("Su3Price1") = ChangeNumber(.Rows(2).Cells(1).Value.ToString).ToString
'    '        jsonObjectnew("Su3Price2") = ChangeNumber(.Rows(2).Cells(2).Value.ToString).ToString
'    '        jsonObjectnew("Su3Price3") = ChangeNumber(.Rows(2).Cells(3).Value.ToString).ToString

'    '        jsonObjectnew("Su4Price1") = ChangeNumber(.Rows(3).Cells(1).Value.ToString).ToString
'    '        jsonObjectnew("Su4Price2") = ChangeNumber(.Rows(3).Cells(2).Value.ToString).ToString
'    '        jsonObjectnew("Su4Price3") = ChangeNumber(.Rows(3).Cells(3).Value.ToString).ToString
'    '    End With

'    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
'    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchaseListByPer", jsonToSendnew)
'    '    If responseDictnew.ContainsKey("message") Then
'    '        If responseDictnew("std") = 0 Then
'    '            'Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
'    '            'CreateTBL_Off(upd_SLite)
'    '        End If
'    '        MsgBox(responseDictnew("message").ToString)
'    '    End If

'    '    Dgv_Row.Rows.Clear()
'    '    DgvPrice.Rows.Clear()
'    '    DgvPriceByPer.Rows.Clear()

'    '    sAID = 0
'    '    isByOne = False
'    'End Sub

'    'Private Sub EditByAll(ByVal isAll As Integer)
'    '    If chkDoAction.Checked = False Then
'    '        MsgBox("Check confirm!")
'    '        Exit Sub
'    '    End If
'    '    If cboDoType.Text = "" Or CboSerch.Text = "" Then
'    '        MsgBox("ရှာဖွေပုံစံမရှိပါ, ပြန်လည်ရှာဖွေပါ။")
'    '        Exit Sub
'    '    End If
'    '    Dim UpDownAmt As Double = ChangeNumber(txtAmount.Text).ToString()
'    '    If UpDownAmt = 0 Then
'    '        MsgBox("Empty Amount!")
'    '        Exit Sub
'    '    End If
'    '    Dim upd As String = ""
'    '    Dim jsonObjectnew As New JObject()
'    '    jsonObjectnew("rkey") = RegKey
'    '    Dim Act As String = "Amt"
'    '    If ChkPercent.Checked Then Act = "%"
'    '    jsonObjectnew("Action") = Act
'    '    jsonObjectnew("Amount") = ChangeNumber(txtAmount.Text).ToString
'    '    jsonObjectnew("DoType") = cboDoType.Text
'    '    jsonObjectnew("CboSerch") = CboSerch.Text
'    '    jsonObjectnew("isAll") = isAll
'    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
'    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchase_ByList", jsonToSendnew)
'    '    If responseDictnew.ContainsKey("message") Then
'    '        If responseDictnew("std") = 0 Then
'    '            'Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
'    '            'CreateTBL_Off(upd_SLite)
'    '        End If
'    '        MsgBox(responseDictnew("message").ToString)
'    '    End If

'    '    ChkPercent.Checked = False
'    '    txtAmount.Text = "0"
'    '    Dgv_Row.Rows.Clear()
'    '    DgvPrice.Rows.Clear()
'    '    sAID = 0
'    '    isByOne = False
'    'End Sub
'    'Private Async Sub DeleteStock()
'    '    Try
'    '        Dim b_ As String = Dgv_Row.Rows(0).Cells(2).Value.ToString
'    '        Dim s_ As String = Dgv_Row.Rows(0).Cells(3).Value.ToString

'    '        Dim d2 As Integer = MessageBox.Show("Barcode: " & b_ & ", Stock Name: " & s_ & " ကိုဖျက်မည်", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'    '        If d2 <> 6 Then
'    '            Exit Sub
'    '        End If
'    '        Dim rtn As String = ""
'    '        Dim jsonObject As New JObject()
'    '        jsonObject("Rkey") = RegKey
'    '        jsonObject("bcode") = b_
'    '        jsonObject("store") = Dgv_Row.Rows(0).Cells(1).Value.ToString
'    '        jsonObject("user") = RegAcNo
'    '        'jsonObject("isconver") = isConvert
'    '        jsonObject("stkname") = s_
'    '        Dim jsonToSend As String = jsonObject.ToString()
'    '        'Dim dt As DataTable
'    '        Dim api As ApiResult = Await PostJsonToApi_DT("Stock/sp_DeleteConversionItemdt_2", jsonToSend)
'    '        If api.Success Then
'    '            rtn = api.val_1
'    '        Else
'    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'    '            Exit Sub
'    '        End If
'    '        If rtn = "Success" Then
'    '            MsgBox("Delete Complete!")
'    '            Dgv_Row.Rows.Remove(Dgv_Row.CurrentRow)
'    '        Else
'    '            MsgBox(rtn)
'    '        End If
'    '    Catch Ex As Exception
'    '        MsgBox(Ex.Message)
'    '    End Try
'    'End Sub

'    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
'        FrmFindSetPrice2.ShowDialog()
'    End Sub

'    Private Sub txtSPrice1_U1_Per_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice1_U1_Per.TextChanged
'        Try
'            Dim BPrice As Double = ChangeNumber(lblSaleU1_PPrice.Text)
'            Dim U_Per As Double = ChangeNumber(txtSPrice1_U1_Per.Text)
'            Dim dAmt As Double = (BPrice * U_Per) / 100
'            txtSPrice1_U1_Amt.Text = Tp(dAmt + BPrice)
'        Catch ex As Exception
'            MessageBox.Show(ex.Message)
'        End Try
'    End Sub

'    'Private Sub txtSPrice1_U1_Per_TextChanged(sender As Object, e As EventArgs) Handles txtSPrice1_U1_Per.TextChanged
'    '    If isUpdatingPrice Then Exit Sub
'    '    Try
'    '        isUpdatingPrice = True
'    '        Dim BPrice As Double = ChangeNumber(lblSaleU1_PPrice.Text)
'    '        Dim U_Per As Double = ChangeNumber(txtSPrice1_U1_Per.Text)

'    '        Dim SaleAmt As Double = BPrice + ((BPrice * U_Per) / 100)
'    '        txtSPrice1_U1_Amt.Text = Tp(SaleAmt)
'    '    Catch ex As Exception
'    '        MessageBox.Show(ex.Message)
'    '    Finally
'    '        isUpdatingPrice = False
'    '    End Try
'    'End Sub
'    'Private Sub txtSPrice1_U1_Amt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSPrice1_U1_Amt.KeyDown

'    '    If e.KeyCode <> Keys.Enter Then Exit Sub

'    '    Try
'    '        isUpdatingPrice = True

'    '        Dim BPrice As Double = ChangeNumber(lblSaleU1_PPrice.Text)
'    '        Dim SaleAmt As Double = ChangeNumber(txtSPrice1_U1_Amt.Text)

'    '        If BPrice <= 0 Then
'    '            txtSPrice1_U1_Per.Text = "0"
'    '            Exit Sub
'    '        End If

'    '        Dim U_Per As Double = ((SaleAmt - BPrice) / BPrice) * 100

'    '        txtSPrice1_U1_Per.Text = Tp(U_Per)

'    '        e.SuppressKeyPress = True

'    '    Catch ex As Exception
'    '        MessageBox.Show(ex.Message)
'    '    Finally
'    '        isUpdatingPrice = False
'    '    End Try

'    'End Sub
'    Private Sub AddPriceHandler(perBox As TextBox, amtBox As TextBox, baseLabel As Label)

'        perBox.Tag = New Object() {amtBox, baseLabel}
'        amtBox.Tag = New Object() {perBox, baseLabel}

'        RemoveHandler perBox.TextChanged, AddressOf PricePercent_TextChanged
'        RemoveHandler amtBox.Leave, AddressOf PriceAmount_Leave

'        AddHandler perBox.TextChanged, AddressOf PricePercent_TextChanged
'        AddHandler amtBox.Leave, AddressOf PriceAmount_Leave

'    End Sub
'    Private Sub PricePercent_TextChanged(sender As Object, e As EventArgs)
'        If isUpdatingPrice Then Exit Sub

'        Try
'            isUpdatingPrice = True

'            Dim perBox As TextBox = DirectCast(sender, TextBox)
'            'If perBox.Text = "0" Then Exit Sub
'            Dim Per_ As Double = ChangeNumber(perBox.Text)
'            If Per_ = 0 Then Exit Sub

'            Dim arr As Object() = DirectCast(perBox.Tag, Object())

'            Dim amtBox As TextBox = DirectCast(arr(0), TextBox)
'            Dim baseLabel As Label = DirectCast(arr(1), Label)

'            Dim BPrice As Double = ChangeNumber(baseLabel.Text)
'            Dim Per As Double = ChangeNumber(perBox.Text)

'            Dim SaleAmt As Double = BPrice + ((BPrice * Per) / 100)

'            amtBox.Text = Tp(SaleAmt)

'        Catch ex As Exception
'            MessageBox.Show(ex.Message)
'        Finally
'            isUpdatingPrice = False
'        End Try

'    End Sub
'    Private Sub PriceAmount_Leave(sender As Object, e As EventArgs)
'        If isUpdatingPrice Then Exit Sub
'        Try
'            isUpdatingPrice = True
'            Dim amtBox As TextBox = DirectCast(sender, TextBox)
'            Dim arr As Object() = DirectCast(amtBox.Tag, Object())
'            Dim Per_ As Double = ChangeNumber(amtBox.Text)
'            If Per_ = 0 Then Exit Sub
'            Dim perBox As TextBox = DirectCast(arr(0), TextBox)
'            Dim baseLabel As Label = DirectCast(arr(1), Label)

'            Dim BPrice As Double = ChangeNumber(baseLabel.Text)
'            Dim SaleAmt As Double = ChangeNumber(amtBox.Text)

'            If BPrice <= 0 Then
'                perBox.Text = "0"
'                Exit Sub
'            End If
'            Dim Per As Double = ((SaleAmt - BPrice) / BPrice) * 100

'            perBox.Text = Tp(Per)
'        Catch ex As Exception
'            MessageBox.Show(ex.Message)
'        Finally
'            isUpdatingPrice = False
'        End Try
'    End Sub

'    Private Sub Dgv_His2_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) 'Handles DgvVr.CellFormatting
'        If e.RowIndex < 0 Then Exit Sub
'        If Dgv_Row.Columns(e.ColumnIndex).Name = "Column2" Then
'            e.Value = My.Resources.Resources.Edit_last_edit
'            e.FormattingApplied = True
'        End If
'    End Sub
'    Private Sub Dgv_His2_CellClick(sender As Object, e As DataGridViewCellEventArgs) 'Handles DgvVr.CellClick
'        If e.RowIndex < 0 Then Exit Sub
'        If Dgv_Row.Columns(e.ColumnIndex).Name = "Column2" Then
'            sAID = 0
'            Barcode_ = ""
'            StockName_ = ""
'            Store_ = ""
'            CrStd_ = ""
'            Dim aid As String = Dgv_Row.CurrentRow.Cells(6).Value.ToString
'            If aid <> "" Then getDetails(aid)
'        End If
'    End Sub

'    Private Sub getDetails(ByVal AID As String)
'        sAID = ChangeNumber(AID)
'        Dim jsonObject As New JObject()
'        jsonObject("RegKey") = RegKey
'        jsonObject("AID") = sAID.ToString
'        Dim jsonToSend As String = jsonObject.ToString()
'        Dim dt As DataTable
'        Me.Cursor = Cursors.WaitCursor
'        Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Stock/GetDetailForItemInSetSalePrice", jsonToSend)
'        Me.Cursor = Cursors.Arrow
'        If api.Success Then
'            dt = api.Table
'        Else
'            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'            Exit Sub
'        End If
'        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'            Barcode_ = dt.Rows(0).Item("Barcode").ToString
'            StockName_ = dt.Rows(0).Item("StockName").ToString
'            Store_ = dt.Rows(0).Item("Store").ToString
'            CrStd_ = dt.Rows(0).Item("CrStd").ToString

'            Dim CrStd As Integer = dt.Rows(0).Item("CrStd")

'            Dim P_Price As Double = dt.Rows(0).Item("PPrice")
'            Dim U1Qty As String = dt.Rows(0).Item("u1Qty")
'            Dim U2Qty As String = dt.Rows(0).Item("u2Qty")
'            Dim U3Qty As String = dt.Rows(0).Item("u3Qty")
'            '     With DgvPrice 'FrmPurchaseInSalePriceShow.DgvRow
'            If CrStd = 0 Then
'                SetCurrency("Ks")
'                lblSaleU1.Text = U1Qty & " " & dt.Rows(0).Item("u1Name").ToString
'                lblSaleU1_PPrice.Text = Tp(P_Price / U1Qty)

'                txtSPrice1_U1_Per.Text = "0"
'                txtSPrice1_U1_Amt.Text = dt.Rows(0).Item("SPrice1")

'                txtSPrice2_U1_Per.Text = "0"
'                txtSPrice2_U1_Amt.Text = dt.Rows(0).Item("SPrice2")

'                txtSPrice3_U1_Per.Text = "0"
'                txtSPrice3_U1_Amt.Text = dt.Rows(0).Item("SPrice3")
'                '============================================
'                If dt.Rows(0).Item("u2Name").ToString = "" Then
'                    SaleUnit_2_UI(False)
'                    txtSPrice1_U2_Amt.Text = "0"
'                    txtSPrice2_U2_Amt.Text = "0"
'                    txtSPrice3_U2_Amt.Text = "0"
'                Else
'                    SaleUnit_2_UI(True)
'                    lblSaleU2.Text = U2Qty & " " & dt.Rows(0).Item("u2Name").ToString
'                    lblSaleU2_PPrice.Text = Tp((P_Price / U1Qty) / U2Qty)

'                    txtSPrice1_U2_Per.Text = "0"
'                    txtSPrice1_U2_Amt.Text = dt.Rows(0).Item("Su2Price1")

'                    txtSPrice2_U2_Per.Text = "0"
'                    txtSPrice2_U2_Amt.Text = dt.Rows(0).Item("Su2Price2")

'                    txtSPrice3_U2_Per.Text = "0"
'                    txtSPrice3_U2_Amt.Text = dt.Rows(0).Item("Su2Price3") 'txtSPrice3_U2_Amt
'                End If
'                '============================================
'                If dt.Rows(0).Item("u3Name").ToString = "" Then
'                    SaleUnit_3_UI(False)
'                    txtSPrice1_U3_Amt.Text = "0"
'                    txtSPrice2_U3_Amt.Text = "0"
'                    txtSPrice3_U3_Amt.Text = "0"
'                Else
'                    SaleUnit_3_UI(True)
'                    lblSaleU3.Text = U3Qty & " " & dt.Rows(0).Item("u3Name").ToString
'                    lblSaleU3_PPrice.Text = Tp(((P_Price / U1Qty) / U2Qty) / U3Qty)

'                    txtSPrice1_U3_Per.Text = "0"
'                    txtSPrice1_U3_Amt.Text = dt.Rows(0).Item("Su3Price1")

'                    txtSPrice2_U3_Per.Text = "0"
'                    txtSPrice2_U3_Amt.Text = dt.Rows(0).Item("Su3Price2")

'                    txtSPrice3_U3_Per.Text = "0"
'                    txtSPrice3_U3_Amt.Text = dt.Rows(0).Item("Su3Price3")
'                End If
'                '============================================
'            Else
'                SetCurrency(Std_Currency)

'                lblSaleU1.Text = U1Qty & " " & dt.Rows(0).Item("u1Name").ToString
'                lblSaleU1_PPrice.Text = Tp(P_Price / U1Qty)

'                txtSPrice1_U1_Per.Text = "0"
'                txtSPrice1_U1_Amt.Text = dt.Rows(0).Item("FSPrice1")

'                txtSPrice2_U1_Per.Text = "0"
'                txtSPrice2_U1_Amt.Text = dt.Rows(0).Item("FSPrice2")

'                txtSPrice3_U1_Per.Text = "0"
'                txtSPrice3_U1_Amt.Text = dt.Rows(0).Item("FSPrice3")
'                '============================================
'                If dt.Rows(0).Item("u2Name").ToString = "" Then
'                    SaleUnit_2_UI(False)
'                    txtSPrice1_U2_Amt.Text = "0"
'                    txtSPrice2_U2_Amt.Text = "0"
'                    txtSPrice3_U2_Amt.Text = "0"
'                Else
'                    SaleUnit_2_UI(True)

'                    lblSaleU2.Text = U2Qty & " " & dt.Rows(0).Item("u2Name").ToString
'                    lblSaleU2_PPrice.Text = Tp((P_Price / U1Qty) / U2Qty)

'                    txtSPrice1_U2_Per.Text = "0"
'                    txtSPrice1_U2_Amt.Text = dt.Rows(0).Item("FSu2Price1")

'                    txtSPrice2_U2_Per.Text = "0"
'                    txtSPrice2_U2_Amt.Text = dt.Rows(0).Item("FSu2Price2")

'                    txtSPrice3_U2_Per.Text = "0"
'                    txtSPrice3_U2_Amt.Text = dt.Rows(0).Item("FSu2Price3") 'txtSPrice3_U2_Amt
'                End If

'                '============================================
'                If dt.Rows(0).Item("u3Name").ToString = "" Then
'                    SaleUnit_3_UI(False)
'                    txtSPrice1_U3_Amt.Text = "0"
'                    txtSPrice2_U3_Amt.Text = "0"
'                    txtSPrice3_U3_Amt.Text = "0"
'                Else
'                    SaleUnit_3_UI(True)
'                    lblSaleU3.Text = U3Qty & " " & dt.Rows(0).Item("u3Name").ToString
'                    lblSaleU3_PPrice.Text = Tp(((P_Price / U1Qty) / U2Qty) / U3Qty)

'                    txtSPrice1_U3_Per.Text = "0"
'                    txtSPrice1_U3_Amt.Text = dt.Rows(0).Item("FSu3Price1")

'                    txtSPrice2_U3_Per.Text = "0"
'                    txtSPrice2_U3_Amt.Text = dt.Rows(0).Item("FSu3Price2")

'                    txtSPrice3_U3_Per.Text = "0"
'                    txtSPrice3_U3_Amt.Text = dt.Rows(0).Item("FSu3Price3")
'                End If
'            End If

'        End If
'    End Sub

'    'Private Sub Find_SaleUnit(ByVal v1 As String)
'    '    Try
'    '        Dim ds As New DataSet
'    '        ds = New DataSet()
'    '        Dim da As SQLiteDataAdapter
'    '        da = New SQLiteDataAdapter("Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where sUName = '" & v1 & "' LIMIT 1", con_off)
'    '        da.Fill(ds, "A")
'    '        If ds.Tables("A").Rows().Count > 0 Then
'    '            With ds.Tables("A").Rows(0)
'    '                'Dim s_ As String = .Item("u1Qty") & " - " & .Item("u1Name")
'    '                'If .Item("u2Name") <> "" Then s_ = s_ & ", " & .Item("u2Qty") & " - " & .Item("u2Name")
'    '                'If .Item("u3Name") <> "" Then s_ = s_ & ", " & .Item("u3Qty") & " - " & .Item("u3Name")
'    '                'If .Item("u4Name") <> "" Then s_ = s_ & ", " & .Item("u4Qty") & " - " & .Item("u4Name")
'    '                'sUAID.Text = .Item("sUName").ToString
'    '                With DgvPrice
'    '                    'For Discount
'    '                    '.Rows.Add()
'    '                    '.Rows(0).Cells(0).Value = "ဝယ်ဈေး"
'    '                    '.Rows(0).Height = 38
'    '                    '.Rows(0).Cells(0).ReadOnly = True
'    '                    '.Rows(0).Cells(1).ReadOnly = True
'    '                    '.Rows(0).Cells(2).ReadOnly = True
'    '                    '.Rows(0).Cells(3).ReadOnly = True

'    '                    .Rows.Add()
'    '                    .Rows(0).Cells(0).Value = "Discount %"
'    '                    .Rows(0).Height = 38
'    '                    .Rows(0).Cells(0).ReadOnly = True
'    '                    .Rows(0).Cells(1).ReadOnly = True
'    '                    .Rows(0).Cells(2).ReadOnly = False
'    '                    .Rows(0).Cells(3).ReadOnly = False
'    '                    .Rows(0).Cells(4).ReadOnly = False

'    '                    .Rows.Add()
'    '                    .Rows(1).Cells(0).Value = ds.Tables("A").Rows(0).Item("u1Name")
'    '                    .Rows(1).Height = 38
'    '                    .Rows(1).Cells(0).ReadOnly = True
'    '                    .Rows(1).Cells(1).ReadOnly = True
'    '                    .Rows(1).Cells(2).ReadOnly = False
'    '                    .Rows(1).Cells(3).ReadOnly = False
'    '                    .Rows(1).Cells(4).ReadOnly = False
'    '                    .Rows(1).Cells(5).Value = ds.Tables("A").Rows(0).Item("u1Qty")

'    '                    .Rows.Add()
'    '                    .Rows(2).Cells(0).Value = ds.Tables("A").Rows(0).Item("u2Name")
'    '                    .Rows(2).Height = 38
'    '                    .Rows(2).Cells(0).ReadOnly = True
'    '                    .Rows(2).Cells(1).ReadOnly = True
'    '                    .Rows(2).Cells(2).ReadOnly = False
'    '                    .Rows(2).Cells(3).ReadOnly = False
'    '                    .Rows(2).Cells(4).ReadOnly = False
'    '                    .Rows(2).Cells(5).Value = ds.Tables("A").Rows(0).Item("u2Qty")
'    '                    If ds.Tables("A").Rows(0).Item("u2Name").ToString = "" Then .Rows(2).Visible = False

'    '                    .Rows.Add()
'    '                    .Rows(3).Cells(0).Value = ds.Tables("A").Rows(0).Item("u3Name")
'    '                    .Rows(3).Height = 38
'    '                    .Rows(3).Cells(0).ReadOnly = True
'    '                    .Rows(3).Cells(1).ReadOnly = True
'    '                    .Rows(3).Cells(2).ReadOnly = False
'    '                    .Rows(3).Cells(3).ReadOnly = False
'    '                    .Rows(3).Cells(4).ReadOnly = False
'    '                    .Rows(3).Cells(5).Value = ds.Tables("A").Rows(0).Item("u3Qty")
'    '                    If ds.Tables("A").Rows(0).Item("u3Name").ToString = "" Then .Rows(3).Visible = False

'    '                    .Rows.Add()
'    '                    .Rows(4).Cells(0).Value = ds.Tables("A").Rows(0).Item("u4Name")
'    '                    .Rows(4).Height = 38
'    '                    .Rows(4).Cells(0).ReadOnly = True
'    '                    .Rows(4).Cells(1).ReadOnly = True
'    '                    .Rows(4).Cells(2).ReadOnly = False
'    '                    .Rows(4).Cells(3).ReadOnly = False
'    '                    .Rows(4).Cells(4).ReadOnly = False
'    '                    .Rows(4).Cells(5).Value = ds.Tables("A").Rows(0).Item("u4Qty")
'    '                    If ds.Tables("A").Rows(0).Item("u4Name").ToString = "" Then .Rows(4).Visible = False
'    '                End With

'    '                'lblSaleUnit.Text = "အရောင်း Unit (" & s_ & ")"
'    '                'lblU1Sale.Text = .Item("u1Name")
'    '                'lblU2Sale.Text = .Item("u2Name")
'    '                'lblU3Sale.Text = .Item("u3Name")
'    '                'lblU4Sale.Text = .Item("u4Name")
'    '                'Visi_SUnit()
'    '            End With

'    '        Else
'    '            DgvPrice.Rows.Clear()
'    '            'sUAID.Text = ""
'    '            'lblSaleUnit.Text = ""
'    '            'LbluPrc()
'    '        End If

'    '    Catch ex As Exception
'    '        MsgBox("Error : " & ex.Message)
'    '    End Try
'    'End Sub
'    Private Sub SetCurrency(ByVal s As String)
'        lblKsSale1_U1.Text = s
'        lblKsSale2_U1.Text = s
'        lblKsSale3_U1.Text = s
'        lblKsSale1_U2.Text = s
'        lblKsSale2_U2.Text = s
'        lblKsSale3_U2.Text = s
'        lblKsSale1_U3.Text = s
'        lblKsSale2_U3.Text = s
'        lblKsSale3_U3.Text = s
'    End Sub
'    Public Async Sub ReportSellByDate(ByVal cboDoType As String, ByVal CboSerch As String, ByVal Store As String)
'        Try
'            Dim jsonObject As New JObject()
'            jsonObject("RegKey") = RegKey
'            jsonObject("LoginStore") = Store 'LoginStore
'            jsonObject("cboDoType") = cboDoType
'            jsonObject("CboBlcSerch") = CboSerch
'            Dim jsonToSend As String = jsonObject.ToString()
'            Dim dt As DataTable
'            Me.Cursor = Cursors.WaitCursor
'            Dim api As ApiResult = Await PostJsonToApi_DT("Stock/ReportSellByDateSetPrice_2", jsonToSend)
'            Me.Cursor = Cursors.Arrow
'            If api.Success Then
'                dt = api.Table
'            Else
'                With FrmWarrningDialog
'                    .lblData.Text = ("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                    .ShowDialog()
'                End With
'                'MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'                Exit Sub
'            End If
'            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'                Dgv_Row.Rows.Clear()
'                For i As Integer = 0 To dt.Rows().Count - 1
'                    Dgv_Row.Rows.Add()
'                    With Dgv_Row.Rows(i)
'                        .Cells(0).Value = i + 1
'                        .Cells(1).Value = dt.Rows(i).Item("Store").ToString
'                        .Cells(2).Value = dt.Rows(i).Item("Barcode").ToString
'                        .Cells(3).Value = dt.Rows(i).Item("StockName").ToString
'                        .Cells(4).Value = dt.Rows(i).Item("Catg").ToString
'                        .Cells(5).Value = dt.Rows(i).Item("SubCatg").ToString
'                        .Cells(6).Value = dt.Rows(i).Item("AID")
'                        .Cells(7).Value = dt.Rows(i).Item("CrStd")
'                        .Cells(8).Value = dt.Rows(i).Item("BrdnName").ToString
'                        .Height = 38
'                    End With
'                Next
'                Rpt_Print_Label = "Sale Price"
'                Rpt_Print_Dgv = Dgv_Row
'            End If
'        Catch ex As Exception
'            Me.Cursor = Cursors.Arrow
'            MsgBox("Error: " & ex.Message)
'        End Try

'    End Sub
'    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
'        If sAID = 0 Then
'            With FrmNoData
'                .data_ = ("Select Data First!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If

'        With FrmYesNoDiaglo
'            .lblStatus.Text = "Save new price?"
'            .ShowDialog()
'            If .isYes Then
'                EditByOne()
'            End If
'        End With
'    End Sub

'    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
'        If Dgv_Row.Rows.Count > 0 Then
'            If grpUpdatePriceData <> "" Then
'                FrmUpdatePriceByList.lblInfo.Text = grpUpdatePriceData
'                FrmUpdatePriceByList.ShowDialog()
'                Dgv_Row.Rows.Clear()
'                txtClrs()
'            Else
'                With FrmNoData
'                    .data_ = "အမျိုးအစား, အမျိုးအစားခွဲ, Brand အလိုက်ရှာထားသောပစ္စည်းများကိုသာ ပြင်နိုင်ပါသည်"
'                    .ShowDialog()
'                End With
'            End If

'        Else
'                With FrmNoData
'                .data_ = "Select Data First!"
'                .ShowDialog()
'            End With
'        End If
'    End Sub

'    Private Sub EditByOne()
'        Dim upd As String = ""
'        Dim jsonObjectnew As New JObject()
'        jsonObjectnew("rkey") = RegKey
'        jsonObjectnew("CrStd") = CrStd_
'        If chkActionAllStore.Checked = False Then
'            jsonObjectnew("Store") = Store_ '
'        Else
'            jsonObjectnew("Store") = ""
'        End If

'        jsonObjectnew("Barcode") = Barcode_
'        jsonObjectnew("RegAcNo") = RegAcNo
'        'jsonObjectnew("AID") = sAID.ToString
'        jsonObjectnew("StockName") = StockName_
'        'jsonObjectnew("D1") = ChangeNumber(.Rows(0).Cells(2).Value.ToString).ToString
'        '    jsonObjectnew("D2") = ChangeNumber(.Rows(0).Cells(3).Value.ToString).ToString
'        '    jsonObjectnew("D3") = ChangeNumber(.Rows(0).Cells(4).Value.ToString).ToString

'        jsonObjectnew("SPrice1") = ChangeNumber(txtSPrice1_U1_Amt.Text).ToString
'        jsonObjectnew("SPrice2") = ChangeNumber(txtSPrice2_U1_Amt.Text).ToString
'        jsonObjectnew("SPrice3") = ChangeNumber(txtSPrice3_U1_Amt.Text).ToString

'        jsonObjectnew("Su2Price1") = ChangeNumber(txtSPrice1_U2_Amt.Text).ToString
'        jsonObjectnew("Su2Price2") = ChangeNumber(txtSPrice2_U2_Amt.Text).ToString
'        jsonObjectnew("Su2Price3") = ChangeNumber(txtSPrice3_U2_Amt.Text).ToString

'        jsonObjectnew("Su3Price1") = ChangeNumber(txtSPrice1_U3_Amt.Text).ToString
'        jsonObjectnew("Su3Price2") = ChangeNumber(txtSPrice2_U3_Amt.Text).ToString
'        jsonObjectnew("Su3Price3") = ChangeNumber(txtSPrice3_U3_Amt.Text).ToString

'        'jsonObjectnew("Su4Price1") = ChangeNumber(.Rows(4).Cells(2).Value.ToString).ToString
'        '    jsonObjectnew("Su4Price2") = ChangeNumber(.Rows(4).Cells(3).Value.ToString).ToString
'        '    jsonObjectnew("Su4Price3") = ChangeNumber(.Rows(4).Cells(4).Value.ToString).ToString
'        Dim jsonToSendnew As String = jsonObjectnew.ToString()
'        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdateStockPrice_UpDown_Amount_ByOne", jsonToSendnew)
'        If responseDictnew.ContainsKey("message") Then
'            If responseDictnew("std") = 0 Then
'            End If
'            With FrmNoData
'                .data_ = responseDictnew("message").ToString
'                .ShowDialog()
'            End With
'        End If
'        'Dgv_Row.Rows.Clear()
'        txtClrs()

'    End Sub

'    Private isChanging As Boolean = False
'    Private Sub chkActionAllStore_CheckedChanged(sender As Object, e As EventArgs) Handles chkActionAllStore.CheckedChanged

'        If isChanging Then Exit Sub
'        If chkActionAllStore.Checked Then
'            With FrmNoData
'                .data_ = "ရောင်းဈေးအသစ်ကို ဆိုင်အားလုံးတွင် သတ်မှတ်မည်?"
'                .ShowDialog()
'            End With
'            'isChanging = False
'            'Dim Result As DialogResult = MessageBox.Show("Store အားလုံး၏ Price ကို Update ပြုလုပ်မည်ဖြစ်ပါသည်။" & vbCrLf & vbCrLf &
'            '"ဆက်လက်လုပ်ဆောင်လိုပါသလား?",
'            '"Warning",
'            'MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
'            'If Result = DialogResult.No Then
'            '    isChanging = True
'            '    chkActionAllStore.Checked = False
'            '    isChanging = False
'            '    Exit Sub
'            'End If
'        End If
'    End Sub

'End Class
