Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSupplierPaidByVouOnly

    Public SAID As Integer
    Public CName As String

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

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub FrmCustomerInPaidByVr_Load(sender As Object, e As EventArgs) Handles Me.Load
        SAID = 0
        CName = ""
        txtCName.Text = ""
        DgvDesign2(DGVVr)
        DGVVr.DataSource = Nothing

        If x_VrInPoint = True Then
            DGVVr.Columns(5).DefaultCellStyle.Format = "N2"
            DGVVr.Columns(6).DefaultCellStyle.Format = "N2"
            DGVVr.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            DGVVr.Columns(5).DefaultCellStyle.Format = "N0"
            DGVVr.Columns(6).DefaultCellStyle.Format = "N0"
            DGVVr.Columns(7).DefaultCellStyle.Format = "N0"
        End If

        txtClrs()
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


    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        SAID = 0
        CName = ""
        FrmSupplierInList.filter = "0"
        FrmSupplierInList.ShowDialog()
        FrmSupplierInList.filter = ""
        txtCName.Text = CName
        'If SAID > 0 Then
        '    cboName_TextChanged()
        'End If
    End Sub
    'Private Sub cboName_TextChanged()
    '    Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/FrmSupplierOut_cboName_TextChanged/" & DbName & "/" & RegKey & "/" & SAID)
    '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then

    '        Dim Amt As Double = dt.Rows(0).Item("Amt")
    '        If Amt > 0 Then
    '            txtAmtIn.Text = Tp(Amt)
    '            Label6.Text = "စုစုပေါင်းပေးရန်ကျန်"
    '        Else
    '            txtAmtIn.Text = Tp((-1) * Amt)
    '            Label6.Text = "စုစုပေါင်းရရန်ကျန်"
    '        End If

    '        Dim FrAmt As Double = dt.Rows(0).Item("FrAmt")
    '        If FrAmt > 0 Then
    '            txtAmtInC.Text = Tp(FrAmt)
    '            Label8.Text = "စုစုပေါင်းပေးရန်ကျန်"
    '        Else
    '            txtAmtInC.Text = Tp((-1) * FrAmt)
    '            Label8.Text = "စုစုပေါင်းရရန်ကျန်"
    '        End If
    '        Label12.Text = Std_Currency
    '    Else
    '        txtClrs()
    '    End If
    'End Sub
    Private Sub txtClrs()
        txtCName.Text = ""
        'txtAmtIn.Text = ""
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If SAID = 0 Then
            MsgBox("Supplier အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If
        PaidByVoucher(txtSDate.Value.ToString("yyyy-MM-dd"), txtEDate.Value.ToString("yyyy-MM-dd"), SAID)
    End Sub

    Public Async Sub PaidByVoucher(ByVal sdt As String, ByVal edt As String, ByVal ID As Integer)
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
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/PaidByVouchersupplier_Clean", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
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
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    'Private Sub Dele()
    '    Try
    '        Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
    '        If aid <> "" Then
    '            Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
    '            Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
    '            Dim jsonObjectnew As New JObject()
    '            jsonObjectnew("aid") = aid
    '            jsonObjectnew("cash") = cash.ToString
    '            jsonObjectnew("bank") = bank.ToString
    '            jsonObjectnew("MeText") = Me.Text
    '            jsonObjectnew("RegAcNo") = RegAcNo
    '            jsonObjectnew("RegKey") = RegKey
    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CustomerIn", jsonToSendnew)
    '            If responseDictnew.ContainsKey("message") Then
    '                If responseDictnew("std") = 0 Then
    '                    DgvRow.Rows.Remove(DgvRow.CurrentRow)
    '                    loadToday()
    '                End If
    '                MsgBox(responseDictnew("message").ToString)
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Private Sub Edit()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
    '        Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
    '        Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
    '        If aid <> "" Then
    '            With FrmEditInCashAccount
    '                If bank > 0 Then
    '                    .txtAmt.Text = Tp(bank)
    '                Else
    '                    .txtAmt.Text = Tp(cash)
    '                End If
    '                .ShowDialog()
    '                Dim eAmt As Double = ChangeNumber(.txtAmt.Text)
    '                Dim jsonObjectnew As New JObject()
    '                jsonObjectnew("aid") = aid
    '                jsonObjectnew("cash") = cash.ToString
    '                jsonObjectnew("bank") = bank.ToString
    '                jsonObjectnew("eAmt") = eAmt.ToString
    '                jsonObjectnew("MeText") = Me.Text
    '                jsonObjectnew("RegAcNo") = RegAcNo
    '                jsonObjectnew("RegKey") = RegKey
    '                Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Edit_CustomerOut", jsonToSendnew)
    '                If responseDictnew.ContainsKey("message") Then
    '                    If responseDictnew("std") = 0 Then
    '                        loadToday()
    '                    End If
    '                    MsgBox(responseDictnew("message").ToString)
    '                End If
    '            End With
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Private Sub loadToday()
    '    Try
    '        Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        jsonObject("LoginDate") = LDate
    '        jsonObject("LoginCashAccount") = LoginCashAccount
    '        jsonObject("type") = GetDoType()
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim dt As DataTable
    '        Dim api As ApiResult = PostJsonToApi_DT("Cash/loadToday_SupforPaidByVouAndConsig", jsonToSend)
    '        If api.Success Then
    '            dt = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If
    '        With DgvRow
    '            .DataSource = Nothing
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 4
    '                .Columns(0).DataPropertyName = "Name_"
    '                .Columns(1).DataPropertyName = "OutAmt"
    '                .Columns(2).DataPropertyName = "OutAmt_b"
    '                .Columns(3).DataPropertyName = "AID"
    '                Dim R As DataRow = dt.NewRow
    '                Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
    '                Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
    '                ',InAmt,InAmt_b
    '                Dim rR1 As Double = dt.Compute("SUM(InAmt)", "")
    '                Dim rR2 As Double = dt.Compute("SUM(InAmt_b)", "")
    '                R("Name_") = "ပြင်ဆင်ခြင်းမှ ပြန်ဝင်"
    '                R("OutAmt") = rR1
    '                R("OutAmt_b") = rR2

    '                Dim rw2 As DataRow = dt.NewRow
    '                rw2("Name_") = "Total"
    '                rw2("OutAmt") = r1 - rR1
    '                rw2("OutAmt_b") = r2 - rR2

    '                If rR1 > 0 Or rR2 > 0 Then dt.Rows.Add(R)
    '                dt.Rows.Add(rw2)
    '                .DataSource = dt
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With

    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("message: " & ex.Message)
    '    End Try
    'End Sub

    Private Function GetDoType() As String
        Dim rtn As String = ""
        Select Case Me.Text
            Case "အကြွေးဆပ် (ဘောင်ချာဖြင့်)"
                rtn = "SOutByVou"
            Case "Consigment ပေးငွေ"
                rtn = "SOutConsg"
        End Select
        Return rtn
    End Function

    Private Sub DGVVr_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVVr.CellDoubleClick
        Try
            PaidByVr()
        Catch ex As Exception

        End Try
    End Sub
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
    'Private Sub EditByVr()
    '    Try
    '        Dim CAID_ As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(10).Value.ToString)
    '        If CAID_ = 0 Then
    '            MsgBox("Invalid Supplier!")
    '            Exit Sub
    '        End If
    '        If DGVVr.CurrentRow.Cells(2).Value.ToString = "" Then
    '            MsgBox("Invalid Vr No.!")
    '            Exit Sub
    '        End If
    '        Dim CAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(5).Value.ToString)
    '        Dim PAmt As Integer = ChangeNumber(DGVVr.CurrentRow.Cells(6).Value.ToString)
    '        Dim BAmt As Double = CAmt - PAmt
    '        If BAmt > 0 Then
    '            With FrmSupplierEditByVr
    '                .txtTotal.Text = CAmt
    '                .txtPaidAmt.Text = PAmt
    '                .txtOrgPaidAmt.Text = PAmt
    '                .txtVr.Text = DGVVr.CurrentRow.Cells(2).Value
    '                .txtSDt.Text = DGVVr.CurrentRow.Cells(1).Value
    '                .CAID.Text = CAID_
    '                Dim Name_ As String = ""
    '                Dim jsonObject As New JObject()
    '                jsonObject("RegKey") = RegKey
    '                jsonObject("CAID_") = CAID_.ToString
    '                Dim jsonToSend As String = jsonObject.ToString()
    '                Dim api As ApiResult = PostJsonToApi_DT("Cash/SupplierEditByVr_Name_2", jsonToSend)
    '                If api.Success Then
    '                    Name_ = api.val_1
    '                Else
    '                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                    Exit Sub
    '                End If

    '                If Name_ <> "" Then
    '                    .txtCName.Text = Name_
    '                Else
    '                    .CAID.Text = ""
    '                    .txtCName.Text = ""
    '                    MsgBox("Invalid Customer!")
    '                    Exit Sub
    '                End If
    '                .ShowDialog()
    '            End With
    '        Else
    '            MsgBox("Invalid Qty!")
    '        End If

    '    Catch ex As Exception
    '        MsgBox("message: " & ex.Message)
    '    End Try
    'End Sub
End Class