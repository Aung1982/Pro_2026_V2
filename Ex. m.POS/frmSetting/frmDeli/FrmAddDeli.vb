Imports Newtonsoft.Json.Linq

Public Class FrmAddDeli
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        txtYaAmt.Text = ""
        AID.Text = ""
        txtTown.Text = ""
        txtOrgName.Text = ""
    End Sub

    Private Sub FrmAddDeli_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Button4.BackgroundImage = img_
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
        Dim bAmt As Double = 0 ' ChangeNumber(txtYaAmt.Text)
        'If PAmt <> 0 And YAmt <> 0 Then
        '    MsgBox("ပေးရန်ကျန်နှင့် ရရန်ကျန် နှစ်ခုလုံးထည့်မရပါ")
        '    Exit Sub
        'End If
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtTown.Text = UnUsedRemove(txtTown.Text)


        Dim sqLiteUpdate As String = ""
        If txtName.Text <> "" Then
            'Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
            'Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
            'Dim SvAmt As Double = 0
            'If PAmt > 0 Then
            '    SvAmt = -1 * PAmt
            'Else
            '    SvAmt = YAmt
            'End If

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text

            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("bAmt") = bAmt.ToString

            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = txtTown.Text
            jsonObjectnew("Oth_AccountNo_List") = Oth_AccountNo_List
            Dim jsonToSendnew As String = jsonObjectnew.ToString()


            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Deli_Add", jsonToSendnew)

            If responseDictnew.ContainsKey("message") Then

                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString

                    If AID.Text = "" Then
                        Dim cAID As Integer = GetString_to_ID_off("Select  AID From TblDProfile Where DName = '" & txtName.Text & "' LIMT 1")
                        If cAID = 0 Then
                            sqLiteUpdate = sqLiteUpdate & " INSERT INTO TblDProfile (DName,PhNo,Address,OAmt,Town) ('" &
                               txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & bAmt & "','" & txtTown.Text & "');"
                        End If
                    End If

                    If sqLiteUpdate <> "" Then
                        CreateTBL_Off(sqLiteUpdate)

                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                txtName.Enabled = True
                txtClrs()
                Me.Close()
            End If







            'Dim M_ As String = ""
            'If AID.Text = "" Then
            '    Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblDProfile Where DName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
            '    If ChkName > 0 Then
            '        MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည် ထည့်ပါ။")
            '        txtName.Focus()
            '        Exit Sub
            '    End If
            '    'New_Old = 1
            '    'TblDProfile (DName,PhNo,Address,OAmt,rKey,Town
            '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) DName FROM TblDProfile"
            '    M_ = M_ & " WHERE DName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblDProfile (DName,PhNo,Address,OAmt,rKey,Town) values (N'"
            '    M_ = M_ & txtName.Text & "',N'" & txtPhNo.Text & "',N'" & txtAddress.Text & "',N'" & bAmt & "','" & RegKey & "',N'" & txtTown.Text & "') End;"
            'Else
            '    If txtOrgName.Text.Trim <> txtName.Text Then
            '        Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblDProfile Where DName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
            '        If ChkName > 0 Then
            '            MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည် ထည့်ပါ။")
            '            txtName.Focus()
            '            Exit Sub
            '        End If
            '        'New_Old = 0
            '        M_ = M_ & "Update TblDProfile Set DName = N'" & txtName.Text & "',PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text & "',OAmt = '" & bAmt &
            '          "',Town = N'" & txtTown.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

            '        sqLiteUpdate = "Update TblDProfile Set DName = '" & txtName.Text & "',PhNo = '" & txtPhNo.Text & "',Address = '" & txtAddress.Text & "',OAmt = '" & bAmt &
            '           "',Town = '" & txtTown.Text & "' Where AID = '" & AID.Text & "';"
            '    Else
            '        M_ = M_ & "Update TblDProfile Set PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text & "',OAmt = '" & bAmt &
            '              "',Town = N'" & txtTown.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

            '        sqLiteUpdate = "Update TblDProfile Set PhNo = '" & txtPhNo.Text & "',Address = '" & txtAddress.Text & "',Town = '" &
            '            txtTown.Text & "' Where AID = '" & AID.Text & "';"
            '    End If
            'End If
            'If sqLiteUpdate <> "" Then M_ = M_ & SqLiteUpdateStock("Customer©" & sqLiteUpdate, "TblStockUpd")
            'Dim log_ As String = "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Update Deli Information',N'" &
            '         RegAcNo & "','" & RegKey & "',N'အမည်၊ " & txtName.Text & "');"

            'If CreateTBL(M_ & log_) = True Then
            '    If sqLiteUpdate <> "" Then
            '        CreateTBL_Off(sqLiteUpdate)
            '    Else
            '        If AID.Text = "" Then
            '            Dim sqLiteInsert As String = ""
            '            Dim cAID As Integer = GetString_to_ID("Select Top(1) AID From TblDProfile Where rKey = '" & RegKey & "' Order By AID DESC")
            '            If cAID > 0 Then
            '                sqLiteInsert = "INSERT INTO TblDProfile (AID,DName,PhNo,Address,OAmt,Town) Values ('" & cAID & "','" &
            '                    txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & bAmt & "','" & txtTown.Text & "');"
            '            End If
            '            If sqLiteInsert <> "" Then
            '                CreateTBL_Off(sqLiteInsert)
            '                Dim oth_ As String = SqLiteUpdateStock("Customer©" & cAID & "©" & sqLiteInsert, "TblStockUpd")
            '                If oth_ <> "" Then CreateTBL(oth_)
            '            End If
            '        End If
            '        'Get_DeliOne()
            '    End If

            '    If AID.Text <> "" Then
            '        Me.Close()
            '    End If
            '    txtClrs()
            '    FrmDeli.LoadDeli()
            '    MsgBox("Complete!")
            'End If
        End If
    End Sub
End Class