Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class frmSupplierSub
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPhNo.Text = ""
        cboDivision.Text = ""
        cboTown.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        ChkConsig.Checked = False
        cboCategory.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button3.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        cboCategory.Text = UnUsedRemove(cboCategory.Text)
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        Dim isConsig As Integer = 0
        If is_Consigment = True And ChkConsig.Checked = True Then
            isConsig = 1
        End If
        If txtName.Text <> "" Then
            Dim M_ As String = ""
            Dim sqLiteUpdate As String = ""
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = aid_
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = cboTown.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            jsonObjectnew("isConsig") = isConsig.ToString
            jsonObjectnew("PAmt") = "0" 'SvAmt.ToString
            jsonObjectnew("YAmt") = "0" 'SvAmtF.ToString
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("isOpening") = "0"
            jsonObjectnew("Category") = cboCategory.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Add_SupplierSub", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    '************
                    Dim StdCatg As String = GetID_to_String_off("SELECT Category FROM TblCusSupCatg  WHERE  UPPER(Category) = UPPER('" & cboCategory.Text &
                                                                "') and UPPER(Type) = UPPER('Sup') LIMIT 1")
                    If StdCatg = "" Then
                        CreateTBL_Off("INSERT INTO TblCusSupCatg (Category,Type) values ('" & cboCategory.Text & "','Sup');")
                        LoadSupCatg()
                    End If
                    '************
                    If aid_ = 0 Then
                        'Get_SupplierCloudToOff()
                        'SendNoti("Supplier", "")
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                If aid_ > 0 Then
                    Me.Close()
                Else
                    txtClrs()
                End If
            End If
        End If
    End Sub

    Private Sub LoadSupCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Category From TblCusSupCatg Where Type = 'Sup'", con_off)
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Category") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCategory.DataSource = ds.Tables("A")
        cboCategory.DisplayMember = "Category"
    End Sub
    Private Sub FrmAddSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtName.Focus()
        ChkConsig.Visible = is_Consigment
        LoadSupCatg()
        Me.ControlBox = False
    End Sub

    Private Sub FrmAddSupplier_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        If aid_ = 0 Then
            Get_SupplierCloudToOff()
            SendNoti("Supplier", "")
        End If
        txtClrs()
    End Sub
    Private Sub cboDivision_TextChanged(sender As Object, e As EventArgs) Handles cboDivision.TextChanged
        Try
            If cboDivision.Text <> "" Then
                LoadComboxAID_off(cboTown, "Select  name From tbltownship where dvi_name = '" & cboDivision.Text & "' ")
            End If
        Catch ex As Exception
            MsgBox("Message: " & ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Del_Profile()
        If AID.Text = "" Or txtOrgName.Text = "" Then
            MsgBox("No Data!")
            Exit Sub
        End If
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            'Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
            Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = AID.Text ' DGV_AllList.CurrentRow.Cells(3).Value.ToString
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Del_Profile_Supplier", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblSProfile Where AID = '" & AID.Text & "';")
                        SendNoti("", "Delete from TblSProfile Where AID = '" & AID.Text & "'«")
                    FrmSupplierInList.DGV_AllList.Rows.Remove(FrmSupplierInList.DGV_AllList.CurrentRow)
                End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            'End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Del_Profile()
    End Sub
End Class