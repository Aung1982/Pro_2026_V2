Imports Newtonsoft.Json.Linq
Imports System.Runtime.CompilerServices

    Public Class FrmProfitRecord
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
        Private Async Sub GetRecord()
            Try
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/ProfitYearlyRecord", jsonToSend)
            If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                DGV_AllList.Rows.Clear()
                If dt.Rows().Count > 0 Then
                    For j As Integer = 0 To dt.Rows().Count - 1
                        DGV_AllList.Rows.Add()
                        With dt.Rows(j)
                        ' Amt,Description,CONVERT(VARCHAR(10), IDate, 23) as IDate,ROW_NUMBER() OVER (ORDER BY AID ASC) AS Row,Store
                        DGV_AllList.Rows(j).Cells(0).Value = .Item("Row")
                        DGV_AllList.Rows(j).Cells(1).Value = .Item("IDate").ToString
                        DGV_AllList.Rows(j).Cells(2).Value = .Item("Description").ToString
                        DGV_AllList.Rows(j).Cells(3).Value = .Item("Store").ToString
                        DGV_AllList.Rows(j).Cells(4).Value = .Item("Amt")
                    End With
                    Next
                    DGV_AllList.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    DGV_AllList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
                'End With
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
            Me.Cursor = Cursors.Arrow

        End Sub

        Private Sub FrmCapitalRecord_Load(sender As Object, e As EventArgs) Handles Me.Load
            DesignDGV(DGV_AllList)
            If x_VrInPoint = True Then
            DGV_AllList.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DGV_AllList.Columns(4).DefaultCellStyle.Format = "N0"
        End If
            GetRecord()
        End Sub
    End Class