Imports System.Runtime.CompilerServices
Imports Newtonsoft.Json.Linq

Public Class UCFixedAssets
    Public Shared DGVAllList As DataGridView
    Public Shared txt_AllIn As Label
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub
    Private Sub UCFixedAssets_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGV_AllList)

        'isFixed = False
    End Sub
    Public Sub LoadIni()
        DGVAllList = Me.DGV_AllList
        txt_AllIn = Me.txtAllIn

        If x_VrInPoint = True Then
            DGVAllList.Columns(2).DefaultCellStyle.Format = "N2"
            DGVAllList.Columns(5).DefaultCellStyle.Format = "N2"
            DGVAllList.Columns(6).DefaultCellStyle.Format = "N2"
        Else
            DGVAllList.Columns(2).DefaultCellStyle.Format = "N0"
            DGVAllList.Columns(5).DefaultCellStyle.Format = "N0"
            DGVAllList.Columns(6).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    'Private Async Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
    Public Sub FindFixedAssets(ByVal serType As String, ByVal stDate As String, ByVal edDate As String)
        If serType = "" Then
            MsgBox("ရှာဖွေပုံစံ ရွေးပါ။")
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = stDate
            jsonObject("eDt") = edDate
            jsonObject("Type") = serType 'cboSearchType.Text
            jsonObject("isLive") = "1"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/GetAssetRemainingValue", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'isFixed = False
            If serType = "ပုံသေပိုင်ပစ္စည်း" Then
                DGVAllList.Columns(9).Visible = True
            Else
                DGVAllList.Columns(9).Visible = False
            End If
            Dim total_ As Double = 0
            DGVAllList.Rows.Clear()
            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DGVAllList.Rows.Add()
                    With dt.Rows(j)
                        DGVAllList.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DGVAllList.Rows(j).Cells(1).Value = .Item("Abt").ToString
                        DGVAllList.Rows(j).Cells(2).Value = .Item("FixNetAmount")
                        DGVAllList.Rows(j).Cells(3).Value = .Item("fixStDate").ToString
                        DGVAllList.Rows(j).Cells(4).Value = .Item("GetMonth").ToString
                        'If .Item("AccDep") < .Item("RemainingValue") Then
                        'End If
                        DGVAllList.Rows(j).Cells(5).Value = .Item("AccDep")
                        DGVAllList.Rows(j).Cells(6).Value = .Item("RemainingValue")
                        DGVAllList.Rows(j).Cells(7).Value = .Item("Store")
                        DGVAllList.Rows(j).Cells(8).Value = .Item("AID")
                        DGVAllList.Rows(j).Cells(9).Value = .Item("isFixed").ToString
                        DGVAllList.Rows(j).Height = 45
                        total_ += .Item("RemainingValue")
                        'If .Item("isFixed") = 1 Then
                        'DGV_AllList.Rows(j).Cells(9).Value = True
                        'Else
                        '    DGV_AllList.Rows(j).Cells(9).Value = False
                        'End If
                    End With
                Next
                txt_AllIn.Text = Tp(total_)
                'DGV_AllList.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                'DGV_AllList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                'If cboSearchType.Text = "ပုံသေပိုင်ပစ္စည်း" Then isFixed = True
            End If
            'End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        frmFindFixedAssets.ShowDialog()
    End Sub
End Class
