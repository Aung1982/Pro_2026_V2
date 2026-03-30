

Imports Newtonsoft.Json.Linq
Imports System.Data.Entity.Core.Common.EntitySql

Public Class frmCF_Inflow
    Public InsMonth As Integer
    Public InsYear As Integer
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmPersonalDrawing_Load(sender As Object, e As EventArgs) Handles Me.Load

        DgvDesign2(DgvRow)
        loadToday()

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        LoadAbt()

        If x_VrInPoint = True Then
            DgvRow.Columns(1).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(1).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(2).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
            If aid <> "" Then
                'Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
                'Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
                'Dim dAmt As Double = cash
                'Dim cb As String = "CASH"
                'If bank > 0 Then
                '    cb = "BANK"
                '    dAmt = bank
                'End If
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("title") = DgvRow.CurrentRow.Cells(0).Value.ToString

                jsonObjectnew("RegKey") = RegKey

                jsonObjectnew("MeText") = Me.Text
                jsonObjectnew("RegAcNo") = RegAcNo



                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/Dele_CFInflow", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        DgvRow.Rows.Remove(DgvRow.CurrentRow)

                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If





                'Dim d As String = "Delete From TblCashBookSummary Where AID = '" & aid & "' and rKey ='" & RegKey & "';"
                'd = d & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & " / Delete',N'" & RegAcNo & "','" & RegKey & "',N'Title: " & DgvRow.CurrentRow.Cells(0).Value.ToString & "');"
                'If CreateTBL(d) Then
                '    DgvRow.Rows.Remove(DgvRow.CurrentRow)
                '    MsgBox("Delete complete!")
                'End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    'Private Sub Edit()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim aid As String = DgvRow.CurrentRow.Cells(3).Value.ToString
    '        Dim cash As Double = ChangeNumber(DgvRow.CurrentRow.Cells(1).Value.ToString)
    '        Dim bank As Double = ChangeNumber(DgvRow.CurrentRow.Cells(2).Value.ToString)
    '        Dim cb As String = "CASH"
    '        Dim qy_ As String = "InAmt"
    '        If aid <> "" Then
    '            With FrmEditInCashAccount
    '                If bank > 0 Then
    '                    cb = "BANK"
    '                    qy_ = "InAmt_b"
    '                    .txtAmt.Text = Tp(bank)
    '                Else
    '                    .txtAmt.Text = Tp(cash)
    '                End If
    '                .ShowDialog()
    '                Dim eAmt As Double = ChangeNumber(.txtAmt.Text)
    '                Dim ed_ As String = "Update TblBalance Set " & qy_ & " = '" & eAmt & "' Where AID = '" & aid & "' and rKey = '" & RegKey & "';"
    '                ed_ = ed_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Me.Text & " / Edit',N'" & RegAcNo & "','" & RegKey & "',N'" & cb & " / Amount: " & Tp(eAmt) & "');"
    '                If CreateTBL(ed_) Then
    '                    loadToday()
    '                    MsgBox("Update complete!")
    '                    txtClrs()
    '                End If
    '            End With
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Async Sub loadToday()
        Try
            If Me.Text = "Inflow" Then
                DgvRow.Columns(1).Visible = True
                DgvRow.Columns(2).Visible = False
            Else
                DgvRow.Columns(1).Visible = False
                DgvRow.Columns(2).Visible = True
            End If
            'SELECT TOP (200) AID, IDate, Store, rKey, Description, Amt, Amt_b, TotalAmt, CreatedAt, Type, IOs, CF_InAmt, CF_OutAmt
            'From TblCashBookSummary
            'Dim Sq_ As String = "Select Description,CF_InAmt,CF_OutAmt,AID From TblCashBookSummary Where rKey = '" & RegKey &
            '    "' and Type = N'" & Me.Text & "' AND MONTH(IDate) = '" & InsMonth & "' AND YEAR(IDate) ='" & InsYear & "'"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            'Dim dt As DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/RptPro/loadToday_InFlow/" & DbName & "/" & RegKey & "/" & Me.Text.Replace("/", "^") & "/" & InsMonth & "/" & InsYear)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("MeText") = Me.Text
            jsonObject("InsMonth") = InsMonth.ToString
            jsonObject("InsYear") = InsYear.ToString
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/loadToday_InFlow_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Description"
                    .Columns(1).DataPropertyName = "CF_InAmt"
                    .Columns(2).DataPropertyName = "CF_OutAmt"
                    .Columns(3).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(CF_InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(CF_OutAmt)", "")
                    R("Description") = "Total"
                    R("CF_InAmt") = r1
                    R("CF_OutAmt") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        DoAction()
    End Sub
    Private Sub DoAction()
        Dim TranAmt As Double = ChangeNumber(txtAmount.Text)
        If TranAmt <= 0 Then
            MsgBox("Invalid amount")
            Exit Sub
        End If
        Dim abt As String = UnUsedRemove(cboAboutTitle.Text)
        'Dim rmk As String = UnUsedRemove(txtRemark.Text)
        Dim q_clm As String = ""

        If TranAmt = 0 Then
            MsgBox("Set the Cash Amount!")
            Exit Sub
        End If

        Dim endOfMonth As Date = New DateTime(InsYear, InsMonth, DateTime.DaysInMonth(InsYear, InsMonth))
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("TranAmt") = TranAmt.ToString
        jsonObjectnew("abt") = abt
        jsonObjectnew("endOfMonth") = endOfMonth.ToString("yyyy-MM-dd")
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginStore") = LoginStore

        jsonObjectnew("MeText") = Me.Text
        jsonObjectnew("RegAcNo") = RegAcNo



        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/DoAction_CFInflow", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim Dr() As DataRow = CashFlowTitle_Table.Select("Description = '" & abt & "'  and Type = '" & Me.Text & "'")
                If Dr.Length = 0 Then
                    Dim R As DataRow = CashFlowTitle_Table.NewRow
                    R("Description") = abt
                    R("Type") = Me.Text
                    CashFlowTitle_Table.Rows.InsertAt(R, 0)
                End If
                LoadAbt()

                txtClrs()

                loadToday()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If



        '      If Me.Text = "Inflow" Then
        '          q_clm = "CF_InAmt"
        '      Else
        '          q_clm = "CF_OutAmt"
        '      End If
        '      'SELECT TOP (200) AID, IDate, Store, rKey, Description, Amt, Amt_b, TotalAmt, CreatedAt, Type, IOs, CF_InAmt, CF_OutAmt
        '      'From TblCashBookSummary

        '      'Dim today As Date = Date.Today        ' လကုန်ရက်

        '      Dim sq As String = "INSERT INTO TblCashBookSummary (IDate," & q_clm & ",Description,rKey,Store,Type) values ('" & endOfMonth & "','" &
        'TranAmt & "',N'" & abt & "','" & RegKey & "',N'" & LoginStore & "',N'" & Me.Text & "');"
        '      sq = sq & "INSERT INTO TblLog (Date,Action,Usr,rKey,Remark) values ('" & endOfMonth & "',N'" & Me.Text & "',N'" & RegAcNo & "','" & RegKey & "',N'Amount: " & Tp(TranAmt) & "');"
        '      If CreateTBL(sq) = True Then
        '          Dim Dr() As DataRow = CashFlowTitle_Table.Select("Description = '" & abt & "'  and Type = '" & Me.Text & "'")
        '          If Dr.Length = 0 Then
        '              Dim R As DataRow = CashFlowTitle_Table.NewRow
        '              R("Description") = abt
        '              R("Type") = Me.Text
        '              CashFlowTitle_Table.Rows.InsertAt(R, 0)
        '          End If
        '          LoadAbt()

        '          txtClrs()
        '          MsgBox("Save complete!")
        '          loadToday()
        '      End If
    End Sub
    Private Sub LoadAbt()
        Dim rows() As DataRow = CashFlowTitle_Table.Select("Type = '" & Me.Text & "'")
        Dim New_Dt As DataTable
        If rows.Length > 0 Then
            New_Dt = rows.CopyToDataTable()
            cboAboutTitle.DataSource = New_Dt
            cboAboutTitle.DisplayMember = "Description"
        End If
    End Sub
    Private Sub txtClrs()
        txtAmount.Text = ""
        cboAboutTitle.Text = ""
    End Sub
    Private Sub txtAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DoAction()
        End Select
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvRow.MouseClick
        Try
            If DgvRow.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvRow.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvRow.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvRow.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 100)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

End Class
