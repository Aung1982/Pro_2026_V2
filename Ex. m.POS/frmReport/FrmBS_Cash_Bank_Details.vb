Imports Newtonsoft.Json.Linq

Public Class FrmBS_Cash_Bank_Details
        Private isFixed As Boolean
        Private Sub FrmDeperationRecord_Load(sender As Object, e As EventArgs) Handles Me.Load

            DesignDGV(DGV_AllList)
        If x_VrInPoint = True Then
            DGV_AllList.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            DGV_AllList.Columns(3).DefaultCellStyle.Format = "N0"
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
            jsonObject("Type") = cboSearchType
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/GetCashBankDetails", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            isFixed = False
            DGV_AllList.Rows.Clear()
            ''Store,CashAccount,BankName,Amount, BankAmount(-)
            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGV_AllList.Rows.Add()
                    With dt.Rows(j)
                        DGV_AllList.Rows(j).Cells(0).Value = j + 1
                        DGV_AllList.Rows(j).Cells(1).Value = .Item("Store").ToString
                        If cboSearchType = "Cash" Then
                            DGV_AllList.Rows(j).Cells(2).Value = .Item("CashAccount").ToString
                        Else
                            DGV_AllList.Rows(j).Cells(2).Value = .Item("BankName").ToString
                        End If
                        DGV_AllList.Rows(j).Cells(3).Value = .Item("Amount")
                    End With
                Next
                DGV_AllList.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DGV_AllList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
                MsgBox("Error: " & ex.Message)
            End Try
        End Sub


End Class