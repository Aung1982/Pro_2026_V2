Imports Microsoft.Office.Interop.Excel
Imports Newtonsoft.Json.Linq

Public Class FrmEditSalePricePercent
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        Dim pCent As Double = ChangeNumber(txtPercent.Text)
        If pCent <= 0 Then
            MsgBox("Invalid % !")
            Exit Sub
        End If
        If txtCatg.Text = "" Or txtStore.Text = "" Then
            MsgBox("Invalid data!")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("txtStore") = txtStore.Text
        jsonObjectnew("txtCatg") = txtCatg.Text
        jsonObjectnew("pCent") = pCent.ToString

        jsonObjectnew("cboDoType") = cboDoType.Text
        jsonObjectnew("LoginUser") = LoginUser
        jsonObjectnew("LoginCashAccount") = LoginCashAccount
        jsonObjectnew("RegAcNo") = RegAcNo


        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/EditSale_Percent", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then

            If responseDictnew("std") = 0 Then
                Dim Str_Sqlite As String = responseDictnew("sqlite").ToString()
                CreateTBL_Off(Str_Sqlite)
            End If
            MsgBox(responseDictnew("message").ToString())
        End If

        'Dim Qy As String = " Where rKey = '" & RegKey & "' and Store = N'" & txtStore.Text & "' and Catg = N'" & txtCatg.Text & "';"
        '' Dim SqStore As String = ""
        'Dim Slite As String = " Where  Store = '" & txtStore.Text & "' and Catg = '" & txtCatg.Text & "';"
        'Dim updQy As String = ""
        'If cboDoType.Text = "ဈေးတင်ရန်" Then
        '    ' "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3,"
        '    ' "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3)
        '    updQy = updQy & "Update TblStock set SPrice1 = SPrice1 + ((SPrice1 * '" & pCent & "') / 100),SPrice2 = SPrice2 + ((SPrice2 * '" & pCent & "') / 100),SPrice3 = SPrice3 + ((SPrice3 * '" & pCent & "') / 100),Su2Price1 = Su2Price1 + ((Su2Price1 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",Su3Price1 = Su3Price1 + ((Su3Price1 * '" & pCent & "') / 100),Su3Price2 = Su3Price2 + ((Su3Price2 * '" & pCent & "') / 100),Su3Price3 = Su3Price3 + ((Su3Price3 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",Su2Price2 = Su2Price2 + ((Su2Price2 * '" & pCent & "') / 100),Su2Price3 = Su2Price3 + ((Su2Price3 * '" & pCent & "') / 100),Su4Price1 = Su4Price1 + ((Su4Price1 * '" & pCent & "') / 100),Su4Price2 = Su4Price2 + ((Su4Price2 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",Su4Price3 = Su4Price3 + ((Su4Price3 * '" & pCent & "') / 100),FSPrice1 = FSPrice1 + ((FSPrice1 * '" & pCent & "') / 100),FSPrice2 = FSPrice2 + ((FSPrice2 * '" & pCent & "') / 100),FSPrice3 = FSPrice3 + ((FSPrice3 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",FSu2Price1 = FSu2Price1 + ((FSu2Price1 * '" & pCent & "') / 100),FSu2Price2 = FSu2Price2 + ((FSu2Price2 * '" & pCent & "') / 100),FSu2Price3 =FSu2Price3 + ((FSu2Price3 * '" & pCent & "') / 100),FSu3Price1 = FSu3Price1 + ((FSu3Price1 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",FSu3Price2 = FSu3Price2 + ((FSu3Price2 * '" & pCent & "') / 100),FSu3Price3 = FSu3Price3 + ((FSu3Price3 * '" & pCent & "') / 100),FSu4Price1 =FSu4Price1 + ((FSu4Price1 * '" & pCent & "') / 100),FSu4Price2 = FSu4Price2 + ((FSu4Price2 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",FSu4Price3 = FSu4Price3 + ((FSu4Price3 * '" & pCent & "') / 100)"
        'Else
        '    updQy = updQy & "Update TblStock set SPrice1 = SPrice1 - ((SPrice1 * '" & pCent & "') / 100),SPrice2 = SPrice2 - ((SPrice2 * '" & pCent & "') / 100),SPrice3 = SPrice3 - ((SPrice3 * '" & pCent & "') / 100),Su2Price1 = Su2Price1 - ((Su2Price1 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",Su3Price1 = Su3Price1 - ((Su3Price1 * '" & pCent & "') / 100),Su3Price2 = Su3Price2 - ((Su3Price2 * '" & pCent & "') / 100),Su3Price3 = Su3Price3 - ((Su3Price3 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",Su2Price2 = Su2Price2 - ((Su2Price2 * '" & pCent & "') / 100),Su2Price3 = Su2Price3 - ((Su2Price3 * '" & pCent & "') / 100),Su4Price1 = Su4Price1 - ((Su4Price1 * '" & pCent & "') / 100),Su4Price2 = Su4Price2 - ((Su4Price2 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",Su4Price3 = Su4Price3 - ((Su4Price3 * '" & pCent & "') / 100),FSPrice1 = FSPrice1 - ((FSPrice1 * '" & pCent & "') / 100),FSPrice2 = FSPrice2 - ((FSPrice2 * '" & pCent & "') / 100),FSPrice3 = FSPrice3 - ((FSPrice3 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",FSu2Price1 = FSu2Price1 - ((FSu2Price1 * '" & pCent & "') / 100),FSu2Price2 = FSu2Price2 - ((FSu2Price2 * '" & pCent & "') / 100),FSu2Price3 =FSu2Price3 - ((FSu2Price3 * '" & pCent & "') / 100),FSu3Price1 = FSu3Price1 - ((FSu3Price1 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",FSu3Price2 = FSu3Price2 - ((FSu3Price2 * '" & pCent & "') / 100),FSu3Price3 = FSu3Price3 - ((FSu3Price3 * '" & pCent & "') / 100),FSu4Price1 =FSu4Price1 - ((FSu4Price1 * '" & pCent & "') / 100),FSu4Price2 = FSu4Price2 - ((FSu4Price2 * '" & pCent & "') / 100)"
        '    updQy = updQy & ",FSu4Price3 = FSu4Price3 - ((FSu4Price3 * '" & pCent & "') / 100)"
        'End If
        'Dim Str_Sqlite As String = updQy & Slite
        'updQy = updQy & Qy

        'Dim sq As String = "INSERT INTO TblLog (Action,Usr,rKey) values (N'ဈေးနှုန်းပြင်ခြင်း("
        'sq = sq & txtStore.Text & "၊ " & txtCatg.Text & "၊ " & cboDoType.Text & ")',N'" & LoginUser & "," & LoginCashAccount & "','" & RegKey & "');"
        'If Intr_Condi = True Then updQy = updQy & SqLiteUpdateStock(Str_Sqlite, "TblStockUpd")
        'If CreateTBL(updQy & sq) = True Then
        '    CreateTBL_Off(Str_Sqlite)
        '    MsgBox("Update Complete")
        '    Me.Close()
        'End If

    End Sub
End Class