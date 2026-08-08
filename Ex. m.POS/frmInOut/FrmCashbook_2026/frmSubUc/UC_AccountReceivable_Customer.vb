Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_AccountReceivable_Customer
    Public CAID As Integer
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
            .RowTemplate.Height = 68
        End With
    End Sub
    Private Sub FrmCustomerInPaidByVr_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        CAID = 0
        CName = ""
        txtSCName.Text = ""
        DesignDGV(DGVVr)
        DGVVr.Rows.Clear()
        LoadCustCatg()
    End Sub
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

    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            CAID = GetString_to_ID_off("Select AID From TblCProfile Where CName = '" & txtSCName.Text & "'")
        Else
            CAID = 0
        End If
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
    Public Async Sub PaidByVouchercusp(ByVal sdt As String, ByVal edt As String, ByVal ID As Integer, ByVal isDeli As Boolean)
        Try
            'If isDeli = False Then
            DGVVr.Columns(11).Visible = False
                'Else
                '    DGVVr.Columns(11).Visible = True
                'End If
                Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sdt") = edt
            jsonObject("edt") = sdt
            jsonObject("LoginStore") = LoginStore
            jsonObject("CID") = ID.ToString
            jsonObject("isDeli") = isDeli
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/PaidByVouchercusp_Clean", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                Me.Cursor = Cursors.Arrow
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
                        DGVVr.Rows(j).Cells(5).Value = .Item("DisTotal").ToString
                        DGVVr.Rows(j).Cells(6).Value = .Item("Total").ToString
                        DGVVr.Rows(j).Cells(7).Value = .Item("paidAmt").ToString
                        DGVVr.Rows(j).Cells(8).Value = .Item("BlcAmt").ToString
                        DGVVr.Rows(j).Cells(9).Value = .Item("Store").ToString
                        DGVVr.Rows(j).Cells(10).Value = .Item("CID").ToString
                        DGVVr.Rows(j).Cells(11).Value = .Item("DName").ToString
                        DGVVr.Rows(j).Cells(12).Value = .Item("DliAID").ToString
                        DGVVr.Rows(j).Cells(13).Value = .Item("DMenAID").ToString
                        DGVVr.Rows(j).Cells(14).Value = .Item("pQty").ToString
                        DGVVr.Rows(j).Height = 40
                    End With
                Next
            End If

            'With DGVVr
            '    .Visible = True
            '    .DataSource = Nothing
            '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '        .AutoGenerateColumns = False
            '        .ColumnCount = 15
            '        .Columns(0).DataPropertyName = "Row"
            '        .Columns(1).DataPropertyName = "IDate"
            '        .Columns(2).DataPropertyName = "VNo"
            '        .Columns(3).DataPropertyName = "CName"
            '        .Columns(4).DataPropertyName = "Qty"
            '        .Columns(5).DataPropertyName = "DisTotal"
            '        .Columns(6).DataPropertyName = "Total"
            '        .Columns(7).DataPropertyName = "paidAmt"
            '        .Columns(8).DataPropertyName = "BlcAmt"
            '        .Columns(9).DataPropertyName = "Store"
            '        .Columns(10).DataPropertyName = "CID"
            '        .Columns(11).DataPropertyName = "DName"
            '        .Columns(12).DataPropertyName = "DliAID"
            '        .Columns(13).DataPropertyName = "DMenAID"
            '        .Columns(14).DataPropertyName = "pQty"
            '        .DataSource = dt
            '        .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            '        .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            '        .Columns(5).Visible = False
            '    End If
            'End With
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    'Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
    '    CAID = 0
    '    CName = ""
    '    Dim abt As String = Me.Text
    '    If abt = "" Then
    '        MsgBox("အကြောင်းအရာ ရွေးချယ်ပါ။")
    '    Else
    '        If Me.Text = "COD" Then
    '            FrmCustomerInList.isDeli = True
    '        Else
    '            FrmCustomerInList.isDeli = False
    '        End If
    '        FrmCustomerInList.ShowDialog()
    '        txtCName.Text = CName

    '    End If
    'End Sub
    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If CAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        FindByVr()
    End Sub
    Private Sub FindByVr()
        Dim dte1 As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim dte2 As String = txtEDate.Value.ToString("yyyy-MM-dd")
        Dim isdli As Boolean = False
        If Me.Text = "COD" Then
            isdli = True
        End If
        PaidByVouchercusp(dte1, dte2, CAID, isdli)
    End Sub
    'Private Function GetDoType() As String
    '    Dim rtn As String = ""
    '    Select Case Me.Text
    '        Case "အကြွေးရငွေ (ဘောင်ချာဖြင့်)"
    '            rtn = "CInByVou"
    '        Case "COD"
    '            rtn = "CInCODYa"
    '    End Select
    '    Return rtn
    'End Function
    'Private Sub DgvRow_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVVr.CellDoubleClick
    '    Try
    '        PaidByVr()
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub PaidByVr()
        Try
            Dim CAID_ As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(10).Value.ToString)
            Dim pQty As Double = ChangeNumber(DGVVr.CurrentRow.Cells(14).Value.ToString)
            Dim Vno As String = (DGVVr.CurrentRow.Cells(2).Value.ToString)
            Dim RtnQty As Double = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = Vno
            jsonObject("CAID_") = CAID_.ToString '
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/Cash_RtnQty_2", jsonToSend)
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
                MsgBox("Invalid Delivery!")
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
                    .Text = Me.Text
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

    Private Sub DGVVr_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGVVr.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DGVVr.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.details_in_dgv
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
