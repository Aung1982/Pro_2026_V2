Imports Newtonsoft.Json.Linq

Public Class UCLedgerRecord
    Public Shared DgvCA, Dgv_InOut As DataGridView
    Public Shared txt_AllIn, txt_AllOut As Label
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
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
    Private Sub DgvDesignByDgvCA()
        DgvCA.Columns.Clear()
        DgvCA.AutoGenerateColumns = False
        DgvCA.Columns.Add("Row", "စဉ်")
        DgvCA.Columns.Add("IDate", "ရက်စွဲ")
        DgvCA.Columns.Add("VNo", "ခေါင်းစဉ်")
        DgvCA.Columns.Add("CB", "Cash / Bank")
        DgvCA.Columns.Add("CA", "Cash Acc")
        DgvCA.Columns.Add("inA", "ဝင်ငွေ")
        DgvCA.Columns.Add("outA", "ထွက်ငွေ")
        DgvCA.Columns.Add("InAmtC", "ဝင်ငွေ (c)")
        DgvCA.Columns.Add("OutAmtC", "ထွက်ငွေ (c)")
        DgvCA.Columns.Add("Remark", "မှတ်ချက်")

        With DgvCA.Columns
            .Item("Row").FillWeight = 5
            .Item("IDate").FillWeight = 7
            .Item("VNo").FillWeight = 30
            .Item("CB").FillWeight = 8
            .Item("CA").FillWeight = 8
            .Item("inA").FillWeight = 8
            .Item("outA").FillWeight = 8
            .Item("InAmtC").FillWeight = 8
            .Item("OutAmtC").FillWeight = 9 '44 + 14 = 46 + 12 = 58 + 9 = 67 / 42
            .Item("Remark").FillWeight = 10
        End With

        'DgvCA.Columns.Item("InAmtC").Visible = False
        'DgvCA.Columns.Item("OutAmtC").Visible = False
        If Std_Currency <> "" Then
            DgvCA.Columns(8).Visible = True
            DgvCA.Columns(7).Visible = True
        Else
            DgvCA.Columns(8).Visible = False
            DgvCA.Columns(7).Visible = False
        End If

        DgvCA.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DgvCA.Columns("Row").Width = 65

        DgvCA.Columns("Row").DisplayIndex = 0
        DgvCA.Columns("IDate").DisplayIndex = 1
        DgvCA.Columns("VNo").DisplayIndex = 2
        DgvCA.Columns("CB").DisplayIndex = 3
        DgvCA.Columns("CA").DisplayIndex = 4
        DgvCA.Columns("inA").DisplayIndex = 5
        DgvCA.Columns("outA").DisplayIndex = 6
        DgvCA.Columns("InAmtC").DisplayIndex = 7
        DgvCA.Columns("OutAmtC").DisplayIndex = 8
        DgvCA.Columns("Remark").DisplayIndex = 9

        DgvCA.Columns("inA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCA.Columns("outA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DgvCA.Columns("InAmtC").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        DgvCA.Columns("OutAmtC").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        DgvCA.Columns("inA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCA.Columns("outA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DgvCA.Columns("InAmtC").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DgvCA.Columns("OutAmtC").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DgvCA.DefaultCellStyle.Padding = New Padding(0)
        DgvCA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DgvCA.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DgvCA.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub

    Private Sub DgvDesignByInOut()
        Dgv_InOut.Columns.Clear()
        Dgv_InOut.AutoGenerateColumns = False
        Dgv_InOut.Columns.Add("Row", "စဉ်")
        Dgv_InOut.Columns.Add("IDate", "ရက်စွဲ")
        Dgv_InOut.Columns.Add("sTime", "အချိန်")
        Dgv_InOut.Columns.Add("VNo", "ခေါင်းစဉ်")
        Dgv_InOut.Columns.Add("inA", "ဝင်ငွေ")
        Dgv_InOut.Columns.Add("outA", "ထွက်ငွေ")
        Dgv_InOut.Columns.Add("InAmtC", "ဝင်ငွေ (c)")
        Dgv_InOut.Columns.Add("OutAmtC", "ထွက်ငွေ (c)")
        Dgv_InOut.Columns.Add("Abt", "အကြောင်းအရာ")
        Dgv_InOut.Columns.Add("Remark", "မှတ်ချက်")

        With Dgv_InOut.Columns
            .Item("Row").FillWeight = 5
            .Item("IDate").FillWeight = 10
            .Item("sTime").FillWeight = 11
            .Item("VNo").FillWeight = 16
            .Item("inA").FillWeight = 10
            .Item("outA").FillWeight = 10
            '.Item("InAmtC").FillWeight = 40
            '.Item("OutAmtC").FillWeight = 40
            .Item("Abt").FillWeight = 19
            .Item("Remark").FillWeight = 19
        End With

        Dgv_InOut.Columns.Item("InAmtC").Visible = False
        Dgv_InOut.Columns.Item("OutAmtC").Visible = False

        Dgv_InOut.Columns("Row").AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        Dgv_InOut.Columns("Row").Width = 65

        Dgv_InOut.Columns("Row").DisplayIndex = 0
        Dgv_InOut.Columns("IDate").DisplayIndex = 1
        Dgv_InOut.Columns("sTime").DisplayIndex = 2
        Dgv_InOut.Columns("VNo").DisplayIndex = 3
        Dgv_InOut.Columns("inA").DisplayIndex = 4
        Dgv_InOut.Columns("outA").DisplayIndex = 5
        Dgv_InOut.Columns("Abt").DisplayIndex = 6
        Dgv_InOut.Columns("Remark").DisplayIndex = 7

        Dgv_InOut.Columns("inA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")
        Dgv_InOut.Columns("outA").DefaultCellStyle.Format = If(x_VrInPoint, "N2", "N0")

        Dgv_InOut.Columns("inA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv_InOut.Columns("outA").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dgv_InOut.DefaultCellStyle.Padding = New Padding(0)
        Dgv_InOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Dgv_InOut.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Dgv_InOut.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub

    Public Sub InClr()
        lblInOutRcd.ForeColor = Color.FromArgb(188, 188, 188)
        lblLedger.ForeColor = Color.FromArgb(188, 188, 188)

        lblInOutRcd.Font = Ft14
        lblLedger.Font = Ft14
    End Sub

    Private Sub lblLedger_Click(sender As Object, e As EventArgs) Handles lblLedger.Click
        InClr()
        lblLedger.ForeColor = Color.White
        lblLedger.Font = Ft14b
    End Sub
    Private Sub lblInOutRcd_Click(sender As Object, e As EventArgs) Handles lblInOutRcd.Click
        InClr()
        lblInOutRcd.ForeColor = Color.White
        lblInOutRcd.Font = Ft14b
    End Sub
    Private Sub UCLedgerRecord_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGVLedger)
        DesignDGV(DgvInOut)

    End Sub
    Public Sub LoadIni()
        Dgv_InOut = Me.DgvInOut
        DgvCA = Me.DGVLedger

        txt_AllIn = Me.txtAllIn
        txt_AllOut = Me.txtAllOut

        DgvDesignByDgvCA()
        DgvDesignByInOut()
        InClr()

        lblLedger.ForeColor = Color.White
        lblLedger.Font = Ft14b
    End Sub


    Private Sub lblShipCost_Click(sender As Object, e As EventArgs) Handles lblShipCost.Click, picShipCost.Click, pnlShipCost.Click
        If lblInOutRcd.ForeColor = Color.White Then
            FrmFindWallet.ShowDialog()
        Else
            FrmFindLedger.ShowDialog()
        End If
    End Sub

    Public Sub FindLedger(ByVal stDate As String, ByVal edDate As String, ByVal store_ As String, ByVal title_ As String, ByVal subTitle_ As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = stDate
            jsonObject("eDt") = edDate
            jsonObject("Store") = store_ ' CboStore.Text
            jsonObject("Title") = title_ 'cboTitle.Text
            jsonObject("SubTitle") = subTitle_ ' cboSubTitle.Text
            'အဝယ် (Purchase)
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/GetCashBookHistory", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            ' Row,CONVERT(VARCHAR(10), IDate, 23) AS IDate,Title +  CASE WHEN Title <> '' THEN ', ' END +  Abt + ', ' + VNo as Description," +
            '  "(InAmt - DisAmt) AS inA, (OutAmt - DisAmt) AS outA, InAmtC,OutAmtC,bankName, CashAccount,Remark
            With DgvCA
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Description"
                    .Columns(3).DataPropertyName = "bankName"
                    .Columns(4).DataPropertyName = "CashAccount"
                    .Columns(5).DataPropertyName = "inA"
                    .Columns(6).DataPropertyName = "outA"
                    .Columns(7).DataPropertyName = "InAmtC"
                    .Columns(8).DataPropertyName = "OutAmtC"
                    .Columns(9).DataPropertyName = "Remark"
                    .DataSource = dt
                    Dim r1 As Double = dt.Compute("SUM(inA)", "")
                    Dim r2 As Double = dt.Compute("SUM(outA)", "")

                    txt_AllIn.Text = Tp(r1)
                    txt_AllOut.Text = Tp(r2)
                    Rpt_Print_Label = "Cash Book Ledger  " & stDate & " to " & edDate
                    Rpt_Print_Dgv = DgvCA
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Public Sub FindWallet(ByVal CAcc As String, ByVal CB As String, ByVal stDate As String, ByVal edDate As String)
        If CAcc = "" Then
            MsgBox("Cash Account ရွေးပါ။")
            Exit Sub
        End If
        If CB = "" Then
            MsgBox("Cash / Bank ရွေးပါ။")
            Exit Sub
        End If

        Dim isC As Integer = 0
        If CB = "CASH" Then
            isC = 1
        End If
        Dgv_InOut.Columns(7).Visible = False
        Dgv_InOut.Columns(6).Visible = False
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDt") = stDate
            jsonObject("eDt") = edDate
            jsonObject("CA") = CAcc ' cboCashAccount.Text
            jsonObject("BN") = CB 'cboCashBank.Text
            jsonObject("isCash") = isC
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Cash/sp_ReportCashAccountHistory_dt_2", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With Dgv_InOut
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "sTime"
                    .Columns(3).DataPropertyName = "VNo"
                    .Columns(4).DataPropertyName = "inA"
                    .Columns(5).DataPropertyName = "outA"
                    .Columns(6).DataPropertyName = "InAmtC"
                    .Columns(7).DataPropertyName = "OutAmtC"
                    .Columns(8).DataPropertyName = "Abt"
                    .Columns(9).DataPropertyName = "Remark"
                    .DataSource = dt

                    Dim r1 As Double = dt.Compute("SUM(inA)", "")
                    Dim r2 As Double = dt.Compute("SUM(outA)", "")

                    txt_AllIn.Text = Tp(r1)
                    txt_AllOut.Text = Tp(r2)
                    Dgv_InOut.Columns(5).Visible = True

                    Rpt_Print_Label = "Cash Account (ငွေသွင်း/ငွေထုတ် မှတ်တမ်း) " & stDate & " to " & edDate
                    Rpt_Print_Dgv = Dgv_InOut
                End If
            End With
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
End Class
