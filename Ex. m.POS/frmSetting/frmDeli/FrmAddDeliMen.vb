Imports Newtonsoft.Json.Linq

Public Class FrmAddDeliMen
    Public Sub txtClrs()
        txtIDNo.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtTown.Text = ""
        txtOrgName.Text = ""
    End Sub

    Private Sub FrmAddDeli_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Button4.BackgroundImage = img_
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtIDNo.Text = UnUsedRemove(txtIDNo.Text)
        txtTown.Text = UnUsedRemove(txtTown.Text)

        Dim sqLiteUpdate As String = ""
        If txtIDNo.Text = "" Then
            MsgBox("Fill ID No.")
            Exit Sub
        End If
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
            jsonObjectnew("DAID") = DAID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtIDNo") = txtIDNo.Text
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = txtTown.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DeliMen_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        Get_DeliMen()
                        SendNoti("DeliMen", "")
                        'Dim cAID As Integer = GetString_to_ID_off("Select  AID From TblDMenProfile Where MName = '" & txtName.Text & "' LIMT 1")
                        'If cAID = 0 Then
                        '    sqLiteUpdate = sqLiteUpdate & "INSERT INTO TblDMenProfile (IDNo,MName,PhNo,Town,DAID) Values ('" &
                        '       txtIDNo.Text & "','" & txtName.Text & "','" & txtPhNo.Text & "','" & txtTown.Text & "','" & DAID.Text & "');"
                        'End If
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                If AID.Text <> "" Then
                    Me.Close()
                End If
                txtClrs()
                FrmDeli.LoadDeliMen(DAID.Text)
            End If

        End If
    End Sub

    Private Sub FrmAddDeliMen_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        DAID.Text = ""
    End Sub

    '  Dim M_ As String = ""
    '  If AID.Text = "" Then
    '      Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblDMenProfile Where MName = N'" & txtName.Text &
    '                                               "' and rKey = '" & RegKey & "' and DAID = '" & DAID.Text & "'")
    '      If ChkName > 0 Then
    '          MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည် ထည့်ပါ။")
    '          txtName.Focus()
    '          Exit Sub
    '      End If
    '      'New_Old = 1
    '      'CREATE TABLE TblDMenProfile (AID int IDENTITY,DAID int,IDNo  nvarchar(200),MName nvarchar(200),PhNo nvarchar(200),
    '      'Address nvarchar(MAX),Town nvarchar(200),rKey nvarchar(50))
    '      M_ = M_ & "IF NOT EXISTS (SELECT Top(1) MName FROM TblDMenProfile" &
    '  " WHERE MName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblDMenProfile (IDNo,MName,PhNo,rKey,Town,DAID) values (N'" &
    'txtIDNo.Text & "',N'" & txtName.Text & "',N'" & txtPhNo.Text & "','" & RegKey & "',N'" & txtTown.Text & "','" & DAID.Text & "') End;"
    '  Else
    '      If txtOrgName.Text.Trim <> txtName.Text Then
    '          Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblDMenProfile Where MName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '          If ChkName > 0 Then
    '              MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည် ထည့်ပါ။")
    '              txtIDNo.Focus()
    '              Exit Sub
    '          End If

    '          M_ = M_ & "Update TblDMenProfile Set MName = N'" & txtName.Text & "',PhNo = N'" & txtPhNo.Text &
    '            "',Town = N'" & txtTown.Text & "',IDNo = N'" & txtIDNo.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

    '          sqLiteUpdate = "Update TblDMenProfile Set MName = '" & txtName.Text & "',PhNo = '" & txtPhNo.Text &
    '             "',Town = '" & txtTown.Text & "',IDNo = '" & txtIDNo.Text & "' Where AID = '" & AID.Text & "';"
    '      Else
    '          M_ = M_ & "Update TblDMenProfile Set PhNo = N'" & txtPhNo.Text &
    '                "',Town = N'" & txtTown.Text & "',IDNo = N'" & txtIDNo.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

    '          sqLiteUpdate = "Update TblDMenProfile Set PhNo = '" & txtPhNo.Text & "',Town = '" & txtTown.Text & "',IDNo = '" &
    '              txtIDNo.Text & "' Where AID = '" & AID.Text & "';"
    '      End If
    '  End If

    '  If sqLiteUpdate <> "" Then M_ = M_ & SqLiteUpdateStock("Customer©" & sqLiteUpdate, "TblStockUpd")

    '  Dim log_ As String = "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'Update Delivery Men Information',N'" &
    '           RegAcNo & "','" & RegKey & "',N'အမည်၊ " & txtName.Text & "');"

    '  If CreateTBL(M_ & log_) = True Then
    '      If sqLiteUpdate <> "" Then
    '          CreateTBL_Off(sqLiteUpdate)
    '      Else
    '          If AID.Text = "" Then
    '              Dim sqLiteInsert As String = ""
    '              Dim cAID As Integer = GetString_to_ID("Select Top(1) AID From TblDMenProfile Where rKey = '" & RegKey & "' Order By AID DESC")
    '              If cAID > 0 Then
    '                  sqLiteInsert = "INSERT INTO TblDMenProfile (AID,IDNo,MName,PhNo,Town,DAID) Values ('" & cAID & "','" &
    '                     txtIDNo.Text & "','" & txtName.Text & "','" & txtPhNo.Text & "','" & txtTown.Text & "','" & DAID.Text & "');"
    '              End If
    '              If sqLiteInsert <> "" Then
    '                  CreateTBL_Off(sqLiteInsert)
    '                  Dim oth_ As String = SqLiteUpdateStock("Customer©" & cAID & "©" & sqLiteInsert, "TblStockUpd")
    '                  If oth_ <> "" Then CreateTBL(oth_)
    '              End If
    '          End If
    '          'Get_DeliMenOne()
    '      End If
    '      'New_Old = 0
    '      'txtName.Enabled = True
    '      If AID.Text <> "" Then
    '          Me.Close()
    '      End If
    '      txtClrs()
    '      FrmDeli.LoadDeliMen(DAID.Text)
    '      MsgBox("Complete!")
    '  End If



End Class