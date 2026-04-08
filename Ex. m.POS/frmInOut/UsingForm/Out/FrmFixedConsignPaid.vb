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

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtClrs()
        cboCashBank.DataSource = If(LoginCashAccount = "Owner Account", CashAccount_Table, GetCashOnlyTable(False))
        cboCashBank.DisplayMember = "Account"
        cboCashBank.Text = "CASH"

        DgvDesign2(DgvRow)
        'If FixCgnAID > 0 Then loadToday()
    End Sub

    Private Sub Dele()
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
                        'If FixCgnAID > 0 Then loadToday()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Async Sub loadToday()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            'jsonObject("FixCgnAID") = FixCgnAID.ToString
            jsonObject("LoginCashAccount") = LoginCashAccount
            jsonObject("Type") = "OutFxAsstConPaid"
            jsonObject("VNo") = Me.Text ' "ပုံသေပိုင်အရစ်ကျ ပေးချေခြင်း"

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("UCFix/loadToday_CgnPaid", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DoAction()
    End Sub
    Private Sub DoAction()

        If cboCashBank.Text = "" Then
            MsgBox("invalid account!")
            Exit Sub
        End If
        Dim TotalAmt As Double = ChangeNumber(txtAmount.Text)
        Dim PaidAmt As Double = ChangeNumber(txtPaidAmt.Text)
        Dim NowAmt As Double = ChangeNumber(txtPayAmt.Text)

        If (PaidAmt + NowAmt) > TotalAmt Then
            MsgBox("ပေးငွေ က ကျသင့်ငွေထက်များနေပါသည်။")
            Exit Sub
        End If
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        Dim jsonObjectnew As New JObject()

        jsonObjectnew("txtCashAccount") = LoginCashAccount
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
                'If FixCgnAID > 0 Then loadToday()

            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub txtClrs()
        FixCgnAID = 0
        txtRemark.Text = ""
        txtAmount.Text = ""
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

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmFixedCogsnItemSelect.ShowDialog()
        'If FixCgnAID > 0 Then loadToday()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class