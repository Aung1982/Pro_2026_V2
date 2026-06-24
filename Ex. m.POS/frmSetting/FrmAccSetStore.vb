Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class FrmAccSetStore
    'Public CashAccount_ As String
    Private Sub DesignDGV(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub

    Private Sub FrmAccSetStore_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvCust)
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        Me.ControlBox = False
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        If cboStore.Text = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If

        If DgvCust.Rows.Count > 0 Then
            For i As Integer = 0 To DgvCust.Rows.Count - 1
                If cboStore.Text = DgvCust.Rows(i).Cells(1).Value.ToString Then
                    MsgBox("ဆိုင်/ဆိုင်ခွဲ ရှိပြီးသားဖြစ်သည်")
                    Exit Sub
                End If
            Next
        End If

        Dim dCount As Integer = DgvCust.Rows.Count
        DgvCust.Rows.Add()
        DgvCust.Rows(dCount).Cells(0).Value = dCount + 1
        DgvCust.Rows(dCount).Cells(1).Value = cboStore.Text

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtAcc.Text <> "" Then
            Dim sq As String = ""
            For i As Integer = 0 To DgvCust.Rows.Count - 1
                sq = sq & DgvCust.Rows(i).Cells(1).Value.ToString()
                If i <> DgvCust.Rows.Count - 1 Then
                    sq = sq & "£"
                End If
            Next

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("sq") = sq
            jsonObjectnew("txtAcc") = txtAcc.Text
            jsonObjectnew("rKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Update_AccSet_Store", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Me.Close()
                End If
                MsgBox(responseDictnew("message").ToString)
            End If
        Else
            MsgBox("Invalid AID!")
        End If
    End Sub

    Private Sub DgvCust_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvCust.CellDoubleClick
        Try
            Dim d2 As Integer = MessageBox.Show("ဖျက်မည်? Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                DgvCust.Rows.Remove(DgvCust.CurrentRow)
                MsgBox("Delete Complete!(need to Save button)")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    'Private Sub DgvCustCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvCust.CellFormatting
    '    If e.RowIndex < 0 Then Exit Sub
    '    If DgvCust.Columns(e.ColumnIndex).Name = "Column2" Then
    '        e.Value = My.Resources.Resources.Edit_Dgv
    '        e.FormattingApplied = True
    '    End If
    'End Sub
    'Private Sub DgvCust_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvCust.CellClick
    '    Try
    '        If e.RowIndex < 0 Then Exit Sub
    '        If DgvCust.Columns(e.ColumnIndex).Name = "Column2" Then
    '            CashAccount_ = ""
    '            Dim a_ As String = DgvCust.CurrentRow.Cells(1).Value.ToString
    '            If a_ <> "" Then
    '                With FrmCAtoStorePermission
    '                    .txtStore.Text = a_
    '                    .ShowDialog()
    '                    DgvCust.CurrentRow.Cells(2).Value = CashAccount_
    '                    DgvCust.CurrentRow.Cells(4).Value = CashAccount_
    '                End With
    '            Else
    '                MsgBox("Invalid!")
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
End Class