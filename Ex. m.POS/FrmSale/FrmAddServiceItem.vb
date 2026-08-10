Imports System.Data.SQLite
Imports System.Reflection
Imports System.Security.Cryptography
Imports System.Windows.Input
Imports Newtonsoft.Json.Linq

Public Class FrmAddServiceItem
    Public CAID As Integer
    Public CName, CPh, CAddress As String
    Public DraftNo As String

    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
        da.Fill(ds, "A")
        '"Select  AID,CName,PhNo,Address,Town,Division From TblCProfile "
        Dim R As DataRow = ds.Tables("A").NewRow
        R("CName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        txtSCName.DataSource = ds.Tables("A")
        txtSCName.DisplayMember = "CName"
    End Sub

    'Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
    '    If txtSCName.Text <> "" Then
    '        If Intr_Condi = True Then
    '            cData_Online()
    '        Else
    '            cData_Offline()
    '        End If


    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Private Sub cData_Offline()
        Try
            CAID = 0
            CName = ""
            CAddress = ""
            CPh = ""
            Dim dt As DataTable
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblCProfile Where CName = '" & txtSCName.Text & "'", con_off)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                CAID = dt.Rows(0).Item("AID")
                '    Public CName, CPh, CAddress As String
                'lblCDetails.Text = dt.Rows(0).Item("Category").ToString & " " & dt.Rows(0).Item("PhNo").ToString & " " & dt.Rows(0).Item("Town").ToString
                CName = txtSCName.Text
                CAddress = dt.Rows(0).Item("Address").ToString
                CPh = dt.Rows(0).Item("PhNo").ToString
                'town_ = dt.Rows(0).Item("Town").ToString
                'dividion_ = dt.Rows(0).Item("Division").ToString
                'CashLabelStd_off()

            End If
        Catch ex As Exception

            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Exit Sub
            'MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmAddCustomer.ShowDialog()
        LoadCustCatg()
    End Sub

    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft13
            .ColumnHeadersDefaultCellStyle.Font = Ft13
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

    Private Sub FrmAddServiceItem_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(SaleDgv)
        LoadCustCatg()
        'load_()
    End Sub

    Private Sub txtItem_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItem.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtItem.Text = UnUsedRemove(txtItem.Text)
                If txtItem.Text = "" Then
                    'MsgBox("အမည် ထည့်ပါ။")
                    With FrmNoData
                        .data_ = ("အမည် ထည့်ပါ။")
                        .ShowDialog()
                    End With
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
                Add_to_Sale()
        End Select
    End Sub
    Private Sub Add_to_Sale()
        txtItem.Text = UnUsedRemove(txtItem.Text)
        txtQty.Text = UnUsedRemove(txtQty.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        If txtItem.Text = "" And txtQty.Text = "" Then
            'MsgBox("အမည် နှင့်  အရေအတွက်ထည့်ပါ ထည့်ပါ။")
            With FrmNoData
                .data_ = ("အမည် နှင့်  အရေအတွက်ထည့်ပါ ထည့်ပါ။")
                .ShowDialog()
            End With
            Exit Sub
        Else
            Load_DGV()
            txtItem.Text = ""
            txtQty.Text = ""
            txtRemark.Text = ""
            txtItem.Focus()
        End If
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim rw As Integer = SaleDgv.Rows.Count
        If rw = 0 Then
            'MsgBox("စာရင်းသွင်းရန် data မရှိပါ။")
            With FrmNoData
                .data_ = ("စာရင်းသွင်းရန် data မရှိပါ။")
                .ShowDialog()
            End With
            Exit Sub
        End If
        cData_Offline()
        If CAID = 0 Then
            'MsgBox("Customer အမည် ထည့်ပါ။")
            With FrmNoData
                .data_ = ("Customer အမည် ထည့်ပါ။")
                .ShowDialog()
            End With
            Exit Sub
        End If
        SaveDraft()
    End Sub
    Public Sub SaveDraft()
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
        jsonObject("LoginUser") = RegAcNo
        jsonObject("CID") = CAID.ToString
        jsonObject("CName") = CName ' txtSCName.Text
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
                txtSCName.Text = ""
            End If
            With FrmNoData
                .data_ = (responseDictnew1("message").ToString)
                .ShowDialog()
            End With
            'MsgBox(responseDictnew1("message").ToString)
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
            Lbl_P(0) = "" ' Label6.Text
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
            V_lbl(0) = CName ' txtCName.Text
            V_lbl(1) = CAddress ' txtAddress.Text
            V_lbl(2) = CPh ' txtPh.Text
            V_lbl(3) = "( - )" 'txtVr.Text
            V_lbl(4) = LoginDate & ": " & TimeOfDay()
            V_lbl(5) = RegAcNo
            V_lbl(6) = ""
            V_lbl(7) = "0"
            V_lbl(8) = ""
            V_lbl(9) = ""
            V_lbl(10) = ""
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, CName, 0, x_CrPrintStyle, x_VrInDis)
        End If
    End Sub
    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Add_to_Sale()
    End Sub

    Private Sub AddToVrDGV()
        'Dim Amt As Double = ChangeNumber(txtAmount.Text)
        'Dim Dis As Double = ChangeNumber(txtDiscount.Text)
        Prt_Vr_DGV_2.Rows.Clear()
        'Prt_Vr_DGV_2.Rows.Add()
        'Dim rmk As String = ""
        'If txtRemark.Text <> "" Then rmk = "မှတ်ချက်။    " & txtRemark.Text

        For j As Integer = 0 To SaleDgv.Rows.Count - 1
            With SaleDgv.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = j + 1
                Prt_Vr_DGV_2.Rows(0).Cells(1).Value = .Cells(1).Value.ToString
                Prt_Vr_DGV_2.Rows(0).Cells(2).Value = .Cells(3).Value.ToString
                Prt_Vr_DGV_2.Rows(0).Cells(3).Value = .Cells(2).Value.ToString
                Prt_Vr_DGV_2.Rows(0).Cells(4).Value = ""
                Prt_Vr_DGV_2.Rows(0).Cells(5).Value = ""
                Prt_Vr_DGV_2.Rows(0).Cells(6).Value = "" '.Cells(5).Value.ToString

            End With
        Next
    End Sub


    Private Sub SaleDgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles SaleDgv.CellDoubleClick
        Try
            With FrmYesNoDiaglo
                .lblStatus.Text = "ဖျက်မည် Press(Yes)!"
                If .isYes Then
                    SaleDgv.Rows.Remove(SaleDgv.CurrentRow)
                End If
            End With
            'Dim result As DialogResult = MessageBox.Show("ဖျက်မည် Press(Yes)!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            'Select Case result
            '    Case DialogResult.Cancel

            '    Case DialogResult.Yes
            '        Try
            '            SaleDgv.Rows.Remove(SaleDgv.CurrentRow)
            '        Catch ex As Exception

            '        End Try
            'End Select
        Catch ex As Exception

        End Try

    End Sub
End Class