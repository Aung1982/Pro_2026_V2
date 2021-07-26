Imports System.Data.SQLite

Public Class FrmAddServices
    Dim Cls As UCSale = New UCSale
    Private Sub FrmAddServices_Load(sender As Object, e As EventArgs) Handles Me.Load
        CboName.Text = ""
        txtQty.Text = ""
        txtPrice.Text = ""
        txtAmount.Text = ""
    End Sub

    Private Sub CboName_TextChanged(sender As Object, e As EventArgs) Handles CboName.TextChanged
        If CboName.Text <> "" Then
            ' SName,Max(UName) As UName,Max(Price) as Price
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter("Select UName,Price From TblServices Where SName = '" & CboName.Text & "' LIMIT 1", con_off)
            ds = New DataSet()
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                txtPrice.Text = ds.Tables("A").Rows(0).Item("Price")
                cboUnit.Text = ds.Tables("A").Rows(0).Item("UName").ToString
            Else
                txtQty.Text = ""
                txtPrice.Text = ""
                txtAmount.Text = ""
            End If
        Else
            txtQty.Text = ""
            txtPrice.Text = ""
            txtAmount.Text = ""
        End If
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged, txtPrice.TextChanged
        If txtQty.Text <> "" Then
            txtAmount.Text = ChangeNumber(txtQty.Text) * ChangeNumber(txtPrice.Text)
        Else
            txtAmount.Text = ""
        End If
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Qt As Double = ChangeNumber(txtQty.Text)
        Dim Prc As Double = ChangeNumber(txtPrice.Text)
        If CboName.Text <> "" And Qt > 0 Then
            'UCSaleSetting.U.SrvStd = True
            UCSale.U.SetServices(Qt, CboName.Text, Prc, cboUnit.Text) ', UCSaleSetting.AutoStoreName)
            Me.Close()
        End If
    End Sub
    'TblServices AID,SName ,Price,Unit ,rKey
End Class