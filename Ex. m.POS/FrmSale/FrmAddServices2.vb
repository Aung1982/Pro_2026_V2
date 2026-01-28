Imports System.Data.SQLite

Public Class FrmAddServices2
    Dim Cls As UCSale = New UCSale
    Private Sub FrmAddServices_Load(sender As Object, e As EventArgs) Handles Me.Load
        CboName.Text = ""
        txtPrice.Text = ""
        txtAmount.Text = ""
        txtDiscount.Text = ""
        txtUnit.Text = ""
        txtSRate.Text = ""
    End Sub

    'Private Sub CboName_TextChanged(sender As Object, e As EventArgs) Handles CboName.TextChanged
    Private Sub CboName_DropDownClosed(sender As Object, e As EventArgs) Handles CboName.DropDownClosed
        If CboName.Text <> "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select UName,Price From TblServices Where SName = '" & CboName.Text & "' LIMIT 1", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                txtPrice.Text = ds.Tables("A").Rows(0).Item("Price")
                txtUnit.Text = ds.Tables("A").Rows(0).Item("UName").ToString
                LoadCatg()
                txtAmount.Text = txtPrice.Text
                txtPriceC1.Text = ""
                txtPriceC2.Text = ""
                txtPriceC3.Text = ""
            Else
                txtClrs()
                cboCatg1.DataSource = Nothing
            End If
        Else
            txtClrs()
            cboCatg1.DataSource = Nothing
        End If
    End Sub
    Private Sub txtClrs()
        txtPrice.Text = ""
        txtAmount.Text = ""
        txtDiscount.Text = ""

        cboCatg1.Text = ""
        cboCatg2.Text = ""
        cboCatg3.Text = ""

        txtPriceC1.Text = ""
        txtPriceC2.Text = ""
        txtPriceC3.Text = ""
    End Sub
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg_1 From TblServices Where SName = '" & CboName.Text & "'", con_off) 'Group By Catg
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg_1") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCatg1.DataSource = ds.Tables("A")
        cboCatg1.DisplayMember = "Catg_1"
    End Sub
    Private Sub LoadCatg_2()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg_2 From TblServices Where SName = '" & CboName.Text & "' and Catg_1 = '" & cboCatg1.Text & "'", con_off) 'Group By Catg
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg_2") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCatg2.DataSource = ds.Tables("A")
        cboCatg2.DisplayMember = "Catg_2"
    End Sub
    Private Sub LoadCatg_3()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg_3 From TblServices Where SName = '" & CboName.Text & "' and Catg_1 = '" & cboCatg1.Text & "' and Catg_2 = '" & cboCatg2.Text & "'", con_off) 'Group By Catg
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg_3") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCatg3.DataSource = ds.Tables("A")
        cboCatg3.DisplayMember = "Catg_3"
    End Sub


    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Prc As Double = ChangeNumber(txtPrice.Text)
        Dim Dis As Double = ChangeNumber(txtDiscount.Text)
        CboName.Text = UnUsedRemove(CboName.Text)
        If CboName.Text <> "" Then
            Dim D_p As Double = (Dis * 100) / Prc
            Cls.SetServices(1, CboName.Text, Prc, txtUnit.Text, D_p, 0, 0, "")
            Me.Close()
        End If
    End Sub


    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()
    End Sub

    'Private Sub cboCatg1_TextChanged(sender As Object, e As EventArgs) Handles cboCatg1.TextChanged
    Private Sub cboCatg1_DropDownClosed(sender As Object, e As EventArgs) Handles cboCatg1.DropDownClosed
        If CboName.Text <> "" And cboCatg1.Text <> "" Then
            txtPriceC1.Text = GetString_to_Double_off("Select C1Price From TblServices Where SName = '" & CboName.Text & "' and Catg_1 = '" & cboCatg1.Text & "' LIMIT 1")
            LoadCatg_2()
            txtAmount.Text = txtPriceC1.Text
        Else
            'txtPrice.Text = ""
            'txtAmount.Text = ""
            'txtDiscount.Text = ""
            txtPriceC1.Text = ""
            'cboCatg1.DataSource = Nothing
            cboCatg2.DataSource = Nothing
            cboCatg3.DataSource = Nothing
            cboCatg1.Focus()
        End If
        txtPriceC2.Text = ""
        txtPriceC3.Text = ""
    End Sub
    'Private Sub cboCatg2_TextChanged(sender As Object, e As EventArgs) Handles cboCatg2.TextChanged
    Private Sub cboCatg2_DropDownClosed(sender As Object, e As EventArgs) Handles cboCatg2.DropDownClosed
        If CboName.Text <> "" And cboCatg1.Text <> "" And cboCatg2.Text <> "" Then
            txtPriceC2.Text = GetString_to_Double_off("Select C2Price From TblServices Where SName = '" & CboName.Text & "' and Catg_1 = '" & cboCatg1.Text & "'  and Catg_2 = '" & cboCatg2.Text & "'  LIMIT 1")
            LoadCatg_3()
            txtAmount.Text = txtPriceC2.Text
        Else
            'txtPrice.Text = ""
            'txtAmount.Text = ""
            'txtDiscount.Text = ""
            txtPriceC2.Text = ""
            'cboCatg2.DataSource = Nothing
            cboCatg3.DataSource = Nothing
            cboCatg2.Focus()
        End If
        txtPriceC3.Text = ""
    End Sub

    'Private Sub cboCatg3_TextChanged(sender As Object, e As EventArgs) Handles cboCatg3.TextChanged
    Private Sub cboCatg3_DropDownClosed(sender As Object, e As EventArgs) Handles cboCatg3.DropDownClosed
        If CboName.Text <> "" And cboCatg1.Text <> "" And cboCatg2.Text <> "" And cboCatg3.Text <> "" Then
            txtPriceC3.Text = GetString_to_Double_off("Select C2Price From TblServices Where SName = '" & CboName.Text & "' and Catg_1 = '" & cboCatg1.Text & "'  and Catg_2 = '" & cboCatg2.Text & "'  LIMIT 1")
            txtAmount.Text = txtPriceC3.Text
        Else
            'txtPrice.Text = ""
            'txtAmount.Text = ""
            'txtDiscount.Text = ""
            txtPriceC3.Text = ""
            cboCatg2.Focus()
        End If
    End Sub
    Private Sub SetTotal()
        If txtPriceC3.Text <> "" Then
            txtSRate.Text = txtPriceC3.Text
            Exit Sub
        End If

        If txtPriceC2.Text <> "" Then
            txtSRate.Text = txtPriceC2.Text
            Exit Sub
        End If

        If txtPriceC1.Text <> "" Then
            txtSRate.Text = txtPriceC1.Text
            Exit Sub
        End If

        If txtPrice.Text <> "" Then
            txtSRate.Text = txtPrice.Text
            Exit Sub
        End If
    End Sub
    Private Sub txtDiscount_TextChanged(sender As Object, e As EventArgs) Handles txtDiscount.TextChanged, txtSRate.TextChanged
        txtAmount.Text = 1 * (ChangeNumber(txtSRate.Text) - ChangeNumber(txtDiscount.Text))
    End Sub
    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged, txtPriceC1.TextChanged, txtPriceC2.TextChanged, txtPriceC3.TextChanged
        SetTotal()
        'txtAmount.Text = 1 * (ChangeNumber(txtPrice.Text) - ChangeNumber(txtDiscount.Text))
    End Sub
End Class