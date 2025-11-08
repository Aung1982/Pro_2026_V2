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
        Select Case Me.Text
            Case "အပျက်စာရင်းသွင်းရန် "
                Me.Close()

                UC_Sale.UsgDmg(2, txtRemark.Text, "အပျက်စာရင်းသွင်းပြီးပါပြီ။")
            Case "အသုံးစာရင်းသွင်းရန်"
                Me.Close()
                UC_Sale.UsgDmg(1, txtRemark.Text, "အသုံးစာရင်းသွင်းပြီးပါပြီ။")
            Case "ပြောင်းရွှေ့ရန်"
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
        End Select
    End Sub


End Class