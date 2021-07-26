Imports System.Data.SqlClient
Public Class UCSet_Permission
    Public Shared U As UCSet_Permission
    Public Shared Dgv_Acc As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        DgvAcc.DefaultCellStyle.Font = Ft9b
        DgvAcc.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Acc = Me.DgvAcc
        loadUper()

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Edit permission", Nothing, New EventHandler(AddressOf EdPerm))
        MenuStrip1.Items.Add("အကောင့် ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()

        txtClrs()
    End Sub
    Private Sub txtClrs()
        GrSale(False)
        GrPurchase(False)
        GrRtn(False)
        GrIO(False)
        GrBalance(False)
        ChkSale.Checked = False
        chkPurchase.Checked = False
        chkRtn.Checked = False
        chkInOut.Checked = False
        chkBalance.Checked = False
        chkSetting.Checked = False
        AID.Text = ""
        txtCName.Text = ""
        txtPwd.Text = ""
    End Sub
    Private Sub EdPerm()
        MenuStrip1.Hide()
        Try
            With DgvAcc.CurrentRow
                Dim Qty As Integer = ChangeNumber(.Cells(5).Value.ToString)
                If Qty > 0 Then
                    txtCName.Text = .Cells(1).Value
                    txtPwd.Text = .Cells(2).Value

                    ChkSale.Checked = .Cells(6).Value
                    ChkSale_Sale.Checked = .Cells(7).Value
                    ChkSale_Draft.Checked = .Cells(8).Value
                    ChkSale_Trans.Checked = .Cells(9).Value

                    chkPurchase.Checked = .Cells(10).Value
                    chkPur_Purchase.Checked = .Cells(11).Value
                    chkPur_Draft.Checked = .Cells(12).Value
                    chkPur_Sup.Checked = .Cells(13).Value

                    chkRtn.Checked = .Cells(14).Value
                    chkRtn_Sale.Checked = .Cells(15).Value
                    chkRtn_Pur.Checked = .Cells(16).Value
                    chkRtn_Edit.Checked = .Cells(17).Value
                    chkRtn_Rcd.Checked = .Cells(18).Value

                    chkInOut.Checked = .Cells(19).Value
                    chkInOut_In.Checked = .Cells(20).Value
                    chkInOut_Out.Checked = .Cells(21).Value
                    chkInOut_Fix.Checked = .Cells(22).Value

                    chkBalance.Checked = .Cells(23).Value
                    chkBalance_SP.Checked = .Cells(24).Value
                    chkBalance_CS.Checked = .Cells(25).Value
                    chkBalance_IO.Checked = .Cells(26).Value
                    chkBalance_PL.Checked = .Cells(27).Value

                    chkSetting.Checked = .Cells(28).Value

                    AID.Text = Qty
                End If
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DelInAmt()
        MenuStrip1.Hide()
        Try
            Dim Qty As Integer = ChangeNumber(DgvAcc.CurrentRow.Cells(5).Value.ToString)
            If Qty > 0 Then
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    If CreateTBL("Delete From TblLogin Where AID = '" & Qty & "' and rKey = '" & RegKey & "'") = True Then
                        DgvAcc.Rows.Remove(DgvAcc.CurrentRow)
                        MsgBox("Delete Complete!")
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub GrSale(ByVal std As Boolean)
        grpSale.Enabled = std
        ChkSale_Draft.Checked = std
        ChkSale_Sale.Checked = std
        ChkSale_Trans.Checked = std
    End Sub
    Private Sub GrPurchase(ByVal std As Boolean)
        grpPurchase.Enabled = std
        chkPur_Draft.Checked = std
        chkPur_Purchase.Checked = std
        chkPur_Sup.Checked = std
    End Sub
    Private Sub GrRtn(ByVal std As Boolean)
        grpRtn.Enabled = std
        chkRtn_Edit.Checked = std
        chkRtn_Pur.Checked = std
        chkRtn_Rcd.Checked = std
        chkRtn_Sale.Checked = std
    End Sub
    Private Sub GrIO(ByVal std As Boolean)
        grpIO.Enabled = std
        chkInOut_Fix.Checked = std
        chkInOut_In.Checked = std
        chkInOut_Out.Checked = std
    End Sub
    Private Sub GrBalance(ByVal std As Boolean)
        grpBalance.Enabled = std
        chkBalance_CS.Checked = std
        chkBalance_IO.Checked = std
        chkBalance_PL.Checked = std
        chkBalance_SP.Checked = std
    End Sub

    'Private Sub ChkSale_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSale.CheckedChanged
    'TblLogin AID,ChrName,PWD,LoginType,Mac,LogInStd,rKey
    'p_Sale,ps_Sale,ps_Draft,ps_Transfer,
    'p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,
    'p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,
    'p_InOut,pio_In,pio_Out,pio_Fix,
    'p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,
    'p_Setting
    'End Sub
    Public Sub loadUper()
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,"
            Sq_ = Sq_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,"
            Sq_ = Sq_ & "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,"
            Sq_ = Sq_ & "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting from TblLogin Where rKey = '" & RegKey & "' Order By AID"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With DgvAcc
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 29
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "UserName"
                    .Columns(2).DataPropertyName = "PWD"
                    .Columns(3).DataPropertyName = "LoginType"
                    .Columns(4).DataPropertyName = "LogInStd"
                    .Columns(5).DataPropertyName = "AID"
                    'p_Sale,ps_Sale,ps_Draft,ps_Transfer,
                    .Columns(6).DataPropertyName = "p_Sale"
                    .Columns(7).DataPropertyName = "ps_Sale"
                    .Columns(8).DataPropertyName = "ps_Draft"
                    .Columns(9).DataPropertyName = "ps_Transfer"
                    'p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,
                    .Columns(10).DataPropertyName = "p_Purchase"
                    .Columns(11).DataPropertyName = "pp_Purchase"
                    .Columns(12).DataPropertyName = "pp_Draft"
                    .Columns(13).DataPropertyName = "pp_Supplier"
                    'p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,
                    .Columns(14).DataPropertyName = "p_Return"
                    .Columns(15).DataPropertyName = "pr_Sale"
                    .Columns(16).DataPropertyName = "pr_Purchase"
                    .Columns(17).DataPropertyName = "pr_Edit"
                    .Columns(18).DataPropertyName = "pr_Record"
                    'p_InOut,pio_In,pio_Out,pio_Fix,
                    .Columns(19).DataPropertyName = "p_InOut"
                    .Columns(20).DataPropertyName = "pio_In"
                    .Columns(21).DataPropertyName = "pio_Out"
                    .Columns(22).DataPropertyName = "pio_Fix"
                    'p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,
                    .Columns(23).DataPropertyName = "p_Balance"
                    .Columns(24).DataPropertyName = "pb_SP"
                    .Columns(25).DataPropertyName = "pb_CS"
                    .Columns(26).DataPropertyName = "pb_IO"
                    .Columns(27).DataPropertyName = "pb_PL"
                    'p_Setting
                    .Columns(28).DataPropertyName = "p_Setting"
                    .DataSource = ds.Tables("E")
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvAcc.MouseClick
        Try

            If DgvAcc.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvAcc.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvAcc.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvAcc.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 330)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim M_ As String = ""
        If AID.Text = "" Then
            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin"
            M_ = M_ & " WHERE UserName = N'" & txtCName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey,"
            M_ = M_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,"
            M_ = M_ & "p_Setting) values (N'"
            M_ = M_ & txtCName.Text & "',N'" & txtPwd.Text & "',N'PC','','0','" & RegKey & "','" & ChkSale.CheckState & "','" & ChkSale_Sale.CheckState & "','" & ChkSale_Draft.CheckState & "','" & ChkSale_Trans.CheckState & "','"
            M_ = M_ & chkPurchase.CheckState & "','" & chkPur_Purchase.CheckState & "','" & chkPur_Draft.CheckState & "','" & chkPur_Sup.CheckState & "','" & chkRtn.CheckState & "','" & chkRtn_Sale.CheckState & "','" & chkRtn_Pur.CheckState & "','"
            M_ = M_ & chkRtn_Edit.CheckState & "','" & chkRtn_Rcd.CheckState & "','" & chkInOut.CheckState & "','" & chkInOut_In.CheckState & "','" & chkInOut_Out.CheckState & "','" & chkInOut_Fix.CheckState & "','"
            M_ = M_ & chkBalance.CheckState & "','" & chkBalance_SP.CheckState & "','" & chkBalance_CS.CheckState & "','" & chkBalance_IO.CheckState & "','" & chkBalance_PL.CheckState & "','" & chkSetting.CheckState & "') End;"
        Else
            M_ = M_ & "Update TblLogin Set UserName = N'" & txtCName.Text & "',PWD = N'" & txtPwd.Text & "',p_Sale = '" & ChkSale.CheckState & "',ps_Sale = '" & ChkSale_Sale.CheckState & "',ps_Draft = '" & ChkSale_Draft.CheckState & "',ps_Transfer = '" & ChkSale_Trans.CheckState & "',"
            M_ = M_ & "p_Purchase = '" & chkPurchase.CheckState & "',pp_Purchase = '" & chkPur_Purchase.CheckState & "',pp_Draft = '" & chkPur_Draft.CheckState & "',pp_Supplier = '" & chkPur_Sup.CheckState & "',p_Return = '" & chkRtn.CheckState & "',pr_Sale = '" & chkRtn_Sale.CheckState
            M_ = M_ & "',pr_Purchase = '" & chkRtn_Pur.CheckState & "',pr_Edit = '" & chkRtn_Edit.CheckState & "',pr_Record = '" & chkRtn_Rcd.CheckState & "',"
            M_ = M_ & "p_InOut = '" & chkInOut.CheckState & "',pio_In = '" & chkInOut_In.CheckState & "',pio_Out = '" & chkInOut_Out.CheckState & "',pio_Fix = '" & chkInOut_Fix.CheckState & "',p_Balance = '" & chkBalance.CheckState & "',pb_SP = '" & chkBalance_SP.CheckState
            M_ = M_ & "',pb_CS = '" & chkBalance_CS.CheckState & "',pb_IO = '" & chkBalance_IO.CheckState & "',pb_PL = '" & chkBalance_PL.CheckState & "',p_Setting = '" & chkSetting.CheckState & "'"
            M_ = M_ & " Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        End If
        If M_ <> "" Then
            If CreateTBL(M_) = True Then
                loadUper()
                txtClrs()
            Else
                MsgBox("Fail!")
            End If
        End If
    End Sub

    Private Sub ChkSale_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSale.CheckedChanged
        grpSale.Enabled = ChkSale.Checked
    End Sub
    Private Sub chkPurchase_CheckedChanged(sender As Object, e As EventArgs) Handles chkPurchase.CheckedChanged
        grpPurchase.Enabled = chkPurchase.Checked
    End Sub
    Private Sub chkRtn_CheckedChanged(sender As Object, e As EventArgs) Handles chkRtn.CheckedChanged
        grpRtn.Enabled = chkRtn.Checked
    End Sub
    Private Sub chkInOut_CheckedChanged(sender As Object, e As EventArgs) Handles chkInOut.CheckedChanged
        grpIO.Enabled = chkInOut.Checked
    End Sub
    Private Sub chkBalance_CheckedChanged(sender As Object, e As EventArgs) Handles chkBalance.CheckedChanged
        grpBalance.Enabled = chkBalance.Checked
    End Sub
End Class
