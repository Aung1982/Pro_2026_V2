Imports System.Data.SQLite
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCPosReport
    Dim U As UCPosReport
    Dim Dgv_Sale As DataGridView
    Dim DGV_SaleTaxDisTax As DataGridView
    Dim Dgv_SaleBSelling As DataGridView
    Dim Dgv_Purchase As DataGridView
    Dim Dgv_Stock As DataGridView
    Dim Dgv_Refund As DataGridView
    Dim Dgv_Return As DataGridView
    Dim Dgv_Sale4 As DataGridView
    Dim Dgv_Sale2 As DataGridView
    Dim Dgv_Expired As DataGridView
    Dim Dgv_Deli As DataGridView
    Dim Dgv_DmgUsed As DataGridView
    Dim Dgv_Tranfer As DataGridView

    Public Shared AddCtrlStd As Boolean
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    Private Sub UCPosReport_Load(sender As Object, e As EventArgs) Handles Me.Load
        DGVStock.Columns(24 + 1).HeaderText = "Unit 1 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(25 + 1).HeaderText = "Unit 2 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(26 + 1).HeaderText = "Unit 3 လက်လီ (" & Std_Currency & ")"
        DGVStock.Columns(27 + 1).HeaderText = "Unit 4 လက်လီ (" & Std_Currency & ")"

        DGVStock.Columns(28 + 1).HeaderText = "Unit 1 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(29 + 1).HeaderText = "Unit 2 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(30 + 1).HeaderText = "Unit 3 လက်ကား ၁ (" & Std_Currency & ")"
        DGVStock.Columns(31 + 1).HeaderText = "Unit 4 လက်ကား ၁ (" & Std_Currency & ")"

        DGVStock.Columns(32 + 1).HeaderText = "Unit 1 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(33 + 1).HeaderText = "Unit 2 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(34 + 1).HeaderText = "Unit 3 လက်ကား ၂ (" & Std_Currency & ")"
        DGVStock.Columns(35 + 1).HeaderText = "Unit 4 လက်ကား ၂ (" & Std_Currency & ")"

        DGVPurchase.Columns(9).HeaderText = "ဝယ်ဈေးနှုန်း (" & Std_Currency & ")"
        DGVPurchase.Columns(12).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
        DGVPurchase.Columns(15).HeaderText = Std_Currency & " (ပေါက်ဈေး)"

        DesignDGV(DGVSaleByItem)
        DesignDGV(DGVSaleBSelling)
        DesignDGV(DGVPurchase)
        DesignDGV(DgvExpired)
        DesignDGV(DGVSaleTaxDisTax)
        DesignDGV(DGVStock)
        DesignDGV(DGVSaleByTotal)
        DesignDGV(DGVSaleByVou)
        DesignDGV(DGVDeli)
        DesignDGV(DGVRefund)
        DesignDGV(DGVReturn)
        DesignDGV(DgvDmgUsed)
        DesignDGV(DgvTranfer)

        Dgv_Purchase = Me.DGVPurchase
        Dgv_Sale4 = Me.DGVSaleByTotal
        Dgv_Sale2 = Me.DGVSaleByVou
        Dgv_Sale = Me.DGVSaleByItem
        Dgv_SaleBSelling = Me.DGVSaleBSelling
        Dgv_Deli = Me.DGVDeli
        DGV_SaleTaxDisTax = Me.DGVSaleTaxDisTax
        Dgv_Expired = Me.DgvExpired
        Dgv_Stock = Me.DGVStock
        Dgv_Refund = Me.DGVRefund
        Dgv_Return = Me.DGVReturn
        Dgv_DmgUsed = Me.DgvDmgUsed
        Dgv_Tranfer = Me.DgvTranfer
        '1088, 511
        Dgv_Tranfer.Location = New Point(1, 98)
        Dgv_Tranfer.Width = 1092
        Dgv_Tranfer.Height = 511

        Dgv_DmgUsed.Location = New Point(1, 98)
        Dgv_DmgUsed.Width = 1092
        Dgv_DmgUsed.Height = 511

        Dgv_Return.Location = New Point(1, 98)
        Dgv_Return.Width = 1092
        Dgv_Return.Height = 511

        Dgv_Refund.Location = New Point(1, 98)
        Dgv_Refund.Width = 1092
        Dgv_Refund.Height = 511

        Dgv_Expired.Location = New Point(1, 98)
        Dgv_Expired.Width = 1092
        Dgv_Expired.Height = 511

        DGV_SaleTaxDisTax.Location = New Point(1, 98)
        DGV_SaleTaxDisTax.Width = 1092
        DGV_SaleTaxDisTax.Height = 511

        Dgv_Purchase.Location = New Point(1, 98)
        Dgv_Purchase.Width = 1092
        Dgv_Purchase.Height = 511

        Dgv_Sale4.Location = New Point(1, 98)
        Dgv_Sale4.Width = 1092
        Dgv_Sale4.Height = 511

        Dgv_Sale2.Location = New Point(1, 98)
        Dgv_Sale2.Width = 1092
        Dgv_Sale2.Height = 511

        Dgv_Sale.Location = New Point(1, 98)
        Dgv_Sale.Width = 1092
        Dgv_Sale.Height = 511

        Dgv_SaleBSelling.Location = New Point(1, 98)
        Dgv_SaleBSelling.Width = 1092
        Dgv_SaleBSelling.Height = 511

        Dgv_Deli.Location = New Point(1, 98)
        Dgv_Deli.Width = 1092
        Dgv_Deli.Height = 511

        Dgv_Stock.Location = New Point(1, 98)
        Dgv_Stock.Width = 1092
        Dgv_Stock.Height = 511

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အပျက်စာရင်း (or) ဆိုင်သုံးစာရင်း ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Dmg_Usage))
        MenuStrip1.Hide()

    End Sub
    Private Sub dgv_fmt()
        'If is_TaxInclude Then
        '    Dgv_Sale4.Columns(6).Visible = True
        '    Dgv_Sale2.Columns(6).Visible = True
        'Else
        '    Dgv_Sale4.Columns(6).Visible = False
        '    Dgv_Sale2.Columns(6).Visible = False
        'End If
        'If is_SaleFocUsed Then
        '    Dgv_Sale4.Columns(8).Visible = True
        '    Dgv_Sale2.Columns(6).Visible = True
        'Else
        '    Dgv_Sale4.Columns(8).Visible = False
        '    Dgv_Sale2.Columns(6).Visible = False
        'End If
        If x_VrInPoint = True Then
            Dgv_Purchase.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Purchase.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_Purchase.Columns(10).DefaultCellStyle.Format = "N2"
            Dgv_Purchase.Columns(11).DefaultCellStyle.Format = "N2"
            Dgv_Purchase.Columns(12).DefaultCellStyle.Format = "N2"

            Dgv_Sale4.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Sale4.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_Sale4.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_Sale4.Columns(8).DefaultCellStyle.Format = "N2"

            Dgv_Sale2.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_Sale2.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Sale2.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Sale2.Columns(6).DefaultCellStyle.Format = "N2"

            Dgv_Sale.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Sale.Columns(9).DefaultCellStyle.Format = "N2"

            Dgv_Deli.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Deli.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_Deli.Columns(10).DefaultCellStyle.Format = "N2"
            Dgv_Deli.Columns(11).DefaultCellStyle.Format = "N2"

            DGV_SaleTaxDisTax.Columns(6).DefaultCellStyle.Format = "N2"

            For i As Integer = 10 To 36
                Dgv_Stock.Columns(i).DefaultCellStyle.Format = "N2"
            Next

            Dgv_Refund.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_Refund.Columns(8).DefaultCellStyle.Format = "N2"

            Dgv_Return.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_Return.Columns(8).DefaultCellStyle.Format = "N2"

            Dgv_DmgUsed.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_DmgUsed.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Purchase.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Purchase.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_Purchase.Columns(10).DefaultCellStyle.Format = "N0"
            Dgv_Purchase.Columns(11).DefaultCellStyle.Format = "N0"
            Dgv_Purchase.Columns(12).DefaultCellStyle.Format = "N0"

            Dgv_Sale4.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Sale4.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_Sale4.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_Sale4.Columns(8).DefaultCellStyle.Format = "N0"

            Dgv_Sale2.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_Sale2.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Sale2.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Sale2.Columns(6).DefaultCellStyle.Format = "N0"

            Dgv_Sale.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Sale.Columns(9).DefaultCellStyle.Format = "N0"

            Dgv_Deli.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Deli.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_Deli.Columns(10).DefaultCellStyle.Format = "N0"
            Dgv_Deli.Columns(11).DefaultCellStyle.Format = "N0"

            DGV_SaleTaxDisTax.Columns(6).DefaultCellStyle.Format = "N0"

            For i As Integer = 10 To 36
                Dgv_Stock.Columns(i).DefaultCellStyle.Format = "N0"
            Next

            Dgv_Refund.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_Refund.Columns(8).DefaultCellStyle.Format = "N0"

            Dgv_Return.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_Return.Columns(8).DefaultCellStyle.Format = "N0"

            Dgv_DmgUsed.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_DmgUsed.Columns(7).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub Dele_Dmg_Usage()
        MenuStrip1.Hide()
        Try
            Dim str As String = ""
            Dim std As Double = ChangeNumber(Dgv_DmgUsed.CurrentRow.Cells(10).Value.ToString)
            Select Case std
                Case 1
                    str = "ဆိုင်သုံးစာရင်း"
                Case 2
                    str = "အပျက်စာရင်း"
                Case Else
                    Exit Sub
            End Select
            Dim d2 As Integer = MessageBox.Show(str + " ဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(Dgv_DmgUsed.CurrentRow.Cells(11).Value.ToString)
                If Qty > 0 Then
                    Delete_(str)
                Else
                    MsgBox("Invalid Qty!")
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    '        ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where Barcode = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
    'Ex_Sqlite = "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '        'StUpdSqLiteOth = StUpdSqLiteOth & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '        If K_exp <> "" Then
    '            If is_ExpiredUsed = True Then
    '                Try
    '                    Dim spd As String = K_exp.ToString("yyyy-MM-dd")
    '                    ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey,ExpDate) values (N'" & K_Bcode & "','" &
    '                   DefQty & "','" & K_PPrice & "',N'" & K_Store & "','" & RegKey & "','" & spd & "');"
    '                Catch ex As Exception

    '                End Try
    '            ElseIf is_ImeiUsed = True Then
    '                ExSq = ExSq & "Insert Into TblStockIMEI (Barcode,Store,IMEI,rKey) values (N'" & K_Bcode & "',N'" & K_Store & "',N'" & K_exp & "','" & RegKey & "');"
    '            End If
    'Dim cmd As New SqlCommand("sp_ReportDeleteUsgDmg", conn)
    'cmd.CommandType = CommandType.StoredProcedure
    'cmd.Parameters.AddWithValue("@AID", AID)
    'cmd.Parameters.AddWithValue("@Barcode", K_Bcode)
    'cmd.Parameters.AddWithValue("@Store", K_Store)
    'cmd.Parameters.AddWithValue("@rKey", RegKey)
    'cmd.Parameters.AddWithValue("@DefQty", DefQty)
    'cmd.Parameters.AddWithValue("@PPrice", K_PPrice)
    'cmd.Parameters.AddWithValue("@ExpDate", If(IsDate(K_exp), CDate(K_exp), DBNull.Value))
    'cmd.Parameters.AddWithValue("@Usr", LoginUser)
    'cmd.Parameters.AddWithValue("@Del_Section", Del_Section)
    'cmd.Parameters.AddWithValue("@isExpiredUsed", is_ExpiredUsed)
    'cmd.Parameters.AddWithValue("@isImeiUsed", is_ImeiUsed)
    'cmd.Parameters.AddWithValue("@Imei", K_exp)
    'cmd.Parameters.AddWithValue("@StockName", sName)
    '' OUTPUT parameter
    'Dim outMsg As New SqlParameter("@ResultMsg", SqlDbType.NVarChar, 500)
    'outMsg.Direction = ParameterDirection.Output
    'cmd.Parameters.Add(outMsg)
    'If conn.State = ConnectionState.Closed Then conn.Open()
    'cmd.ExecuteNonQuery()
    'If conn.State = ConnectionState.Open Then conn.Close()
    '' String return ကို ထုတ်ယူ
    'Dim resultMessage As String = outMsg.Value.ToString()
    'MsgBox(resultMessage)
    'Dgv_DmgUsed.Rows.Remove(Dgv_DmgUsed.CurrentRow)
    Public Sub Delete_(ByVal Del_Section As String)
        Try

            'Dim StUpdSqLiteOth As String = ""
            Dim ExSq As String = ""
            'Dim Ex_Sqlite As String = ""
            Dim sName As String = Dgv_DmgUsed.CurrentRow.Cells(3).Value
            Dim DefQty As Double = 0
            With Dgv_DmgUsed.CurrentRow
                DefQty = .Cells(11).Value
                Dim K_Bcode As String = .Cells(2).Value
                Dim K_Store As String = .Cells(8).Value
                'Dim K_Date As Date = .Cells(1).Value
                Dim K_exp As String = .Cells(13).Value
                Dim AID As Integer = .Cells(12).Value
                Dim K_PPrice As Double = .Cells(6).Value
                If DefQty <> 0 Then
                    '    ExSq = ExSq & "Delete From TblUsgDmg  WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
                    If K_Bcode <> "" Then
                        Dim jsonObjectnew As New JObject()
                        jsonObjectnew("AID") = AID.ToString
                        jsonObjectnew("K_Bcode") = K_Bcode.ToString
                        jsonObjectnew("LoginStore") = LoginStore
                        jsonObjectnew("K_Store") = K_Store

                        jsonObjectnew("RegKey") = RegKey
                        jsonObjectnew("DefQty") = DefQty.ToString
                        jsonObjectnew("K_PPrice") = K_PPrice.ToString
                        jsonObjectnew("K_exp") = K_exp.ToString
                        jsonObjectnew("LoginUser") = LoginUser.ToString
                        jsonObjectnew("Del_Section") = Del_Section.ToString
                        jsonObjectnew("is_ExpiredUsed") = is_ExpiredUsed.ToString
                        jsonObjectnew("is_ImeiUsed") = is_ImeiUsed.ToString

                        jsonObjectnew("sName") = sName.ToString
                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("RptPro/sp_ReportDeleteUsgDmg", jsonToSendnew)
                        If responseDictnew.ContainsKey("message") Then MsgBox(responseDictnew("message").ToString)
                        Dgv_DmgUsed.Rows.Remove(Dgv_DmgUsed.CurrentRow)
                    End If
                End If
                'End If
                'End If
            End With
        Catch ex As Exception
            'If conn.State = ConnectionState.Open Then conn.Close()
            MsgBox(ex.Message)
        End Try
    End Sub
    'Next
    'If ExSq <> "" Then
    'ExSq = ExSq & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" + Del_Section + " ဖျက်ခြင်း',N'" & LoginUser & "','" & RegKey & "',N'" & sName & ", Qty(" & DefQty & ")');"
    'If Intr_Condi = True Then
    '    ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    'End If
    'If ExSq <> "" Then
    'If CreateTBL(ExSq) = True Then
    '    'If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
    '    Dgv_DmgUsed.Rows.Remove(Dgv_DmgUsed.CurrentRow)
    '    MsgBox(Del_Section + " ဖျက်ပြီးပါပြီ။")
    'Else
    '    MsgBox("Error")
    'End If
    'End If
    'End If

    'Private Sub DgvMoney()
    '    If x_VrInPoint = True Then
    '        Dgv_Sale.Columns(8).DefaultCellStyle.Format = "N2"
    '        Dgv_Sale.Columns(9).DefaultCellStyle.Format = "N2"

    '        For i As Integer = 10 To 36
    '            Dgv_Stock.Columns(i).DefaultCellStyle.Format = "N2"
    '        Next

    '        Dgv_Deli.Columns(8).DefaultCellStyle.Format = "N2"
    '        Dgv_Deli.Columns(9).DefaultCellStyle.Format = "N2"
    '        Dgv_Deli.Columns(10).DefaultCellStyle.Format = "N2"
    '        Dgv_Deli.Columns(11).DefaultCellStyle.Format = "N2"

    '        Dgv_Sale2.Columns(3).DefaultCellStyle.Format = "N2"
    '        Dgv_Sale2.Columns(4).DefaultCellStyle.Format = "N2"
    '        Dgv_Sale2.Columns(5).DefaultCellStyle.Format = "N2"
    '        Dgv_Sale2.Columns(6).DefaultCellStyle.Format = "N2"

    '        For i As Integer = 8 To 12
    '            Dgv_Purchase.Columns(i).DefaultCellStyle.Format = "N2"
    '        Next

    '        DGV_SaleTaxDisTax.Columns(6).DefaultCellStyle.Format = "N2"

    '        Dgv_Sale4.Columns(5).DefaultCellStyle.Format = "N2"
    '        Dgv_Sale4.Columns(6).DefaultCellStyle.Format = "N2"
    '        Dgv_Sale4.Columns(7).DefaultCellStyle.Format = "N2"
    '        Dgv_Sale4.Columns(8).DefaultCellStyle.Format = "N2"

    '        Dgv_Refund.Columns(7).DefaultCellStyle.Format = "N2"
    '        Dgv_Refund.Columns(8).DefaultCellStyle.Format = "N2"

    '        Dgv_Return.Columns(7).DefaultCellStyle.Format = "N2"
    '        Dgv_Return.Columns(8).DefaultCellStyle.Format = "N2"

    '        Dgv_DmgUsed.Columns(7).DefaultCellStyle.Format = "N2"
    '        Dgv_DmgUsed.Columns(8).DefaultCellStyle.Format = "N2"

    '        Dgv_Tranfer.Columns(7).DefaultCellStyle.Format = "N2"
    '        Dgv_Tranfer.Columns(8).DefaultCellStyle.Format = "N2"

    '    Else
    '        Dgv_Sale.Columns(8).DefaultCellStyle.Format = "N0"
    '        Dgv_Sale.Columns(9).DefaultCellStyle.Format = "N0"

    '        For i As Integer = 10 To 36
    '            Dgv_Stock.Columns(i).DefaultCellStyle.Format = "N0"
    '        Next

    '        Dgv_Deli.Columns(8).DefaultCellStyle.Format = "N0"
    '        Dgv_Deli.Columns(9).DefaultCellStyle.Format = "N0"
    '        Dgv_Deli.Columns(10).DefaultCellStyle.Format = "N0"
    '        Dgv_Deli.Columns(11).DefaultCellStyle.Format = "N0"

    '        Dgv_Sale2.Columns(3).DefaultCellStyle.Format = "N0"
    '        Dgv_Sale2.Columns(4).DefaultCellStyle.Format = "N0"
    '        Dgv_Sale2.Columns(5).DefaultCellStyle.Format = "N0"
    '        Dgv_Sale2.Columns(6).DefaultCellStyle.Format = "N0"

    '        For i As Integer = 8 To 12
    '            Dgv_Purchase.Columns(i).DefaultCellStyle.Format = "N0"
    '        Next

    '        DGV_SaleTaxDisTax.Columns(6).DefaultCellStyle.Format = "N0"

    '        Dgv_Sale4.Columns(5).DefaultCellStyle.Format = "N0"
    '        Dgv_Sale4.Columns(6).DefaultCellStyle.Format = "N0"
    '        Dgv_Sale4.Columns(7).DefaultCellStyle.Format = "N0"
    '        Dgv_Sale4.Columns(8).DefaultCellStyle.Format = "N0"

    '        Dgv_Refund.Columns(7).DefaultCellStyle.Format = "N0"
    '        Dgv_Refund.Columns(8).DefaultCellStyle.Format = "N0"

    '        Dgv_Return.Columns(7).DefaultCellStyle.Format = "N0"
    '        Dgv_Return.Columns(8).DefaultCellStyle.Format = "N0"

    '        Dgv_DmgUsed.Columns(7).DefaultCellStyle.Format = "N0"
    '        Dgv_DmgUsed.Columns(8).DefaultCellStyle.Format = "N0"

    '        Dgv_Tranfer.Columns(7).DefaultCellStyle.Format = "N0"
    '        Dgv_Tranfer.Columns(8).DefaultCellStyle.Format = "N0"
    '    End If
    'End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_DmgUsed_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvDmgUsed.MouseClick
        Try
            'Dim Qty As Double = ChangeNumber(DataGridView1.CurrentRow.Cells(14).Value.ToString)
            'If Qty <= 0 Then
            '    'MsgBox("Invalid Delete!")
            '    Exit Sub
            'End If
            If Dgv_DmgUsed.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_DmgUsed.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_DmgUsed.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_DmgUsed.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 120)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Public Sub LoadIni()
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
        'Dgv_Sale.Location = New Point(1, 98)
        cboSearch.DataSource = Nothing
        cboRptType.SelectedIndex = 0

        pnlDeli.Visible = False
        IniVisivle()
        Dgv_Sale.Visible = True
        AddCombo()

        chkStock.Visible = False
        chkStockSUnit.Visible = False

        PnlExpired.Visible = False
        txtSDate.Visible = False
        txtEDate.Visible = False
        cboDate.Visible = True
        cboDate.SelectedIndex = 0
        SaleRptType()
        cboSType.SelectedIndex = 0

        cboStore.Text = LoginStore

        AddComboRptType()
        cboRptType.SelectedIndex = 0
        Dgv_Stock.Columns(37).Visible = is_ImeiUsed
        Dgv_Stock.Columns(38).Visible = is_ExpiredUsed
        If is_ExpiredUsed Then
            Dgv_Sale.Columns(10).HeaderText = "Expired Date"
        End If
        If is_ImeiUsed Then
            Dgv_Sale.Columns(10).HeaderText = "IMEI"
        End If
        If is_ExpiredUsed = False And is_ImeiUsed = False Then
            Dgv_Sale.Columns(10).Visible = False
        Else
            Dgv_Sale.Columns(10).Visible = True
        End If
        CtrlAdd()
        'DgvMoney()
        dgv_fmt()
    End Sub

    Public Sub CtrlAdd()
        AddCtrlStd = True
        Dgv_Stock = Me.DGVStock
        Dgv_Purchase = Me.DGVPurchase
        Dgv_Deli = Me.DGVDeli
        AddHandler Dgv_Stock.CellContentClick, AddressOf Dgv_Stock_CellContentClick
        AddHandler Dgv_Purchase.CellContentClick, AddressOf Dgv_Purchase_CellContentClick
    End Sub
    Public Sub CtrlRemove()
        AddCtrlStd = False
        RemoveHandler Dgv_Stock.CellContentClick, AddressOf Dgv_Stock_CellContentClick
        RemoveHandler Dgv_Purchase.CellContentClick, AddressOf Dgv_Purchase_CellContentClick
        Dgv_Stock.Controls.Clear()
        Dgv_Purchase.Controls.Clear()
        Dgv_Deli.Controls.Clear()
    End Sub
    Private Sub UC_P2_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = False AndAlso AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Private Sub UC_P2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        If AddCtrlStd = True Then
            CtrlRemove()
        End If
    End Sub
    Private Sub Dgv_Purchase_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Dim imei_ As String = Dgv_Purchase.CurrentRow.Cells(17).Value.ToString
            'Dim exp As String = Dgv_Purchase.CurrentRow.Cells(38).Value.ToString
            Try
                Dim b_ As String = Dgv_Purchase.CurrentRow.Cells(3).Value.ToString
                Dim s_ As String = Dgv_Purchase.CurrentRow.Cells(12).Value.ToString
                Dim q_ As String = Dgv_Purchase.CurrentRow.Cells(2).Value.ToString

                If e.ColumnIndex = 17 Then
                    If imei_ = "None" Then
                        MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ImeiClickPurchase(b_, s_, q_)
                    End If
                End If
            Catch ex As Exception
                MsgBox("error: " & ex.Message)
            End Try
        End If
    End Sub
    Public Sub ImeiClickPurchase(ByVal bar_ As String, ByVal S_ As String, ByVal vno As String)
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            'Dim dt As DataTable
            'Dim qy As String = "Select IMEI From TblPurchaseIMEI Where rKey = '" & RegKey & "' and Barcode = N'" & bar_ & "' and Store = N'" & S_ &
            '    "' and VNo = N'" & vno & "' and isReturn = '1'"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(qy, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ImeiClickPurchase/" & DbName & "/" & bar_.Replace("/", "^") & "/" & S_.Replace("/", "^") & "/" & RegKey & "/" & vno.Replace("/", "^"))

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("bar_") = bar_
            jsonObject("S_") = S_
            jsonObject("vno") = vno
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ImeiClickPurchase_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    If dt.Rows(j).Item("IMEI").ToString <> "" Then
                        imei_ = imei_ & dt.Rows(j).Item("IMEI").ToString & "£"
                        q_ += 1
                    End If
                Next
            End If
            With FrmPurchaseIMEI
                .isEditType = 3
                .lblQty.Text = "Qty: " & q_
                .PurchasedIMEI = ""
                .PurchasedIMEI = imei_
                .ShowDialog()
            End With
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub Dgv_Stock_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs)
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
        e.RowIndex >= 0 Then
            Dim imei_ As String = Dgv_Stock.CurrentRow.Cells(37).Value.ToString
            Dim exp As String = Dgv_Stock.CurrentRow.Cells(38).Value.ToString
            Try
                Dim b_ As String = Dgv_Stock.CurrentRow.Cells(1).Value.ToString
                Dim s_ As String = Dgv_Stock.CurrentRow.Cells(4).Value.ToString
                'Dim q_ As String = Dgv_Refund.CurrentRow.Cells(16).Value.ToString

                If e.ColumnIndex = 37 Then
                    If imei_ = "None" Then
                        MsgBox("IMEI ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ImeiClick(b_, s_)
                    End If
                ElseIf e.ColumnIndex = 38 Then

                    If exp = "None" Then
                        MsgBox("Expired ဖြင့် အဝယ်သွင်းထားခြင်းမရှိပါ။")
                    Else
                        ExpClick(b_, s_)
                    End If
                End If
            Catch ex As Exception
                MsgBox("error: " & ex.Message)
            End Try
        End If
    End Sub
    Public Sub ExpClick(ByVal bar_ As String, ByVal S_ As String)
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            'Dim dt As DataTable
            'Dim qy As String = "Select CONVERT(VARCHAR(10), ExpDate, 103) as ExpDate From TblPurchasePrice Where rKey = '" & RegKey & "' and SName = N'" & bar_ & "' and Store = N'" & S_ & "' and Qty > 0  and ExpDate IS NOT NULL"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(qy, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ExpClick/" & DbName & "/" & bar_.Replace("/", "^") & "/" & S_.Replace("/", "^") & "/" & RegKey)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("bar_") = bar_
            jsonObject("S_") = S_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ExpClick_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    If dt.Rows(j).Item("ExpDate").ToString <> "" Then
                        imei_ = imei_ & dt.Rows(j).Item("ExpDate").ToString & "£"
                        q_ += 1
                    End If
                Next
            End If
            With FrmReportExpiredDate
                .ExipredDate = ""
                .ExipredDate = imei_
                .ShowDialog()

            End With
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Public Sub ImeiClick(ByVal bar_ As String, ByVal S_ As String)
        Try
            Dim q_ As Integer = 0
            Dim imei_ As String = ""
            'Dim dt As DataTable
            'Dim qy As String = "Select IMEI From TblStockIMEI Where rKey = '" & RegKey & "' and Barcode = N'" & bar_ & "' and Store = N'" & S_ & "'"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(qy, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ImeiClick/" & DbName & "/" & bar_.Replace("/", "^") & "/" & S_.Replace("/", "^") & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("bar_") = bar_
            jsonObject("S_") = S_
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ImeiClick_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j = 0 To dt.Rows.Count - 1
                    If dt.Rows(j).Item("IMEI").ToString <> "" Then
                        imei_ = imei_ & dt.Rows(j).Item("IMEI").ToString & "£"
                        q_ += 1
                    End If
                Next
            End If
            With FrmPurchaseIMEI
                .isEditType = 3
                .lblQty.Text = "Qty: " & q_
                .PurchasedIMEI = ""
                .PurchasedIMEI = imei_
                .ShowDialog()

            End With
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub

    Private Sub cboDate_TextChanged(sender As Object, e As EventArgs) Handles cboDate.TextChanged
        If cboDate.Text = "Custom" Then
            txtSDate.Visible = True
            txtEDate.Visible = True
            cboDate.Visible = False
        Else
            txtSDate.Visible = False
            txtEDate.Visible = False
            cboDate.Visible = True
        End If
    End Sub
    Private Sub SaleRptType()
        cboSType.Items.Clear()
        cboSType.Items.Add("By item")
        cboSType.Items.Add("By Voucher")
        cboSType.Items.Add("By Date")
        cboSType.Items.Add("By Total")
    End Sub
    Private Sub SaleRptType_Vr()
        cboSType.Items.Clear()
        cboSType.Items.Add("By item")
        cboSType.Items.Add("By Voucher")
        cboSType.Items.Add("By Date")
    End Sub
    Private Sub cboDoType_DropDownClosed(sender As Object, e As EventArgs) Handles cboDoType.DropDownClosed
        SaleRptType()
        pnlDeli.Visible = False
        cboSearch.Visible = True
        cboSearch.DataSource = Nothing
        If cboRptType.Text = "အရောင်းစာရင်း" Then
            cboSType.Visible = True
        Else
            cboSType.Visible = False
        End If

        Dim qyLite As String = ""
        If cboStore.Text <> "" Then
            qyLite = " Where Store = '" & cboStore.Text & "'"
        End If
        Select Case cboDoType.Text
            Case "Delivery"
                IniVisivle()
                Dgv_Deli.Visible = True
                pnlDeli.Visible = True
                cboSearch.Visible = False
                cboSType.Visible = False
                '"ဆိုင်အလိုက်"
            Case "ကုန်ပစ္စည်းအမည်"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select StockName From TblStock " & qyLite & " Group By StockName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("StockName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "StockName"
                'cboSType.Items.Clear()
                'cboSType.Items.Add("By item")
            Case "Barcode"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Barcode From TblStock " & qyLite & " Group By Barcode", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Barcode") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Barcode"
                'cboSType.Items.Clear()
                'cboSType.Items.Add("By item")
            Case "အမျိုးအစား"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("Catg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "Catg"
                'cboSType.Items.Clear()
                'cboSType.Items.Add("By item")
            Case "အမျိုးအစားခွဲ"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SubCatg From TblSubCatg", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("SubCatg") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "SubCatg"
                'cboSType.Items.Clear()
                'cboSType.Items.Add("By item")
            Case "Brand"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select BrdnName From TblBrdnName", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("BrdnName") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "BrdnName"
                'cboSType.Items.Clear()
                'cboSType.Items.Add("By item")
            Case "Cash Account အလိုက်"
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CashAccount From TblCashAccount", con_off)
                da.Fill(ds, "A")
                Dim R As DataRow = ds.Tables("A").NewRow
                R("CashAccount") = ""
                ds.Tables("A").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("A")
                cboSearch.DisplayMember = "CashAccount"
                'cboSType.Items.Clear()
                'cboSType.Items.Add("By item")
            Case "Customer Name"
                SaleRptType_Vr()
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("CName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("E")
                cboSearch.DisplayMember = "CName"
            Case "Supplier Name"
                'SaleRptType_Vr()
                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SName From TblSProfile", con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("SName") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("E")
                cboSearch.DisplayMember = "SName"
            Case "အရောင်းဝန်ထမ်း တစ်ဦးချင်း"
                Dim qry As String = "Select Staff From TblStaff"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("Staff") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("E")
                cboSearch.DisplayMember = "Staff"
            Case "ဒေသအလိုက်ရောင်းအား"
                '"Select  name From tbltownship where dvi_name = N'" & cboDivision.Text & "'"
                Dim qry As String = "Select  name From tbltownship where dvi_name <> ''"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                Dim R As DataRow = ds.Tables("E").NewRow
                R("name") = ""
                ds.Tables("E").Rows.InsertAt(R, 0)
                cboSearch.DataSource = ds.Tables("E")
                cboSearch.DisplayMember = "name"
            Case "FOC",
                   "Discount များ",
             "Taxes များ", "ဘောက်ချာနံပါတ်"
                cboSearch.DataSource = Nothing
                SaleRptType_Vr()
            Case "အရောင်းဝန်ထမ်း နှိုင်းယှဉ်ချက်"
                cboSType.Items.Clear()
                cboSType.Items.Add("By Date")
            Case "လက်ငင်းအရောင်း",
             "အကြွေးရောင်း",
             "လက်လီအရောင်း",
             "လက်ကားစုစုပေါင်းအရောင်း",
             "လအလိုက်ရောင်းအား",
             "နှစ်အလိုက်ရောင်းအား",
             "အရောင်းကောင်းဆုံး ကုန်ပစ္စည်းများ",
                 "အရောင်းထိုင်းသော ကုန်ပစ္စည်းများ"
                cboSearch.DataSource = Nothing
            Case "အမြတ်အများဆုံး ကုန်ပစ္စည်းများ"
                Dim qry As String = "Select Staff From TblStaff Where Staff = 'xxbfjasdasdadsadaadas'"
                Dim ds As New DataSet
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                'Dim R As DataRow = ds.Tables("E").NewRow
                'R("Staff") = "FIFO"
                'ds.Tables("E").Rows.InsertAt(R, 0)
                ''@@@@
                'Dim R1 As DataRow = ds.Tables("E").NewRow
                'R1("Staff") = "Last Price"
                'ds.Tables("E").Rows.InsertAt(R1, 0)
                ''@@@@
                'Dim R2 As DataRow = ds.Tables("E").NewRow
                'R2("Staff") = "Average"
                'ds.Tables("E").Rows.InsertAt(R2, 0)
                Select Case St_GpCalculationType
                    Case 0
                        Dim R As DataRow = ds.Tables("E").NewRow
                        R("Staff") = "Last Price"
                        ds.Tables("E").Rows.InsertAt(R, 0)
                    Case 1
                        Dim R As DataRow = ds.Tables("E").NewRow
                        R("Staff") = "Average"
                        ds.Tables("E").Rows.InsertAt(R, 0)
                    Case 2
                        Dim R As DataRow = ds.Tables("E").NewRow
                        R("Staff") = "FIFO"
                        ds.Tables("E").Rows.InsertAt(R, 0)
                End Select
                '@@@@ "FIFO","Last Price""Average"
                cboSearch.DataSource = ds.Tables("E")
                cboSearch.DisplayMember = "Staff"
                cboSearch.SelectedIndex = 0
        End Select
        cboSType.SelectedIndex = 0
    End Sub
    Private Sub cboSType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSType.DropDownClosed
        Select Case cboSType.Text
            Case "By Item"
                IniVisivle()
                Dgv_Sale.Visible = True
            Case "By Voucher"
                '@SDate, @EDate,@rKey,@Store, @Counter,@VNo,@CName,@Staff,@Town,@isCrdSale,@SaleType
                IniVisivle()
                Dgv_Sale2.Visible = True
            Case "By Date"
            Case "By Total"
                IniVisivle()
                Dgv_Sale4.Visible = True
        End Select
    End Sub
    Private Sub IniVisivle()
        Dgv_Purchase.Visible = False
        Dgv_Sale4.Visible = False
        Dgv_Sale2.Visible = False
        Dgv_Sale.Visible = False
        Dgv_SaleBSelling.Visible = False
        Dgv_Deli.Visible = False
        DGV_SaleTaxDisTax.Visible = False
        Dgv_Expired.Visible = False
        Dgv_Stock.Visible = False
        Dgv_Refund.Visible = False
        Dgv_Return.Visible = False
        Dgv_DmgUsed.Visible = False
        Dgv_Tranfer.Visible = False
    End Sub
    Public Sub AddComboRptType()
        cboRptType.Items.Clear()
        cboRptType.Items.Add("အရောင်းစာရင်း")
        cboRptType.Items.Add("အဝယ်စာရင်း")
        cboRptType.Items.Add("လက်ကျန်စာရင်း")
        If is_ExpiredUsed Then cboRptType.Items.Add("Expired Stock")
        cboRptType.Items.Add("Refund စာရင်း")
        cboRptType.Items.Add("Return စာရင်း")
        cboRptType.Items.Add("အပြောင်းအရွှေ့စာရင်း")
        cboRptType.Items.Add("ပျက်စီးစာရင်း")
        cboRptType.Items.Add("ဆိုင်သုံးစာရင်း")
    End Sub
    Public Sub AddCombo()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("အမျိုးအစားခွဲ")
        cboDoType.Items.Add("Brand")
        cboDoType.Items.Add("ဘောက်ချာနံပါတ်")
        cboDoType.Items.Add("Cash Account အလိုက်")
        cboDoType.Items.Add("Customer Name")
        cboDoType.Items.Add("အရောင်းဝန်ထမ်း တစ်ဦးချင်း")
        cboDoType.Items.Add("အရောင်းဝန်ထမ်း နှိုင်းယှဉ်ချက်")
        cboDoType.Items.Add("လက်ငင်းအရောင်း")
        cboDoType.Items.Add("အကြွေးရောင်း")
        cboDoType.Items.Add("လက်လီအရောင်း")
        cboDoType.Items.Add("လက်ကားစုစုပေါင်းအရောင်း")
        cboDoType.Items.Add("FOC")
        cboDoType.Items.Add("ဒေသအလိုက်ရောင်းအား")
        cboDoType.Items.Add("Discount များ")
        cboDoType.Items.Add("Taxes များ")
        cboDoType.Items.Add("အရောင်းကောင်းဆုံး ကုန်ပစ္စည်းများ")
        cboDoType.Items.Add("အရောင်းထိုင်းသော ကုန်ပစ္စည်းများ")
        cboDoType.Items.Add("အမြတ်အများဆုံး ကုန်ပစ္စည်းများ")
        If is_Delivery Then cboDoType.Items.Add("Delivery")
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Select Case cboRptType.Text
            Case "အရောင်းစာရင်း"
                If P_Rpt_Sale = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                SaleRpt()
            Case "အဝယ်စာရင်း"
                If P_Rpt_Purchase = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                PurchaseRpt()
            Case "လက်ကျန်စာရင်း"
                If P_Rpt_Remain = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                ReportStock()
            Case "Expired Stock"
                If P_Rpt_ExpStk = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If
                ReportExpired()
            Case Else
                getReportOther()
        End Select
    End Sub
    Public Sub ReportExpired()
        Try
            'Dim Sq As String = ""
            'If cboStore.Text <> "" Then
            '    Sq = cboStore.Text
            'End If
            'Dim val As String = ""
            'Dim bDay As Integer = ChangeNumber(txtbfDay.Text)
            'If bDay > 0 Then
            '    Dim chkDt As Date = Today.AddDays(bDay)
            '    'Sq = Sq & " and S.ExpDate <= '" & chkDt & "'"
            '    val = chkDt.ToString("yyyy-MM-dd")
            '    'Else
            '    '    If chkAllExpStock.Checked = True Then
            '    '        Sq = Sq & " and CAST(S.ExpDate AS DATE) < CAST(GETDATE() AS DATE)"
            '    '    End If
            'End If

            Dim Sq As String = "All"
            If cboStore.Text <> "" Then
                Sq = cboStore.Text
            End If
            Dim val As String = "All"
            Dim bDay As Integer = ChangeNumber(txtbfDay.Text)
            If bDay > 0 Then
                Dim chkDt As Date = Today.AddDays(bDay)
                val = chkDt.ToString("yyyy-MM-dd")
            End If
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportExpired_dt/" & DbName & "/" & val & "/" & Sq.Replace("/", "^") & "/" & RegKey)
            'Dim dt As DataTable = sp_ReportExpired_dt(val, Sq)
            '            Dim dt As DataTable
            '            Dim qry As String = "SELECT ROW_NUMBER() OVER (ORDER BY S.SName ASC) AS Row,S.SName,ROUND(S.Qty, 5) AS Qty,ROUND(S.Price * ROUND(S.Qty, 5), 2) AS Amt,
            '    S.Store,D.StockName,D.UName,CASE WHEN S.ExpDate IS NULL THEN '' ELSE CONVERT(VARCHAR(10), S.ExpDate, 103) END AS ExpDate FROM TblPurchasePrice AS S
            'LEFT JOIN TblStock AS D ON S.SName = D.Barcode AND S.rKey = D.rKey AND S.Store = D.Store " + v1
            '            Dim da As SqlDataAdapter
            '            Dim ds As New DataSet
            '            da = New SqlDataAdapter(qry, conn)
            '            da.Fill(ds, "E")
            '            dt = ds.Tables("E")

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboSearch") = val
            jsonObject("cboStore") = Sq
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportExpired_dt_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With Dgv_Expired
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Qty"
                    .Columns(4).DataPropertyName = "UName"
                    .Columns(5).DataPropertyName = "ExpDate"
                    .Columns(6).DataPropertyName = "Store"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Amt)", "")
                    R("StockName") = "Total"
                    R("Qty") = Math.Round(r1, 2)
                    'R("Amt") = Math.Round(r2, 2)
                    dt.Rows.Add(R)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    'lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                    'lblTotalQty.Visible = True
                    'Label2.Visible = True
                End If
            End With
            Rpt_Print_Label = "Expired ပစ္စည်းစာရင်း"
            Rpt_Print_Dgv = Dgv_Expired

            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    'Private Sub PurchaseRpt()
    '    Dim Sdt As String = ""
    '    Dim Edt As String = ""
    '    Select Case cboDate.Text
    '        Case "Today"
    '            Sdt = Today.ToString("yyyy-MM-dd")
    '            Edt = Today.ToString("yyyy-MM-dd")
    '        Case "This Week"
    '            Dim today As Date = Date.Today
    '            ' Sunday = 0, Monday = 1, ... Saturday = 6
    '            Dim dow As Integer = CInt(today.DayOfWeek)
    '            Dim offset As Integer = If(dow = 0, -6, (1 - dow))
    '            Dim startOfWeek As Date = today.AddDays(offset)
    '            Dim endOfWeek As Date = startOfWeek.AddDays(6)
    '            ' ဒီလထဲမှာ Clamp လုပ်ချင်ရင်
    '            Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
    '            Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
    '            If startOfWeek < firstDayOfMonth Then
    '                startOfWeek = firstDayOfMonth
    '            End If
    '            If endOfWeek > lastDayOfMonth Then
    '                endOfWeek = lastDayOfMonth
    '            End If
    '            Sdt = startOfWeek.ToString("yyyy-MM-dd")
    '            Edt = endOfWeek.ToString("yyyy-MM-dd")
    '        Case "This Month"
    '            Dim mth As Date = New Date(Today.Year, Today.Month, 1)
    '            Sdt = mth.ToString("yyyy-MM-dd")
    '            Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
    '        Case "Custom"
    '            Sdt = txtSDate.Value.ToString("yyyy-MM-dd")
    '            Edt = txtEDate.Value.ToString("yyyy-MM-dd")
    '    End Select
    '    Dim p_ As String = ""
    '    Dim v_ As String = ""
    '    If cboSearch.Text <> "" Then v_ = cboSearch.Text
    '    Select Case cboDoType.Text
    '        Case "ကုန်ပစ္စည်းအမည်"
    '            p_ = "@StockName"
    '        Case "Barcode"
    '            p_ = "@Barcode"
    '        Case "အမျိုးအစား"
    '            p_ = "@Catg"
    '        Case "အမျိုးအစားခွဲ"
    '            p_ = "@SubCatg"
    '        Case "Brand"
    '            p_ = "@BrdnName"
    '        Case "ဘောက်ချာနံပါတ်"
    '            p_ = "@VNo"
    '        Case "Cash Account အလိုက်"
    '            p_ = "@Counter"
    '        Case "Supplier Name"
    '            p_ = "@SName"
    '        Case "လက်ငင်းအဝယ်"
    '            p_ = "@isCreditPurchase"
    '            v_ = "0"
    '        Case "အကြွေးအဝယ်"
    '            p_ = "@isCreditPurchase"
    '            v_ = "1"
    '        Case "FOC"
    '            p_ = "@isFOC"
    '            v_ = "1"
    '        Case "Discount များ"
    '            p_ = "@isDis"
    '            v_ = "1"
    '        Case "Consigment"
    '            p_ = "@isConsig"
    '            v_ = "1"
    '        Case "စာရင်းဖွင့်ကုန်ပစ္စည်း"
    '            Dim d1 As Date = New Date(1990, 1, 1)
    '            Sdt = d1.ToString("yyyy-MM-dd")
    '            Edt = Today.ToString("yyyy-MM-dd")
    '            p_ = "@isOpening"
    '            v_ = "1"
    '    End Select
    '    ReportPurchase(p_, v_, Sdt, Edt)
    'End Sub
    Private Sub PurchaseRpt()
        Try
            Dim dt1 As String = txtSDate.Value.ToString("yyyy-MM-dd")
            Dim dt2 As String = txtEDate.Value.ToString("yyyy-MM-dd")
            Dim Store As String = "All"
            If cboStore.Text <> "" Then Store = cboStore.Text
            Dim v_ As String = "All"
            If cboSearch.Text <> "" Then v_ = cboSearch.Text
            Dim dotype As String = "All"
            If cboDoType.Text <> "" Then dotype = cboDoType.Text
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportPurchase/" & DbName & "/" & cboDate.Text & "/" & Store & "/" & v_ & "/" & RegKey & "/" & dotype & "/" & dt1 & "/" & dt2)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboDate") = cboDate.Text
            jsonObject("Store") = Store
            jsonObject("cboSearch") = v_
            jsonObject("cboDoType") = dotype
            jsonObject("txtSDate") = dt1
            jsonObject("txtEDate") = dt2
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportPurchase_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Purchase
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 19
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qty"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "Price"
                    .Columns(9).DataPropertyName = "FPrice"
                    .Columns(10).DataPropertyName = "DisTotal"
                    .Columns(11).DataPropertyName = "Total"
                    .Columns(12).DataPropertyName = "FTotal"
                    .Columns(13).DataPropertyName = "Store"
                    .Columns(14).DataPropertyName = "SName"
                    .Columns(15).DataPropertyName = "CrRate"
                    .Columns(16).DataPropertyName = "expDate"
                    .Columns(17).DataPropertyName = "IMEI"
                    .Columns(18).DataPropertyName = "Remark"

                    .Columns(16).Visible = is_ExpiredUsed
                    .Columns(17).Visible = is_ImeiUsed
                    If Std_Currency <> "" Then
                        .Columns(9).Visible = True
                        .Columns(12).Visible = True
                        .Columns(15).Visible = True
                    Else
                        .Columns(9).Visible = False
                        .Columns(12).Visible = False
                        .Columns(15).Visible = False
                    End If
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim dis As Double = dt.Compute("SUM(DisTotal)", "")

                    Dim fo As Double = dt.Compute("SUM(FOC)", "")
                    Dim fo_f As Double = dt.Compute("SUM(FOC_f)", "")
                    R("Store") = "#FOC ks " & fo
                    R("SName") = "#FOC $ " & fo_f

                    R("Catg") = "Total (-FOC)"
                    R("Qty") = r1
                    R("Total") = r2 - fo
                    R("DisTotal") = dis
                    Dim r3 As Double = dt.Compute("SUM(FTotal)", "")
                    R("FTotal") = r3 - fo_f

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotal.Text = Tp(CStr(r2 - fo))
                    lblBalanceC.Text = Tp(CStr(r3 - fo_f))
                End If
            End With
            Rpt_Print_Label = "အဝယ်စာရင်း"
            Rpt_Print_Dgv = Dgv_Purchase
            'Rpt_Print_Dgv.Columns.Clear()
            'For Each col As DataGridViewColumn In Dgv_Purchase.Columns
            '    Rpt_Print_Dgv.Columns.Add(DirectCast(col.Clone(), DataGridViewColumn))
            'Next

            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
        cboDate.SelectedIndex = 0

    End Sub

    Private Sub SaleRpt()
        Dim Sdt As String = ""
        Dim Edt As String = ""
        Select Case cboDate.Text
            Case "Today"
                Sdt = Today.ToString("yyyy-MM-dd")
                Edt = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today
                ' Sunday = 0, Monday = 1, ... Saturday = 6
                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)
                ' ဒီလထဲမှာ Clamp လုပ်ချင်ရင်
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                Sdt = startOfWeek.ToString("yyyy-MM-dd")
                Edt = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                Sdt = mth.ToString("yyyy-MM-dd")
                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                Sdt = txtSDate.Value.ToString("yyyy-MM-dd")
                Edt = txtEDate.Value.ToString("yyyy-MM-dd")
        End Select

        If cboSType.Text = "" Then
            MsgBox("အချက်အလက်ပြည့်စုံစွာထည့်ပါ")
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Dim Sq As String = " and S.rKey = '" & RegKey & "'"
        If cboStore.Text <> "" Then
            Sq = Sq & " and S.Store = N'" & cboStore.Text & "'"
        End If
        Dim p_ As String = "@VNo"
        Dim v_ As String = ""
        If cboSearch.Text <> "" Then v_ = cboSearch.Text
        Select Case cboDoType.Text
            Case "Delivery"
                If P_Rpt_Deli = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                IniVisivle()
                Dgv_Deli.Visible = True
                ReportSell_ByDelivery(Sdt, Edt)
                'UCRptOut.U.Do_Dgv = "Deli"
                Exit Sub
                '"ဆိုင်အလိုက်" StockName,Barcode,Catg,SubCatg,BrdnName,Counter
            Case "ကုန်ပစ္စည်းအမည်"
                p_ = "@StockName"
            Case "Barcode"
                p_ = "@Barcode"
            Case "အမျိုးအစား"
                p_ = "@Catg"
            Case "အမျိုးအစားခွဲ"
                p_ = "@SubCatg"
            Case "Brand"
                p_ = "@BrdnName"
            Case "ဘောက်ချာနံပါတ်"
                p_ = "@VNo"
            Case "Cash Account အလိုက်"
                p_ = "@Counter"
            Case "Customer Name"
                p_ = "@CName"
            Case "အရောင်းဝန်ထမ်း တစ်ဦးချင်း"
                p_ = "@Staff"
            Case "ဒေသအလိုက်ရောင်းအား"
                p_ = "@Town"
            Case "လက်ငင်းအရောင်း"
                p_ = "@isCrdSale"
                v_ = "0"
            Case "အကြွေးရောင်း"
                p_ = "@isCrdSale"
                v_ = "1"
            Case "လက်လီအရောင်း"
                p_ = "@SaleType"
                v_ = "လက်လီ"
            Case "လက်ကားစုစုပေါင်းအရောင်း"
                p_ = "@SaleType2"
                v_ = "လက်လီ"
            Case "FOC"
                IniVisivle()
                v_ = "FOC"
            Case "Discount များ"
                IniVisivle()
                v_ = "Dis"
            Case "Taxes များ"
                IniVisivle()
                v_ = "Tax"
            Case "အရောင်းဝန်ထမ်း နှိုင်းယှဉ်ချက်"
                IniVisivle()
                v_ = "GroupStaff"
            Case "အရောင်းကောင်းဆုံး ကုန်ပစ္စည်းများ"
                IniVisivle()
                Dgv_SaleBSelling.Visible = True
                ReportSell_BSelItm(Sdt, Edt, "Qty DESC", 0)
                Exit Sub
            Case "အရောင်းထိုင်းသော ကုန်ပစ္စည်းများ"
                IniVisivle()
                Dgv_SaleBSelling.Visible = True
                ReportSell_BSelItm(Sdt, Edt, "Qty ASC", 0)
                Exit Sub
            Case "အမြတ်အများဆုံး ကုန်ပစ္စည်းများ"
                IniVisivle()
                Dgv_SaleBSelling.Visible = True
                Dim b As Integer = 1 ' "FifoPrice"
                Select Case cboDoType.Text
                    Case "Last Price"
                        b = 0' "PPriceLP"
                    Case "Average"
                        b = 2 '"PPrice"
                End Select

                ReportSell_BSelItm(Sdt, Edt, "Amt DESC", b)
                Exit Sub
        End Select

        Select Case cboSType.Text
            Case "By item"
                If cboDoType.Text = "FOC" Or cboDoType.Text = "Discount များ" Or cboDoType.Text = "Taxes များ" Then
                    DGV_SaleTaxDisTax.Visible = True
                    ReportSell_ByItem_FocTax_Dis(v_, Sdt, Edt)
                Else
                    ReportSell_ByItem(p_, v_, Sdt, Edt)
                End If
            Case "By Voucher"
                IniVisivle()
                Dgv_Sale2.Visible = True
                ReportSell_ByVoucher(p_, v_, Sdt, Edt)
           '@SDate, @EDate,@rKey,@Store, @Counter,@VNo,@CName,@Staff,@Town,@isCrdSale,@SaleType
            Case "By Date"
                IniVisivle()
                Dgv_Sale2.Visible = True
                ReportSell_ByDate(p_, v_, Sdt, Edt)
            Case "By Total"
                IniVisivle()
                Dgv_Sale4.Visible = True
                ReportSell_ByTotal(p_, v_, Sdt, Edt)
        End Select
        cboDate.SelectedIndex = 0
    End Sub
    Public Sub ReportSell_ByItem(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String)
        Try
            Dim Store As String = "All"
            If cboStore.Text <> "" Then Store = cboStore.Text
            If para = "" Then para = "All"
            If vlue = "" Then vlue = "All"
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportSaleByItem_dt/" & DbName & "/" & d1 & "/" & d2 & "/" & para.Replace("/", "^") & "/" & vlue.Replace("/", "^") & "/" & Store & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("para") = para
            jsonObject("vlue") = vlue
            jsonObject("Store") = Store
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportSaleByItem_dt_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Sale
                .Visible = True
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 17
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "dQty"
                    .Columns(7).DataPropertyName = "duPName"
                    .Columns(8).DataPropertyName = "Price"
                    .Columns(9).DataPropertyName = "Total"
                    .Columns(10).DataPropertyName = "ExpDate"
                    .Columns(11).DataPropertyName = "SaleType"
                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "CName"
                    .Columns(14).DataPropertyName = "Counter"
                    .Columns(15).DataPropertyName = "Cashier"
                    .Columns(16).DataPropertyName = "Staff"
                    'Refund Amount တွေ ဖေါ်ပြပေးရန်လို
                    .Columns(11).Visible = is_ExpiredUsed
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim fo As Double = dt.Compute("SUM(FOC)", "")
                    R("duPName") = "#FOC " & fo
                    R("Catg") = "Total (-FOC)"
                    R("Total") = r2 - fo
                    R("FOC") = fo
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblBalanceC.Visible = False
                    lblCury.Visible = False
                    lblTotal.Text = Tp(CStr(r2 - fo))
                End If
            End With
            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSType.Text & ")"
            Rpt_Print_Dgv = Dgv_Sale
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell_ByItem_FocTax_Dis(ByVal para As String, ByVal d1 As String, ByVal d2 As String)
        Try
            Dim Sq As String = ""
            'If cboStore.Text <> "" Then
            '    Sq = cboStore.Text
            'End If
            Dim Store As String = "All"
            If cboStore.Text <> "" Then Store = cboStore.Text
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportSaleByItem_FocDisTax_dt/" & DbName & "/" & d1 & "/" & d2 & "/" & para.Replace("/", "^") & "/" & Store & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("para") = para
            jsonObject("Store") = Store
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportSaleByItem_FocDisTax_dt_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DGV_SaleTaxDisTax
                .DataSource = Nothing
                .Visible = True
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 8
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "dQty"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "Store"
                    .Columns(6).HeaderText = "Total " & para
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    R("StockName") = "Total"
                    R("Total") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblBalanceC.Visible = False
                    lblCury.Visible = False
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboDoType.Text & ")"
            Rpt_Print_Dgv = DGV_SaleTaxDisTax

            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell_BSelItm(ByVal d1 As String, ByVal d2 As String, ByVal Ord As String, ByVal pPrice As Integer)
        Try
            ' "FIFO","Last Price""Average"
            '  Dim dt As DataTable
            '  Dim sq As String = "Select ROW_NUMBER() OVER(ORDER BY Sum(Qty) ASC) AS Row,Max(Barcode) As Barcode,Store,Max(StockName) As StockName," &
            '   "Max(sUName) As sUName,Max(Catg) As Catg,Max(UName) As UName,Sum(pQty) As Qty,Sum(((Price - Discount + Tax) - " & pPrice & ") *  Qty) as Amt,'' as suQty  From TblSale " &
            'dt_f & v1 & " And (Barcode Is Not NULL) And (Barcode <> '') and Qty <> 0  Group By Barcode,Store"
            cboDate.SelectedIndex = 0
            'Dim st As String = ""
            'If cboStore.Text <> "" Then
            '    st = cboStore.Text
            'End If
            Dim Store As String = "All"
            If cboStore.Text <> "" Then Store = cboStore.Text
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportSaleBsetSelling_dt/" & DbName & "/" & d1 & "/" & d2 & "/" & pPrice & "/" & Store & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("pPrice") = pPrice
            jsonObject("Store") = Store

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportSaleBsetSelling_dt_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_SaleBSelling
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    For j As Integer = 0 To dt.Rows.Count - 1
                        With dt.Rows(j)
                            Dim CalDta As String = Cal_USaleUnit_Sqlite(.Item("Qty"), .Item("sUName").ToString)
                            .Item("suQty") = CalDta
                        End With
                    Next

                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "UName"
                    .Columns(6).DataPropertyName = "Store"

                    dt.DefaultView.Sort = Ord
                    .DataSource = dt 'ds.Tables("E")
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Amt)", "")

                    For P As Integer = 0 To .Rows.Count - 1
                        .Rows(P).Cells(0).Value = P + 1
                    Next

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    'lblTotalQty.Text = CStr(r1)
                    'lblTotalQty.Visible = False
                    'Label2.Visible = False
                    'lblTotal.Text = CStr(r2)
                End If
            End With
            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboDoType.Text & ")"
            Rpt_Print_Dgv = Dgv_SaleBSelling
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell_ByVoucher(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String)
        Try
            '            Dim n_ As String = "SELECT    ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,ISNULL(J.CName, '') AS CName,
            '    MIN(S.IDate) AS IDate,MIN(S.Store) AS Store,SUM(CASE WHEN S.isFOC = 1 THEN ROUND(S.Price * S.Qty, 2) ELSE 0 END) AS FOC,
            '    ROUND(SUM(S.Qty * S.Discount), 2) AS DisTotal,ROUND(SUM(S.Qty * S.Tax), 2) AS TaxTotal,ROUND(SUM(S.Qty * (S.Price + S.Tax - S.Discount)), 2) AS Total,
            '    S.VNo FROM TblSale AS S LEFT JOIN TblCProfile AS J ON J.rKey = S.rKey  AND J.AID = S.CID " + dt_f + v1 + " AND S.Qty <> 0   AND S.isReturn = 0
            'GROUP BY S.VNo, S.rKey, J.CName;"
            cboDate.SelectedIndex = 0
            Dgv_Sale2.Columns(2).Visible = True
            Dgv_Sale2.Columns(8).Visible = True

            Dgv_Sale2.Columns(3).Visible = False
            Dgv_Sale2.Columns(4).Visible = False
            Dgv_Sale2.Columns(5).Visible = False
            Dgv_Sale2.Columns(6).Visible = True
            'Dim Sq As String = ""
            'If cboStore.Text <> "" Then
            '    Sq = cboStore.Text
            'End If
            ''Dim Sdt As String = txtSDate.Value.ToString("yyyy-MM-dd")
            ''Dim Edt As String = txtEDate.Value.ToString("yyyy-MM-dd")
            'Dim dt As DataTable = sp_ReportSaleByVoucher_dt(d1, d2, para, vlue, Sq, "sp_ReportSaleByVoucher")

            Dim Store As String = "All"
            If para = "" Then para = "All"
            If vlue = "" Then vlue = "All"
            If cboStore.Text <> "" Then Store = cboStore.Text
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportSaleByVoucher_dt/" & DbName & "/" & d1 & "/" & d2 & "/" & para.Replace("/", "^") & "/" & vlue.Replace("/", "^") & "/" & Store & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("para") = para
            jsonObject("vlue") = vlue
            jsonObject("Store") = Store
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportSaleByVoucher_dt_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Sale2
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "DisTotal"
                    .Columns(4).DataPropertyName = "TaxTotal"
                    .Columns(5).DataPropertyName = "Total"
                    .Columns(6).DataPropertyName = "FOC"
                    .Columns(7).DataPropertyName = "Store"
                    .Columns(8).DataPropertyName = "CName"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(FOC)", "")
                    R("VNo") = "Total (-FOC)"
                    R("TaxTotal") = r1
                    R("Total") = r2 - r4
                    R("DisTotal") = r3
                    R("FOC") = r4
                    R("Store") = "#FOC " & Tp(r4)
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    Select Case cboDoType.Text
                        Case "FOC"
                            Dgv_Sale2.Columns(6).Visible = True
                            lblTotal.Text = Tp(r4)
                        Case "Discount များ"
                            Dgv_Sale2.Columns(3).Visible = True
                            lblTotal.Text = Tp(r3)
                        Case "Taxes များ"
                            Dgv_Sale2.Columns(4).Visible = True
                            lblTotal.Text = Tp(r1)
                        Case Else
                            Dgv_Sale2.Columns(5).Visible = True
                            lblTotal.Text = Tp(r2 - r4)
                    End Select
                End If
            End With
            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSType.Text & ")"
            Rpt_Print_Dgv = Dgv_Sale2
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell_ByDate(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String)
        Try
            '            Dim n_ As String = "SELECT    ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,ISNULL(J.CName, '') AS CName,
            '    MIN(S.IDate) AS IDate,MIN(S.Store) AS Store,SUM(CASE WHEN S.isFOC = 1 THEN ROUND(S.Price * S.Qty, 2) ELSE 0 END) AS FOC,
            '    ROUND(SUM(S.Qty * S.Discount), 2) AS DisTotal,ROUND(SUM(S.Qty * S.Tax), 2) AS TaxTotal,ROUND(SUM(S.Qty * (S.Price + S.Tax - S.Discount)), 2) AS Total,
            '    S.VNo FROM TblSale AS S LEFT JOIN TblCProfile AS J ON J.rKey = S.rKey  AND J.AID = S.CID " + dt_f + v1 + " AND S.Qty <> 0   AND S.isReturn = 0
            'GROUP BY S.VNo, S.rKey, J.CName;"
            cboDate.SelectedIndex = 0

            Dgv_Sale2.Columns(2).Visible = False
            Dgv_Sale2.Columns(8).Visible = False

            Dgv_Sale2.Columns(3).Visible = False
            Dgv_Sale2.Columns(4).Visible = False
            Dgv_Sale2.Columns(5).Visible = False
            Dgv_Sale2.Columns(6).Visible = True
            'Dim Sq As String = ""
            'If cboStore.Text <> "" Then
            '    Sq = cboStore.Text
            'End If
            Dim Store As String = "All"

            If cboStore.Text <> "" Then Store = cboStore.Text
            Dim dt As DataTable
            If vlue = "GroupStaff" Then
                Dgv_Sale2.Columns(5).HeaderText = "ရောင်းရငွေ"
                'dt = sp_ReportSaleByVoucher_dt(d1, d2, "", "", Sq, "sp_ReportSaleByDateStaff")
                'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportSaleByDateStaff_dt/" & DbName & "/" & d1 & "/" & d2 & "/" & Store & "/" & RegKey)

                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("d1") = d1
                jsonObject("d2") = d2
                jsonObject("Store") = Store
                Dim jsonToSend As String = jsonObject.ToString()
                'Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportSaleByDateStaff_dt_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If

            Else
                If para = "" Then para = "All"
                If vlue = "" Then vlue = "All"
                Dgv_Sale2.Columns(5).HeaderText = "ကျသင့်ငွေ"
                'dt = sp_ReportSaleByVoucher_dt(d1, d2, para, vlue, Sq, "sp_ReportSaleByDate")
                'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportSaleByDate_dt/" & DbName & "/" & d1 & "/" & d2 & "/" & para.Replace("/", "^") & "/" & vlue.Replace("/", "^") & "/" & Store & "/" & RegKey)

                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("d1") = d1
                jsonObject("d2") = d2
                jsonObject("para") = para
                jsonObject("vlue") = vlue
                jsonObject("Store") = Store
                Dim jsonToSend As String = jsonObject.ToString()
                Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportSaleByDate_dtt_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
            End If
            '        CREATE PROCEDURE [dbo].[sp_ReportSaleByDateStaff]
            '@SDate DATE,
            '@EDate DATE,
            '@rKey NVARCHAR(50),
            '@Store NVARCHAR(100) = NULL

            'Dim Sdt As String = txtSDate.Value.ToString("yyyy-MM-dd")
            'Dim Edt As String = txtEDate.Value.ToString("yyyy-MM-dd")

            With Dgv_Sale2
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    '.Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "DisTotal"
                    .Columns(4).DataPropertyName = "TaxTotal"
                    .Columns(5).DataPropertyName = "Total"
                    .Columns(6).DataPropertyName = "FOC"
                    .Columns(7).DataPropertyName = "Store"
                    '.Columns(8).DataPropertyName = "CName"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(FOC)", "")
                    R("Store") = "Total (- FOC)"
                    R("TaxTotal") = r1
                    R("Total") = r2 - r4
                    R("DisTotal") = r3
                    R("FOC") = r4

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    Select Case cboDoType.Text
                        Case "FOC"
                            Dgv_Sale2.Columns(6).Visible = True
                            lblTotal.Text = Tp(r4)
                        Case "Discount များ"
                            Dgv_Sale2.Columns(3).Visible = True
                            lblTotal.Text = Tp(r3)
                        Case "Taxes များ"
                            Dgv_Sale2.Columns(4).Visible = True
                            lblTotal.Text = Tp(r1)
                        Case Else
                            Dgv_Sale2.Columns(6).Visible = True
                            Dgv_Sale2.Columns(5).Visible = True
                            lblTotal.Text = Tp(r2 - r4)
                    End Select
                End If
            End With
            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSType.Text & ")"
            Rpt_Print_Dgv = Dgv_Sale2
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    'Dim Optz As String = "SELECT  su.sUName,ISNULL(st.Qty, 0) AS SQty,ISNULL(sname.StockName, 'Services') AS SName,sname.Catg AS Cg,
    '    ROW_NUMBER() OVER (ORDER BY S.Barcode ASC) AS Row,S.Barcode,S.Store,SUM(S.pQty) AS Qty,ROUND(SUM(S.Qty * ((S.Price + S.Tax) - S.Discount)), 2) AS Total,
    '    ROUND(SUM(S.Qty * S.Tax), 2) AS TaxTotal,ROUND(SUM(S.Qty * S.Discount), 2) AS DisTotal,SUM(CASE WHEN S.isFOC = 1 THEN ROUND(S.Price * S.Qty, 2) ELSE 0 END) AS FOC,
    '    '' AS SaleQty,'' AS StockQty FROM TblSale AS S OUTER APPLY (SELECT TOP 1 D1.sUName  FROM TblSale AS D1  WHERE D1.Barcode = S.Barcode AND D1.Store = S.Store  
    '    ORDER BY D1.AID DESC) su OUTER APPLY (SELECT TOP 1 D1.StockName, D1.Catg   FROM TblSale AS D1   WHERE D1.Barcode = S.Barcode AND D1.Store = S.Store  
    '    ORDER BY D1.AID DESC) sname LEFT JOIN TblStock st ON st.Barcode = S.Barcode AND st.Store = S.Store Where IDate Between '" & d1 & "' and '" & d2 & "'   AND S.Qty <> 0  GROUP BY S.Barcode,
    'S.Store, su.sUName, st.Qty, sname.StockName, sname.Catg ORDER BY S.Barcode ASC;"
    'Dim dt As DataTable
    'Dim da As SqlDataAdapter
    'Dim ds As New DataSet
    'da = New SqlDataAdapter(Optz, conn)
    'da.Fill(ds, "E")
    'dt = ds.Tables("E")
    'Dim Sq As String = ""
    'If cboStore.Text <> "" Then
    '    Sq = cboStore.Text
    'End If

    Public Sub ReportSell_ByTotal(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String)
        Try
            Dim Store As String = "All"
            If para = "" Then para = "All"
            If vlue = "" Then vlue = "All"
            If cboStore.Text <> "" Then Store = cboStore.Text
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportSaleByTotal_dt/" & DbName & "/" & d1 & "/" & d2 & "/" & para.Replace("/", "^") & "/" & vlue.Replace("/", "^") & "/" & Store & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("para") = para
            jsonObject("vlue") = vlue
            jsonObject("Store") = Store
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportSaleByTotal_dt_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With Dgv_Sale4
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    For j As Integer = 0 To dt.Rows.Count - 1
                        With dt.Rows(j)
                            Dim CalDta As String = Cal_USaleUnit_Sqlite(.Item("Qty"), .Item("sUName").ToString)
                            .Item("SaleQty") = CalDta
                            Dim CalDta_2 As String = Cal_USaleUnit_Sqlite(.Item("SQty"), .Item("sUName").ToString)
                            .Item("StockQty") = CalDta_2
                        End With
                    Next
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "SName"
                    .Columns(3).DataPropertyName = "Cg"
                    .Columns(4).DataPropertyName = "SaleQty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "TaxTotal"
                    .Columns(7).DataPropertyName = "Total"
                    .Columns(8).DataPropertyName = "FOC"
                    .Columns(9).DataPropertyName = "StockQty"
                    .Columns(10).DataPropertyName = "Store"
                    'Counter,Cashier
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r5 As Double = dt.Compute("SUM(FOC)", "")
                    R("Cg") = "Total (- FOC)"
                    R("Total") = r2 - r5
                    R("DisTotal") = r3
                    R("TaxTotal") = r4
                    R("FOC") = r5
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotal.Text = Tp(r2 - r5)

                    Dgv_Sale2.Columns(5).Visible = False
                    Dgv_Sale2.Columns(6).Visible = False
                    Dgv_Sale2.Columns(7).Visible = False
                    Dgv_Sale2.Columns(8).Visible = True
                    Select Case cboDoType.Text
                        Case "FOC"
                            Dgv_Sale2.Columns(8).Visible = True
                            lblTotal.Text = Tp(r5)
                        Case "Discount များ"
                            Dgv_Sale2.Columns(5).Visible = True
                            lblTotal.Text = Tp(r3)
                        Case "Taxes များ"
                            Dgv_Sale2.Columns(6).Visible = True
                            lblTotal.Text = Tp(r4)
                        Case Else
                            Dgv_Sale2.Columns(7).Visible = True
                            lblTotal.Text = Tp(r2)
                    End Select

                    'lblTotalQty.Visible = False
                    'Label2.Visible = False
                End If
            End With
            Rpt_Print_Label = "အရောင်းစာရင်း (" & cboSType.Text & ")"
            Rpt_Print_Dgv = Dgv_Sale4
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Public Sub ReportSell_ByDelivery(ByVal d1 As String, ByVal d2 As String)
        Try

            cboDate.SelectedIndex = 0
            'Dim para As String = ""
            'Dim vlue As String = ""
            'Select Case CboDeliDoType.Text
            '    Case "Deli Name"
            '        para = "@DlAID"
            '        If cboDeliSearch.Text <> "" Then vlue = cboDeliSearch.Text
            '        'If cboDeliSearch.Text <> "" Then dt_f = dt_f & " and S.DliAID = (Select Top(1) AID From TblDProfile Where DName = N'" &
            '        'cboDeliSearch.Text & "' and rKey = '" & RegKey & "')"
            '    Case "Delivery Men"
            '        para = "@DMAID"
            '        If cboDeliSearch.Text <> "" Then vlue = cboDeliSearch.Text
            '    Case "Picked Deli"
            '        para = "@isPk"
            '        vlue = "1"
            '        'dt_f = dt_f & " and isPick = '1'"
            '    Case "unPick Deli"
            '        para = "@isPk"
            '        vlue = "1"
            '        'dt_f = dt_f & " and isPick = '0'"
            'End Select

            'Dim Sq As String = ""
            'If cboStore.Text <> "" Then
            '    Sq = cboStore.Text
            'End If

            Dim DelidoType As String = "All"
            Dim DeliSearch As String = "All"
            Dim Store As String = "All"
            If cboDeliSearch.Text <> "" Then DeliSearch = cboDeliSearch.Text
            If CboDeliDoType.Text <> "" Then DelidoType = CboDeliDoType.Text
            If cboStore.Text <> "" Then Store = cboStore.Text
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportSell_ByDelivery/" & DbName & "/" & d1 & "/" & d2 & "/" & DelidoType & "/" & DeliSearch & "/" & Store & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            jsonObject("CboDeliDoType") = DelidoType
            jsonObject("cboDeliSearch") = DeliSearch
            jsonObject("cboStore") = Store
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportSell_ByDelivery_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            'Dim dt As DataTable = sp_ReportSaleByVoucher_dt(d1, d2, para, vlue, Sq, "sp_ReportSaleDeliReport")
            With Dgv_Deli
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 17
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "DName"
                    .Columns(3).DataPropertyName = "MName"
                    .Columns(4).DataPropertyName = "COD"
                    .Columns(5).DataPropertyName = "CName"
                    .Columns(6).DataPropertyName = "VNo"
                    .Columns(7).DataPropertyName = "Qty"
                    .Columns(8).DataPropertyName = "DisTotal"
                    .Columns(9).DataPropertyName = "Total"
                    .Columns(10).DataPropertyName = "paidAmt"
                    .Columns(11).DataPropertyName = "BlcAmt"
                    .Columns(12).DataPropertyName = "Store"
                    .Columns(13).DataPropertyName = "pDate"
                    .Columns(14).DataPropertyName = "pTime"
                    .Columns(15).DataPropertyName = "isPick"
                    .Columns(16).DataPropertyName = "dliRmk"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    R("VNo") = "Total"
                    R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("paidAmt") = r4
                    R("BlcAmt") = r5
                    '##########
                    dt.Rows.Add(R)

                    'New Version 2
                    Dim netTotal As Double = r2
                    Dim netQty As Double = r1
                    'If ref <> "1" And shAl = "" Then Sum(RQty) as RtnQty,
                    '  Sum(rQty * (Price - ISNULL(Discount, 0))) As RtnAmt,
                    'Dim rFAmt() As String
                    '  rFAmt = GetString_to_2Val("Select Sum(RQty) as Qty,Sum(RQty * (Price  -  ISNULL(Discount,0))) as Amt From TblSale As S " & dt_f & " and DliAID > 0 ")
                    Dim rQty As Double = dt.Compute("SUM(RtnQty)", "") 'ChangeNumber(rFAmt(0))
                    Dim rAmt As Double = dt.Compute("SUM(RtnAmt)", "") 'ChangeNumber(rFAmt(1))
                    Dim Rw1 As DataRow = dt.NewRow
                    Rw1("VNo") = "Refund Item"
                    Rw1("Total") = rAmt
                    Rw1("Qty") = rQty
                    dt.Rows.Add(Rw1)

                    Dim Rw2 As DataRow = dt.NewRow
                    Rw2("VNo") = "Net Total"
                    Rw2("Total") = r2 - rAmt
                    Rw2("Qty") = r1 - rQty
                    dt.Rows.Add(Rw2)
                    netTotal = r2 - rAmt
                    netQty = r1 - rQty

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'lblTotal.Text = Tp(CStr(r2))
                    'lblTotalQty.Text = Tp(CStr(netQty))
                    lblTotal.Text = Tp(CStr(netTotal))
                End If
            End With
            Rpt_Print_Label = "အရောင်းစာရင်း (Delivery)"
            Rpt_Print_Dgv = Dgv_Deli
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub CboDeliDoType_DropDownClosed(sender As Object, e As EventArgs) Handles CboDeliDoType.DropDownClosed
        Select Case CboDeliDoType.Text
            Case "Deli Name"
                cboDeliSearch.Visible = True
                Dim bTable As DataTable = Get_DeliOff()
                Dim Rd As DataRow = bTable.NewRow
                Rd("DName") = ""
                bTable.Rows.InsertAt(Rd, 0)
                cboDeliSearch.DataSource = bTable
                cboDeliSearch.DisplayMember = "DName"
            Case "Delivery Men"
                cboDeliSearch.Visible = True
                Dim bTable As DataTable = Get_DeliManOffAll()
                Dim R As DataRow = bTable.NewRow
                R("MName") = ""
                bTable.Rows.InsertAt(R, 0)
                cboDeliSearch.DataSource = bTable
                cboDeliSearch.DisplayMember = "MName"
            Case "Picked Deli"
                cboDeliSearch.Visible = False
            Case "unPick Deli"
                cboDeliSearch.Visible = False
        End Select
        'Deli Name
        '        Delivery Men
        'Pick Deli
        'unPick Deli
    End Sub
    Private Sub cboRptType_DropDownClosed(sender As Object, e As EventArgs) Handles cboRptType.DropDownClosed
        cboSType.Visible = False
        pnlDeli.Visible = False
        pnlDate.Visible = False
        cboDoType.Visible = False
        cboSearch.Visible = False
        cboSType.Visible = False
        PnlExpired.Visible = False

        chkStock.Visible = False
        chkStockSUnit.Visible = False
        Select Case cboRptType.Text
            Case "အရောင်းစာရင်း"
                AddCombo()
                pnlDate.Visible = True
                cboDoType.Visible = True
                cboSearch.Visible = True
                cboSType.Visible = True
                IniVisivle()
                Dgv_Sale.Visible = True
            Case "အဝယ်စာရင်း"
                AddComboPurchase()
                IniVisivle()
                Dgv_Purchase.Visible = True
                pnlDate.Visible = True
                cboDoType.Visible = True
                cboSearch.Visible = True
                cboSType.Visible = False
            Case "လက်ကျန်စာရင်း"
                AddComboStock()
                IniVisivle()
                Dgv_Stock.Visible = True

                pnlDate.Visible = False
                cboDoType.Visible = True
                cboSearch.Visible = True
                cboSType.Visible = False

                chkStock.Visible = True
                chkStockSUnit.Visible = True
            Case "Expired Stock"

                IniVisivle()
                pnlDate.Visible = False
                cboDoType.Visible = False
                cboSearch.Visible = False
                cboSType.Visible = False
                PnlExpired.Visible = True
                Dgv_Expired.Visible = True
            Case Else
                AddComboOther()
                IniVisivle()
                Dgv_Refund.Visible = True

                pnlDate.Visible = True
                cboDoType.Visible = True
                cboSearch.Visible = True
                cboSType.Visible = False

                PnlExpired.Visible = False
                Dgv_Expired.Visible = False
        End Select
    End Sub
    Public Sub AddComboPurchase()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("အမျိုးအစားခွဲ")
        cboDoType.Items.Add("Brand")
        cboDoType.Items.Add("ဘောက်ချာနံပါတ်")
        cboDoType.Items.Add("Cash Account အလိုက်")
        cboDoType.Items.Add("Supplier Name")
        cboDoType.Items.Add("လက်ငင်းအဝယ်")
        cboDoType.Items.Add("အကြွေးအဝယ်")
        cboDoType.Items.Add("FOC")
        cboDoType.Items.Add("Discount များ")
        cboDoType.Items.Add("Consigment")
        cboDoType.Items.Add("စာရင်းဖွင့်ကုန်ပစ္စည်း")
    End Sub
    Public Sub AddComboStock()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("အမျိုးအစားခွဲ")
        cboDoType.Items.Add("Brand")
        cboDoType.Items.Add("အနည်းဆုံးလက်ကျန်အောက်")
        cboDoType.Items.Add("အများဆုံးလက်ကျန်")
        cboDoType.Items.Add("အနည်းဆုံးလက်ကျန်")
        cboDoType.Items.Add("လက်ကျန်မရှိသောစာရင်း")
        cboDoType.Items.Add("Discount %")
    End Sub
    'Public Sub ReportPurchase(ByVal para As String, ByVal vlue As String, ByVal d1 As String, ByVal d2 As String)
    '    Try
    '        Dim Sq As String = ""
    '        If cboStore.Text <> "" Then
    '            Sq = cboStore.Text
    '        End If
    '        'Dim Sdt As String = txtSDate.Value.ToString("yyyy-MM-dd")
    '        'Dim Edt As String = txtEDate.Value.ToString("yyyy-MM-dd")

    '        'Dim dt As DataTable = sp_ReportSaleByVoucher_dt(d1, d2, para, vlue, Sq, "sp_ReportPurchase")
    '        Dim Store As String = "All"

    '        If cboStore.Text <> "" Then Store = cboStore.Text
    '        Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportPurchase/" & d1 & "/" & d2 & "/" & para & "/" & vlue & "/" & Store & "/" & RegKey)

    '        '        Dim dt As DataTable
    '        '        Dim imei_1 As String = ",'' as IMEI"
    '        '        Dim imei_2 As String = ""
    '        '        If is_ImeiUsed = True Then
    '        '            imei_1 = ",CASE WHEN PI.Barcode IS NOT NULL THEN 'IMEI' ELSE 'None' END AS IMEI"
    '        '            imei_2 = "LEFT JOIN (SELECT DISTINCT Barcode, Store, rKey   FROM TblPurchaseIMEI
    '        '                            WHERE rKey = '" & RegKey & "') AS PI  ON PI.Barcode = S.Barcode   AND PI.Store = S.Store"
    '        '        End If
    '        '        Dim n_ As String = "SELECT  ISNULL(D1.SName, '') AS SName,CASE WHEN S.ExpDate IS NULL THEN '' ELSE CONVERT(VARCHAR(10),S.ExpDate, 103) END AS ExpDate,
    '        'ROW_NUMBER() OVER (ORDER BY S.AID ASC) AS Row,S.Barcode,S.StockName,S.Store,S.IDate,S.VNo,ROUND(S.Qty, 5) AS Qty,S.Price,S.FPrice,(S.Qty * S.Price) AS Total,
    '        '(S.Qty * S.FPrice) AS FTotal,S.Catg,S.UName,S.Remark" & imei_1 & " FROM TblPurchase AS S LEFT JOIN TblSProfile AS D1 ON D1.AID = S.SID " & imei_2 & dt_f & v1 &
    '        '"  AND S.Qty <> 0 ORDER BY S.AID ASC;"
    '        'Dim da As SqlDataAdapter
    '        'Dim ds As New DataSet
    '        'da = New SqlDataAdapter(n_, conn)
    '        'da.Fill(ds, "E")
    '        'dt = ds.Tables("E")
    '        With Dgv_Purchase
    '            .DataSource = Nothing
    '            If dt.Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 19
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Qty"
    '                .Columns(7).DataPropertyName = "UName"
    '                .Columns(8).DataPropertyName = "Price"
    '                .Columns(9).DataPropertyName = "FPrice"
    '                .Columns(10).DataPropertyName = "DisTotal"
    '                .Columns(11).DataPropertyName = "Total"
    '                .Columns(12).DataPropertyName = "FTotal"
    '                .Columns(13).DataPropertyName = "Store"
    '                .Columns(14).DataPropertyName = "SName"
    '                .Columns(15).DataPropertyName = "CrRate"
    '                .Columns(16).DataPropertyName = "expDate"
    '                .Columns(17).DataPropertyName = "IMEI"
    '                .Columns(18).DataPropertyName = "Remark"

    '                .Columns(16).Visible = is_ExpiredUsed
    '                .Columns(17).Visible = is_ImeiUsed
    '                If Std_Currency <> "" Then
    '                    .Columns(9).Visible = True
    '                    .Columns(12).Visible = True
    '                    .Columns(15).Visible = True
    '                Else
    '                    .Columns(9).Visible = False
    '                    .Columns(12).Visible = False
    '                    .Columns(15).Visible = False
    '                End If
    '                Dim R As DataRow = dt.NewRow
    '                Dim r1 As Double = dt.Compute("SUM(Qty)", "")
    '                Dim r2 As Double = dt.Compute("SUM(Total)", "")
    '                Dim dis As Double = dt.Compute("SUM(DisTotal)", "")
    '                R("Catg") = "Total"
    '                R("Qty") = r1
    '                R("Total") = r2
    '                R("DisTotal") = dis

    '                Dim r3 As Double = dt.Compute("SUM(FTotal)", "")
    '                R("FTotal") = r3
    '                dt.Rows.Add(R)
    '                .DataSource = dt
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                lblTotal.Text = Tp(CStr(r2))
    '                lblBalanceC.Text = Tp(CStr(r3))
    '            End If
    '        End With
    '        Me.Cursor = Cursors.Arrow
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    '    cboDate.SelectedIndex = 0
    'End Sub


    ''Dim imei As String = ",'' as IMEI"
    ''If is_ImeiUsed = True Then
    ''    imei = ",CASE WHEN EXISTS (SELECT 1  FROM TblStockIMEI AS i  WHERE i.Barcode = S.Barcode   AND i.rKey = '" & RegKey & "' 
    ''  AND i.Store = S.Store ) THEN 'IMEI' ELSE 'None' END AS IMEI"
    ''End If
    ''Dim exp As String = ",'' as exp"
    ''If is_ExpiredUsed = True Then
    ''    exp = ",Case When ISNULL((Select Count(ExpDate)  From TblPurchasePrice as i Where i.SName = S.Barcode and rKey = '" & RegKey &
    ''      "' and i.Store = S.Store),0) > 0 THEN 'Expired'  Else 'None' END as exp"
    ''End If
    ''Dim dt As DataTable
    ''Dim jDta As String = "D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty As u1Qty,D.u2Qty As u2Qty,D.u3Qty As u3Qty,D.u4Qty As u4Qty,'' As uSaleUnit" & imei & exp
    ''Dim StQry As String = "Select  ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,S.Barcode,S.StockName,S.Catg,ROUND(Qty,5) As Qt,Qty As Qty,S.Reorder,S.Store,S.UName,S.sUName,S.D1,S.D2,S.D3,"
    ''StQry = StQry & "S.SPrice1,S.SPrice2,S.SPrice3,S.Su2Price1,S.Su2Price2,S.Su2Price3,S.Su3Price1,S.Su3Price2,S.Su3Price3,S.Su4Price1,S.Su4Price2,S.Su4Price3,(S.SPrice1 * Qty) as Sp1Amt,"
    ''StQry = StQry & "S.FSPrice1,S.FSPrice2,S.FSPrice3,S.FSu2Price1,S.FSu2Price2,S.FSu2Price3,S.FSu3Price1,S.FSu3Price2,S.FSu3Price3,S.FSu4Price1,S.FSu4Price2,S.FSu4Price3," + jDta + " From TblStock As S "
    ''StQry = StQry + " Left Join TblSaleUnit As D On S.sUName = D.sUName and S.rKey = D.rKey "
    ''StQry = StQry + v1 + OrdBy

    ''Dim da As SqlDataAdapter
    ''Dim ds As New DataSet
    ''da = New SqlDataAdapter(StQry, conn)
    ''da.Fill(ds, "E")
    ''dt = ds.Tables("E")
    'Dim p_ As String = ""
    'Dim v_ As String = ""
    'If cboSearch.Text <> "" Then v_ = cboSearch.Text
    'Dim Sq As String = ""
    'If cboStore.Text <> "" Then
    '    Sq = cboStore.Text
    'End If
    'Dim Odr As Integer = 2
    'Dim Type As Integer = 0
    'If is_ImeiUsed = True Then Type = 1
    'If is_ExpiredUsed = True Then Type = 2

    ''Dim Sq2 As String = ""
    'Select Case cboDoType.Text
    '    Case "ကုန်ပစ္စည်းအမည်"
    '        p_ = "@StockName"
    '    Case "Barcode"
    '        p_ = "@Barcode"
    '    Case "အမျိုးအစား"
    '        p_ = "@Catg"
    '    Case "အမျိုးအစားခွဲ"
    '        p_ = "@SubCatg"
    '    Case "Brand"
    '        p_ = "@BrdnName"
    '    Case "အနည်းဆုံးလက်ကျန်အောက်"
    '        p_ = "@Reorder"
    '        v_ = "1"
    '    'Sq = Sq & " AND (S.Qty <= S.Reorder)"
    '    Case "အများဆုံးလက်ကျန်"
    '        p_ = ""
    '        Odr = 0
    '    'Sq2 = Sq2 & " Order By (S.Qty) DESC"
    '    Case "အနည်းဆုံးလက်ကျန်"
    '        p_ = ""
    '        Odr = 1
    '    'Sq2 = Sq2 & " Order By (S.Qty) ASC "
    '    Case "လက်ကျန်မရှိသောစာရင်း"
    '        p_ = "@Qty"
    '        v_ = "0"
    '    'Sq2 = Sq2 & " And S.Qty <= '0' Order By (S.Qty) ASC "
    '    Case "Discount %"
    '        p_ = "@Dis"
    '        v_ = "0"
    'End Select
    'sp_ReportStock_dt(ByVal typ As Integer, ByVal Odr As Integer, ByVal st As String, ByVal AsgPara As String, ByVal AsgValue As String) 

    Public Sub ReportStock()
        Try
            Dim p_ As String = ""
            Dim v_ As String = "All"
            If cboSearch.Text <> "" Then v_ = cboSearch.Text
            Dim Sq As String = "All"
            If cboStore.Text <> "" Then
                Sq = cboStore.Text
            End If
            Dim Type As Integer = 0
            If is_ImeiUsed = True Then Type = 1
            If is_ExpiredUsed = True Then Type = 2

            Dim dotype As String = "All"
            If cboDoType.Text <> "" Then
                dotype = cboDoType.Text
            End If
            'Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/RptPro/ReportStock_dt/" & DbName & "/" & v_ & "/" & Sq & "/" & dotype & "/" & Type & "/" & RegKey)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboSearch") = v_
            jsonObject("cboStore") = Sq
            jsonObject("cboDoType") = dotype
            jsonObject("Type") = Type
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/ReportStock_dt_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With Dgv_Stock
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    If chkStockSUnit.Checked = True Then
                        Dgv_Stock.Columns(7).Visible = True
                        For j As Integer = 0 To dt.Rows.Count - 1
                            '"D.u1Name, d.u2Name, d.u3Name, d.u4Name, d.u1Qty, d.u2Qty, d.u3Qty, d.u4Qty,'' As uSaleUnit"
                            With dt.Rows(j)
                                If .Item("StockName").ToString <> "" Then
                                    Dim CalDta As String = "Invalid Unit"
                                    Try
                                        CalDta = Cal_USaleUnit(.Item("Qty"), .Item("u1Name").ToString, .Item("u2Name").ToString,
                                                                         .Item("u3Name").ToString, .Item("u4Name").ToString, .Item("u1Qty").ToString,
                                                                         .Item("u2Qty"), .Item("u3Qty"), .Item("u4Qty"))
                                    Catch ex As Exception

                                    End Try
                                    .Item("uSaleUnit") = CalDta
                                End If
                            End With
                        Next
                    Else
                        Dgv_Stock.Columns(7).Visible = False
                    End If
                    .AutoGenerateColumns = False
                    .ColumnCount = 39
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Barcode"
                    .Columns(2).DataPropertyName = "StockName"
                    .Columns(3).DataPropertyName = "Catg"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "Qt"
                    .Columns(6).DataPropertyName = "UName"
                    .Columns(7).DataPropertyName = "uSaleUnit"
                    .Columns(8).DataPropertyName = "Reorder"
                    .Columns(9).DataPropertyName = "sUName"

                    .Columns(10).DataPropertyName = "SPrice1"
                    .Columns(11).DataPropertyName = "Su2Price1"
                    .Columns(12).DataPropertyName = "Su3Price1"
                    .Columns(13).DataPropertyName = "Su4Price1"

                    .Columns(14).DataPropertyName = "D1"
                    .Columns(15).DataPropertyName = "D2"
                    .Columns(16).DataPropertyName = "D3"

                    .Columns(17).DataPropertyName = "SPrice2"
                    .Columns(18).DataPropertyName = "Su2Price2"
                    .Columns(19).DataPropertyName = "Su3Price2"
                    .Columns(20).DataPropertyName = "Su4Price2"

                    .Columns(21).DataPropertyName = "SPrice3"
                    .Columns(22).DataPropertyName = "Su2Price3"
                    .Columns(23).DataPropertyName = "Su3Price3"
                    .Columns(24).DataPropertyName = "Su4Price3"

                    .Columns(25).DataPropertyName = "FSPrice1"
                    .Columns(26).DataPropertyName = "FSu2Price1"
                    .Columns(27).DataPropertyName = "FSu3Price1"
                    .Columns(28).DataPropertyName = "FSu4Price1"

                    .Columns(29).DataPropertyName = "FSPrice2"
                    .Columns(30).DataPropertyName = "FSu2Price2"
                    .Columns(31).DataPropertyName = "FSu3Price2"
                    .Columns(32).DataPropertyName = "FSu4Price2"

                    .Columns(33).DataPropertyName = "FSPrice3"
                    .Columns(34).DataPropertyName = "FSu2Price3"
                    .Columns(35).DataPropertyName = "FSu3Price3"
                    .Columns(36).DataPropertyName = "FSu4Price3"

                    .Columns(37).DataPropertyName = "IMEI"
                    .Columns(38).DataPropertyName = "exp"
                    'IMEI 37
                    'Expired
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qt)", "")
                    Dim r2 As Double = dt.Compute("SUM(Sp1Amt)", "")

                    R("Store") = "Total"
                    R("Qt") = Math.Round(r1, 2)
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    'lblTotalQty.Text = Tp(CStr(r1))
                    lblTotal.Text = Tp(CStr(r2))
                    'lblTotalQty.Visible = True
                    'Label2.Visible = True
                    Dgv_Stock.Columns(37).Visible = is_ImeiUsed
                    Dgv_Stock.Columns(38).Visible = is_ExpiredUsed
                    If chkStock.Checked = False Then
                        ChkVisi(False)
                    Else
                        ChkVisi(True)
                        Visi_Std()
                    End If
                End If
            End With
            Rpt_Print_Label = "လက်ကျန်ပစ္စည်းစာရင်း"
            Rpt_Print_Dgv = Dgv_Stock
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub ChkVisi(ByVal Std As Boolean)
        With Dgv_Stock
            For i = 13 + 1 To 35 + 1
                .Columns(i).Visible = Std
            Next
        End With
    End Sub
    Public Sub Visi_Std()
        With Dgv_Stock
            Select Case St_NumSalePrice
                Case 2
                    ' .Columns(1).Visible = False
                    .Columns(15 + 1).Visible = False

                    .Columns(20 + 1).Visible = False
                    .Columns(21 + 1).Visible = False
                    .Columns(22 + 1).Visible = False
                    .Columns(23 + 1).Visible = False
                Case 1
                    For i = 14 + 1 To 23 + 1
                        .Columns(i).Visible = False
                    Next
            End Select

            If Std_Currency <> "" Then
                Select Case St_NumSalePrice
                    Case 2
                        For r As Integer = 32 + 1 To 35 + 1
                            .Columns(r).Visible = False
                        Next
                    Case 1
                        For r As Integer = 28 + 1 To 35 + 1
                            .Columns(r).Visible = False
                        Next
                End Select
            Else
                For r As Integer = 24 + 1 To 35 + 1
                    .Columns(r).Visible = False
                Next
            End If
        End With
    End Sub

    Private Sub getReportOther()
        Dim Sdt As String = ""
        Dim Edt As String = ""
        Select Case cboDate.Text
            Case "Today"
                Sdt = Today.ToString("yyyy-MM-dd")
                Edt = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today
                ' Sunday = 0, Monday = 1, ... Saturday = 6
                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)
                ' ဒီလထဲမှာ Clamp လုပ်ချင်ရင်
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                Sdt = startOfWeek.ToString("yyyy-MM-dd")
                Edt = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                Sdt = mth.ToString("yyyy-MM-dd")
                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                Sdt = txtSDate.Value.ToString("yyyy-MM-dd")
                Edt = txtEDate.Value.ToString("yyyy-MM-dd")
        End Select

        Select Case cboRptType.Text
            Case "Refund စာရင်း"
                If P_Rpt_Refund = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                IniVisivle()
                Dgv_Refund.Visible = True
                getRefund(Sdt, Edt)
            Case "Return စာရင်း"
                If P_Rpt_Return = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                IniVisivle()
                Dgv_Return.Visible = True
                getReturn(Sdt, Edt)

            Case "အပြောင်းအရွှေ့စာရင်း"
                If P_Rpt_Tran = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                IniVisivle()
                Dgv_Tranfer.Visible = True
                getTranser(Sdt, Edt)
            Case "ပျက်စီးစာရင်း"
                If P_Rpt_Dmg = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                IniVisivle()
                Dgv_DmgUsed.Visible = True
                GetDmgOrUsaged(Sdt, Edt, 2)
            Case "ဆိုင်သုံးစာရင်း"
                If P_Rpt_Used = 0 Then
                    MsgBox("Not Allowed!")
                    Exit Sub
                End If

                IniVisivle()
                Dgv_DmgUsed.Visible = True
                GetDmgOrUsaged(Sdt, Edt, 1)
        End Select

    End Sub
    Private Sub getTranser(ByVal d1 As String, ByVal d2 As String)
        '        Select Case Top(200) AID, IDate, VNo, Barcode, StockName, Qty, Catg, FrmStore, ToStore, rKey, UName, Remark, ExpDate, PPrice, SubCatg, BrdnName, IMEI, ITime,
        '        PPriceLP, Std_Currency, Currency_Rate, FifoPrice
        'From TblStockTranfer
        'Dim Sq_Tran As String = ""
        'If cboStore.Text <> "" Then
        '    Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStore.Text & "'"
        'End If
        'Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,VNo,Barcode,StockName,Catg,ROUND(Qty,5) + ' ' + UName as Qty,
        '        FrmStore,ToStore,Remark,(Qty * FifoPrice) as Total,FifoPrice From TblStockTranfer  Where rKey = '" & RegKey & "'" & Sq_Tran & getOtherFilter() &
        '        " and IDate BETWEEN '" & d1 & "' and '" & d2 & "' Order By AID"
        Dim St As String = "All"
        Dim Search As String = "All"
        Dim DoType As String = "All"
        Dim RptType As String = "All"

        If cboStore.Text <> "" Then
            St = cboStore.Text
        End If
        If cboSearch.Text <> "" Then
            Search = cboSearch.Text
        End If
        If cboDoType.Text <> "" Then
            DoType = cboDoType.Text
        End If
        If cboRptType.Text <> "" Then
            RptType = cboRptType.Text
        End If

        Try 'FifoPrice,PPriceLP,PPrice
            'Dim dt As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/getTranser/" & DbName & "/" & Search & "/" & St & "/" & RegKey & "/" & DoType & "/" & RptType & "/" & d1 & "/" & d2)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboSearch") = Search
            jsonObject("cboStore") = St
            jsonObject("cboDoType") = DoType
            jsonObject("cboRptType") = RptType
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/getTranser_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With Dgv_Tranfer
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qty"
                    '.Columns(7).DataPropertyName = "FifoPrice"
                    '.Columns(8).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "FrmStore"
                    .Columns(8).DataPropertyName = "ToStore"
                    .Columns(9).DataPropertyName = "Remark"
                    'Dim R As DataRow = dt.NewRow
                    'Dim r2 As Double = dt.Compute("SUM(Qty)", "")
                    'R("Catg") = "Total Qty"
                    'R("Qty") = r2
                    'dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblBalanceC.Visible = False
                    lblCury.Visible = False
                    'lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Rpt_Print_Label = cboRptType.Text
            Rpt_Print_Dgv = Dgv_Tranfer
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
        cboDate.SelectedIndex = 0
    End Sub
    Private Sub GetDmgOrUsaged(ByVal d1 As String, ByVal d2 As String, ByVal t As Integer)
        '        SELECT        TOP (200) AID, IDate, Barcode, StockName, Catg, Qty, SPrice, Store, rKey, PPrice, UName, Remark, U_Std, uFormula, duPriceName, dQty, pQty, sUName, SaveSuName,
        '        SaveSuQtyFList, SaveSuQty, ExpDate, SubCatg, 
        '                         BrdnName, ITime, PPriceLP, FifoPrice, Std_Currency, Currency_Rate
        'FROM            TblUsgDmg

        'Dim Sq As String = ""
        'If cboStore.Text <> "" Then
        '    Sq = Sq & " and Store = N'" & cboStore.Text & "'"
        'End If
        'Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,Barcode,StockName,Catg,dQty,Store,
        '            (Qty * FifoPrice) As Total,FifoPrice,Remark,U_Std,pQty,AID,ISNULL(ExpDate,'') As ExpDate From TblUsgDmg Where U_Std = " & t & " and rKey = '" & RegKey & "'" & Sq & getOtherFilter() &
        '            " and IDate BETWEEN '" & d1 & "' and '" & d2 & "' Order By AID"
        'Try 'FifoPrice,PPriceLP,PPrice
        Try
            'Dim dt As DataTable
            '    Dim da As SqlDataAdapter
            '    Dim ds As New DataSet
            '    da = New SqlDataAdapter(Sq_, conn)
            '    da.Fill(ds, "E")
            '    dt = ds.Tables("E")
            Dim St As String = "All"
            Dim Search As String = "All"
            Dim DoType As String = "All"
            Dim RptType As String = "All"

            If cboStore.Text <> "" Then
                St = cboStore.Text
            End If
            If cboSearch.Text <> "" Then
                Search = cboSearch.Text
            End If
            If cboDoType.Text <> "" Then
                DoType = cboDoType.Text
            End If
            If cboRptType.Text <> "" Then
                RptType = cboRptType.Text
            End If
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/GetDmgOrUsaged/" & DbName & "/" & Search & "/" & St & "/" & RegKey & "/" & DoType & "/" & RptType & "/" & d1 & "/" & d2 & "/" & t)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboSearch") = Search
            jsonObject("cboStore") = St
            jsonObject("cboDoType") = DoType
            jsonObject("cboRptType") = RptType
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/GetDmgOrUsaged_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_DmgUsed
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 14
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Barcode"
                    .Columns(3).DataPropertyName = "StockName"
                    .Columns(4).DataPropertyName = "Catg"
                    .Columns(5).DataPropertyName = "dQty"
                    .Columns(6).DataPropertyName = "FifoPrice"
                    .Columns(7).DataPropertyName = "Total"
                    .Columns(8).DataPropertyName = "Store"
                    .Columns(9).DataPropertyName = "Remark"
                    .Columns(10).DataPropertyName = "U_Std"
                    .Columns(11).DataPropertyName = "pQty"
                    .Columns(12).DataPropertyName = "AID"
                    .Columns(13).DataPropertyName = "ExpDate"
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    R("Catg") = "Total"
                    R("Total") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblBalanceC.Visible = False
                    lblCury.Visible = False
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Rpt_Print_Label = cboRptType.Text
            Rpt_Print_Dgv = Dgv_DmgUsed
            Me.Cursor = Cursors.Arrow
        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
        Me.Cursor = Cursors.Arrow
        End Try
        cboDate.SelectedIndex = 0

    End Sub
    Private Sub getRefund(ByVal d1 As String, ByVal d2 As String)
        Dim Sq As String = ""
        Dim St As String = "All"
        Dim Search As String = "All"
        Dim DoType As String = "All"
        Dim RptType As String = "All"

        If cboStore.Text <> "" Then
            St = cboStore.Text.Replace("/", "^")
        End If
        If cboSearch.Text <> "" Then
            Search = cboSearch.Text.Replace("/", "^")
        End If
        If cboDoType.Text <> "" Then
            DoType = cboDoType.Text.Replace("/", "^")
        End If
        If cboRptType.Text <> "" Then
            RptType = cboRptType.Text.Replace("/", "^")
        End If
        ' If cboStore.Text <> "" Then
        '     Sq = Sq & " and Store = N'" & cboStore.Text & "'"
        ' End If
        ' Dim Sq_ As String = "Select VNo,Catg,Barcode,Barcode,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,RQty,(RQty * (Price - Discount + Tax)) as Total,Remark" &
        '",Price from TblSale As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & getOtherFilter() & "' and RDate BETWEEN '" & d1 & "' and '" & d2 & "' Order by AID"
        Try
            'Dim dt As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/getRefund/" & DbName & "/" & Search & "/" & St & "/" & RegKey & "/" & DoType & "/" & RptType & "/" & d1 & "/" & d2)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboSearch") = Search
            jsonObject("cboStore") = St
            jsonObject("cboDoType") = DoType
            jsonObject("cboRptType") = RptType
            jsonObject("d1") = d2
            jsonObject("d2") = d1
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/getRefund_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Refund
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "RDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "RQty"
                    .Columns(7).DataPropertyName = "Price"
                    .Columns(8).DataPropertyName = "Total"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim fo As Double = dt.Compute("SUM(RQty)", "")
                    R("Catg") = "Total"
                    R("Total") = r2
                    R("RQty") = fo
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblBalanceC.Visible = False
                    lblCury.Visible = False
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Rpt_Print_Label = cboRptType.Text
            Rpt_Print_Dgv = Dgv_Refund
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
        cboDate.SelectedIndex = 0
    End Sub
    Private Sub getReturn(ByVal d1 As String, ByVal d2 As String)
        Dim Sq As String = ""
        'If cboStore.Text <> "" Then
        '    Sq = Sq & " and Store = N'" & cboStore.Text & "'"
        'End If
        Dim St As String = "All"
        Dim Search As String = "All"
        Dim DoType As String = "All"
        Dim RptType As String = "All"
        Dim Curr As String = "All"

        If cboStore.Text <> "" Then
            St = cboStore.Text.Replace("/", "^")
        End If
        If cboSearch.Text <> "" Then
            Search = cboSearch.Text.Replace("/", "^")
        End If
        If cboDoType.Text <> "" Then
            DoType = cboDoType.Text.Replace("/", "^")
        End If
        If cboRptType.Text <> "" Then
            RptType = cboRptType.Text.Replace("/", "^")
        End If
        If Std_Currency <> "" Then
            Curr = Std_Currency
        Else
            Curr = "none"
        End If
        'Dim c As String = ",CASE WHEN FPrice > 0 THEN N'" & Std_Currency & "' ELSE 'KS' END cy"
        'Dim b As String = ",CASE WHEN FPrice > 0 THEN (RQty * FPrice)  ELSE (RQty * Price) END Total"
        'Dim d As String = ",CASE WHEN FPrice > 0 THEN FPrice  ELSE Price END Price"

        'Dim Sq_ As String = "Select Catg,UName,Barcode,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,RQty,rRemark" & c & b & d
        'Sq_ = Sq_ & " from TblPurchase As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & getOtherFilter() & "' and RDate BETWEEN '" & d1 & "' and '" & d2 & "' Order By AID"
        Try
            'Dim dt As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/getReturn/" & DbName & "/" & Search & "/" & St & "/" & RegKey & "/" & DoType & "/" & RptType & "/" & d1 & "/" & d2 & "/" & Curr)
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboSearch") = Search
            jsonObject("cboStore") = St
            jsonObject("cboDoType") = DoType
            jsonObject("cboRptType") = RptType
            jsonObject("d1") = d1
            jsonObject("d2") = d2
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("RptPro/getReturn_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_Return
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 12
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "RDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "RQty"
                    .Columns(7).DataPropertyName = "Price"
                    .Columns(8).DataPropertyName = "Total"
                    .Columns(9).DataPropertyName = "cy"
                    .Columns(10).DataPropertyName = "Store"
                    .Columns(11).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim fo As Double = dt.Compute("SUM(RQty)", "")
                    R("Catg") = "Total"
                    R("Total") = r2
                    R("RQty") = fo
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblBalanceC.Visible = False
                    lblCury.Visible = False
                    lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Rpt_Print_Label = cboRptType.Text
            Rpt_Print_Dgv = Dgv_Return
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
        cboDate.SelectedIndex = 0
    End Sub
    Private Function getOtherFilter() As String
        Dim rtn As String = ""
        Select Case cboDoType.Text
            Case "ကုန်ပစ္စည်းအမည်"
                rtn = " and StockName = N'" & cboSearch.Text & "'"
            Case "Barcode"
                rtn = " and Barcode = N'" & cboSearch.Text & "'"
            Case "အမျိုးအစား"
                rtn = " and Catg = N'" & cboSearch.Text & "'"
            Case "အမျိုးအစားခွဲ"
                rtn = " and SubCatg = N'" & cboSearch.Text & "'"
            Case "Brand"
                rtn = " and BrdnName = N'" & cboSearch.Text & "'"
            Case "ဆိုင်-ဆိုင်ခွဲ သို့"
                If cboRptType.Text = "အပြောင်းအရွှေ့စာရင်း" Then rtn = " and ToStore = N'" & cboSearch.Text & "'"
        End Select
        Return rtn
    End Function
    Public Sub AddComboOther()
        cboDoType.Items.Clear()
        cboDoType.Items.Add("")
        cboDoType.Items.Add("ကုန်ပစ္စည်းအမည်")
        cboDoType.Items.Add("Barcode")
        cboDoType.Items.Add("အမျိုးအစား")
        cboDoType.Items.Add("အမျိုးအစားခွဲ")
        cboDoType.Items.Add("Brand")
        If cboRptType.Text = "အပြောင်းအရွှေ့စာရင်း" Then cboDoType.Items.Add("ဆိုင်-ဆိုင်ခွဲ သို့")
    End Sub
    'Private Function GetTbl() As String
    '    Dim Rnt As String = "" '"TblSale"

    '    Dim Sq As String = ""
    '    If cboStation.Text <> "" Then
    '        Sq = Sq & " and Store = N'" & cboStation.Text & "'"
    '    End If

    '    Select Case cboDoType.Text
    '        Case "အရောင်းပြန်ပို့"
    '            'Dim SupName As String = "(Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID  and rKey = '" & RegKey & "')  As SC_Name,"
    '            Dim Sq_ As String = "Select VNo,Catg,Barcode,Barcode,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,RQty,(RQty * (Price - Discount)) as Total,Remark"
    '            Sq_ = Sq_ & " from TblSale As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order by AID"
    '            Rnt = Sq_
    '            Dgv_Rpt.Columns(9).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
    '        Case "အဝယ်ပြန်ပို့"
    '            Dim SupName As String = "(Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "')  As SC_Name,"
    '            Dim P_Std As String = "(RQty * Price)  As Total,"
    '            Dim P_StdF As String = "(RQty * FPrice)  As TotalF,"
    '            Dim Stro As String = "Catg,UName,RQtyRcd,RDateRcd,Barcode,Barcode,0 as U_Std,0 as PPrice,AID,"

    '            Dim Sq_ As String = "Select " & SupName & Stro & P_Std & P_StdF & "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,StockName,Store,RDate,VNo,(RQty) As Qt,rRemark  as Rmk,0 as pQty"
    '            Sq_ = Sq_ & " from TblPurchase As S Where RQty > 0  " & Sq & " and rKey = '" & RegKey & "' and RDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '        Case "အပြောင်းအရွှေ့"
    '            Dim Sq_Tran As String = ""
    '            If cboStation.Text <> "" Then
    '                Sq_Tran = Sq_Tran & " and FrmStore = N'" & cboStation.Text & "'"
    '            End If
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' as  VNo,Barcode,StockName,Catg,(UName) as Store,ROUND(Qty,5) as Qt,"
    '            Sq_ = Sq_ & "FrmStore as SC_Name,ToStore as RDateRcd,(Remark) as RQtyRcd,(Qty * PPrice) as Total,0  as TotalF,Barcode,0 as U_Std,0 as PPrice,AID,0 as pQty From TblStockTranfer  Where rKey = '" &
    '                RegKey & "'" & Sq_Tran & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '        Case "အပျက်စာရင်း"
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(dQty) as Qt,"
    '            Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(sUName) as SC_Name,(Remark) as RQtyRcd,0  As TotalF,U_Std,PPrice,AID,pQty From TblUsgDmg Where U_Std = 2 and rKey = '" &
    '                RegKey & "'" & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '        Case "ဆိုင်သုံးစာရင်း"
    '            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate as RDate,'' As VNo,Barcode,StockName,Catg,(dQty) as Qt,"
    '            Sq_ = Sq_ & "Store,(Qty * SPrice) As Total,(sUName) as SC_Name,(Remark) as RQtyRcd,0  As TotalF,U_Std,PPrice,AID,pQty From TblUsgDmg Where U_Std = 1 and rKey = '" &
    '                RegKey & "'" & Sq & " and IDate BETWEEN '" & txtSDate.Text & "' and '" & txtEDate.Text & "' Order By AID"
    '            Rnt = Sq_
    '    End Select
    '    Sr_Type = cboDoType.Text
    '    Return Rnt
    'End Function
End Class
