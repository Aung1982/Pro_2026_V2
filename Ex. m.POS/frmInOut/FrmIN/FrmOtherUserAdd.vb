Imports System.Runtime.CompilerServices
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.Exporting.XPS.Schema

Public Class FrmOtherUserAdd
    Private New_Old As Integer
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtOrgName.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)

        If txtName.Text <> "" Then
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""

            Dim OpnAmt As Double = 0
            Dim YaAmt As Double = ChangeNumber(txtYaAmt.Text)
            Dim PayAmt As Double = ChangeNumber(txtPayAmt.Text)

            If YaAmt > 0 Then
                OpnAmt = -1 * YaAmt
            ElseIf PayAmt > 0 Then
                OpnAmt = PayAmt
            End If

            '****************************************
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("isFixed") = FrmOtherUserList.isFixed.ToString
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("OpnAmt") = OpnAmt.ToString
            Me.Cursor = Cursors.WaitCursor
            '            double OpnAmt_2 = Double.Parse(data.GetProperty("OpnAmt_2").GetString());
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Other_UserAdd", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    New_Old = responseDictnew("new_old")
                    If New_Old = 1 Then
                        Get_OtherName()
                        SendNoti("Other", "")
                        'Dim cAID As Integer = GetString_to_ID_off("Select  AID from TblOProfile Where CName = '" & txtName.Text & "' LIMIT 1")
                        'If cAID = 0 Then
                        '    sqLiteUpdate = sqLiteUpdate & "INSERT INTO  TblOProfile (CName,PhNo,Address,isFixed) values ('" &
                        'txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & FrmOtherUserList.isFixed & "');"
                        'End If
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate)
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                txtName.Enabled = True
                txtClrs()
                Me.Cursor = Cursors.Arrow
                Me.Close()
            End If
            Me.Cursor = Cursors.Arrow
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    '       If AID.Text = "" Then
    '           Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblOProfile Where CName = N'" & txtName.Text & "' and rKey = '" & RegKey & "' and isFixed = '" &
    '                                                    FrmOtherUserList.isFixed & "'")
    '           If ChkName > 0 Then
    '               MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '               txtName.Focus()
    '               Exit Sub
    '           End If
    '           'TblOProfile (CName,PhNo,Address,rKey,isFixed)

    '           New_Old = 1
    '           M_ = M_ & "IF NOT EXISTS (SELECT Top(1) CName FROM TblOProfile WHERE CName = N'" & txtName.Text & "' AND rKey= '" & RegKey &
    '               "'  and isFixed = '" & FrmOtherUserList.isFixed & "') BEGIN INSERT INTO TblOProfile (CName,PhNo,Address,rKey,isFixed) values (N'" & txtName.Text & "',N'" &
    '               txtPhNo.Text & "',N'" & txtAddress.Text & "','" & RegKey & "','" & FrmOtherUserList.isFixed & "') End;"
    '       Else
    '           If txtOrgName.Text <> txtName.Text Then
    '               Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblOProfile Where CName = N'" & txtName.Text & "' and rKey = '" & RegKey & "' and isFixed = '" &
    '                                                        FrmOtherUserList.isFixed & "'")
    '               If ChkName > 0 Then
    '                   MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '                   txtName.Focus()
    '                   Exit Sub
    '               End If
    '               New_Old = 0
    '               M_ = M_ & "Update TblOProfile Set CName = N'" & txtName.Text & "',PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text &
    '                   "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

    '               sqLiteUpdate = "Update TblOProfile Set CName = '" & txtName.Text & "',PhNo = '" & txtPhNo.Text & "',Address = '" &
    'txtAddress.Text & "' Where AID = '" & AID.Text & "';"
    '           Else
    '               M_ = M_ & "Update TblOProfile Set PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text & "' Where AID = '" & AID.Text &
    '                   "' and rKey = '" & RegKey & "';"

    '               sqLiteUpdate = "Update TblOProfile Set PhNo = '" & txtPhNo.Text & "',Address = '" & txtAddress.Text & "' Where AID = '" & AID.Text & "';"
    '           End If
    '           'M_ = M_ & SqLiteUpdateStock("TblOProfile©" & AID.Text, "TblStockUpd")
    '       End If
    '       If sqLiteUpdate <> "" Then
    '           M_ = M_ & SqLiteUpdateStock("Customer©" & sqLiteUpdate, "TblStockUpd")
    '       End If
    '       If CreateTBL(M_) = True Then
    '           'New
    '           If sqLiteUpdate <> "" Then
    '               CreateTBL_Off(sqLiteUpdate)
    '           Else
    '               If AID.Text = "" Then
    '                   Dim sqLiteInsert As String = ""
    '                   Dim cAID As Integer = GetString_to_ID("Select Top(1) AID from TblOProfile Where rKey = '" & RegKey & "' Order By AID DESC")
    '                   If cAID > 0 Then
    '                       sqLiteInsert = "INSERT INTO  TblOProfile (AID,CName,PhNo,Address,isFixed) values ('" & cAID & " ','" &
    '                       txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & FrmOtherUserList.isFixed & "');"
    '                   End If
    '                   If sqLiteInsert <> "" Then
    '                       CreateTBL_Off(sqLiteInsert)
    '                       Dim oth_ As String = SqLiteUpdateStock("Customer©" & cAID & "©" & sqLiteInsert, "TblStockUpd")
    '                       If oth_ <> "" Then CreateTBL(oth_)
    '                   End If
    '               End If
    '           End If

    '           'End New
    '           txtName.Enabled = True
    '           txtClrs()
    '           Me.Close()
    '       End If

    Private Sub FrmAddCustomer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

    End Sub

    Private Sub FrmAddCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtName.Enabled = True
        If AID.Text = "" Then
            New_Old = 1
        Else
            New_Old = 0
        End If

        If (FrmOtherUserList.isFixed = 3 Or FrmOtherUserList.isFixed = 4) Then
            txtYaAmt.Enabled = False
            txtPayAmt.Enabled = False

            Me.Height = 260
            GroupBox1.Height = 170
            Button4.Location = New Point(260, 180)
        Else
            txtYaAmt.Enabled = True
            txtPayAmt.Enabled = True

            Me.Height = 335
            GroupBox1.Height = 244
            Button4.Location = New Point(260, 255)
        End If
    End Sub

End Class