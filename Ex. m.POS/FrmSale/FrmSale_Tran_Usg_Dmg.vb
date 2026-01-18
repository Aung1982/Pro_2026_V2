Public Class FrmSale_Tran_Usg_Dmg
    Dim UC_Sale As UCSale = New UCSale
    Private Sub FrmSale_Tran_Usg_Dmg_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboToStore.DataSource = Store_TableForTransfer
        cboToStore.DisplayMember = "Store"

        txtRemark.Text = ""

        Dim str As String = LoginStore & " - ရောင်းဈေးအတိုင်း Transfer လုပ်မည် (Check) Or" & vbCrLf
        str = str & cboToStore.Text & " ရောင်းဈေး အတိုင်းထားမည် (Uncheck)။"
        ChkTrnPrice.Text = str
    End Sub
    Private Sub cboToStore_DropDownClosed(sender As Object, e As EventArgs) Handles cboToStore.DropDownClosed
        Dim str As String = LoginStore & " - ရောင်းဈေးအတိုင်း Transfer လုပ်မည် (Check) Or" & vbCrLf
        str = str & cboToStore.Text & " ရောင်းဈေး အတိုင်းထားမည် (Uncheck)။"
        ChkTrnPrice.Text = str
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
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
                UC_Sale.StoreTransfer(LoginStore, cboToStore.Text, txtRemark.Text, ChkTrnPrice.Checked, False)

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()
    End Sub
End Class