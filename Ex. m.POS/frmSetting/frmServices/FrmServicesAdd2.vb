Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmServicesAdd2
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = UnUsedRemove(txtName.Text)
        cboUnit.Text = UnUsedRemove(cboUnit.Text)

        cboCatg1.Text = UnUsedRemove(cboCatg1.Text)
        cboCatg2.Text = UnUsedRemove(cboCatg2.Text)
        cboCatg3.Text = UnUsedRemove(cboCatg3.Text)
        If txtName.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        Dim M_Lite As String = ""

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtPrice") = ChangeNumber(txtPrice.Text).ToString
        jsonObjectnew("cboUnit") = cboUnit.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegAcNo") = RegAcNo

        jsonObjectnew("cboCatg1") = cboCatg1.Text
        jsonObjectnew("cboCatg2") = cboCatg2.Text
        jsonObjectnew("cboCatg3") = cboCatg3.Text

        jsonObjectnew("PriceC1") = ChangeNumber(txtPriceC1.Text).ToString
        jsonObjectnew("PriceC2") = ChangeNumber(txtPriceC2.Text).ToString
        jsonObjectnew("PriceC3") = ChangeNumber(txtPriceC3.Text).ToString

        If txtOName.Text = "" Then
            jsonObjectnew("Std") = ""
        Else
            Dim Std As String = GetID_to_String_off("SELECT SName FROM TblServices  WHERE SName = '" & txtOName.Text & "' LIMIT 1")
            jsonObjectnew("Std") = Std
        End If
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Service_Add2", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                M_Lite = responseDictnew("sqlite").ToString
                If M_Lite <> "" Then
                    CreateTBL_Off(M_Lite.Replace("«", ";"))
                    SendNoti("Services", "")
                End If
                txtName.Text = ""
                txtPrice.Text = "0"
                cboUnit.Text = ""
                txtOName.Text = ""
                cboCatg1.Text = ""
                cboCatg2.Text = ""
                cboCatg3.Text = ""
                txtPriceC1.Text = "0"
                txtPriceC2.Text = "0"
                txtPriceC3.Text = "0"
                frmServices2.loadDGV() 'Rnt, "Service")
                If AID.Text <> "" Then
                    Me.Close()
                End If
            End If
            MsgBox(responseDictnew("message").ToString)

        End If
    End Sub


    Private Sub cboCatg1_TextChanged(sender As Object, e As EventArgs) Handles cboCatg1.TextChanged
        If cboCatg1.Text <> "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Catg_2 From TblServices Where Catg_1 = '" & cboCatg1.Text & "'", con_off) 'Group By Catg
            da.Fill(ds, "A")
            Dim R As DataRow = ds.Tables("A").NewRow
            R("Catg_2") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            cboCatg2.DataSource = ds.Tables("A")
            cboCatg2.DisplayMember = "Catg_2"
        Else
            cboCatg2.DataSource = Nothing
        End If
    End Sub

    Private Sub cboCatg2_TextChanged(sender As Object, e As EventArgs) Handles cboCatg2.TextChanged
        If cboCatg1.Text <> "" And cboCatg2.Text <> "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Catg_3 From TblServices Where Catg_1 = '" & cboCatg1.Text & "' and Catg_2 = '" & cboCatg2.Text & "'", con_off) 'Group By Catg
            da.Fill(ds, "A")
            Dim R As DataRow = ds.Tables("A").NewRow
            R("Catg_3") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            cboCatg3.DataSource = ds.Tables("A")
            cboCatg3.DisplayMember = "Catg_3"
        Else
            cboCatg2.DataSource = Nothing
            cboCatg3.DataSource = Nothing
        End If
    End Sub

End Class


