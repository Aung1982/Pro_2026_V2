Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UCOtherOpening
    Public Shared isYaYanShi As Boolean
    Public Shared TypeOfOther As String

    Private Sub LoadOther(ByVal type As String)
        cboName.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblOProfile Where Type = '" & type & "'", con_off)
        da.Fill(ds, "E")
        Dim R As DataRow = ds.Tables("E").NewRow
        R("CName") = ""
        ds.Tables("E").Rows.InsertAt(R, 0)
        cboName.DataSource = ds.Tables("E")
        cboName.DisplayMember = "CName"
    End Sub

    Private Async Sub GetOther(ByVal t As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Name") = cboName.Text
            jsonObject("Type") = TypeOfOther
            jsonObject("t") = t
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/GetOpeningProfile", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                'TblDProfile (DName,PhNo,Address,rKey,Town,Division,Remark,OAmt
                AID.Text = dt.Rows(0).Item("AID").ToString
                txtAddress.Text = "" ' dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                cboDivision.Text = "" ' dt.Rows(0).Item("Division").ToString
                cboTown.Text = "" 'dt.Rows(0).Item("Town").ToString
                txtOrgName.Text = dt.Rows(0).Item("CName").ToString
                Dim OAmt As Double = dt.Rows(0).Item("OpnAmt")

                If isYaYanShi Then
                    txtOpening.Text = Tp(OAmt)
                Else
                    txtOpening.Text = Tp(-1 * OAmt)
                End If

                'If OAmt > 0 Then
                '    txtYaAmt.Text = Tp(OAmt)
                'Else
                '    txtPayAmt.Text = Tp(-1 * OAmt)
                'End If

                If t = "Bank" Then
                    txtOpening.Text = Tp(OAmt)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub cboName_KeyDown(sender As Object, e As KeyEventArgs) Handles cboName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    If cboName.Text <> "" Then
                        txtClrsOther()
                        Me.Cursor = Cursors.WaitCursor
                        GetOther(TypeOfOther)
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
        End Select
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Sub LoadIni()
        txtClrs()
        LoadOther(TypeOfOther)
        If isYaYanShi Then
            lblOpening.Text = "စာရင်းဖွင့် ရရန်ရှိ"
        Else
            lblOpening.Text = "စာရင်းဖွင့် ပေးရန်ရှိ"
        End If
    End Sub
    Public Sub txtClrs()
        txtAddress.Text = ""
        cboName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtOrgName.Text = ""
        txtOpening.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
    End Sub
    Public Sub txtClrsOther()
        txtAddress.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtOpening.Text = ""
        txtOrgName.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
    End Sub
    Private Sub cboDivision_TextChanged(sender As Object, e As EventArgs) Handles cboDivision.TextChanged
        Try
            If cboDivision.Text <> "" Then
                LoadComboxAID_off(cboTown, "Select  name From tbltownship where dvi_name = '" & cboDivision.Text & "'")
            End If
        Catch ex As Exception
            MsgBox("Message: " & ex.Message)
        End Try
    End Sub
    Private Sub Other(ByVal t As String)
        cboName.Text = UnUsedRemove(cboName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        If cboName.Text <> "" Then
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""

            Dim OpnAmt As Double = 0
            'Dim YaAmt As Double = ChangeNumber(txtYaAmt.Text)
            'Dim PayAmt As Double = ChangeNumber(txtPayAmt.Text)

            Dim SvAmt As Double = 0
            If isYaYanShi Then
                SvAmt = ChangeNumber(txtOpening.Text)
            Else
                SvAmt = -1 * ChangeNumber(txtOpening.Text)
            End If

            'If YaAmt > 0 Then
            '    OpnAmt = YaAmt
            'ElseIf PayAmt > 0 Then
            '    OpnAmt = -1 * PayAmt
            'End If

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = cboName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("Type") = t
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("OpnAmt") = OpnAmt.ToString
            jsonObjectnew("isOpening") = "1"
            jsonObjectnew("txtTown") = cboTown.Text
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("txtRemark") = "" 'txtRemark.Text
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Other_UserAdd", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        Get_OtherName()
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                txtClrs()
            End If
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Other(TypeOfOther)
    End Sub
End Class
