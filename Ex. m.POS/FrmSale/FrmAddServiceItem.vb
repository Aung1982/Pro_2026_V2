Imports System.Data.SQLite
Imports System.Reflection
Imports System.Security.Cryptography
Imports System.Windows.Input
Imports Newtonsoft.Json.Linq

Public Class FrmAddServiceItem
    Public CAID As Integer
    Public CName, CPh, CAddress As String
    Public DraftNo As String
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        CAID = 0
        CName = ""
        CPh = ""
        CAddress = ""

        FrmCustomerInList.isDeli = False
        FrmCustomerInList.lblTile.Text = "ဝယ်သူ အမည်ရွေးချယ်ရန်"

        FrmCustomerInList.ShowDialog()
        txtCName.Text = CName
        'txtAddress.Text = CAddress
    End Sub

    Private Sub DgvDesign2(ByVal dgv As DataGridView)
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

    Private Sub FrmAddServiceItem_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign2(SaleDgv)
        'SaleDgv.Rows.Clear()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        load_()
    End Sub

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles SaleDgv.MouseClick
        Try
            If SaleDgv.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = SaleDgv.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = SaleDgv.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = SaleDgv.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 370)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            SaleDgv.Rows.Remove(SaleDgv.CurrentRow)
            'Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            'If aid <> "" Then
            '    Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
            '    Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)

            '    Dim jsonObjectnew As New JObject()
            '    jsonObjectnew("aid") = aid
            '    jsonObjectnew("cash") = cash.ToString
            '    jsonObjectnew("bank") = bank.ToString
            '    jsonObjectnew("MeText") = Me.Text
            '    jsonObjectnew("RegAcNo") = RegAcNo
            '    jsonObjectnew("RegKey") = RegKey

            '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
            '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CustomerIn", jsonToSendnew)
            '    If responseDictnew.ContainsKey("message") Then
            '        If responseDictnew("std") = 0 Then
            '            loadToday()
            '        End If
            '        MsgBox(responseDictnew("message").ToString)
            '    End If
            'End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtItem_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItem.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtItem.Text = UnUsedRemove(txtItem.Text)
                If txtItem.Text = "" Then
                    MsgBox("အမည် ထည့်ပါ။")
                    Exit Sub
                Else
                    txtQty.Focus()
                End If
        End Select

    End Sub
    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtRemark.Focus()
        End Select
    End Sub
    Private Sub txtRemark_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRemark.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtItem.Text = UnUsedRemove(txtItem.Text)
                txtQty.Text = UnUsedRemove(txtQty.Text)
                txtRemark.Text = UnUsedRemove(txtRemark.Text)
                If txtItem.Text = "" And txtQty.Text = "" Then
                    MsgBox("အမည် နှင့်  အရေအတွက်ထည့်ပါ ထည့်ပါ။")
                    Exit Sub
                Else
                    Load_DGV()
                    txtItem.Text = ""
                    txtQty.Text = ""
                    txtRemark.Text = ""
                    txtItem.Focus()
                End If
        End Select
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim rw As Integer = SaleDgv.Rows.Count
        If rw = 0 Then
            MsgBox("စာရင်းသွင်းရန် data မရှိပါ။")
            Exit Sub
        End If
        If CAID = 0 Then
            MsgBox("Customer အမည် ထည့်ပါ။")
            Exit Sub
        End If
        SaveDraft()
    End Sub
    Public Sub SaveDraft()

        'off_m = off_m + "INSERT INTO TblSSaveDraft (VrNo,StockName,Store,CID,rKey) values (N'";
        '            off_m = off_m + VID + "',N'§Special',N'" + LoginStore + "','" + CID + "','" + rkey + "');";
        Dim orderList As New List(Of Dictionary(Of String, String))()
        Dim jsonObject As New JObject()
        For j As Integer = 0 To SaleDgv.Rows.Count - 1
            Dim map As New Dictionary(Of String, String)()
            map("txtItem") = SaleDgv.Rows(j).Cells(1).Value.ToString
            map("txtQty") = SaleDgv.Rows(j).Cells(2).Value.ToString
            map("txtRemark") = SaleDgv.Rows(j).Cells(3).Value.ToString
            orderList.Add(map)
        Next
        jsonObject("VID") = DraftNo
        jsonObject("rkey") = RegKey
        jsonObject("LoginStore") = LoginStore
        jsonObject("LoginUser") = LoginUser
        jsonObject("CID") = CAID.ToString
        jsonObject("CName") = CName
        jsonObject("Staff") = cboStaffName.Text

        jsonObject("address") = JArray.FromObject(orderList)
        Dim jsonToSendnew1 As String = jsonObject.ToString()
        Dim responseDictnew1 As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveDraftServiceItem", jsonToSendnew1)
        If responseDictnew1.ContainsKey("message") Then
            If responseDictnew1("std") = 0 Then
                Print()
                SaleDgv.Rows.Clear()
                DraftNo = ""
                CAID = 0
                CName = ""
                CPh = ""
                CAddress = ""
                txtCName.Text = ""
            End If
            MsgBox(responseDictnew1("message").ToString)
            Me.Close()
        End If
    End Sub

    Private Sub Load_DGV()
        Dim rw As Integer = SaleDgv.Rows.Count
        SaleDgv.Rows.Add()
        SaleDgv.Rows(rw).Cells(0).Value = rw + 1
        SaleDgv.Rows(rw).Cells(1).Value = txtItem.Text
        SaleDgv.Rows(rw).Cells(2).Value = txtQty.Text
        SaleDgv.Rows(rw).Cells(3).Value = txtRemark.Text
    End Sub

    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
        FrmSalePerson.ShowDialog()
        load_()
    End Sub
    Private Sub load_()
        Try
            Dim qry As String = "Select Staff From TblStaff"
            Dim dt As DataTable
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            Dim R As DataRow = dt.NewRow
            R("Staff") = ""
            dt.Rows.InsertAt(R, 0)
            cboStaffName.DataSource = dt
            cboStaffName.DisplayMember = "Staff"
        Catch ex As Exception

        End Try

    End Sub
    Private Sub Print()
        If chkPrint.Checked = True Then
            AddToVrDGV()
            Dim Lbl_P() As String
            ReDim Lbl_P(9)
            Lbl_P(0) = Label6.Text
            Lbl_P(1) = "" ' "ပေးငွေ"
            Lbl_P(2) = ""
            Lbl_P(3) = ""
            Lbl_P(4) = "" ' "လျော့ငွေ"
            Lbl_P(5) = ""
            Lbl_P(6) = ""
            Lbl_P(7) = ""
            Lbl_P(8) = ""
            Lbl_P(9) = ""
            'Dim tAmt As Double = ChangeNumber(txtAmtIn.Text)
            'Dim pAmt As Double = ChangeNumber(txtAmount.Text)
            'Dim RAmt As Double = ChangeNumber(txtDiscount.Text)

            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
            VouFooterList.Add(Tuple.Create("", "", False))
            VouFooterList.Add(Tuple.Create("", "", False))
            VouFooterList.Add(Tuple.Create("", "", False))

            'VouFooterList.Add(Tuple.Create(Label6.Text, Tpc(tAmt), False))
            'VouFooterList.Add(Tuple.Create("ပေးငွေ", Tpc(pAmt), False))
            'VouFooterList.Add(Tuple.Create("လျော့ငွေ", Tpc(RAmt), False))
            Dim Lbl_Dta() As String
            ReDim Lbl_Dta(9)
            Lbl_Dta(0) = "" ' Tpc(tAmt)
            Lbl_Dta(1) = "" ' Tpc(pAmt)
            Lbl_Dta(2) = ""
            Lbl_Dta(3) = ""
            Lbl_Dta(4) = "" ' Tpc(RAmt)
            Lbl_Dta(5) = ""
            Lbl_Dta(6) = ""
            Lbl_Dta(7) = ""
            Lbl_Dta(8) = ""
            Lbl_Dta(9) = ""

            Dim V_lbl() As String
            ReDim V_lbl(11)
            V_lbl(0) = txtCName.Text
            V_lbl(1) = CAddress ' txtAddress.Text
            V_lbl(2) = CPh ' txtPh.Text
            V_lbl(3) = "( - )" 'txtVr.Text
            V_lbl(4) = LoginDate & ": " & TimeOfDay()
            V_lbl(5) = LoginUser
            V_lbl(6) = ""
            V_lbl(7) = "0"
            V_lbl(8) = ""
            V_lbl(9) = ""
            V_lbl(10) = ""
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, txtCName.Text, False)
        End If
    End Sub
    Private Sub AddToVrDGV()
        'Dim Amt As Double = ChangeNumber(txtAmount.Text)
        'Dim Dis As Double = ChangeNumber(txtDiscount.Text)
        Prt_Vr_DGV_2.Rows.Clear()
        Prt_Vr_DGV_2.Rows.Add()
        'Dim rmk As String = ""
        'If txtRemark.Text <> "" Then rmk = "မှတ်ချက်။    " & txtRemark.Text

        For j As Integer = 0 To SaleDgv.Rows.Count - 1
            With SaleDgv.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = j + 1
                Prt_Vr_DGV_2.Rows(0).Cells(1).Value = .Cells(1).Value.ToString
                Prt_Vr_DGV_2.Rows(0).Cells(2).Value = .Cells(3).Value.ToString
                Prt_Vr_DGV_2.Rows(0).Cells(3).Value = ""
                Prt_Vr_DGV_2.Rows(0).Cells(4).Value = .Cells(2).Value.ToString
                Prt_Vr_DGV_2.Rows(0).Cells(5).Value = ""
                Prt_Vr_DGV_2.Rows(0).Cells(6).Value = "" '.Cells(5).Value.ToString

            End With
        Next
    End Sub


End Class