Imports System.Data.SQLite
Public Class UCRtnOut
    Dim UC_Edit As UCRtnEdit = New UCRtnEdit
    Dim UC_PRtn As UCPRtn = New UCPRtn
    Dim UC_SRtn As UCSRtn = New UCSRtn
    Dim UC_RRcd As UCRtnRcd = New UCRtnRcd
    Public Shared U As UCRtnOut
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        btnPRtn.BackColor = N_Clr
        btnPRtn.ForeColor = N_Clr

        btnRtnRcd.BackColor = N_Clr
        btnRtnRcd.ForeColor = N_Clr

        btnEdit.BackColor = N_Clr
        btnEdit.ForeColor = N_Clr

        btnSRtn.BackColor = N_Clr
        btnSRtn.ForeColor = N_Clr
    End Sub
    Private Sub LoadCatg()
        'Select Catg,UName From TblStock  group by Catg,UName
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select Catg From TblStock Group By Catg", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmEditStock.CboItCatg.DataSource = ds.Tables("A")
        FrmEditStock.CboItCatg.DisplayMember = "Catg"
    End Sub
    Private Sub LoadUnit()
        'Select Catg,UName From TblStock  group by Catg,UName
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select UName From TblStock Group By UName", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmEditStock.cboUnit.DataSource = ds.Tables("A")
        FrmEditStock.cboUnit.DisplayMember = "UName"
    End Sub

    'Private Sub LoadIni()
    '    FrmEditStock.CboItCatg.Items.Clear()
    '    Dim CatgKey = Lite_Stock_Table.AsEnumerable().GroupBy(Function(row) row.Field(Of String)("Catg"))
    '    For Each grp In CatgKey
    '        FrmEditStock.CboItCatg.Items.Add(grp.Key)
    '    Next
    '    FrmEditStock.cboUnit.Items.Clear()
    '    Dim UnitKey = Lite_Stock_Table.AsEnumerable().GroupBy(Function(row) row.Field(Of String)("UName"))
    '    For Each Ugp In UnitKey
    '        FrmEditStock.cboUnit.Items.Add(Ugp.Key)
    '    Next
    'End Sub
    Private Sub UCRtnOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadUnit()
        LoadCatg()
    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        InClr()
        btnEdit.BackColor = Sl_Clr
        btnEdit.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Edit, Form1.Panel_Main)
        UC_Edit.LoadIni()
    End Sub

    Private Sub btnPRtn_Click(sender As Object, e As EventArgs) Handles btnSRtn.Click
        InClr()
        btnSRtn.BackColor = Sl_Clr
        btnSRtn.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_SRtn, Form1.Panel_Main)
        UC_SRtn.LoadIni()
    End Sub

    Private Sub btnSRtn_Click(sender As Object, e As EventArgs) Handles btnPRtn.Click
        InClr()
        btnPRtn.BackColor = Sl_Clr
        btnPRtn.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_PRtn, Form1.Panel_Main)
        UC_PRtn.LoadIni()
    End Sub

    Private Sub btnRtnRcd_Click(sender As Object, e As EventArgs) Handles btnRtnRcd.Click
        InClr()
        btnRtnRcd.BackColor = Sl_Clr
        btnRtnRcd.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_RRcd, Form1.Panel_Main)
        UC_RRcd.LoadIni()
    End Sub


End Class
