Imports System.Data.SQLite

Public Class UCIOOut
    Dim UC_IOIn As UCOthIn = New UCOthIn
    Dim UC_IOOut As UCOthOut = New UCOthOut
    Dim UC_Fix As UCFix = New UCFix
    Public Shared U As UCIOOut
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        btnOut.BackColor = N_Clr
        btnOut.ForeColor = N_Clr

        btnFix.BackColor = N_Clr
        btnFix.ForeColor = N_Clr

        btnIn.BackColor = N_Clr
        btnIn.ForeColor = N_Clr
    End Sub
    Public Sub LoadIni()

        'Try
        '    Dim DD As Integer = Sup_Table.Rows.Count
        'Catch ex As Exception
        '    Get_Supllier()
        'End Try

        If Sup_Table.Rows.Count = 0 Then
            Get_Supllier()
        End If
        UC_IOOut.cboSName.DataSource = Sup_Table
        UC_IOOut.cboSName.DisplayMember = "SName"

        FrmFindOutAmt.cboSup.DataSource = Sup_Table
        FrmFindOutAmt.cboSup.DisplayMember = "SName"

        'Try
        '    Dim DD As Integer = AboutOut_Table.Rows.Count
        'Catch ex As Exception
        '    Get_AboutTitleOut()
        'End Try
        If AboutOut_Table.Rows.Count = 0 Then
            Get_AboutTitleOut()
        End If
        UC_IOOut.cboOAbt.DataSource = AboutOut_Table
        UC_IOOut.cboOAbt.DisplayMember = "Abt"

        'Try
        '    Dim DD As Integer = About_Table.Rows.Count
        'Catch ex As Exception
        '    Get_AboutTitle()
        'End Try
        If About_Table.Rows.Count = 0 Then
            Get_AboutTitle()
        End If
        'UC_IOIn.cboOAbt.DataSource = AboutOut_Table
        'UC_IOIn.cboOAbt.DisplayMember = "Abt"

        FrmInEditAmt.CboAbt.DataSource = About_Table
        FrmInEditAmt.CboAbt.DisplayMember = "Abt"

        FrmOutEditAmt.CboAbt.DataSource = AboutOut_Table
        FrmOutEditAmt.CboAbt.DisplayMember = "Abt"
    End Sub

    Private Sub UCIOOut_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Private Sub btnOut_Click(sender As Object, e As EventArgs) Handles btnOut.Click
        Form1.UCFormPanel(UC_IOOut, Form1.Panel_Main)
        InClr()
        'LoadIni()
        UC_IOOut.LoadIni()
        UC_IOOut.IniClr()

        btnOut.BackColor = Sl_Clr
        btnOut.ForeColor = Sl_Clr
        UC_IOOut.DoSle = "Supplier"

        UC_IOOut.btnSup.BackColor = Sl_ClrM
        UC_IOOut.btnSup.ForeColor = Color.White

        UC_IOOut.txtClrs()
    End Sub
    'Private Sub AllCust()
    '    Dim da As SQLiteDataAdapter
    '    Dim ds As New DataSet
    '    da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
    '    ds = New DataSet()
    '    da.Fill(ds, "A")
    '    Dim R As DataRow = ds.Tables("A").NewRow
    '    R("CName") = ""
    '    ds.Tables("A").Rows.InsertAt(R, 0)

    '    UC_IOIn.cboName.DataSource = ds.Tables("A")
    '    UC_IOIn.cboName.DisplayMember = "CName"
    'End Sub
    Private Sub btnIn_Click(sender As Object, e As EventArgs) Handles btnIn.Click
        Form1.UCFormPanel(UC_IOIn, Form1.Panel_Main)
        InClr()
        'LoadIni()
        UC_IOIn.LoadIni()
        UC_IOIn.IniClr()

        btnIn.BackColor = Sl_Clr
        btnIn.ForeColor = Sl_Clr
        UC_IOIn.DoSle = "Customer"

        UC_IOIn.btnCust.BackColor = Sl_ClrM
        UC_IOIn.btnCust.ForeColor = Color.White

        FrmFindInAmt.cboCust.DataSource = Cust_Table
        FrmFindInAmt.cboCust.DisplayMember = "CName"
        UC_IOIn.txtDis.Text = "0"
        UC_IOIn.txtDis.Enabled = True
    End Sub

    Private Sub btnFix_Click(sender As Object, e As EventArgs) Handles btnFix.Click
        Form1.UCFormPanel(UC_Fix, Form1.Panel_Main)
        InClr()
        'LoadIni()
        UC_Fix.LoadIni()

        btnFix.BackColor = Sl_Clr
        btnFix.ForeColor = Sl_Clr
    End Sub
End Class
