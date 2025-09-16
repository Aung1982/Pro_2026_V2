Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmPQtyBySQty
    Private Sub load_()

        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            Dim sQy As String = "Select D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty From TblSaleUnit As D Where sUName = N'" & txtSaleUnit.Text & "'"
            da = New SqlDataAdapter(sQy, conn)
            da.Fill(ds, "A")
        Else
            Dim sQy As String = "Select D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty From TblSaleUnit As D Where sUName = '" & txtSaleUnit.Text & "'"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sQy, con_off)
            da.Fill(ds, "A")
        End If


        If ds.Tables("A").Rows().Count > 0 Then
            With ds.Tables("A").Rows(0)
                lbl1Unit.Text = .Item("u1Name").ToString
                lbl2Unit.Text = .Item("u2Name").ToString
                lbl3Unit.Text = .Item("u3Name").ToString
                lbl4Unit.Text = .Item("u4Name").ToString

                txtOQty1.Text = .Item("u1Qty").ToString
                txtOQty2.Text = .Item("u2Qty").ToString
                txtOQty3.Text = .Item("u3Qty").ToString
                txtOQty4.Text = .Item("u4Qty").ToString

                txt1Unit.Text = "0"
                txt2Unit.Text = "0"
                txt3Unit.Text = "0"
                txt4Unit.Text = "0"
                txtPQty.Text = "0"
                If .Item("u1Name").ToString <> "" Then
                    txt1Unit.Enabled = True
                Else
                    txt1Unit.Enabled = False
                End If

                If .Item("u2Name").ToString <> "" Then
                    txt2Unit.Enabled = True
                Else
                    txt2Unit.Enabled = False
                End If
                If .Item("u3Name").ToString <> "" Then
                    txt3Unit.Enabled = True
                Else
                    txt3Unit.Enabled = False
                End If
                If .Item("u4Name").ToString <> "" Then
                    txt4Unit.Enabled = True
                Else
                    txt4Unit.Enabled = False
                End If
                txtOQty1.Focus()
                txtOQty1.SelectAll()
            End With
        Else
            txtClrs()
        End If
    End Sub
    Private Sub txtClrs()
        txt1Unit.Text = "0"
        txt2Unit.Text = "0"
        txt3Unit.Text = "0"
        txt4Unit.Text = "0"

        lbl1Unit.Text = ""
        lbl2Unit.Text = ""
        lbl3Unit.Text = ""
        lbl4Unit.Text = ""

        txtOQty1.Text = "0"
        txtOQty2.Text = "0"
        txtOQty3.Text = "0"
        txtOQty4.Text = "0"

        txtPQty.Text = "0"
    End Sub

    Private Sub FrmPQtyBySQty_Load(sender As Object, e As EventArgs) Handles Me.Load
        If txtSaleUnit.Text <> "" Then
            load_()
        Else
            txtClrs()
        End If
    End Sub

    Private Sub cboSaleUnit_DropDownClosed(sender As Object, e As EventArgs)
        load_()
    End Sub

    Private Sub txt1Unit_TextChanged(sender As Object, e As EventArgs) Handles txt1Unit.TextChanged, txt2Unit.TextChanged, txt3Unit.TextChanged, txt4Unit.TextChanged
        txtPQty.Text = Cal_PurchaseTotal(ChangeNumber(txtOQty1.Text), ChangeNumber(txtOQty2.Text), ChangeNumber(txtOQty3.Text), ChangeNumber(txtOQty4.Text))
    End Sub

    Private Function Cal_PurchaseTotal(ByVal q1 As Double, ByVal q2 As Double, ByVal q3 As Double, ByVal q4 As Double) As Double
        Dim s1Q As Double = ChangeNumber(txt1Unit.Text)
        Dim s2Q As Double = ChangeNumber(txt2Unit.Text)
        Dim s3Q As Double = ChangeNumber(txt3Unit.Text)
        Dim s4Q As Double = ChangeNumber(txt4Unit.Text)

        Dim u1TotalQ As Double = 0
        'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
        If q1 > 0 And s1Q > 0 Then u1TotalQ += s1Q
        If q2 > 0 And s2Q > 0 Then u1TotalQ += (s2Q / q2)
        If q3 > 0 And s3Q > 0 Then u1TotalQ += (s3Q / (q2 * q3))
        If q4 > 0 And s4Q > 0 Then u1TotalQ += (s4Q / (q2 * q3 * q4))
        Dim Rtn As Double = u1TotalQ / q1
        Return Rtn
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class