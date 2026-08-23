Imports Newtonsoft.Json.Linq

Public Class FrmDepcrationRecord
    Private isFixed As Boolean
    Private Sub FrmDeperationRecord_Load(sender As Object, e As EventArgs) Handles Me.Load

        DesignDGV(DGV_AllList)
            If x_VrInPoint = True Then
                DGV_AllList.Columns(2).DefaultCellStyle.Format = "N2"
                DGV_AllList.Columns(5).DefaultCellStyle.Format = "N2"
                DGV_AllList.Columns(6).DefaultCellStyle.Format = "N2"
            Else
                DGV_AllList.Columns(2).DefaultCellStyle.Format = "N0"
                DGV_AllList.Columns(5).DefaultCellStyle.Format = "N0"
                DGV_AllList.Columns(6).DefaultCellStyle.Format = "N0"
            End If
            isFixed = False
        End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 230, 230) ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Public Async Sub LoadIni(ByVal cboSearchType As String)
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = "2010-01-01"
            jsonObject("eDt") = Today.Date.ToString("yyyy-MM-dd")
            jsonObject("Type") = cboSearchType
            jsonObject("isLive") = "1"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/GetAssetRemainingValue", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            isFixed = False
            'With DGV_AllList
            '    .DataSource = Nothing
            DGV_AllList.Rows.Clear()

            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGV_AllList.Rows.Add()
                    With dt.Rows(j)
                        DGV_AllList.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGV_AllList.Rows(j).Cells(1).Value = .Item("Abt").ToString
                        DGV_AllList.Rows(j).Cells(2).Value = .Item("FixNetAmount")
                        DGV_AllList.Rows(j).Cells(3).Value = .Item("fixStDate").ToString
                        DGV_AllList.Rows(j).Cells(4).Value = .Item("GetMonth").ToString
                        If .Item("AccDep") < .Item("RemainingValue") Then
                        End If
                        DGV_AllList.Rows(j).Cells(5).Value = .Item("AccDep")
                        DGV_AllList.Rows(j).Cells(6).Value = .Item("RemainingValue")
                        DGV_AllList.Rows(j).Cells(7).Value = .Item("AID")
                        If .Item("isFixed") = 1 Then
                            DGV_AllList.Rows(j).Cells(8).Value = True
                        Else
                            DGV_AllList.Rows(j).Cells(8).Value = False
                        End If
                    End With
                Next
                DGV_AllList.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DGV_AllList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                If cboSearchType = "ပုံသေပိုင်ပစ္စည်း" Then isFixed = True
            End If
            'End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    'Private Sub Dep_Stop()
    '        Try
    '            Dim aid As String = DGV_AllList.CurrentRow.Cells(7).Value.ToString
    '            Dim b_ As Boolean = DGV_AllList.CurrentRow.Cells(8).Value
    '            If aid <> "" And b_ Then
    '                Dim d2 As Integer = MessageBox.Show("Depreciation တွက်ချက်မှုရပ်တန့်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                If d2 = 6 Then
    '                    Dim jsonObjectnew As New JObject()
    '                    jsonObjectnew("aid") = aid
    '                    jsonObjectnew("MeText") = Me.Text
    '                    jsonObjectnew("RegAcNo") = RegAcNo
    '                    jsonObjectnew("RegKey") = RegKey
    '                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("UCFix/StopDepreciation", jsonToSendnew)
    '                    If responseDictnew.ContainsKey("message") Then
    '                        If responseDictnew("std") = 0 Then
    '                            'loadToday()
    '                        End If
    '                        MsgBox(responseDictnew("message").ToString)
    '                    End If
    '                End If
    '            End If
    '        Catch ex As Exception

    '        End Try
    '    End Sub

    '    Private Sub DGV_AllList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellContentClick
    '    Try
    '        If isFixed Then
    '            If e.RowIndex < 0 Then Exit Sub
    '            If DGV_AllList.Columns(e.ColumnIndex).Name = "Column4" Then
    '                Dep_Stop()
    '            End If

    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
End Class