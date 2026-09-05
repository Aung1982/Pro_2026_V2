
Imports Newtonsoft.Json.Linq

Public Class FrmUpdatePriceByList
    Dim UC_ItemSetPrice As UCItemSetPrice = New UCItemSetPrice

    Private _toolTip As New ToolTip()
    Private Sub FrmUpdatePriceByList_Load(sender As Object, e As EventArgs) Handles Me.Load
        _toolTip.IsBalloon = True
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.ToolTipTitle = "Information"

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim msg As String = "တိုးချင်လျှင်     Eg : 10%" & vbCrLf &
"လျှော့ချင်လျှင်    Eg : -10%" & vbCrLf & vbCrLf &
"အသုံးပြုနိုင်သည့်နေရာများ" & vbCrLf &
"• Item အုပ်စုတစ်ခုလုံး၏ ရောင်းဈေးကို တစ်ပြိုင်တည်း ပြင်ဆင်ရန်" & vbCrLf &
"• Promotion / Discount ပေးသည့်အချိန်တွင် အသုံးပြုရန်"
        _toolTip.Show(msg, PictureBox1, 0, -140, 3000)

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        With FrmYesNoDiaglo
            .lblStatus.Text = "Save new price?"
            .ShowDialog()
            If .isYes Then
                EditByAll()
            End If
        End With
    End Sub
    Private Async Sub EditByAll()

        Dim UpDownAmt As Double = ChangeNumber(txtAmt.Text).ToString()
        If UpDownAmt = 0 Then
            MsgBox("Empty Amount!")
            Exit Sub
        End If
        Dim isAll As Integer = 0
        If chkActionAllStore.Checked Then isAll = 1

        'Dim upd As String = ""
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("Amount") = ChangeNumber(txtAmt.Text).ToString
        jsonObjectnew("DoType") = UC_ItemSetPrice.DoType ' cboDoType.Text
        jsonObjectnew("CboSerch") = UC_ItemSetPrice.grpUpdatePriceData 'SerchData '  CboSerch.Text
        jsonObjectnew("Store") = UC_ItemSetPrice.FindStore '  CboSerch.Text
        jsonObjectnew("isAll") = isAll
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdateStockPrice_UpDown_Percent_ByGroup", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew.ContainsKey("std") AndAlso ChangeNumber(responseDictnew("std").ToString()) = 0 Then
                'SQL 018 mirrors legacy price changes into ItemUnitPriceV2.
                Await Get_CloudUnitConversionV2()
                SendNoti("UnitV2", "")
            End If
            With FrmNoData
                .data_ = responseDictnew("message").ToString
                .ShowDialog()
            End With
        End If
        Me.Close()
    End Sub
End Class
'Imports Newtonsoft.Json.Linq

'Public Class FrmUpdatePriceByList
'    Dim UC_ItemSetPrice As UCItemSetPrice = New UCItemSetPrice

'    Private _toolTip As New ToolTip()
'    Private Sub FrmUpdatePriceByList_Load(sender As Object, e As EventArgs) Handles Me.Load
'        _toolTip.IsBalloon = True
'        _toolTip.ToolTipIcon = ToolTipIcon.Info
'        _toolTip.ToolTipTitle = "Information"

'    End Sub

'    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
'        Dim msg As String = "တိုးချင်လျှင်     Eg : 10%" & vbCrLf &
'"လျှော့ချင်လျှင်    Eg : -10%" & vbCrLf & vbCrLf &
'"အသုံးပြုနိုင်သည့်နေရာများ" & vbCrLf &
'"• Item အုပ်စုတစ်ခုလုံး၏ ရောင်းဈေးကို တစ်ပြိုင်တည်း ပြင်ဆင်ရန်" & vbCrLf &
'"• Promotion / Discount ပေးသည့်အချိန်တွင် အသုံးပြုရန်"
'        _toolTip.Show(msg, PictureBox1, 0, -140, 3000)

'    End Sub

'    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
'        With FrmYesNoDiaglo
'            .lblStatus.Text = "Save new price?"
'            .ShowDialog()
'            If .isYes Then
'                EditByAll()
'            End If
'        End With
'    End Sub
'    Private Sub EditByAll()

'        Dim UpDownAmt As Double = ChangeNumber(txtAmt.Text).ToString()
'        If UpDownAmt = 0 Then
'            MsgBox("Empty Amount!")
'            Exit Sub
'        End If
'        Dim isAll As Integer = 0
'        If chkActionAllStore.Checked Then isAll = 1

'        'Dim upd As String = ""
'        Dim jsonObjectnew As New JObject()
'        jsonObjectnew("rkey") = RegKey
'        jsonObjectnew("Amount") = ChangeNumber(txtAmt.Text).ToString
'        jsonObjectnew("DoType") = UC_ItemSetPrice.DoType ' cboDoType.Text
'        jsonObjectnew("CboSerch") = UC_ItemSetPrice.SerchData '  CboSerch.Text
'        jsonObjectnew("Store") = UC_ItemSetPrice.FindStore '  CboSerch.Text
'        jsonObjectnew("isAll") = isAll
'        Dim jsonToSendnew As String = jsonObjectnew.ToString()
'        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdateStockPrice_UpDown_Percent_ByGroup", jsonToSendnew)
'        If responseDictnew.ContainsKey("message") Then
'            If responseDictnew("std") = 0 Then
'            End If
'            With FrmNoData
'                .data_ = responseDictnew("message").ToString
'                .ShowDialog()
'            End With
'        End If
'        Me.Close()
'    End Sub
'End Class