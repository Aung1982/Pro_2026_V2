Public Class FrmSale_Tran_Usg_Dmg
    Dim UC_Sale As UCSale = New UCSale
    Private Sub FrmSale_Tran_Usg_Dmg_Load(sender As Object, e As EventArgs) Handles Me.Load
        For i As Integer = Store_TableForTransfer.Rows.Count - 1 To 0 Step -1
            If Store_TableForTransfer.Rows(i)("Store").ToString() = LoginStore Then
                Store_TableForTransfer.Rows.RemoveAt(i)
            End If
        Next
        cboToStore.DataSource = Store_TableForTransfer
        cboToStore.DisplayMember = "Store"
        txtFrom.Text = LoginStore
        txtDate.Text = Today.Date.ToString("yyyy-MM-dd")
        txtRemark.Text = ""
        'Me.ControlBox = False
    End Sub
    'Private Sub cboToStore_DropDownClosed(sender As Object, e As EventArgs) Handles cboToStore.DropDownClosed
    '    Dim str As String = LoginStore & " - ရောင်းဈေးအတိုင်း Transfer လုပ်မည် (Check) Or" & vbCrLf
    '    str = str & cboToStore.Text & " ရောင်းဈေး အတိုင်းထားမည် (Uncheck)။"
    '    ChkTrnPrice.Text = str
    'End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        Dim rmk As String = ""

        If LoginStore = cboToStore.Text Then
            MsgBox("ဆိုင်အမည်တူနေပါသည်!")
            Exit Sub
        End If
        If cboToStore.Text = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        If cboToStore.Text = "သို့ပြောင်းရန်" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        Me.Close()
        UC_Sale.StoreTransfer(LoginStore, cboToStore.Text, txtRemark.Text, ChkTrnPrice.Checked, chkPrint.Checked)
    End Sub

End Class
'Public Class FrmSale_Tran_Usg_Dmg
'    Dim UC_Sale As UCSale = New UCSale
'    Private Sub FrmSale_Tran_Usg_Dmg_Load(sender As Object, e As EventArgs) Handles Me.Load
'        For i As Integer = Store_TableForTransfer.Rows.Count - 1 To 0 Step -1
'            If Store_TableForTransfer.Rows(i)("Store").ToString() = LoginStore Then
'                Store_TableForTransfer.Rows.RemoveAt(i)
'            End If
'        Next
'        cboToStore.DataSource = Store_TableForTransfer
'        cboToStore.DisplayMember = "Store"
'        txtFrom.Text = LoginStore
'        txtDate.Text = Today.Date.ToString("yyyy-MM-dd")
'        txtRemark.Text = ""
'        'Me.ControlBox = False
'    End Sub
'    'Private Sub cboToStore_DropDownClosed(sender As Object, e As EventArgs) Handles cboToStore.DropDownClosed
'    '    Dim str As String = LoginStore & " - ရောင်းဈေးအတိုင်း Transfer လုပ်မည် (Check) Or" & vbCrLf
'    '    str = str & cboToStore.Text & " ရောင်းဈေး အတိုင်းထားမည် (Uncheck)။"
'    '    ChkTrnPrice.Text = str
'    'End Sub
'    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button4.Click
'        txtRemark.Text = UnUsedRemove(txtRemark.Text)
'        Dim rmk As String = ""

'        If LoginStore = cboToStore.Text Then
'            MsgBox("ဆိုင်အမည်တူနေပါသည်!")
'            Exit Sub
'        End If
'        If cboToStore.Text = "" Then
'            MsgBox("Select Store!")
'            Exit Sub
'        End If
'        If cboToStore.Text = "သို့ပြောင်းရန်" Then
'            MsgBox("Select Store!")
'            Exit Sub
'        End If
'        Me.Close()
'        UC_Sale.StoreTransfer(LoginStore, cboToStore.Text, txtRemark.Text, ChkTrnPrice.Checked, chkPrint.Checked)
'    End Sub

'    Private Sub Button2_Click(sender As Object, e As EventArgs)
'        Me.Close()
'    End Sub
'End Class