Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class FrmFixedConsignPaid
    Public FixCgnAID As Integer
    Public OthAID As Integer
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    'Private Sub LoadConsigFixed()
    '    Try
    '        Dim jsonObject As New JObject()
    '        jsonObject("RegKey") = RegKey
    '        Dim jsonToSend As String = jsonObject.ToString()
    '        Dim api As ApiResult = PostJsonToApi_DT("UCFix/getFixedConsignItem", jsonToSend)
    '        If api.Success Then
    '            FixedCgn_Table = api.Table
    '        Else
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '        End If

    '        cboFixedItem.DataSource = FixedCgn_Table
    '        cboFixedItem.DisplayMember = "FixedName"
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try

    'End Sub
    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor

        FixCgnAID = 0
        'LoadConsigFixed()

        txtCashAccount.Text = LoginCashAccount

        'CashAccount_Table = Api_DtTable("http://" & ApiUrl & "/api/Shop/sp_getCashAccountCashBankAmount/" & DbName & "/" & RegKey & "/" & LoginCashAccount.Replace("/", "^") & "/" & LoginStore.Replace("/", "^"))
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("LoginCashAccount") = LoginCashAccount
        jsonObject("LoginStore") = LoginStore
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_DT("Shop/sp_getCashAccountCashBankAmount_2", jsonToSend)
        If api.Success Then
            CashAccount_Table = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            'Exit Sub
        End If

        cboCashBank.DataSource = CashAccount_Table
        cboCashBank.DisplayMember = "Account"

        DgvDesign2(DgvRow)
        If FixCgnAID > 0 Then loadToday()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        LoadAmount()
        Me.Cursor = Cursors.Arrow
    End Sub
    'Private Sub cboFixedItem_DropDownClosed(sender As Object, e As EventArgs)
    '    If cboFixedItem.Text <> "" Then
    '        'OAID,BlcAID,AID,FixedName,Remark,NetAmount,Amount,CName,Paid
    '        'txtOName.Text = (From r In FixedCgn_Table.AsEnumerable()
    '        '                 Where r.Field(Of String)("FixedName") = cboFixedItem.Text
    '        '                 Select r.Field(Of String)("CName")).FirstOrDefault()

    '        'Dim result = (From r In FixedCgn_Table.AsEnumerable()
    '        '              Where r.Field(Of String)("FixedName") = cboFixedItem.Text
    '        '              Select New With {
    '        '      .CName = r("CName").ToString(),
    '        '      .Amount = If(IsDBNull(r("Amount")), 0, Convert.ToDouble(r("Amount"))),
    '        '      .Remark = r("Remark").ToString()
    '        '  }).FirstOrDefault()

    '        'If result IsNot Nothing Then
    '        '    txtOName.Text = result.CName
    '        '    txtAmount.Text = result.Amount.ToString()
    '        '    txtRemark.Text = result.Remark
    '        'End If

    '        Dim result = (From r In FixedCgn_Table.AsEnumerable()
    '                      Where r.Field(Of String)("FixedName") = cboFixedItem.Text
    '                      Select (
    '            r("CName").ToString,
    '            r("NetAmount").ToString,
    '            r("Paid").ToString, r("AID").ToString,
    '                             r("OAID").ToString
    '          )).FirstOrDefault()

    '        txtOName.Text = result.Item1
    '        txtAmount.Text = result.Item2.ToString()
    '        txtPaidAmt.Text = result.Item3
    '        FixCgnAID = ChangeNumber(result.Item4)
    '        OthAID = ChangeNumber(result.Item5)
    '    Else
    '        txtOName.Text = ""
    '        txtAmount.Text = ""
    '        txtPaidAmt.Text = ""
    '        FixCgnAID = 0
    '        OthAID = 0
    '    End If
    'End Sub

    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
                Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("cash") = cash.ToString
                jsonObjectnew("bank") = bank.ToString
                jsonObjectnew("S_AID") = DgvRow.CurrentRow.Cells(4).Value.ToString
                jsonObjectnew("MeText") = Me.Text
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_FixedAssets", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        If FixCgnAID > 0 Then loadToday()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub loadToday()
        Try

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("FixCgnAID") = FixCgnAID.ToString
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("Type") = "OutFxAsstConPaid"
            jsonObject("VNo") = Me.Text ' "ပုံသေပိုင်အရစ်ကျ ပေးချေခြင်း"

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("UCFix/loadToday_CgnPaid", jsonToSend) '"UCFix/loadToday_2"  SY_AID_Fixed
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'IDate,OutAmt,OutAmt_b,AID
            'N'ပုံသေပိုင်ဝယ် (fixed assets)'
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "IDate"
                    .Columns(1).DataPropertyName = "OutAmt"
                    .Columns(2).DataPropertyName = "OutAmt_b"
                    .Columns(3).DataPropertyName = "AID"
                    .Columns(4).DataPropertyName = "SY_AID_Fixed"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(OutAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt_b)", "")
                    R("OutAmt") = r1
                    R("OutAmt_b") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub cboOAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboCashBank.DropDownClosed
        LoadAmount()
    End Sub
    Private Sub LoadAmount()
        If cboCashBank.Text <> "" Then
            Dim getBalance As Double = (From r In CashAccount_Table.AsEnumerable()
                                        Where r.Field(Of String)("Account") = cboCashBank.Text
                                        Select r.Field(Of Double)("Amt")).FirstOrDefault()
            txtOBalance.Text = Tp(getBalance)
        Else
            txtOBalance.Text = "0"
        End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        DoAction()
    End Sub
    Private Sub DoAction()
        If txtCashAccount.Text = "" Then
            MsgBox("invalid your cash account!")
            Exit Sub
        End If
        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If

        Dim Amt As Double = ChangeNumber(txtOBalance.Text)
        If Amt <= 0 Then
            MsgBox("ငွေမလုံလောက်ပါ။")
            Exit Sub
        End If

        Dim TotalAmt As Double = ChangeNumber(txtAmount.Text)
        Dim PaidAmt As Double = ChangeNumber(txtPaidAmt.Text)
        Dim NowAmt As Double = ChangeNumber(txtPayAmt.Text)

        If Amt < NowAmt Then
            MsgBox("လက်ကျန်ငွေ မလုံလောက်ပါ။")
            Exit Sub
        End If

        If (PaidAmt + NowAmt) > TotalAmt Then
            MsgBox("ပေးငွေ က ကျသင့်ငွေထက်များနေပါသည်။")
            Exit Sub
        End If
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("txtCashAccount") = txtCashAccount.Text
        jsonObjectnew("cboCashBank") = cboCashBank.Text
        jsonObjectnew("FixCgnAID") = FixCgnAID.ToString
        jsonObjectnew("OthAID") = OthAID.ToString
        jsonObjectnew("abt") = txtCgnItm.Text
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("NowAmt") = NowAmt.ToString
        jsonObjectnew("Type") = "OutFxAsstConPaid"

        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("UCFix/FixedCosgnPaid", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                cboCashBank.SelectedIndex = 0
                txtClrs()
                If FixCgnAID > 0 Then loadToday()
                'FixCgnAID = 0
                'LoadConsigFixed()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        txtRemark.Text = ""
        txtAmount.Text = ""
        txtOBalance.Text = ""
        cboCashBank.SelectedIndex = 0

        txtOName.Text = ""
        txtPayAmt.Text = ""
        txtPaidAmt.Text = ""
        OthAID = 0
        txtCgnItm.Text = ""
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvRow.MouseClick
        Try
            If DgvRow.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvRow.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvRow.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvRow.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 380)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        FrmFixedCogsnItemSelect.ShowDialog()
        If FixCgnAID > 0 Then loadToday()
    End Sub

End Class