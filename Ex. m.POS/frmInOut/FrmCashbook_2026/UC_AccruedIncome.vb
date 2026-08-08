Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class UC_AccruedIncome
    Public OAID As Integer

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Sub LoadIni()
        OAID = 0
        LoadCustCatg()
    End Sub
    Public Sub DoAction()
        If String.IsNullOrWhiteSpace(FrmCashIn._activeCashInCode) Then
            MessageBox.Show("ငွေအဝင်အမျိုးအစား အရင်ရွေးပါ။", "Cash In", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim TranAmt As Double = ChangeNumber(Me.txtAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        If OAID = 0 Then
            MsgBox("အမည် ရွေးချယ်ပါ။")
            Exit Sub
        End If

        Dim abt As String = "" ' UnUsedRemove(cboAboutTitle.Text)
        Dim rmk As String = UnUsedRemove(Me.txtRemark.Text)

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("Type") = FrmCashIn._activeCashInCode 'GetDoType()
        jsonObjectnew("Amount") = TranAmt.ToString
        jsonObjectnew("OAID") = OAID.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("rmk") = rmk
        'jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore
        jsonObjectnew("RegAcNo") = RegAcNo
        Me.Cursor = Cursors.WaitCursor
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoActionForNoCashBook", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtClrs()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    ' FrmCashIn._activeCashInCode =  "YaYanShiIncome"
    'Private Function GetDoType() As String
    '    Dim rtn As String = ""
    '    Select Case Me.Text
    '        Case "ပေးရန်ရှိအသုံးစားရိတ် (မှတ်တမ်း)"
    '            rtn = "PaYanShiExpense"
    '        Case "ရရန်ရှိဝင်ငွေ (မှတ်တမ်း)"
    '            rtn = "YaYanShiIncome"
    '    End Select
    '    Return rtn
    'End Function

    Private Sub txtClrs()
        OAID = 0
        Me.txtSCName.Text = ""
        Me.txtRemark.Text = ""
        Me.txtAmount.Text = ""
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        OAID = 0
        FrmOtherUserList.type = FrmCashIn._activeCashInCode
        FrmOtherUserAdd.ShowDialog()
        LoadCustCatg()
    End Sub
    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        Dim qy As String = "Select CName From TblOProfile Where Type = '" & FrmCashIn._activeCashInCode & "'"
        da = New SQLiteDataAdapter(qy, con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("CName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        Me.txtSCName.DataSource = ds.Tables("A")
        Me.txtSCName.DisplayMember = "CName"
    End Sub
    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            OAID = GetString_to_ID_off("Select AID From TblOProfile Where CName = '" & txtSCName.Text & "' and Type = '" & FrmCashIn._activeCashInCode & "'")
        Else
            OAID = 0
        End If
    End Sub
End Class

'Private Sub DgvRow_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvRow.CellFormatting
'    If e.RowIndex < 0 Then Exit Sub
'    If DgvRow.Columns(e.ColumnIndex).Name = "Column4" Then
'        e.Value = My.Resources.Resources.book_in_dgv
'        e.FormattingApplied = True

'    ElseIf DgvRow.Columns(e.ColumnIndex).Name = "Column5" Then
'        e.Value = My.Resources.Resources.del_in_dgv
'        e.FormattingApplied = True
'    End If
'End Sub
'Private Sub DgvRow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRow.CellClick
'    If e.RowIndex < 0 Then Exit Sub
'    If DgvRow.Columns(e.ColumnIndex).Name = "Column4" Then
'        Try
'            Edit()
'        Catch ex As Exception

'        End Try
'    ElseIf DgvRow.Columns(e.ColumnIndex).Name = "Column5" Then
'        Try
'            Dele()
'        Catch ex As Exception

'        End Try
'    End If
'End Sub
'Private Sub Dele()
'    Try
'        Dim aid As String = DgvRow.CurrentRow.Cells(4).Value.ToString
'        If aid <> "" Then
'            Dim d2 As Integer = MessageBox.Show("ဖျက်မည် " & DgvRow.CurrentRow.Cells(0).Value.ToString & " ?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
'            If d2 <> 6 Then
'                Exit Sub
'            End If
'            Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
'            Dim jsonObjectnew As New JObject()
'            jsonObjectnew("aid") = aid
'            jsonObjectnew("Amt") = bank.ToString
'            jsonObjectnew("MeText") = Me.Text
'            jsonObjectnew("RegAcNo") = RegAcNo
'            jsonObjectnew("RegKey") = RegKey
'            Dim jsonToSendnew As String = jsonObjectnew.ToString()
'            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_NoCashBook", jsonToSendnew)
'            If responseDictnew.ContainsKey("message") Then
'                If responseDictnew("std") = 0 Then
'                    loadNoCashBook()
'                End If
'                MsgBox(responseDictnew("message").ToString)
'            End If
'        End If
'    Catch ex As Exception

'    End Try
'End Sub
'Private Sub Edit()
'    Try
'        Dim aid As String = DgvRow.CurrentRow.Cells(4).Value.ToString
'        Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
'        If aid <> "" Then
'            With FrmEditPreExpenses
'                .txtAmt.Text = Tp(bank)
'                .ShowDialog()
'                If .isEdited Then
'                    Dim eAmt As Double = ChangeNumber(.txtAmt.Text)
'                    Dim jsonObjectnew As New JObject()
'                    jsonObjectnew("aid") = aid
'                    jsonObjectnew("eAmt") = eAmt.ToString
'                    jsonObjectnew("MeText") = Me.Text
'                    jsonObjectnew("RegAcNo") = RegAcNo
'                    jsonObjectnew("RegKey") = RegKey
'                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
'                    Me.Cursor = Cursors.WaitCursor
'                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Edit_NoCashBook", jsonToSendnew)
'                    Me.Cursor = Cursors.Arrow
'                    If responseDictnew.ContainsKey("message") Then
'                        If responseDictnew("std") = 0 Then
'                            loadNoCashBook()
'                            txtClrs()
'                        End If
'                        MsgBox(responseDictnew("message").ToString)
'                    End If
'                End If
'            End With
'        End If
'    Catch ex As Exception
'        Me.Cursor = Cursors.Arrow
'    End Try
'End Sub
'Private Async Sub loadNoCashBook()
'    Try
'        DgvRow.Rows.Clear()
'        Dim jsonObject As New JObject()
'        jsonObject("RegKey") = RegKey
'        jsonObject("type") = GetDoType()
'        Dim LDate As String = LoginDate.ToString("yyyy-MM-dd")
'        jsonObject("LoginDate") = LDate
'        Dim jsonToSend As String = jsonObject.ToString()
'        Dim dt As DataTable
'        Dim api As ApiResult = Await PostJsonToApi_DT("Cash/loadNoCashBook", jsonToSend)
'        If api.Success Then
'            dt = api.Table
'        Else
'            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
'            Exit Sub
'        End If

'        'With DgvRow
'        '    .DataSource = Nothing
'        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
'            For j As Integer = 0 To dt.Rows().Count - 1
'                DgvRow.Rows.Add()
'                With dt.Rows(j)
'                    DgvRow.Rows(j).Cells(0).Value = .Item("Name_").ToString
'                    DgvRow.Rows(j).Cells(1).Value = .Item("IDate").ToString
'                    DgvRow.Rows(j).Cells(2).Value = .Item("Amt")
'                    DgvRow.Rows(j).Cells(3).Value = .Item("Remark").ToString
'                    DgvRow.Rows(j).Cells(4).Value = .Item("AID")
'                End With
'            Next

'            DgvRow.DefaultCellStyle.WrapMode = DataGridViewTriState.True
'            DgvRow.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
'        End If
'        'End With

'    Catch ex As Exception
'        Me.Cursor = Cursors.Arrow
'        MsgBox("message: " & ex.Message)
'    End Try
'End Sub
