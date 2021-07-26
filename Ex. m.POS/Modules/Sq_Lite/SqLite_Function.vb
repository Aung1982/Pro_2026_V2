'Imports Mono.Data.Sqlite
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Imports Z.BulkOperations

Module SqLite_Function
    Public PosDb As String = Application.StartupPath & "\ExPosOffile.db3"
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)

    Dim UC_Shop As UCShop = New UCShop
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut
    Dim UC_Fix As UCFix = New UCFix
    Dim UC_RtnRcd As UCRtnRcd = New UCRtnRcd
    Dim UC_RptBalance As UCRptBalance = New UCRptBalance
    Dim UC_RptInOut As UCRptInOut = New UCRptInOut
    Dim UC_RptPS As UCRpt_PS = New UCRpt_PS

    Dim UC_IOIn As UCOthIn = New UCOthIn
    'Dim UC_OthIn As UCOthIn = New UCOthIn
    Public Store_Table As DataTable = Nothing
    Public Cust_Table As DataTable = Nothing
    Dim UC_Pur As UC_P2 = New UC_P2

    'Public Lite_Stock_Table As DataTable = Nothing

    Public Sub AllLoadCust()
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
        ds = New DataSet()
        da.Fill(ds, "E")
        Dim R As DataRow = ds.Tables("E").NewRow
        R("CName") = ""
        ds.Tables("E").Rows.InsertAt(R, 0)

        FrmSaleCustomer.cboCust.DataSource = ds.Tables("E")
        FrmSaleCustomer.cboCust.DisplayMember = "CName"

        FrmFindInAmt.cboCust.DataSource = ds.Tables("E")
        FrmFindInAmt.cboCust.DisplayMember = "CName"

        'UC_OthIn.cboName.DataSource = ds.Tables("E")
        'UC_OthIn.cboName.DisplayMember = "CName"
        Cust_Table = ds.Tables("E")
        'FrmSaleCustomer.cboCust.DataSource = ds.Tables("E")
        'FrmSaleCustomer.cboCust.DisplayMember = "CName"
    End Sub
    Public Sub AllStoreLoad()
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Store") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)

        FrmFindInAmt.cboStation.DataSource = ds.Tables("A")
        FrmFindInAmt.cboStation.DisplayMember = "Store"

        FrmFindOutAmt.cboStation.DataSource = ds.Tables("A")
        FrmFindOutAmt.cboStation.DisplayMember = "Store"

        frmFindFix.cboStation.DataSource = ds.Tables("A")
        frmFindFix.cboStation.DisplayMember = "Store"

        FrmInEditAmt.cboStation.DataSource = ds.Tables("A")
        FrmInEditAmt.cboStation.DisplayMember = "Store"

        FrmOutEditAmt.cboStation.DataSource = ds.Tables("A")
        FrmOutEditAmt.cboStation.DisplayMember = "Store"

        Store_Table = ds.Tables("A")
    End Sub
    Public Sub create_sqlite_database()
        If Not My.Computer.FileSystem.FileExists(PosDb) Then
            Try
                ' Create the SQLite database
                SQLiteConnection.CreateFile(PosDb)
                '  MessageBox.Show("Database Created...")
            Catch ex As Exception
                MessageBox.Show("Database Created Failed...")
            End Try
        End If
    End Sub

    Public Function CreateTBL_Off(ByVal v1 As String) As Boolean
        Dim cmd As SQLiteCommand
        Try
            cmd = New SQLiteCommand(v1, con_off)
            If con_off.State = ConnectionState.Closed Then con_off.Open()
            cmd.ExecuteNonQuery()
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return True
        Catch ex As Exception
            MsgBox("update Er. " & ex.Message)
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return False
        End Try
    End Function
    Public Function Chk_Db_Off(ByVal v1 As String) As Boolean
        Try
            Dim sqladp As SQLiteDataAdapter = New SQLiteDataAdapter(v1, con_off)
            Dim ds As New DataSet
            sqladp.Fill(ds, "Table")
            If ds.Tables("Table").Rows.Count > 0 Then
                Return True
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Sub LoadComboxAID_off(ByVal v1 As ComboBox, ByVal v2 As String)
        v1.Items.Clear()
        v1.Items.Add("")
        Dim sqladp As SQLiteDataAdapter = New SQLiteDataAdapter(v2, con_off)
        Dim ds As New DataSet
        sqladp.Fill(ds, "Table")
        Dim Count As Integer = ds.Tables("Table").Rows.Count
        For i As Integer = 0 To Count - 1
            v1.Items.Add(ds.Tables("Table").Rows(i).Item(0).ToString())
        Next
    End Sub
    Public Function GetString_to_ID_off(ByVal v1 As String) As Integer
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(v1, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
        Else
            Return 0
        End If
    End Function
    Public Function GetString_to_Double_off(ByVal v1 As String) As Double
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(v1, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
        Else
            Return 0
        End If
    End Function
    Public Function GetID_to_String_off(ByVal v1 As String) As String
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(v1, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Return ds.Tables("E").Rows(0).Item(0).ToString
        Else
            Return ""
        End If
    End Function
    Public Sub LoadCombox_Off(ByVal v1 As ComboBox, ByVal v2 As String)
        'conn.ConnectionString = ""
        v1.Items.Clear()
        v1.Items.Add("")
        Dim sqladp As SQLiteDataAdapter = New SQLiteDataAdapter(v2, con_off)
        Dim ds As New DataSet
        sqladp.Fill(ds, "Table")
        Dim Count As Integer = ds.Tables("Table").Rows.Count
        For i As Integer = 0 To Count - 1
            v1.Items.Add(ds.Tables("Table").Rows(i).Item(0).ToString())
        Next
    End Sub

    Public Sub Get_Services()
        Dim Qry_Srv As String = "Select SName,Max(UName) As UName,Max(Price) as Price From TblServices As S Where rKey = '" & RegKey & "' Group By SName"
        FillCopy_SqLite("TblServices", Qry_Srv)
    End Sub

    Public Sub Get_Customer()
        Dim Q1 As String = "((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" & RegKey & "' Group By D.CID),0) + S.OAmt) "
        Q1 = Q1 & " - ISNULL((Select Sum(InAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Balance"
        Dim Qry_Cust As String = "Select AID,CName,PhNo,Address,OAmt," & Q1 & " from TblCProfile As S Where rKey = '" & RegKey & "' Order By AID DESC"
        FillCopy_SqLite("TblCProfile", Qry_Cust)
    End Sub

    Public Sub FillCopy_SqLite(ByVal TblName As String, ByVal Qry As String)
        If CreateTBL_Off("Delete From " & TblName) = True Then
            Try
                Dim da As SqlDataAdapter
                Dim ds As New DataSet
                da = New SqlDataAdapter(Qry, conn)
                da.Fill(ds, "E")
                Dim val = New BulkOperation(con_off)
                If con_off.State = ConnectionState.Closed Then con_off.Open()
                val.DestinationTableName = TblName ' "TblStore"
                val.AutoMapOutputIdentity = True
                val.BulkInsert(ds.Tables("E"))
                If con_off.State = ConnectionState.Open Then con_off.Close()

            Catch ex As Exception
                MsgBox("Copy " & TblName & " Data to offline datebase, Error!")
            End Try
        End If
    End Sub
    'Select Catg,UName From TblStock  group by Catg,UName
    'Public Sub QLite_Stock_Table()
    '    Try
    '        Dim da As SQLiteDataAdapter
    '        Dim ds As New DataSet
    '        Dim QQ As String = "Barcode,StockName,Catg,Qty,Reorder,UName,Store,ISNULL(PackSize,0) As PackSize,CrStd,"
    '        QQ = QQ & "ISNULL(SPrice1,0) As SPrice1,ISNULL(SPrice2,0) As SPrice2,ISNULL(SPrice3,0) As SPrice3,ISNULL(SPrice4,0) As SPrice4,"
    '        QQ = QQ & "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,"
    '        QQ = QQ & "ISNULL(FSPrice1,0) As FSPrice1,ISNULL(FSPrice2,0) As FSPrice2,ISNULL(FSPrice3,0) As FSPrice3,ISNULL(FSPrice4,0) As FSPrice4,"
    '        QQ = QQ & "ISNULL(PkSale1,0) As PkSale1,ISNULL(PkSale2,0) As PkSale2,ISNULL(PkSale3,0) As PkSale3,ISNULL(PkSale4,0) As PkSale4,"
    '        QQ = QQ & "ISNULL(FPkSale1,0) As FPkSale1,ISNULL(FPkSale2,0) As FPkSale2,ISNULL(FPkSale3,0) As FPkSale3,ISNULL(FPkSale4,0) As FPkSale4,"
    '        QQ = QQ & "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" & RegKey & "' Order By AID DESC),0) As Price,"
    '        QQ = QQ & "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" & RegKey & "'  Order By AID DESC),0) As FPrice,"
    '        QQ = QQ & "ISNULL(DSP1,0) As DSP1,ISNULL(DSP2,0) As DSP2,ISNULL(DSP3,0) As DSP3,ISNULL(DSP4,0) As DSP4"
    '        Dim Qry As String = "Select " & QQ & " From TblStock"
    '        da = New SQLiteDataAdapter(Qry, con_off)
    '        da.Fill(ds, "E")
    '        Lite_Stock_Table = ds.Tables("E")
    '    Catch ex As Exception
    '    End Try
    'End Sub
End Module
