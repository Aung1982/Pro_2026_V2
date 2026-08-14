
Imports System.Data.SQLite
    Imports Newtonsoft.Json.Linq

    Public Class UC_PaidToSupplier

        Public SAID As Integer
        Public CName As String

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

    Private Sub FrmCustomerInPaidByVr_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Sub LoadIni()
        btnCustomer.BackColor = Color.FromArgb(26, 92, 107)
        btnCustomer.ForeColor = Color.White

        FrmCashOut._activeCashOutCode = "SOutByVou"
        SAID = 0
        CName = ""
        txtSCName.Text = ""
        DesignDGV(DGVVr)
        DGVVr.Rows.Clear()

        If x_VrInPoint = True Then
            DGVVr.Columns(5).DefaultCellStyle.Format = "N2"
            DGVVr.Columns(6).DefaultCellStyle.Format = "N2"
            DGVVr.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            DGVVr.Columns(5).DefaultCellStyle.Format = "N0"
            DGVVr.Columns(6).DefaultCellStyle.Format = "N0"
            DGVVr.Columns(7).DefaultCellStyle.Format = "N0"
        End If
        LoadCustCatg()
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

    '    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
    '        SAID = 0
    '        CName = ""
    '        FrmSupplierInList.filter = "0"
    '        FrmSupplierInList.ShowDialog()
    '        FrmSupplierInList.filter = ""
    '        txtCName.Text = CName

    'End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles Button15.Click
            If SAID = 0 Then
                MsgBox("Supplier အမည် ရွေးချယ်ပါ။")
                Exit Sub
            End If
            PaidByVoucher(txtSDate.Value.ToString("yyyy-MM-dd"), txtEDate.Value.ToString("yyyy-MM-dd"), SAID)
        End Sub

    Public Sub PaidByVoucher(ByVal sdt As String, ByVal edt As String, ByVal ID As Integer)
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim Currency As String = ""
            If Std_Currency <> "" Then
                DGVVr.Columns(8).Visible = True
                Currency = Std_Currency
            Else
                Currency = "Nothing"
                DGVVr.Columns(8).Visible = False
            End If
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Currency") = Currency
            jsonObject("LoginStore") = LoginStore
            jsonObject("CID") = ID.ToString
            jsonObject("sdt") = sdt
            jsonObject("edt") = edt
            'jsonObject("findString") = findtype
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/PaidByVouchersupplier_Clean", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            DGVVr.Rows.Clear()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGVVr.Rows.Add()
                    With dt.Rows(j)
                        DGVVr.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGVVr.Rows(j).Cells(1).Value = .Item("IDate").ToString
                        DGVVr.Rows(j).Cells(2).Value = .Item("VNo").ToString
                        DGVVr.Rows(j).Cells(3).Value = .Item("CName").ToString
                        DGVVr.Rows(j).Cells(4).Value = .Item("Qty").ToString
                        DGVVr.Rows(j).Cells(6).Value = .Item("Total").ToString
                        DGVVr.Rows(j).Cells(7).Value = .Item("paidAmt").ToString
                        DGVVr.Rows(j).Cells(8).Value = .Item("BlcAmt").ToString
                        DGVVr.Rows(j).Cells(9).Value = .Item("CSign").ToString
                        DGVVr.Rows(j).Cells(10).Value = .Item("Store").ToString
                        DGVVr.Rows(j).Cells(11).Value = .Item("SID").ToString
                        DGVVr.Rows(j).Height = 40
                    End With
                Next
            End If

            'With DGVVr
            '    .DataSource = Nothing
            '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '        .AutoGenerateColumns = False
            '        .ColumnCount = 11
            '        .Columns(0).DataPropertyName = "Row"
            '        .Columns(1).DataPropertyName = "IDate"
            '        .Columns(2).DataPropertyName = "VNo"
            '        .Columns(3).DataPropertyName = "CName"
            '        .Columns(4).DataPropertyName = "Qty"
            '        .Columns(5).DataPropertyName = "Total"
            '        .Columns(6).DataPropertyName = "paidAmt"
            '        .Columns(7).DataPropertyName = "BlcAmt"
            '        .Columns(8).DataPropertyName = "CSign"
            '        .Columns(9).DataPropertyName = "Store"
            '        .Columns(10).DataPropertyName = "SID"
            '        .DataSource = dt
            '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            '    End If
            'End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    'Private Function GetDoType() As String
    '        Dim rtn As String = ""
    '        Select Case Me.Text
    '            Case "အကြွေးဆပ် (ဘောင်ချာဖြင့်)"
    '                rtn = "SOutByVou"
    '            Case "Consigment ပေးငွေ"
    '                rtn = "SOutConsg"
    '        End Select
    '        Return rtn
    '    End Function

    'Private Sub DGVVr_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVVr.CellDoubleClick
    '        Try
    '            PaidByVr()
    '        Catch ex As Exception

    '        End Try
    '    End Sub
    Private Sub PaidByVr()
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
                    .txtVr.Text = DGVVr.CurrentRow.Cells(2).Value
                    .txtCName.Text = DGVVr.CurrentRow.Cells(3).Value
                    Dim v_() As String = Find_CustData(CAID_)
                    .txtAddress.Text = v_(1)
                    .txtPh.Text = v_(0)
                    .CAID.Text = CAID_
                    .ShowDialog()
                    'loadToday()
                End With
            Else
                MsgBox("Invalid Qty!")
            End If
        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select SName From TblSProfile Where isConsign = 0", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("SName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        Me.txtSCName.DataSource = ds.Tables("A")
        Me.txtSCName.DisplayMember = "SName"
    End Sub
    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            SAID = GetString_to_ID_off("Select AID From TblSProfile Where SName = '" & txtSCName.Text & "' and isConsign = 0")
        Else
            SAID = 0
        End If
    End Sub
    '===========================
    Private Sub DGVVr_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGVVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DGVVr.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvVr_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVVr.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DGVVr.Columns(e.ColumnIndex).Name = "Column1" Then
            PaidByVr()
        End If
    End Sub

End Class