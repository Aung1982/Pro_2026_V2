Public Class FrmSelectExpDate
    Public bCode As String
    Public Store As String
    Public dt_Expired As DataTable
    Private _toolTip As New ToolTip()
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(cboExpDate, "Enter (Set the expired date).")
    End Sub
    Private Sub FrmSelectExpDate_Load(sender As Object, e As EventArgs) Handles Me.Load
        ToolTpLoad()
        ' cboExpDate.Items.Add("")
        'cboExpDate.SelectedIndex = 0
        cboExpDate.SelectedIndex = cboExpDate.Items.Count - 1
        LoadUnit()
        cboExpDate.Focus()
    End Sub
    Private Sub LoadUnit()
        Try
            Dim rows As DataRow() = dt_Expired.Select("[ExpDate] = '" & cboExpDate.Text & "'")
            If rows.Count > 0 Then
                txtPrQty.Text = CStr(rows(0).Item("Qty"))
                txtSlQty.Text = CStr(rows(0).Item("uSaleUnit"))
            Else
                txtPrQty.Text = ""
                txtSlQty.Text = ""
            End If
        Catch ex As Exception
            txtPrQty.Text = ""
            txtSlQty.Text = ""
        End Try
    End Sub
    Private Sub cboExpDate_DropDownClosed(sender As Object, e As EventArgs) Handles cboExpDate.DropDownClosed
        LoadUnit()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboExpDate.Text <> "" Then
            'If IsDate(cboExpDate.Text) = False Then
            '    MsgBox("Expire Date ထည့်သွင်းရာတွင်မပြည့်စုံခြင်း (သို့) Date Format မှားနေပါသည် Format(DD/MM/YYYY)")
            'Else
            UCSale.tx_ExpDate.Text = cboExpDate.Text
            UCSale.tx_ExpQty.Text = txtPrQty.Text
            Me.Close()
            'End If
        Else
            UCSale.tx_ExpDate.Text = ""
            UCSale.tx_ExpQty.Text = ""
            Me.Close()
        End If
    End Sub

End Class