Imports System.IO
Imports System.Data.OleDb
Public Class UC_POut2
    Dim UC_SupByOne As UC_PSup2 = New UC_PSup2
    Dim UC_Draft As UC_PDraft2 = New UC_PDraft2

    Public Shared U As UC_POut2
    Public Shared lbl_SubTotal As Label
    Public Shared lbl_Discount As Label
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCPurchaseOutLine_Load(sender As Object, e As EventArgs) Handles Me.Load
        lbl_SubTotal = Me.lblSubTotal
        '    lbl_Discount = Me.lblDiscount

        'BtnDft = Me.btnDraft
        'BtnSup = Me.btnSupplier

        'AddHandler BtnDft.Click, AddressOf btnDraft_Click
        'AddHandler BtnSup.Click, AddressOf btnSupplier_Click
    End Sub
    Public Sub InClr()
        btnDraft.BackColor = N_Clr
        btnDraft.ForeColor = N_Clr

        btnSupplier.BackColor = N_Clr
        btnSupplier.ForeColor = N_Clr

        If Std_Currency = "" Then
            PnlExSlipter.Visible = False
            lblExlbl.Visible = False
            lblExRate.Visible = False
            PicExLogo.Visible = False
        Else
            PnlExSlipter.Visible = True
            lblExlbl.Visible = True
            lblExRate.Visible = True
            PicExLogo.Visible = True
            lblExRate.Text = CStr(Currency_Rate) & " Ks"
            Dim Path_ As String = Application.StartupPath & "\xData\xCurrency\" & Std_Currency & ".png"
            If File.Exists(Path_) Then
                PicExLogo.BackgroundImage = System.Drawing.Image.FromFile(Path_)
            End If
        End If
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles btnDraft.Click
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        btnDraft.BackColor = Sl_Clr
        btnDraft.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Draft, Form1.Panel_Main)
        UC_Draft.LoadIni()
        OthClick(False)
    End Sub

    Private Sub btnSupplier_Click(sender As Object, e As EventArgs) Handles btnSupplier.Click
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        btnSupplier.BackColor = Sl_Clr
        btnSupplier.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_SupByOne, Form1.Panel_Main)
        OthClick(False)
        UC_SupByOne.LoadIni()
        UC_SupByOne.CboSName.DataSource = Sup_Table
        UC_SupByOne.CboSName.DisplayMember = "SName"
    End Sub

    Public Sub OthClick(ByVal std As Boolean)
        lblExlbl.Visible = std
        lblExRate.Visible = std
        PicExLogo.Visible = std
        PnlExSlipter.Visible = std
        Label8.Visible = std
        Label1.Visible = std
        Label10.Visible = std
        Label3.Visible = std
        lblSubTotal.Visible = std
        'Panel2.Visible = std
        PictureBox2.Visible = std
    End Sub
    Private Function ChkData_Purchase() As Boolean
        If UC_P2.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    UC_P2.U.SaveDraft()
                    Return True
                Case DialogResult.No
                    UC_P2.dt_Src.Rows.Clear()
                    UC_P2.Dgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function
    'Private Sub ChkData()
    '    If UC_P2.dt_Src.Rows.Count > 0 Then
    '        Dim d2 As Integer = MessageBox.Show("စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            UC_P2.U.SaveDraft()
    '        Else
    '            Exit Sub
    '        End If
    '    End If
    'End Sub

    Private Sub PicExLogo_Click(sender As Object, e As EventArgs) Handles PicExLogo.Click
        FrmSetExRate.ShowDialog()
        lblExRate.Text = CStr(Currency_Rate) & " Ks"
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If UC_P2.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If

        Dim Total_ As Double = 0
        Dim Discount_ As Double = 0
        For i As Integer = 0 To UC_P2.Dgv.Rows.Count - 1
            Total_ += UC_P2.Dgv.Rows(i).Cells(5).Value
            Discount_ += UC_P2.Dgv.Rows(i).Cells(6).Value
        Next

        With FrmPurchaseSupplier
            'Dim CaNo As String = ""
            'If LoginUser.Count > 1 Then
            '    CaNo = LoginUser.Substring(0, 2)
            'Else
            '    CaNo = LoginUser
            'End If

            'Dim VrAID As Integer = GetString_to_ID("Select Top(1) AVrID  From  TblPurchase Where rKey = '" & RegKey & "' Order By AID DESC")
            'Dim VNo As String = "p." & CaNo & "." & VrAID + 1
            '.txtVNo.Text = VNo
            '.txtSubTotal.Text = Total_ + Discount_
            .txtTotal.Text = Total_
            '.txtDiscount.Text = Discount_
            .txtCurStd.Text = UC_P2.SelectedCurrency
            .txtCash.Text = "0"
            .ShowDialog()
        End With
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Dim Cry As Integer = 0
        If Std_Currency <> "" Then
            With FrmSelectCurrency
                .ShowDialog()
                Cry = .ExcCurrency
            End With
        End If
        If UC_P2.dt_Src.Rows.Count > 0 Then
            With FrmBarcodeSelect
                .DGPurchase.Rows.Clear()
                'For j = 0 To DGPurchase.RowCount - 2
                For j As Integer = 0 To UC_P2.Dgv.Rows.Count - 2
                    'Total_ += UC_P2.Dgv.Rows(i).Cells(5).Value
                    .DGPurchase.Rows.Add()
                    .DGPurchase.Rows(j).Cells(0).Value = True
                    .DGPurchase.Rows(j).Cells(1).Value = UC_P2.Dgv.Rows(j).Cells(1).Value
                    .DGPurchase.Rows(j).Cells(2).Value = UC_P2.Dgv.Rows(j).Cells(2).Value
                    .DGPurchase.Rows(j).Cells(3).Value = UC_P2.Dgv.Rows(j).Cells(3).Value
                    .DGPurchase.Rows(j).Cells(4).Value = UC_P2.Dgv.Rows(j).Cells(7).Value
                Next
                .ShowDialog()
            End With
        End If
    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click
        Dim OpenFileDialog1 As New OpenFileDialog
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim FileName As String = OpenFileDialog1.FileName.ToUpper
            Dim Builder As New OleDbConnectionStringBuilder With {.DataSource = FileName}
            '  TextBox1.Text = OpenFileDialog1.FileName
            If IO.Path.GetExtension(FileName) = ".XLSX" Then
                Builder.Provider = "Microsoft.ACE.OLEDB.12.0"
                Builder.Add("Extended Properties", "Excel 12.0;HDR=No;")
            Else
                Builder.Provider = "Microsoft.Jet.OLEDB.4.0"
                Builder.Add("Extended Properties", "Excel 8.0;HDR=No;")
            End If

            Dim excel As String
            excel = FileName
            '=========
            Dim MyConnection As System.Data.OleDb.OleDbConnection
            Dim DtSet As System.Data.DataSet
            Dim MyCommand As System.Data.OleDb.OleDbDataAdapter
            MyConnection = New System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excel + ";Extended Properties=Excel 12.0;") '("provider=Microsoft.Jet.OLEDB.12.0;Data Source='c:\vb.net-informations.xls';Extended Properties=Excel 12.0;")
            MyCommand = New System.Data.OleDb.OleDbDataAdapter("select * from [Sheet1$]", MyConnection)
            MyCommand.TableMappings.Add("Table", "Net-informations.com")
            DtSet = New System.Data.DataSet
            MyCommand.Fill(DtSet)
            DataGridView2.DataSource = DtSet.Tables(0)
            MyConnection.Close()
            'AddDGV()
        End If
    End Sub
    'Private Sub AddDGV()
    '    Dim Qury As String = ""
    '    DGPurchase.Rows.Clear()
    '    For i As Integer = 0 To DataGridView2.RowCount - 2
    '        If DataGridView2.Rows(i).Cells(0).Value.ToString <> "" And DataGridView2.Rows(i).Cells(1).Value.ToString <> "" And DataGridView2.Rows(i).Cells(2).Value.ToString <> "" Then
    '            DGPurchase.Rows.Add()
    '            DGPurchase.Rows(i).Cells(0).Value = i + 1
    '            DGPurchase.Rows(i).Cells(1).Value = "" 'DateP.Text
    '            DGPurchase.Rows(i).Cells(2).Value = "" 'TxtVID.Text
    '            DGPurchase.Rows(i).Cells(3).Value = DataGridView2.Rows(i).Cells(0).Value.ToString
    '            DGPurchase.Rows(i).Cells(4).Value = DataGridView2.Rows(i).Cells(1).Value.ToString
    '            DGPurchase.Rows(i).Cells(5).Value = DataGridView2.Rows(i).Cells(2).Value.ToString
    '            Dim Chk_Catg As String = GetID_to_String("Select Station From TblStation Where SName = N'" & DataGridView2.Rows(i).Cells(2).Value.ToString & "'")
    '            If Chk_Catg = "" Then Qury = Qury & "INSERT INTO TblStation (SName,Station) values (N'" & DataGridView2.Rows(i).Cells(2).Value.ToString & "','InCatg');"
    '            Dim P_Qty As Double = ChangeNumber(DataGridView2.Rows(i).Cells(3).Value.ToString)
    '            Dim P_size As Double = ChangeNumber(DataGridView2.Rows(i).Cells(4).Value.ToString)
    '            Dim O_Qty As Double = ChangeNumber(DataGridView2.Rows(i).Cells(5).Value.ToString)
    '            DGPurchase.Rows(i).Cells(6).Value = P_Qty
    '            DGPurchase.Rows(i).Cells(7).Value = P_size
    '            DGPurchase.Rows(i).Cells(8).Value = O_Qty
    '            DGPurchase.Rows(i).Cells(9).Value = (P_Qty * P_size) + O_Qty

    '            DGPurchase.Rows(i).Cells(10).Value = DataGridView2.Rows(i).Cells(7).Value.ToString
    '            Dim B_Prc As Double = ChangeNumber(DataGridView2.Rows(i).Cells(8).Value.ToString)

    '            Dim S_PrcI As Double = ChangeNumber(DataGridView2.Rows(i).Cells(9).Value.ToString)
    '            Dim S_PrcII As Double = ChangeNumber(DataGridView2.Rows(i).Cells(10).Value.ToString)
    '            Dim S_PrcIII As Double = ChangeNumber(DataGridView2.Rows(i).Cells(11).Value.ToString)
    '            Dim S_PrcIV As Double = ChangeNumber(DataGridView2.Rows(i).Cells(12).Value.ToString)

    '            Dim Pk_PrcI As Double = ChangeNumber(DataGridView2.Rows(i).Cells(13).Value.ToString)
    '            Dim Pk_PrcII As Double = ChangeNumber(DataGridView2.Rows(i).Cells(14).Value.ToString)
    '            Dim Pk_PrcIII As Double = ChangeNumber(DataGridView2.Rows(i).Cells(15).Value.ToString)
    '            Dim Pk_PrcIV As Double = ChangeNumber(DataGridView2.Rows(i).Cells(16).Value.ToString)

    '            Dim Rdr As Double = ChangeNumber(DataGridView2.Rows(i).Cells(17).Value.ToString)

    '            DGPurchase.Rows(i).Cells(11).Value = B_Prc
    '            DGPurchase.Rows(i).Cells(12).Value = 0
    '            DGPurchase.Rows(i).Cells(13).Value = 0
    '            DGPurchase.Rows(i).Cells(14).Value = B_Prc

    '            DGPurchase.Rows(i).Cells(15).Value = S_PrcI
    '            DGPurchase.Rows(i).Cells(16).Value = S_PrcII
    '            DGPurchase.Rows(i).Cells(17).Value = S_PrcIII
    '            DGPurchase.Rows(i).Cells(18).Value = S_PrcIV

    '            DGPurchase.Rows(i).Cells(19).Value = Rdr
    '            DGPurchase.Rows(i).Cells(20).Value = "" ' TxtSeller.Text
    '            DGPurchase.Rows(i).Cells(21).Value = TimeOfDay()
    '            DGPurchase.Rows(i).Cells(22).Value = CboStation.Text
    '            DGPurchase.Rows(i).Cells(23).Value = DataGridView2.Rows(i).Cells(18).Value.ToString
    '            DGPurchase.Rows(i).Cells(24).Value = 0
    '            Dim Chk_UID As Integer = GetString_to_ID("Select AID From TblU_Name Where U_Name = N'" & DataGridView2.Rows(i).Cells(7).Value.ToString & "'")
    '            If Chk_UID = 0 Then
    '                Add_Unit(DataGridView2.Rows(i).Cells(7).Value.ToString)
    '                DGPurchase.Rows(i).Cells(25).Value = GetString_to_ID("Select Top(1) Max(AID) As UAID From TblU_Name")
    '            Else
    '                DGPurchase.Rows(i).Cells(25).Value = Chk_UID
    '            End If
    '            DGPurchase.Rows(i).Cells(26).Value = Pk_PrcI
    '            DGPurchase.Rows(i).Cells(27).Value = Pk_PrcII
    '            DGPurchase.Rows(i).Cells(28).Value = Pk_PrcIII
    '            DGPurchase.Rows(i).Cells(29).Value = Pk_PrcIV

    '            DGPurchase.Rows(i).Cells(30).Value = 0
    '            DGPurchase.Rows(i).Cells(31).Value = 0
    '            DGPurchase.Rows(i).Cells(32).Value = 0
    '            DGPurchase.Rows(i).Cells(33).Value = 0

    '        Else
    '            For j As Integer = 0 To DataGridView2.RowCount - 2
    '                DataGridView2.Rows.RemoveAt(0)
    '            Next
    '            Try
    '                DGPurchase.Rows.Clear()
    '                DataGridView2.DataSource = Nothing
    '            Catch ex As Exception

    '            End Try
    '            MsgBox("Wrong Format at Row No. " & i)
    '            Exit Sub
    '        End If
    '    Next
    '    DataGridView2.DataSource = Nothing

    '    UC_P2.dt_Src.Rows.Add(New Object() {UC_P2.dt_Src.Rows.Count + 1, txtBCode.Text.Trim, cboItemName.Text,
    '               CboItCatgII.Text, Rdr, cboUnitII.Text, BPrice, BDisPer, BDis, 0, SPrice1, 0, SPrice2, 0, SPrice3, 0, SPrice4, Qty, "", LoginStore,
    '              Spk1, Spk2, Spk3, Spk4, pSize, CrStd, (BPrice - BDis) * Qty})

    'End Sub
End Class
