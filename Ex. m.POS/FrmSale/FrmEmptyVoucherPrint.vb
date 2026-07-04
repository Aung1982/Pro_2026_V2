Imports System.Data.SQLite
Imports System.Net

Public Class FrmEmptyVoucherPrint

    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.Fixed3D
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125) ' Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(125, 125, 125) 'Color.Black

            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(125, 125, 125)

            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 247, 247) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38

            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With
    End Sub

    Private Sub FrmEmptyVoucherPrint_Load(sender As Object, e As EventArgs) Handles Me.Load
        AddTitle()
        DesignDGV(SaleDgv)
    End Sub

    Private Sub AddTitle()
        cboType.Items.Clear()
        cboType.Items.Add("Customer")
        cboType.Items.Add("Supplier")
        If is_Delivery Then cboType.Items.Add("Delivery")
        'cboType.Items.Add("Other")
        cboType.Items.Add("ဝန်ထမ်း")
        cboType.Items.Add("Bank")
    End Sub
    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        Select Case cboType.Text
            Case "Customer"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("CName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboName.DataSource = ds.Tables("E")
                cboName.DisplayMember = "CName"

            Case "Supplier"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SName From TblSProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("SName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboName.DataSource = ds.Tables("E")
                cboName.DisplayMember = "SName"

            Case "Delivery"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select DName From TblDProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("DName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboName.DataSource = ds.Tables("E")
                cboName.DisplayMember = "DName"
                'DName as CName,PhNo,Address From TblDProfile
            'Case "Other"
            '    Dim ds As New DataSet
            '    ds = New DataSet()
            '    Dim da As SQLiteDataAdapter
            '    da = New SQLiteDataAdapter("Select DName From TblDProfile", con_off)
            '    da.Fill(ds, "E")
            '    Dim R As DataRow = ds.Tables("E").NewRow
            '    R("SName") = ""
            '    ds.Tables("E").Rows.InsertAt(R, 0)
            '    cboName.DataSource = ds.Tables("E")
            '    cboName.DisplayMember = "DName"
                ' AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank') 

            Case "ဝန်ထမ်း"
                Dim qry As String = "Select Staff From TblStaff"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("Staff") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboName.DataSource = ds.Tables("E")
                cboName.DisplayMember = "Staff"
                'Case "Bank"
        End Select
    End Sub

    Private Sub txtRemark_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItem.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Add_to_Sale()
        End Select
    End Sub
    Private Sub Add_to_Sale()
        txtItem.Text = UnUsedRemove(txtItem.Text)
        If txtItem.Text = "" Then
            'MsgBox("အမည် ထည့်ပါ။")
            With FrmNoData
                .data_ = ("အမည် ထည့်ပါ။")
                .ShowDialog()
            End With
            Exit Sub
        Else
            Load_DGV()
            txtItem.Text = ""
            txtItem.Focus()
        End If
    End Sub
    Private Sub Load_DGV()
        Dim rw As Integer = SaleDgv.Rows.Count
        SaleDgv.Rows.Add()
        SaleDgv.Rows(rw).Cells(0).Value = rw + 1
        SaleDgv.Rows(rw).Cells(1).Value = txtItem.Text
    End Sub
    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Add_to_Sale()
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

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If SaleDgv.Rows.Count > 0 Then
            Print()
            SaleDgv.Rows.Clear()
            txtItem.Text = ""
        Else
            With FrmNoData
                .data_ = ("Print ထုတ်ရန် အချက်အလက်မရှိပါ။")
                .ShowDialog()
            End With
            'MsgBox("Print ထုတ်ရန် အချက်အလက်မရှိပါ။")
        End If
    End Sub

    Private Sub Print()

        AddToVrDGV()
            Dim Lbl_P() As String
            ReDim Lbl_P(9)
            Lbl_P(0) = ""
            Lbl_P(1) = ""
            Lbl_P(2) = ""
            Lbl_P(3) = ""
            Lbl_P(4) = ""
            Lbl_P(5) = ""
            Lbl_P(6) = ""
            Lbl_P(7) = ""
            Lbl_P(8) = ""
            Lbl_P(9) = ""

            VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create("", "", False))
        Dim Lbl_Dta() As String
            ReDim Lbl_Dta(9)
            Lbl_Dta(0) = ""
            Lbl_Dta(1) = ""
            Lbl_Dta(2) = ""
            Lbl_Dta(3) = ""
            Lbl_Dta(4) = ""
            Lbl_Dta(5) = ""
            Lbl_Dta(6) = ""
            Lbl_Dta(7) = ""
            Lbl_Dta(8) = ""
            Lbl_Dta(9) = ""

            Dim V_lbl() As String
            ReDim V_lbl(11)
            V_lbl(0) = cboName.Text
            V_lbl(1) = "" 'txtAddress.Text
            V_lbl(2) = ""
            V_lbl(3) = "" ' txtVr.Text
            V_lbl(4) = LoginDate & ": " & TimeOfDay()
            V_lbl(5) = RegAcNo
            V_lbl(6) = ""
            V_lbl(7) = "0"
            V_lbl(8) = ""
            V_lbl(9) = ""
            V_lbl(10) = ""
            Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, cboName.Text, 2, x_CrPrintStyle, x_VrInDis)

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
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = .Cells(1).Value.ToString
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = "" '.Cells(3).Value.ToString
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = ""
                Prt_Vr_DGV_2.Rows(j).Cells(4).Value = "" ' .Cells(2).Value.ToString
                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = ""
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = "" '.Cells(5).Value.ToString
            End With
        Next
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)
        FrmSelectVrSetup.ShowDialog()
    End Sub
End Class
