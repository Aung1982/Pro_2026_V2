Imports System.Data.Entity.Core.Common.EntitySql
Imports System.Data.SQLite
Imports System.Reflection
Imports Newtonsoft.Json.Linq
Public Class FrmSetServices
    Dim Cls As UCSale = New UCSale
    Private Const ReceiptItemRowTag As String = "SERVICE_RECEIPT_ITEM_INFO"

    'Service Receipt V2 Phase 3:
    'The received physical item belongs to the customer. It must NEVER become
    'a SaleLineV2/stock line. This row is display-only inside Service Fee UI.
    Public Sub PrepareServiceReceiptItemDisplay(ByVal itemSummary As String)
        DGV_SubSrv.Rows.Clear()

        Dim itemName As String = If(itemSummary, "").Trim()
        If itemName = "" Then Exit Sub

        Dim rowIndex As Integer = DGV_SubSrv.Rows.Add()
        Dim row As DataGridViewRow = DGV_SubSrv.Rows(rowIndex)
        row.Tag = ReceiptItemRowTag
        row.ReadOnly = True

        row.Cells(0).Value = rowIndex + 1
        row.Cells(1).Value = itemName
        row.Cells(2).Value = 1
        row.Cells(3).Value = ""
        row.Cells(4).Value = 0
        row.Cells(5).Value = ""
        row.Cells(6).Value = 0

        GetAmt()
    End Sub

    Private Function IsReceiptItemInfoRow(ByVal row As DataGridViewRow) As Boolean
        Return row IsNot Nothing AndAlso
               String.Equals(Convert.ToString(row.Tag), ReceiptItemRowTag, StringComparison.Ordinal)
    End Function
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft13
            .ColumnHeadersDefaultCellStyle.Font = Ft13
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub
    Private Sub cboService_DropDownClosed(sender As Object, e As EventArgs) Handles cboService.DropDownClosed
        If cboService.Text <> "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select UName,Price,AID From TblServicesNew Where SName = '" & cboService.Text & "' LIMIT 1", con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                SrvAID.Text = ds.Tables("A").Rows(0).Item("AID")
                txtUnit.Text = ds.Tables("A").Rows(0).Item("UName").ToString
                load_SubServices(SrvAID.Text)
            Else
                SrvAID.Text = ""
                txtUnit.Text = ""
                cboSubServices.DataSource = Nothing
            End If
        Else
            SrvAID.Text = ""
            txtUnit.Text = ""
            cboSubServices.DataSource = Nothing
        End If
    End Sub
    Private Sub LoadNewSrvName()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        'da = New SQLiteDataAdapter("Select SName From TblServices Group By SName", con_off)
        da = New SQLiteDataAdapter("Select SName From TblServicesNew", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("SName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboService.DataSource = ds.Tables("A")
        cboService.DisplayMember = "SName"
        'LoadSrvUnit()
    End Sub
    Private Sub FrmSetServices_Load(sender As Object, e As EventArgs) Handles Me.Load
        SrvAID.Text = ""
        txtUnit.Text = ""
        load_()
        LoadUnit()
        LoadNewSrvName()
        'Me.ControlBox = False
        cboStaffName.SelectedIndex = 0
        DesignDGV(DGV_SubSrv)
        cboService.SelectedIndex = 0
        'Me.ControlBox = False
    End Sub
    Private Sub SaleDgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SubSrv.CellClick
        Try
            If DGV_SubSrv.CurrentRow Is Nothing OrElse IsReceiptItemInfoRow(DGV_SubSrv.CurrentRow) Then Exit Sub

            With FrmYesNoDiaglo
                .lblStatus.Text = "ဖျက်မည် Press(Yes)!"
                If .isYes Then
                    DGV_SubSrv.Rows.Remove(DGV_SubSrv.CurrentRow)
                End If
            End With

            'Dim result As DialogResult = MessageBox.Show("ဖျက်မည် Press(Yes)!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            'Select Case result
            '    Case DialogResult.Cancel

            '    Case DialogResult.Yes
            '        Try
            '            DGV_SubSrv.Rows.Remove(DGV_SubSrv.CurrentRow)
            '        Catch ex As Exception

            '        End Try
            'End Select
        Catch ex As Exception

        End Try

    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboUnit.DataSource = ds.Tables("A")
        cboUnit.DisplayMember = "UName"
    End Sub
    Private Sub SrvAID_TextChanged(sender As Object, e As EventArgs) Handles SrvAID.TextChanged
        txtAmount.Text = ""
        txtTotalAmt.Text = ""
        'DGV_SubSrv.Rows.Clear()
        cboStaffName.SelectedIndex = 0
    End Sub
    Private Sub load_SubServices(ByVal id As Integer)
        Try
            Dim qry As String = "Select AID,SubName From TblServicesSub Where SrvAID = '" & id & "' ORDER BY AID"
            Dim dt As DataTable
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            Dim R As DataRow = dt.NewRow
            R("AID") = 0
            R("SubName") = ""
            dt.Rows.InsertAt(R, 0)
            cboSubServices.DataSource = dt
            cboSubServices.DisplayMember = "SubName"
            cboSubServices.ValueMember = "AID"
        Catch ex As Exception

        End Try
    End Sub
    '  §Special
    Private Sub load_()
        Try
            Dim qry As String = "Select Staff From TblStaff"
            Dim dt As DataTable
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            Dim R As DataRow = dt.NewRow
            R("Staff") = ""
            dt.Rows.InsertAt(R, 0)
            cboStaffName.DataSource = dt
            cboStaffName.DisplayMember = "Staff"
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
        FrmSalePerson.ShowDialog()
        load_()
    End Sub
    Private Sub cboSubServices_DropDownClosed(sender As Object, e As EventArgs) Handles cboSubServices.DropDownClosed
        If cboSubServices.Text <> "" Then
            txtAmount.Text = GetString_to_Double_off("Select Price From TblServicesSub Where SubName = '" & cboSubServices.Text & "' LIMIT 1")
        Else
            txtAmount.Text = "0"
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboSubServices.Text = "" Then
            'MsgBox("Select SubService Name!")
            With FrmNoData
                .data_ = ("Select SubService Name!")
                .ShowDialog()
            End With
            Exit Sub
        End If
        If cboService.Text = "" Then
            'MsgBox("Select Service Name!")
            With FrmNoData
                .data_ = ("Select Service Name!")
                .ShowDialog()
            End With
            Exit Sub
        End If
        If cboUnit.Text = "" Then
            'MsgBox("Select Unit Name!")
            With FrmNoData
                .data_ = ("Select Unit Name!")
                .ShowDialog()
            End With
            Exit Sub
        End If
        Dim qty As Double = ChangeNumber(txtQty.Text)
        If qty <= 0 Then
            'MsgBox("အရေအတွက်မှားနေပါသည်။")
            With FrmNoData
                .data_ = ("အရေအတွက်မှားနေပါသည်။")
                .ShowDialog()
            End With
            Exit Sub
        End If
        AddDGV()
        GetAmt()
        cboSubServices.SelectedIndex = 0
        txtAmount.Text = "0"
    End Sub
    Private Sub AddDGV()
        Dim num As Integer = DGV_SubSrv.Rows.Count
        DGV_SubSrv.Rows.Add()
        DGV_SubSrv.Rows(num).Cells(0).Value = num + 1
        DGV_SubSrv.Rows(num).Cells(1).Value = cboSubServices.Text
        DGV_SubSrv.Rows(num).Cells(2).Value = ChangeNumber(txtQty.Text)
        DGV_SubSrv.Rows(num).Cells(3).Value = "" ' cboUnit.Text
        DGV_SubSrv.Rows(num).Cells(4).Value = ChangeNumber(txtQty.Text) * ChangeNumber(txtAmount.Text)
        DGV_SubSrv.Rows(num).Cells(5).Value = cboStaffName.Text
        DGV_SubSrv.Rows(num).Cells(6).Value = ChangeNumber(txtAmount.Text)
    End Sub
    Private Sub GetAmt()
        Dim amt As Double = 0
        For i As Integer = 0 To DGV_SubSrv.Rows.Count - 1
            amt += ChangeNumber(DGV_SubSrv.Rows(i).Cells(2).Value.ToString) * ChangeNumber(DGV_SubSrv.Rows(i).Cells(6).Value.ToString)
        Next
        txtTotalAmt.Text = Tp(amt)
    End Sub
    Private Function GetSubServiceAID(ByVal serviceAID As Integer, ByVal subServiceName As String) As Integer
        If serviceAID <= 0 OrElse String.IsNullOrWhiteSpace(subServiceName) Then
            Return 0
        End If

        Dim dt As New DataTable()

        Dim sql As String =
        "SELECT AID " &
        "FROM TblServicesSub " &
        "WHERE SrvAID = @SrvAID " &
        "AND UPPER(TRIM(SubName)) = UPPER(TRIM(@SubName)) " &
        "ORDER BY AID LIMIT 2;"

        Using cmd As New SQLiteCommand(sql, con_off)
            cmd.Parameters.AddWithValue("@SrvAID", serviceAID)
            cmd.Parameters.AddWithValue("@SubName", subServiceName.Trim())

            Using da As New SQLiteDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using

        If dt.Rows.Count = 0 Then
            Throw New InvalidOperationException(
            "Sub Service '" & subServiceName &
            "' ကို local service master တွင်မတွေ့ပါ။")
        End If

        If dt.Rows.Count > 1 Then
            Throw New InvalidOperationException(
            "Sub Service '" & subServiceName &
            "' သည် Service Category တစ်ခုအောက်တွင် ထပ်နေပါသည်။")
        End If

        Return Convert.ToInt32(dt.Rows(0)("AID"))
    End Function
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim id_ As Integer = ChangeNumber(SrvAID.Text)
        Dim addedServiceCount As Integer = 0

        If cboService.Text <> "" Then
            For i As Integer = 0 To DGV_SubSrv.Rows.Count - 1
                Dim dgvRow As DataGridViewRow = DGV_SubSrv.Rows(i)

                'Receipt item row is UI-only. Never send it to UCSale/Sale V2.
                If IsReceiptItemInfoRow(dgvRow) Then Continue For

                Dim subName As String = Convert.ToString(dgvRow.Cells(1).Value).Trim()
                If subName = "" Then Continue For

                Dim subServiceAID As Integer = GetSubServiceAID(id_, subName)

                Cls.SetServices(
                    ChangeNumber(Convert.ToString(dgvRow.Cells(2).Value)),
                    subName,
                    ChangeNumber(Convert.ToString(dgvRow.Cells(6).Value)),
                    "",
                    0,
                    id_,
                    0,
                    Convert.ToString(dgvRow.Cells(5).Value),
                    subServiceAID,
                    cboService.Text)

                addedServiceCount += 1
            Next
        End If

        'If this dialog was opened from a Service Receipt, the Amount=0 receipt
        'item row alone is not a billable SERVICE line. Keep dialog open until
        'the cashier adds an actual configured service charge.
        If ServiceReceiptSaleV2Context.HasPendingReceipt AndAlso addedServiceCount = 0 Then
            With FrmNoData
                .data_ = "ဝန်ဆောင်ခ အနည်းဆုံးတစ်ကြောင်း ထည့်ပါ။ Receipt ပစ္စည်းအမည် Amount=0 row သည် ဖော်ပြရန်သာဖြစ်ပါသည်။"
                .ShowDialog()
            End With
            Exit Sub
        End If

        Me.Close()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmServicesSetting.ShowDialog()
        'FrmServicesNewAdd.ShowDialog()
        load_()
        LoadNewSrvName()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmServicesSetting.ShowDialog()
        load_()
        LoadNewSrvName()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        If DGV_SubSrv.Rows.Count > 0 Then
            With FrmNoData
                .data_ = ("Data များရှိနေပါသည် ပိတ်မရပါ။")
                .ShowDialog()
            End With
            'MsgBox("Data များရှိနေပါသည် ပိတ်မရပါ။")
            Exit Sub
        Else
            Me.Close()
        End If

    End Sub

    Private Sub DGV_SubSrv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SubSrv.CellDoubleClick

        Try
            If DGV_SubSrv.CurrentRow Is Nothing OrElse IsReceiptItemInfoRow(DGV_SubSrv.CurrentRow) Then Exit Sub

            With FrmYesNoDiaglo
                .lblStatus.Text = "ဖျက်မည်? Press(Yes)"
                If .isYes Then
                    DGV_SubSrv.Rows.Remove(DGV_SubSrv.CurrentRow)
                    GetAmt()
                End If
            End With
            'Dim d2 As Integer = MessageBox.Show("ဖျက်မည်? Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            'If d2 = 6 Then
            '    DGV_SubSrv.Rows.Remove(DGV_SubSrv.CurrentRow)
            '    GetAmt()
            'End If
        Catch ex As Exception

        End Try
    End Sub


    'Private Sub FrmDeshboard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

    'End Sub
    'Private Sub FrmDeshboard_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
    '    Dim Row As Integer = DGV_SubSrv.Rows.Count
    '    If Row > 0 Then

    '        Dim d2 As DialogResult = MessageBox.Show("Software မှ ထွက်မည်?",
    '                                         "Warning",
    '                                         MessageBoxButtons.YesNo,
    '                                         MessageBoxIcon.Exclamation)

    '    If d2 = DialogResult.Yes Then
    '            ' Purchase check fail => Form မပိတ်

    '            e.Cancel = False
    '        Else
    '        ' User No ⇒ Form မပိတ်
    '        e.Cancel = True
    '    End If

    '    End If
    'End Sub
End Class
'Imports System.Data.Entity.Core.Common.EntitySql
'Imports System.Data.SQLite
'Imports System.Reflection
'Imports Newtonsoft.Json.Linq
'Public Class FrmSetServices
'    Dim Cls As UCSale = New UCSale
'    Private Sub DesignDGV(ByVal dgv As DataGridView)
'        With dgv
'            .BorderStyle = BorderStyle.None
'            .DefaultCellStyle.Font = Ft13
'            .ColumnHeadersDefaultCellStyle.Font = Ft13
'            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
'            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

'            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

'            .GridColor = Color.FromArgb(190, 190, 190)
'            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
'            .DefaultCellStyle.ForeColor = Color.Black
'            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
'            .DefaultCellStyle.SelectionForeColor = Color.Black
'            .RowTemplate.Height = 60
'        End With
'    End Sub
'    Private Sub cboService_DropDownClosed(sender As Object, e As EventArgs) Handles cboService.DropDownClosed
'        If cboService.Text <> "" Then
'            Dim ds As New DataSet
'            ds = New DataSet()
'            Dim da As SQLiteDataAdapter
'            da = New SQLiteDataAdapter("Select UName,Price,AID From TblServicesNew Where SName = '" & cboService.Text & "' LIMIT 1", con_off)
'            da.Fill(ds, "A")
'            If ds.Tables("A").Rows().Count > 0 Then
'                SrvAID.Text = ds.Tables("A").Rows(0).Item("AID")
'                txtUnit.Text = ds.Tables("A").Rows(0).Item("UName").ToString
'                load_SubServices(SrvAID.Text)
'            Else
'                SrvAID.Text = ""
'                txtUnit.Text = ""
'                cboSubServices.DataSource = Nothing
'            End If
'        Else
'            SrvAID.Text = ""
'            txtUnit.Text = ""
'            cboSubServices.DataSource = Nothing
'        End If
'    End Sub
'    Private Sub LoadNewSrvName()
'        Dim ds As New DataSet
'        ds = New DataSet()
'        Dim da As SQLiteDataAdapter
'        'da = New SQLiteDataAdapter("Select SName From TblServices Group By SName", con_off)
'        da = New SQLiteDataAdapter("Select SName From TblServicesNew", con_off)
'        da.Fill(ds, "A")
'        Dim R As DataRow = ds.Tables("A").NewRow
'        R("SName") = ""
'        ds.Tables("A").Rows.InsertAt(R, 0)
'        cboService.DataSource = ds.Tables("A")
'        cboService.DisplayMember = "SName"
'        'LoadSrvUnit()
'    End Sub
'    Private Sub FrmSetServices_Load(sender As Object, e As EventArgs) Handles Me.Load
'        SrvAID.Text = ""
'        txtUnit.Text = ""
'        load_()
'        LoadUnit()
'        LoadNewSrvName()
'        'Me.ControlBox = False
'        cboStaffName.SelectedIndex = 0
'        DesignDGV(DGV_SubSrv)
'        cboService.SelectedIndex = 0
'        'Me.ControlBox = False
'    End Sub
'    Private Sub SaleDgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SubSrv.CellClick
'        Try
'            With FrmYesNoDiaglo
'                .lblStatus.Text = "ဖျက်မည် Press(Yes)!"
'                If .isYes Then
'                    DGV_SubSrv.Rows.Remove(DGV_SubSrv.CurrentRow)
'                End If
'            End With

'            'Dim result As DialogResult = MessageBox.Show("ဖျက်မည် Press(Yes)!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
'            'Select Case result
'            '    Case DialogResult.Cancel

'            '    Case DialogResult.Yes
'            '        Try
'            '            DGV_SubSrv.Rows.Remove(DGV_SubSrv.CurrentRow)
'            '        Catch ex As Exception

'            '        End Try
'            'End Select
'        Catch ex As Exception

'        End Try

'    End Sub
'    Private Sub LoadUnit()
'        Dim ds As New DataSet
'        ds = New DataSet()
'        Dim da As SQLiteDataAdapter
'        da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
'        da.Fill(ds, "A")
'        Dim R As DataRow = ds.Tables("A").NewRow
'        R("UName") = ""
'        ds.Tables("A").Rows.InsertAt(R, 0)
'        cboUnit.DataSource = ds.Tables("A")
'        cboUnit.DisplayMember = "UName"
'    End Sub
'    Private Sub SrvAID_TextChanged(sender As Object, e As EventArgs) Handles SrvAID.TextChanged
'        txtAmount.Text = ""
'        txtTotalAmt.Text = ""
'        'DGV_SubSrv.Rows.Clear()
'        cboStaffName.SelectedIndex = 0
'    End Sub
'    Private Sub load_SubServices(ByVal id As Integer)
'        Try
'            Dim qry As String = "Select AID,SubName From TblServicesSub Where SrvAID = '" & id & "' ORDER BY AID"
'            Dim dt As DataTable
'            Dim ds As New DataSet
'            Dim da As SQLiteDataAdapter
'            da = New SQLiteDataAdapter(qry, con_off)
'            da.Fill(ds, "E")
'            dt = ds.Tables("E")
'            Dim R As DataRow = dt.NewRow
'            R("AID") = 0
'            R("SubName") = ""
'            dt.Rows.InsertAt(R, 0)
'            cboSubServices.DataSource = dt
'            cboSubServices.DisplayMember = "SubName"
'            cboSubServices.ValueMember = "AID"
'        Catch ex As Exception

'        End Try
'    End Sub
'    '  §Special
'    Private Sub load_()
'        Try
'            Dim qry As String = "Select Staff From TblStaff"
'            Dim dt As DataTable
'            Dim ds As New DataSet
'            Dim da As SQLiteDataAdapter
'            da = New SQLiteDataAdapter(qry, con_off)
'            da.Fill(ds, "E")
'            dt = ds.Tables("E")
'            Dim R As DataRow = dt.NewRow
'            R("Staff") = ""
'            dt.Rows.InsertAt(R, 0)
'            cboStaffName.DataSource = dt
'            cboStaffName.DisplayMember = "Staff"
'        Catch ex As Exception

'        End Try

'    End Sub

'    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
'        FrmSalePerson.ShowDialog()
'        load_()
'    End Sub
'    Private Sub cboSubServices_DropDownClosed(sender As Object, e As EventArgs) Handles cboSubServices.DropDownClosed
'        If cboSubServices.Text <> "" Then
'            txtAmount.Text = GetString_to_Double_off("Select Price From TblServicesSub Where SubName = '" & cboSubServices.Text & "' LIMIT 1")
'        Else
'            txtAmount.Text = "0"
'        End If
'    End Sub

'    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
'        If cboSubServices.Text = "" Then
'            'MsgBox("Select SubService Name!")
'            With FrmNoData
'                .data_ = ("Select SubService Name!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        If cboService.Text = "" Then
'            'MsgBox("Select Service Name!")
'            With FrmNoData
'                .data_ = ("Select Service Name!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        If cboUnit.Text = "" Then
'            'MsgBox("Select Unit Name!")
'            With FrmNoData
'                .data_ = ("Select Unit Name!")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        Dim qty As Double = ChangeNumber(txtQty.Text)
'        If qty <= 0 Then
'            'MsgBox("အရေအတွက်မှားနေပါသည်။")
'            With FrmNoData
'                .data_ = ("အရေအတွက်မှားနေပါသည်။")
'                .ShowDialog()
'            End With
'            Exit Sub
'        End If
'        AddDGV()
'        GetAmt()
'        cboSubServices.SelectedIndex = 0
'        txtAmount.Text = "0"
'    End Sub
'    Private Sub AddDGV()
'        Dim num As Integer = DGV_SubSrv.Rows.Count
'        DGV_SubSrv.Rows.Add()
'        DGV_SubSrv.Rows(num).Cells(0).Value = num + 1
'        DGV_SubSrv.Rows(num).Cells(1).Value = cboSubServices.Text
'        DGV_SubSrv.Rows(num).Cells(2).Value = ChangeNumber(txtQty.Text)
'        DGV_SubSrv.Rows(num).Cells(3).Value = "" ' cboUnit.Text
'        DGV_SubSrv.Rows(num).Cells(4).Value = ChangeNumber(txtQty.Text) * ChangeNumber(txtAmount.Text)
'        DGV_SubSrv.Rows(num).Cells(5).Value = cboStaffName.Text
'        DGV_SubSrv.Rows(num).Cells(6).Value = ChangeNumber(txtAmount.Text)
'    End Sub
'    Private Sub GetAmt()
'        Dim amt As Double = 0
'        For i As Integer = 0 To DGV_SubSrv.Rows.Count - 1
'            amt += ChangeNumber(DGV_SubSrv.Rows(i).Cells(2).Value.ToString) * ChangeNumber(DGV_SubSrv.Rows(i).Cells(6).Value.ToString)
'        Next
'        txtTotalAmt.Text = Tp(amt)
'    End Sub
'    'Private Function GetSubServiceAID(ByVal serviceAID As Integer, ByVal subServiceName As String) As Integer
'    '    If serviceAID <= 0 OrElse String.IsNullOrWhiteSpace(subServiceName) Then Return 0

'    '    Const sql As String =
'    '        "SELECT AID FROM TblServicesSub " &
'    '        "WHERE SrvAID=@SrvAID AND UPPER(TRIM(SubName))=UPPER(TRIM(@SubName)) " &
'    '        "ORDER BY AID LIMIT 2;"


'    '    Using cmd As New SQLiteCommand(sql, con_off)
'    '        cmd.Parameters.AddWithValue("@SrvAID", serviceAID)
'    '        cmd.Parameters.AddWithValue("@SubName", subServiceName.Trim())

'    '        Dim ids As New List(Of Integer)()
'    '        Using rd As SQLiteDataReader = cmd.ExecuteReader()
'    '            While rd.Read()
'    '                ids.Add(Convert.ToInt32(rd("AID")))
'    '            End While
'    '        End Using

'    '        If ids.Count = 0 Then
'    '            Throw New InvalidOperationException(
'    '                "Sub Service '" & subServiceName & "' ကို local service master တွင်မတွေ့ပါ။")
'    '        End If

'    '        If ids.Count > 1 Then
'    '            Throw New InvalidOperationException(
'    '                "Sub Service '" & subServiceName & "' သည် Service Category တစ်ခုအောက်တွင် ထပ်နေပါသည်။")
'    '        End If

'    '        Return ids(0)
'    '    End Using
'    'End Function
'    Private Function GetSubServiceAID(ByVal serviceAID As Integer, ByVal subServiceName As String) As Integer
'        If serviceAID <= 0 OrElse String.IsNullOrWhiteSpace(subServiceName) Then
'            Return 0
'        End If

'        Dim dt As New DataTable()

'        Dim sql As String =
'        "SELECT AID " &
'        "FROM TblServicesSub " &
'        "WHERE SrvAID = @SrvAID " &
'        "AND UPPER(TRIM(SubName)) = UPPER(TRIM(@SubName)) " &
'        "ORDER BY AID LIMIT 2;"

'        Using cmd As New SQLiteCommand(sql, con_off)
'            cmd.Parameters.AddWithValue("@SrvAID", serviceAID)
'            cmd.Parameters.AddWithValue("@SubName", subServiceName.Trim())

'            Using da As New SQLiteDataAdapter(cmd)
'                da.Fill(dt)
'            End Using
'        End Using

'        If dt.Rows.Count = 0 Then
'            Throw New InvalidOperationException(
'            "Sub Service '" & subServiceName &
'            "' ကို local service master တွင်မတွေ့ပါ။")
'        End If

'        If dt.Rows.Count > 1 Then
'            Throw New InvalidOperationException(
'            "Sub Service '" & subServiceName &
'            "' သည် Service Category တစ်ခုအောက်တွင် ထပ်နေပါသည်။")
'        End If

'        Return Convert.ToInt32(dt.Rows(0)("AID"))
'    End Function
'    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button4.Click
'        Dim id_ As Integer = ChangeNumber(SrvAID.Text)
'        If cboService.Text <> "" Then
'            'Cls.SetServices(1, cboService.Text, 0, txtUnit.Text, 0, id_, 1, "")  " - " &
'            For i As Integer = 0 To DGV_SubSrv.Rows.Count - 1
'                Dim subName As String = DGV_SubSrv.Rows(i).Cells(1).Value.ToString()
'                Dim subServiceAID As Integer = GetSubServiceAID(id_, subName)

'                Cls.SetServices(
'                    ChangeNumber(DGV_SubSrv.Rows(i).Cells(2).Value.ToString),
'                    subName,
'                    ChangeNumber(DGV_SubSrv.Rows(i).Cells(6).Value.ToString),
'                    "",
'                    0,
'                    id_,
'                    0,
'                    DGV_SubSrv.Rows(i).Cells(5).Value.ToString,
'                    subServiceAID,
'                    cboService.Text)
'            Next
'            'SetServices(ByVal Qty As Double, ByVal SvName As String, ByVal Sprice As Double, ByVal Uit As String, ByVal D_ As Double,
'            '                  ByVal Srv_AID As Integer, ByVal Srv_isTitle As Integer, ByVal Srv_Staff As String)
'        End If
'        Me.Close()
'    End Sub

'    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
'        FrmServicesSetting.ShowDialog()
'        'FrmServicesNewAdd.ShowDialog()
'        load_()
'        LoadNewSrvName()
'    End Sub

'    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
'        FrmServicesSetting.ShowDialog()
'        load_()
'        LoadNewSrvName()
'    End Sub

'    Private Sub Button2_Click(sender As Object, e As EventArgs)
'        If DGV_SubSrv.Rows.Count > 0 Then
'            With FrmNoData
'                .data_ = ("Data များရှိနေပါသည် ပိတ်မရပါ။")
'                .ShowDialog()
'            End With
'            'MsgBox("Data များရှိနေပါသည် ပိတ်မရပါ။")
'            Exit Sub
'        Else
'            Me.Close()
'        End If

'    End Sub

'    Private Sub DGV_SubSrv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_SubSrv.CellDoubleClick

'        Try
'            With FrmYesNoDiaglo
'                .lblStatus.Text = "ဖျက်မည်? Press(Yes)"
'                If .isYes Then
'                    DGV_SubSrv.Rows.Remove(DGV_SubSrv.CurrentRow)
'                    GetAmt()
'                End If
'            End With
'        Catch ex As Exception

'        End Try
'    End Sub

'End Class