Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmPayYanShiExpense
    Public OAID As Integer
    Public OName As String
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
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

        OAID = 0
        OName = ""
        txtOName.Text = ""
        DgvDesign2(DgvRow)
        loadNoCashBook()

        If x_VrInPoint = True Then
            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N0"
        End If

        Me.ControlBox = False
    End Sub
    Private Sub Dele()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(4).Value.ToString
            If aid <> "" Then
                Dim d2 As Integer = MessageBox.Show("ဖျက်မည် " & DgvRow.CurrentRow.Cells(0).Value.ToString & " ?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 <> 6 Then
                    Exit Sub
                End If
                Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("Amt") = bank.ToString
                jsonObjectnew("MeText") = Me.Text
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_NoCashBook", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        loadNoCashBook()
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(4).Value.ToString
            Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
            If aid <> "" Then
                With FrmEditPreExpenses
                    .txtAmt.Text = Tp(bank)
                    .ShowDialog()
                    If .isEdited Then
                        Dim eAmt As Double = ChangeNumber(.txtAmt.Text)
                        Dim jsonObjectnew As New JObject()
                        jsonObjectnew("aid") = aid
                        jsonObjectnew("eAmt") = eAmt.ToString
                        jsonObjectnew("MeText") = Me.Text
                        jsonObjectnew("RegAcNo") = RegAcNo
                        jsonObjectnew("RegKey") = RegKey
                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                        Me.Cursor = Cursors.WaitCursor
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Edit_NoCashBook", jsonToSendnew)
                        Me.Cursor = Cursors.Arrow
                        If responseDictnew.ContainsKey("message") Then
                            If responseDictnew("std") = 0 Then
                                loadNoCashBook()
                                txtClrs()
                            End If
                            MsgBox(responseDictnew("message").ToString)
                        End If
                    End If
                End With
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Async Sub loadNoCashBook()
        Try
            DgvRow.Rows.Clear()
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("type") = GetDoType()
            Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
            jsonObject("LoginDate") = LDate
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/loadNoCashBook", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            'With DgvRow
            '    .DataSource = Nothing
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvRow.Rows.Add()
                    With dt.Rows(j)
                        DgvRow.Rows(j).Cells(0).Value = .Item("Name_").ToString
                        DgvRow.Rows(j).Cells(1).Value = .Item("IDate").ToString
                        DgvRow.Rows(j).Cells(2).Value = .Item("Amt")
                        DgvRow.Rows(j).Cells(3).Value = .Item("Remark").ToString
                        DgvRow.Rows(j).Cells(4).Value = .Item("AID")
                    End With
                Next

                '.AutoGenerateColumns = False
                '.ColumnCount = 7
                '.Columns(0).DataPropertyName = "Name_"
                '.Columns(1).DataPropertyName = "IDate"
                '.Columns(2).DataPropertyName = "Amt"
                '.Columns(3).DataPropertyName = "Remark"
                '.Columns(4).DataPropertyName = "AID"
                'Dim R As DataRow = dt.NewRow
                'Dim r1 As Double = dt.Compute("SUM(Amt)", "")
                'R("Name_") = "Total"
                'R("Amt") = r1
                'dt.Rows.Add(R)
                '.DataSource = dt
                'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                DgvRow.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DgvRow.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
            'End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DoAction()
    End Sub
    Private Sub DoAction()
        Dim TranAmt As Double = ChangeNumber(txtAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        If OAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If

        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(txtRemark.Text)

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("Type") = GetDoType()
        jsonObjectnew("Amount") = TranAmt.ToString
        jsonObjectnew("OAID") = OAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoActionForNoCashBook", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                OAID = 0
                OName = ""
                txtClrs()

                loadNoCashBook()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Function GetDoType() As String
        Dim rtn As String = ""
        Select Case Me.Text
            Case "ပေးရန်ရှိအသုံးစားရိတ် (မှတ်တမ်း)"
                rtn = "PaYanShiExpense"
            Case "ရရန်ရှိဝင်ငွေ (မှတ်တမ်း)"
                rtn = "YaYanShiIncome"
        End Select
        Return rtn
    End Function

    Private Sub txtClrs()
        txtOName.Text = ""
        txtRemark.Text = ""
        txtAmount.Text = ""
        cboAboutTitle.Text = ""
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        OAID = 0
        OName = ""
        FrmOtherUserList.type = GetDoType()
        FrmOtherUserList.ShowDialog()
        txtOName.Text = OName
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub DgvRow_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRow.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvRow.Columns(e.ColumnIndex).Name = "Column4" Then
            e.Value = My.Resources.Resources.book_in_dgv
            e.FormattingApplied = True

        ElseIf DgvRow.Columns(e.ColumnIndex).Name = "Column5" Then
            e.Value = My.Resources.Resources.del_in_dgv
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DgvRow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRow.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvRow.Columns(e.ColumnIndex).Name = "Column4" Then
            Try
                Edit()
            Catch ex As Exception

            End Try
        ElseIf DgvRow.Columns(e.ColumnIndex).Name = "Column5" Then
            Try
                Dele()
            Catch ex As Exception

            End Try
        End If
    End Sub
End Class

