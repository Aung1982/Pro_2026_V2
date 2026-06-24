Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class FrmCAtoStorePermission
    Public StoreList_ As String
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
        DgvCust.Rows.Clear()
        cboCashAccount.DataSource = Nothing
        Dim filter_ As String = "IN ("
        If StoreList_ <> "" Then
            Dim st() As String = StoreList_.Split(New String() {" , "}, StringSplitOptions.None)
            For i As Integer = 0 To st.Count - 1
                filter_ = filter_ & "'" & st(i) & "'"
                If i <> st.Count - 1 Then
                    filter_ = filter_ & ","
                End If
            Next
            cboCashAccount.DataSource = Get_CashAccountDataTable(filter_ & ")")
            cboCashAccount.DisplayMember = "CashAccount"
        End If
        Me.ControlBox = False
    End Sub

    Private Function Get_CashAccountDataTable(ByVal Store As String) As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            Dim qry As String = "SELECT CashAccount From TblCashAccount Where Store " & Store
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        If cboCashAccount.Text = "" Then
            MsgBox("Select Cash Account!")
            Exit Sub
        End If

        If DgvCust.Rows.Count > 0 Then
            For i As Integer = 0 To DgvCust.Rows.Count - 1
                If cboCashAccount.Text = DgvCust.Rows(i).Cells(1).Value.ToString Then
                    MsgBox("Cash Account ရှိပြီးသားဖြစ်သည်")
                    Exit Sub
                End If
            Next
        End If

        Dim dCount As Integer = DgvCust.Rows.Count
        DgvCust.Rows.Add()
        DgvCust.Rows(dCount).Cells(0).Value = dCount + 1
        DgvCust.Rows(dCount).Cells(1).Value = cboCashAccount.Text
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
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Update_AccSet_CAccount", jsonToSendnew)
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

End Class
