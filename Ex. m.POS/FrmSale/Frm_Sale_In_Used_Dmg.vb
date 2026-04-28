Public Class Frm_Sale_In_Used_Dmg
    Dim UC_Sale As UCSale = New UCSale
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        Dim rmk As String = ""
        Select Case Me.Text
            Case "အပျက်အစီးစာရင်းသွင်းရန်"
                '                lblRemark.Text = "ရောင်းချရန် မဖြစ်နိုင်တော့သော ပျက်စီးသွားသော ကုန်ပစ္စည်းအား
                'စာရင်းသွင်းခြင်းဖြစ်သည်။ ပြုပြင်လိုက်လို့ ပြန်ကောင်းသွားပြီး ပြန်လည်
                'ရောင်းချလိုပါက စာရင်းဖွင့်အနေဖြင့် ဆိုင်ထဲပြန်ထည့်နိုင်သည်။"
                Me.Close()
                UC_Sale.UsgDmg(2, txtRemark.Text, "အပျက်အစီးစာရင်းသွင်းပြီးပါပြီ။")
            Case "ဆိုင်သုံးစာရင်းသွင်းရန်"
                '                lblRemark.Text = "ကိုယ့်ဆိုင်အတွက် လိုအပ်လို့သုံးလိုက်သော ရောင်းကုန်ပစ္စည်းအား
                'စာရင်းသွင်းခြင်းဖြစ်သည်။ ဝယ်သူ (သို့) အခြားတစ်ဦးဦးအတွက်
                'သုံးမည်ဆိုပါက အရောင်းတွင် စာရင်းသွင်းရမည်။"
                Me.Close()
                UC_Sale.UsgDmg(1, txtRemark.Text, "ဆိုင်အသုံးစာရင်းသွင်းပြီးပါပြီ။")

        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Frm_Sale_In_Used_Dmg_Load(sender As Object, e As EventArgs) Handles Me.Load
        Select Case Me.Text
            Case "အပျက်အစီးစာရင်းသွင်းရန်"
                lblRemark.Text = "ရောင်းချရန် မဖြစ်နိုင်တော့သော ပျက်စီးသွားသော ကုန်ပစ္စည်းအား
စာရင်းသွင်းခြင်းဖြစ်သည်။ ပြုပြင်လိုက်လို့ ပြန်ကောင်းသွားပြီး ပြန်လည်
ရောင်းချလိုပါက စာရင်းဖွင့်အနေဖြင့် ဆိုင်ထဲပြန်ထည့်နိုင်သည်။"

            Case "ဆိုင်သုံးစာရင်းသွင်းရန်"
                lblRemark.Text = "ကိုယ့်ဆိုင်အတွက် လိုအပ်လို့သုံးလိုက်သော ရောင်းကုန်ပစ္စည်းအား
စာရင်းသွင်းခြင်းဖြစ်သည်။ ဝယ်သူ (သို့) အခြားတစ်ဦးဦးအတွက်
သုံးမည်ဆိုပါက အရောင်းတွင် စာရင်းသွင်းရမည်။"
        End Select
        Me.ControlBox = False
    End Sub
End Class