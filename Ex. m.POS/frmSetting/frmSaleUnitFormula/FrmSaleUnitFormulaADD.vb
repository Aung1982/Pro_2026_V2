Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSaleUnitFormulaADD
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'With FrmAddOther
        '    .Text = "Unit"
        '    FrmSpEdit.DoAction = "Unit"
        '    .AID.Text = ""
        '    .ShowDialog()
        'End With
        FrmAddPUnit.ShowDialog()
        FrmSaleUnitFormula.LoadUnit()
    End Sub

    Private Sub FrmSaleUnitFormulaADD_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Clrs()
    End Sub

    Private Sub ClrsUnNeed()
        cboPUnit.Text = UnUsedRemove(cboPUnit.Text)
        txtSaleUName.Text = UnUsedRemove(txtSaleUName.Text)
        cbo1Unit.Text = UnUsedRemove(cbo1Unit.Text)
        cbo2Unit.Text = UnUsedRemove(cbo2Unit.Text)
        cbo3Unit.Text = UnUsedRemove(cbo3Unit.Text)
        cbo4Unit.Text = UnUsedRemove(cbo4Unit.Text)
    End Sub
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        ClrsUnNeed()
        'TblUnit (UName,rKey
        If cboPUnit.Text = "" Then
            MsgBox("Main unit ထည့်ပါ")
            Exit Sub
        End If
        If txtSaleUName.Text = "" Then
            MsgBox("အရောင်း unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If
        If cbo1Unit.Text = "" Then
            MsgBox("1st Unit အမည်ထည့်ရမည်။")
            Exit Sub
        End If
        Dim u1q As Double = ChangeNumber(txt1Unit.Text)
        Dim u2q As Double = ChangeNumber(txt2Unit.Text)
        Dim u3q As Double = ChangeNumber(txt3Unit.Text)
        Dim u4q As Double = ChangeNumber(txt4Unit.Text)
        Dim rData As String = Chk()
        If rData <> "" Then
            MsgBox(rData)
            Exit Sub
        End If

        'Dim pUAid As Integer = GetString_to_ID("Select Top(1) AID From TblUnit  Where  UName = N'" & cboPUnit.Text & "' and rKey = '" & RegKey & "'")
        'If pUAid = 0 Then
        '    MsgBox("အဝယ် unit မရှိပါ")
        '    Exit Sub
        'End If

        Dim TblName As String = ""
        'TblSaleUnit AID,pUaid,u1Name,u1Qty,u2Name,u2Qty,u3Name,u3Qty,u4Name,u4Qty,rKey
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("cboPUnit") = cboPUnit.Text
        jsonObjectnew("txtSaleUName") = txtSaleUName.Text
        jsonObjectnew("cbo1Unit") = cbo1Unit.Text
        jsonObjectnew("cbo2Unit") = cbo2Unit.Text
        jsonObjectnew("cbo3Unit") = cbo3Unit.Text
        jsonObjectnew("cbo4Unit") = cbo4Unit.Text
        jsonObjectnew("u1q") = u1q.ToString
        jsonObjectnew("u2q") = u2q.ToString
        jsonObjectnew("u3q") = u3q.ToString
        jsonObjectnew("u4q") = u4q.ToString
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("RegKey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/SaleUnitFormulaAdd", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                SendNoti("SaleUnit", "")
                FrmSaleUnitFormula.LoadDgv()
                txtClrs()
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    '    Dim sUAid As Integer = GetString_to_ID("Select Top(1) AID From TblSaleUnit  Where  sUName = N'" & txtSaleUName.Text & "' and rKey = '" & RegKey & "'")
    '    If sUAid <> 0 Then
    '        MsgBox("အရောင်း unit အမည် ထည့်သွင်းထားပြီးဖြစ်သည် ထပ်မံထည့်သွင်းမရပါ")
    '        Exit Sub
    '    End If
    '    TblName = TblName & "IF NOT EXISTS (SELECT Top(1) AID FROM TblSaleUnit"
    '    TblName = TblName & " WHERE AID = N'" & sUAid & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblSaleUnit (pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty,rKey)"
    '    TblName = TblName & " values (N'" & cboPUnit.Text & "',N'" & txtSaleUName.Text & "',N'" & cbo1Unit.Text & "',N'" & cbo2Unit.Text & "',N'" & cbo3Unit.Text & "',N'" & cbo4Unit.Text
    '    TblName = TblName & "','" & u1q & "','" & u2q & "','" & u3q & "','" & u4q & "','" & RegKey & "') End;"
    'Else
    '    TblName = TblName & "Update TblSaleUnit Set pUName = N'" & cboPUnit.Text & "',u1Name = N'" & cbo1Unit.Text & "',u2Name = N'" & cbo2Unit.Text & "',u3Name = N'" & cbo3Unit.Text & "',u4Name = N'" & cbo4Unit.Text & "',"
    '    TblName = TblName & "u1Qty = '" & u1q & "',u2Qty = '" & u2q & "',u3Qty = '" & u3q & "',u4Qty = '" & u4q & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
    'End If
    'If CreateTBL(TblName) = True Then
    '    FrmSaleUnitFormula.LoadDgv()
    '    txtClrs()
    '    If AID.Text <> "" Then
    '        MsgBox("Update Complete!")
    '        Me.Close()
    '    End If
    'End If

    Private Function Chk() As String
        If cbo1Unit.Text = "" Then
            Return "1st Unit အမည်ထည့်ရမည်။"
        End If
        Dim u1q As Double = ChangeNumber(txt1Unit.Text)
        Dim u2q As Double = ChangeNumber(txt2Unit.Text)
        Dim u3q As Double = ChangeNumber(txt3Unit.Text)
        Dim u4q As Double = ChangeNumber(txt4Unit.Text)
        If u1q = 0 Then
            Return "1st Unit Qty အမည်ထည့်ရမည်။"
        End If
        If u2q > 0 And cbo2Unit.Text = "" Then
            Return "2nd Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
        End If
        If u2q = 0 And cbo2Unit.Text <> "" Then
            Return "2nd Unit ထည့်လျှင် 2nd Unit Qty အမည်ပါထည့်ရမည်။"
        End If

        If u2q > 0 And cbo2Unit.Text <> "" Then
            If u3q > 0 And cbo3Unit.Text = "" Then
                Return "3rd Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
            End If
            If u3q = 0 And cbo3Unit.Text <> "" Then
                Return "3rd Unit ထည့်လျှင် 2rd Unit Qty အမည်ပါထည့်ရမည်။"
            End If

            If u3q > 0 And cbo3Unit.Text <> "" Then
                If u4q > 0 And cbo4Unit.Text = "" Then
                    Return "4th Unit Qty ထည့်လျှင် Unit အမည်ပါထည့်ရမည်။"
                End If
                If u4q = 0 And cbo4Unit.Text <> "" Then
                    Return "4th Unit ထည့်လျှင် 4th Unit Qty အမည်ပါထည့်ရမည်။"
                End If

            Else
                txt3Unit.Text = "0"
                cbo3Unit.Text = ""

                txt4Unit.Text = "0"
                cbo4Unit.Text = ""
            End If
        Else
            txt2Unit.Text = "0"
            cbo2Unit.Text = ""

            txt3Unit.Text = "0"
            cbo3Unit.Text = ""

            txt4Unit.Text = "0"
            cbo4Unit.Text = ""
        End If
        Return ""
    End Function
    Private Sub Clrs()
        lblPU1.Text = ""
        lblPU2.Text = ""
        lblPU3.Text = ""
        lblPU4.Text = ""
    End Sub
    Private Sub txtClrs()
        txtSaleUName.Text = ""
        cbo1Unit.Text = ""
        cbo2Unit.Text = ""
        cbo3Unit.Text = ""
        cbo4Unit.Text = ""
        txt1Unit.Text = ""
        txt2Unit.Text = ""
        txt3Unit.Text = ""
        txt4Unit.Text = ""
        AID.Text = ""
    End Sub

    Private Sub cboPUnit_DropDownClosed(sender As Object, e As EventArgs) Handles cboPUnit.DropDownClosed
        If cboPUnit.Text <> "" Then
            lblPU1.Text = "၁ " & cboPUnit.Text
            txt1Unit.Text = "1"
            cbo1Unit.Text = cboPUnit.Text
        Else
            lblPU1.Text = ""
            txt1Unit.Text = ""
            cbo1Unit.Text = ""
        End If
    End Sub

    Private Sub cbo1Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo1Unit.TextChanged
        If cbo1Unit.Text <> "" Then
            SUName()
            lblPU2.Text = "၁ " & cbo1Unit.Text
        Else
            lblPU2.Text = ""
        End If
    End Sub
    Private Sub cbo2Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo2Unit.TextChanged
        If cbo2Unit.Text <> "" Then
            SUName()
            lblPU3.Text = "၁ " & cbo2Unit.Text
        Else
            lblPU3.Text = ""
        End If
    End Sub
    Private Sub cbo3Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo3Unit.TextChanged
        If cbo3Unit.Text <> "" Then
            SUName()
            lblPU4.Text = "၁ " & cbo3Unit.Text
        Else
            lblPU4.Text = ""
        End If
    End Sub
    Private Sub SUName()
        Dim rtn As String = ""
        If cbo1Unit.Text <> "" Then rtn = rtn & txt1Unit.Text & cbo1Unit.Text & " "
        If cbo2Unit.Text <> "" Then rtn = rtn & txt2Unit.Text & cbo2Unit.Text & " "
        If cbo3Unit.Text <> "" Then rtn = rtn & txt3Unit.Text & cbo3Unit.Text & " "
        If cbo4Unit.Text <> "" Then rtn = rtn & txt4Unit.Text & cbo4Unit.Text '& " "
        If cbo1Unit.Text = "" And cbo2Unit.Text = "" And cbo3Unit.Text = "" And cbo4Unit.Text = "" Then
            txtSaleUName.Text = ""
        Else
            txtSaleUName.Text = rtn.Trim
        End If
    End Sub

    Private Sub cbo4Unit_TextChanged(sender As Object, e As EventArgs) Handles cbo4Unit.TextChanged
        SUName()
    End Sub

    Private Sub FrmSaleUnitFormulaADD_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtClrs()
        Clrs()
    End Sub
End Class