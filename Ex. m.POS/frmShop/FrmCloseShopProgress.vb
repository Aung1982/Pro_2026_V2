Imports Newtonsoft.Json.Linq

Public Class FrmCloseShopProgress
    Public DoUpdStock As Boolean
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Dim rtn As String = "true"
        If DoUpdStock = False Then
            Dim bcode As String = "" ' "All"
            Dim imei As Integer = 0
            If is_ImeiUsed Then imei = 1
            Dim exp As Integer = 0
            If is_ExpiredUsed Then exp = 1

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            jsonObject("bCode") = bcode
            jsonObject("isIMEIUsed") = imei
            jsonObject("is_ExpiredUsed") = exp
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Shop/UpdCurrentStock_dt_2", jsonToSend)
            If api.Success Then
                rtn = api.val_1
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                'Exit Sub
            End If
        End If
        'If rtn <> "True" Then
        '    MsgBox(rtn)
        'End If
        Try
            If LoginStore <> "Nothing" Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("LoginCashAccount") = LoginCashAccount
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("LoginUser") = RegAcNo
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("LoginStore") = LoginStore
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim dt_s As DataTable
                dt_s = PostJsonToGetDt("Logout/Close_ShopFunction", jsonToSendnew)
                If dt_s.Rows.Count > 0 Then
                    SetToLocalDb(dt_s)
                End If

                If DbName = "ExcellentOfflinePOS_PRO" Then
                    Dim offClose As String = GetDataFromApi(HttpPrefix &  "/api/OffReg/DailyJob")
                    If offClose <> "ok" Then
                        MsgBox("error: Daily insert!")
                    End If
                End If
            End If
            e.Result = "true"
        Catch ex As Exception
            e.Result = "false"
        End Try
        'ဒီမှာ Close shop ထည့်ရန်
        '    imei -exp redown
    End Sub
    Private Sub SetToLocalDb(ByVal dt_s As DataTable)
        Dim dl As String = "Delete From   TblStockIMEI;" +
               "Delete From    TblPurchasePrice;"
        If CreateTBL_Off(dl) Then
            Dim exSlite As String = ""
            If dt_s.Rows().Count > 1 Then '1 row မှာ default empty ထည့်ထားတယ်
                For j As Integer = 0 To dt_s.Rows().Count - 1
                    With dt_s.Rows(j)
                        Dim cl As String = .Item("sColumns").ToString()
                        Dim dat As String = .Item("sData").ToString().Replace("¢", "'")
                        exSlite = exSlite & cl & dat & ";"
                    End With
                    If (j > 0 And j Mod 100) = 0 Then
                        If CreateTBL_Off(exSlite) Then
                            exSlite = ""
                        End If
                    End If
                Next
            End If
            If exSlite <> "" Then
                CreateTBL_Off(exSlite)
            End If
        End If
    End Sub
    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
        lblProgrssStd.Text = "App Closing ............" & ProgressBar1.Value.ToString() & "%"
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Dim result As String = e.Result 'Convert.ToInt32()
        'If result = "true" Then
        '    MessageBox.Show("✅ Success!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'Else
        '    MessageBox.Show("❌ Failed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End If
        End
    End Sub

    Private Sub FrmExportToExcelProgrss_Load(sender As Object, e As EventArgs) Handles Me.Load
        ProgressBar1.Style = ProgressBarStyle.Marquee
        ProgressBar1.MarqueeAnimationSpeed = 30   ' Speed adjust (ms)
        BackgroundWorker1.RunWorkerAsync()
    End Sub

End Class