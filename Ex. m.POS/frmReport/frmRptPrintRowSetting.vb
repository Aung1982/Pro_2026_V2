Public Class frmRptPrintRowSetting
    Private Sub frmRptPrintRowSetting_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            DgvSett.Rows.Clear()
            DgvSett.Columns.Clear()
            For i As Integer = 0 To Rpt_Print_Dgv.Columns.Count - 1
                If Rpt_Print_Dgv.Columns(i).Visible = True Then
                    Dim chkCol As New DataGridViewCheckBoxColumn()
                    chkCol.HeaderText = Rpt_Print_Dgv.Columns(i).HeaderText
                    chkCol.Name = Rpt_Print_Dgv.Columns(i).Name
                    'chkCol.Width = 50
                    chkCol.TrueValue = True
                    chkCol.FalseValue = False
                    chkCol.ThreeState = False
                    chkCol.DefaultCellStyle.NullValue = True  ' ✅ Default checked
                    DgvSett.Columns.Add(chkCol) '.Name, Rpt_Print_Dgv.Columns(i).HeaderText)
                End If
            Next
            If DgvSett.Rows.Count = 0 Then
                DgvSett.Rows.Add()
                For i As Integer = 0 To DgvSett.Columns.Count - 1
                    DgvSett.Rows(0).Cells(i).Value = True
                Next
            End If
            DgvSett.Rows(0).Height = 40
            'Rpt_Print_Dgv.Rows.Add()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            For i As Integer = 0 To DgvSett.Columns.Count - 1
                Dim cellValue As Object = DgvSett.Rows(0).Cells(i).Value
                Dim isChecked As Boolean = False
                If cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
                    Boolean.TryParse(cellValue.ToString(), isChecked)
                End If
                Rpt_Print_Dgv.Columns(DgvSett.Columns(i).Name).Visible = isChecked
            Next

            FrmRptOption.exam_DGV_1()
            FrmRptOption.printbonus_1(Rpt_Print_Label)
            FrmRptOption.Close()
            ReSetColumn()
            Me.Close()
        Catch ex As Exception

        End Try

    End Sub
    Private Sub ReSetColumn()
        For i As Integer = 0 To DgvSett.Columns.Count - 1
            'Dim cellValue As Object = DgvSett.Rows(0).Cells(i).Value
            'Dim isChecked As Boolean = False
            'If cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
            '    Boolean.TryParse(cellValue.ToString(), isChecked)
            'End If
            Rpt_Print_Dgv.Columns(DgvSett.Columns(i).Name).Visible = True
        Next
    End Sub
    'Private Sub Dgv_Stock_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
    '    Dim senderGrid = DirectCast(sender, DataGridView)
    '    If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
    '    e.RowIndex >= 0 Then
    '        Dim imei_ As String = Dgv_Stock.CurrentRow.Cells(37).Value.ToString
    '        Dim exp As String = Dgv_Stock.CurrentRow.Cells(38).Value.ToString
    '        Try
    '            Dim b_ As String = Dgv_Stock.CurrentRow.Cells(1).Value.ToString
    '            Dim s_ As String = Dgv_Stock.CurrentRow.Cells(4).Value.ToString
    '            'Dim q_ As String = Dgv_Refund.CurrentRow.Cells(16).Value.ToString

    '            If e.ColumnIndex = 37 Then
    '                If imei_ = "None" Then
    '                    MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
    '                Else
    '                    ImeiClick(b_, s_)
    '                End If
    '            ElseIf e.ColumnIndex = 38 Then

    '                If exp = "None" Then
    '                    MsgBox("Expired ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
    '                Else
    '                    ExpClick(b_, s_)
    '                End If
    '            End If
    '        Catch ex As Exception
    '            MsgBox("error: " & ex.Message)
    '        End Try
    '    End If
    'End Sub

    Private Sub DgvSett_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvSett.CellContentClick
        If DgvSett.CurrentCell.Value Then
            DgvSett.CurrentCell.Value = False
        Else
            DgvSett.CurrentCell.Value = True
        End If
        If DgvSett.Rows.Count > 1 Then
            DgvSett.Rows.RemoveAt(DgvSett.Rows.Count)
        End If
    End Sub
End Class