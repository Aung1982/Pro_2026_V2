Public Class FrmSalePacking
    Dim UC_Sale As UCSale = New UCSale
    Public bCode As String
    Public Store As String
    Public dt_Expired As DataTable
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Add_to_Sale()
    End Sub
    Private Sub Add_to_Sale()
        Dim u1 As Double = ChangeNumber(txt1Unit.Text)
        Dim u2 As Double = ChangeNumber(txt2Unit.Text)
        Dim u3 As Double = ChangeNumber(txt3Unit.Text)
        Dim u4 As Double = ChangeNumber(txt4Unit.Text)
        txt1Unit.Text = u1
        txt2Unit.Text = u2
        txt3Unit.Text = u3
        txt4Unit.Text = u4
        Dim Sp As String = cboSuPrice.Text
        If cboSuPrice.Text = "" Then
            MsgBox("ရောင်းဈေးရွေချယ်ပါ")
            Exit Sub
        End If
        If u1 = 0 And u2 = 0 And u3 = 0 And u4 = 0 Then
            MsgBox("အရအတွက် ထည့်ပါ။")
            Exit Sub
        End If
        cboSuPrice.Text = ChangeNumber(cboSuPrice.Text)
        If cboExpDate.Text <> "" And is_ExpiredUsed = True Then
            'If IsDate(cboExpDate.Text) = False Then
            '    MsgBox("Expire Date ထည့်သွင်းရာတွင်မပြည့်စုံခြင်း (သို့) Date Format မှားနေပါသည် Format(DD/MM/YYYY)")
            'Else
            UCSale.tx_ExpDate.Text = cboExpDate.Text
            UCSale.tx_ExpQty.Text = txtPrQty.Text
            'End If
        Else
            UCSale.tx_ExpDate.Text = ""
            UCSale.tx_ExpQty.Text = ""
        End If

        Me.Close()
    End Sub

    Private Sub cboSuPrice_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSuPrice.SelectedValueChanged
        'UC_Sale.getSPrice(cboSuPrice.Text, UC_Sale.Cbo_SType.Text)
    End Sub

    Private Sub cboSuPrice_GotFocus(sender As Object, e As EventArgs) Handles cboSuPrice.GotFocus
        'cboSuPrice.SelectedIndex = 0
        'cboSuPrice.DroppedDown = True
        'cboSuPrice.Focus()
    End Sub
    Private Sub cboExpDate_GotFocus(sender As Object, e As EventArgs) Handles cboExpDate.GotFocus
        'cboExpDate.SelectedIndex = 0
        'cboExpDate.DroppedDown = True
        'cboExpDate.Focus()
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

    Private Sub FrmSalePacking_Load(sender As Object, e As EventArgs) Handles Me.Load
        If is_ExpiredUsed = True Then
            'Me.Height = 265
            cboExpDate.Visible = True
            Label1.Visible = True
            'Button1.Location = New Point(143, 227)
        Else
            'Me.Height = 228
            cboExpDate.Visible = False
            Label1.Visible = False
            'Button1.Location = New Point(143, 189)
        End If
        txt1Unit.SelectAll()
        txt1Unit.Focus()
        Me.ControlBox = False
    End Sub

    Private Sub txt1Unit_KeyDown(sender As Object, e As KeyEventArgs) Handles txt1Unit.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txt2Unit.Enabled = True Then
                    txt2Unit.Focus()
                Else
                    Add_to_Sale()
                End If
        End Select
    End Sub

    Private Sub txt2Unit_KeyDown(sender As Object, e As KeyEventArgs) Handles txt2Unit.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txt3Unit.Enabled = True Then
                    txt3Unit.Focus()
                Else
                    Add_to_Sale()
                End If
        End Select
    End Sub

    Private Sub txt3Unit_KeyDown(sender As Object, e As KeyEventArgs) Handles txt3Unit.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txt4Unit.Enabled = True Then
                    txt4Unit.Focus()
                Else
                    Add_to_Sale()
                End If
        End Select
    End Sub

    Private Sub txt4Unit_KeyDown(sender As Object, e As KeyEventArgs) Handles txt4Unit.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Add_to_Sale()
        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Add_to_Sale()
    End Sub
End Class