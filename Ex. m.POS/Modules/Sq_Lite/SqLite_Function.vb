Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Windows.Input

Module SqLite_Function
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)

    Dim UC_Shop As UCShop = New UCShop
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut
    Dim UC_RtnRcd As UCRtnRcd = New UCRtnRcd
    Dim UC_RptBalance As UCRptBalance = New UCRptBalance
    Public Store_Table As DataTable = Nothing
    Public Store_AccLogin As String = ""
    Public Store_TableForTransfer As DataTable = Nothing
    Dim UC_Pur As UC_P2 = New UC_P2
    Public Function Get_DeliOff() As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            Dim qry As String = "SELECT DName From TblDProfile"
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(qry, conn)
                da.Fill(ds, "E")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
            End If
            dt = ds.Tables("E")
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function Get_DeliManOff(ByVal dName As String) As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            'blDMenProfile (IDNo,MName,PhNo,rKey,Town,DAID
            If SrvCloud = "f" Then
                Dim Dli As String = "(Select Top(1) AID From TblDProfile Where DName = N'" & dName & "')"
                Dim qry As String = "SELECT MName From TblDMenProfile Where DAID =  " & Dli
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(qry, conn)
                da.Fill(ds, "E")
            Else
                Dim Dli As String = "(Select AID From TblDProfile Where DName = '" & dName & "' LIMIT 1)"
                Dim qry As String = "SELECT MName From TblDMenProfile Where DAID =  " & Dli
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
            End If
            dt = ds.Tables("E")
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function Get_DeliManOffAll() As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            'blDMenProfile (IDNo,MName,PhNo,rKey,Town,DAID
            'Dim Dli As String = "(Select AID From TblDProfile Where DName = '" & dName & "' LIMIT 1)"
            Dim qry As String = "SELECT MName From TblDMenProfile"
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(qry, conn)
                da.Fill(ds, "E")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
            End If
            dt = ds.Tables("E")
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function CreateTBL_OffNonRtn(ByVal v1 As String) As Boolean
        Dim cmd As SQLiteCommand
        Try
            cmd = New SQLiteCommand(v1, con_off)
            If con_off.State = ConnectionState.Closed Then con_off.Open()
            cmd.ExecuteNonQuery()
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return True
        Catch ex As Exception
            'MsgBox("SqLite Er. " & ex.Message)
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return False
        End Try
    End Function
    Public Sub StoreTransferLoad()
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select Store From TblStore", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            da.Fill(ds, "A")
        End If

        Dim R_ As DataRow = ds.Tables("A").NewRow
        R_("Store") = ""
        ds.Tables("A").Rows.InsertAt(R_, 0)
        Store_TableForTransfer = ds.Tables("A")
    End Sub
    Public Sub AllStoreLoad()
        If Store_AccLogin = "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter("Select Store From TblStore", conn)
                da.Fill(ds, "A")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
                da.Fill(ds, "A")
            End If

            Dim R As DataRow = ds.Tables("A").NewRow
            R("Store") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            Store_Table = ds.Tables("A")
        Else
            Dim dt_Src As New DataTable()
            dt_Src.Columns.AddRange(New DataColumn() {
              New DataColumn("Store", GetType(String))})
            Dim StDta() As String = Store_AccLogin.Split("£")
            For i As Integer = 0 To StDta.Length - 1
                dt_Src.Rows.Add(StDta(i))
            Next
            Dim R As DataRow = dt_Src.NewRow
            R("Store") = ""
            dt_Src.Rows.InsertAt(R, 0)
            Store_Table = dt_Src
        End If
        StoreTransferLoad()

        FrmCashAccountName.cboStore.DataSource = Store_Table 'ds.Tables("A")
        FrmCashAccountName.cboStore.DisplayMember = "Store"

        FrmFindPVrNo.cboStore.DataSource = Store_Table ' ds.Tables("A")
        FrmFindPVrNo.cboStore.DisplayMember = "Store"

        FrmFindSVrNo.cboStore.DataSource = Store_Table
        FrmFindSVrNo.cboStore.DisplayMember = "Store"
        'Store_Table = Store_Table 'ds.Tables("A")
    End Sub
    Public Sub create_sqlite_database()
        Dim PosDb As String = Application.StartupPath & "\ExPosOffile.db3"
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
            MsgBox("SqLite Er. " & ex.Message)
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
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Public Function GetString_to_ID_off2Val(ByVal v1 As String) As Array
        Dim rtn() As Integer
        ReDim rtn(2)
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                rtn(0) = ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
                rtn(1) = ChangeNumber(ds.Tables("E").Rows(0).Item(1).ToString)
            Else
                rtn(0) = 0
                rtn(1) = 0
            End If
            Return rtn
        Catch ex As Exception
            rtn(0) = 0
            rtn(1) = 0
        End Try
        Return rtn
    End Function
    Public Function GetString_to_Double_off(ByVal v1 As String) As Double
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Public Function GetID_to_String_off(ByVal v1 As String) As String
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ds.Tables("E").Rows(0).Item(0).ToString
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Function GetID_to_Date_off(ByVal v1 As String) As Date
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                If IsDate(ds.Tables("E").Rows(0).Item(0)) Then
                    Return ds.Tables("E").Rows(0).Item(0).ToString
                End If
            Else
                Return ""
            End If
        Catch ex As Exception
        End Try
    End Function
    Public Sub LoadCombox_Off(ByVal v1 As ComboBox, ByVal v2 As String)
        Try
            v1.Items.Clear()
            v1.Items.Add("")
            Dim sqladp As SQLiteDataAdapter = New SQLiteDataAdapter(v2, con_off)
            Dim ds As New DataSet
            sqladp.Fill(ds, "Table")
            Dim Count As Integer = ds.Tables("Table").Rows.Count
            For i As Integer = 0 To Count - 1
                v1.Items.Add(ds.Tables("Table").Rows(i).Item(0).ToString())
            Next
        Catch ex As Exception

        End Try
    End Sub

    Public Sub Get_Customer()

        Try
            'Dim qry As String = "Select AID,CName,PhNo,Address,limitAmt from TblCProfile Where rKey = '" & RegKey & "' Order By AID DESC"
            Dim dt_s As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(qry, conn)
            'da.Fill(ds, "E")
            'dt_s = ds.Tables("E")
            dt_s = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_Customer/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblCProfile", "TblCProfile", dt_s)
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Get_OtherName()
        'TblOProfile (AID,CName,PhNo,Address,isFixed 
        Try
            'Dim qry As String = "Select AID,CName,PhNo,Address,isFixed from TblOProfile Where rKey = '" & RegKey & "' Order By AID DESC"
            Dim dt_s As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(qry, conn)
            'da.Fill(ds, "E")
            'dt_s = ds.Tables("E")
            dt_s = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_OtherName/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblOProfile", "TblOProfile", dt_s)
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Get_Township()
        'TblOProfile (AID,CName,PhNo,Address,isFixed 
        Try
            Dim aid_ As Integer = GetString_to_ID_off("Select Top(1) AID From tbltownship")
            If aid_ = 0 Then
                Dim qry As String = "Select name,dvi_name from tbltownship"
                Dim dt_s As DataTable
                Dim da As SqlDataAdapter
                Dim ds As New DataSet
                da = New SqlDataAdapter(qry, conn)
                da.Fill(ds, "E")
                dt_s = ds.Tables("E")
                'dt_s = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_OtherName/" & RegKey)
                FillCopy_SqLite_Dt("Delete From tbltownship", "tbltownship", dt_s)
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Get_LogTitle()
        Dim qry As String = "Select DISTINCT Action From TblLog Where  rKey = '" + RegKey + "' and Action <>''"
        Dim dt As DataTable
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter(qry, conn)
        da.Fill(ds, "E")
        dt = ds.Tables("E")
        Dim R As DataRow = dt.NewRow
        R("Action") = ""
        dt.Rows.InsertAt(R, 0)
        LogActionTitle_Table = dt
        'FillCopy_SqLite_Dt("Delete From TbFixedAccess", "TbFixedAccess", dt)
    End Sub
    Public Sub Get_ExpenseTitle()

        'Dim qry As String = "Select DISTINCT Abt,Type From TblBalance Where  rKey = '" + RegKey + "'" ' "' and " & ftr
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_ExpenseTitle/" & RegKey)
        Dim R As DataRow = dt.NewRow
        R("Abt") = ""
        dt.Rows.InsertAt(R, 0)
        ExpenseTitle_Table = dt
        FillCopy_SqLite_Dt("Delete From TblTitle", "TblTitle", dt)
    End Sub

    Public Sub Get_CashFlowTitle()

        Dim qry As String = "Select DISTINCT Description,Type From TblCashBookSummary Where  rKey = '" + RegKey + "' and (Type = 'Inflow' Or Type = 'Outflow') and (CF_InAmt > 0 or CF_OutAmt >0)"
        Dim dt As DataTable
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter(qry, conn)
        da.Fill(ds, "E")
        dt = ds.Tables("E")
        'dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_ExpenseTitle/" & RegKey)
        Dim R As DataRow = dt.NewRow
        R("Description") = ""
        dt.Rows.InsertAt(R, 0)
        CashFlowTitle_Table = dt
        FillCopy_SqLite_Dt("Delete From TblCfTitle", "TblCfTitle", dt)
    End Sub
    'Public Sub ReLoad_SaleUnit()
    '    Dim Qry_SUnit As String = "http://" & SrvIPAddress & ":8090/api/RptPro/getSaleUnit/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
    '    FillCopy_SqLite_JsonAsp("TblSaleUnit", Qry_SUnit)
    'End Sub
    Public Sub FillCopy_SqLite_Dt(ByVal sLiteQry As String, ByVal tname As String, ByVal dt As DataTable)
        If CreateTBL_Off(sLiteQry) = True Then
            Try
                If dt.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    Dim Ins_1 As String = "Insert Into " & tname & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                End If
                            End With
                        Next
                        If k = dt.Rows.Count - 1 Then
                            Add_Dta = Add_Dta & ");"
                        Else
                            Add_Dta = Add_Dta & "),"
                        End If
                        Ins_1 = Ins_1 & Add_Dta
                    Next
                    CreateTBL_Off(Ins_1)
                End If

            Catch Ex As Exception
                MsgBox("Copy " & tname & " Data to offline datebase error, Error Details: " & Ex.Message)
            End Try
        End If
        'End If
    End Sub
    Public Sub Get_SupplierCloudToOff()
        Try
            'Dim qry As String = "SELECT  AID,SName,PhNo,Address,Town,isConsign,Division From TblSProfile Where  rKey = '" + RegKey + "'"
            Dim dt As DataTable
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(qry, conn)
            'da.Fill(ds, "E")
            'dt = ds.Tables("E")
            dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_SupplierCloudToOff/" & RegKey)
            Dim R As DataRow = dt.NewRow
            FillCopy_SqLite_Dt("Delete From TblSProfile", "TblSProfile", dt)
        Catch ex As Exception

        End Try
    End Sub
    'TblCA_Account AID,CA_AID,Account,isBank,rKey

    Public Sub Get_CA_Account()
        'Dim qry As String = "Select AID,CA_AID,Account,isBank From TblCA_Account Where  rKey = '" + RegKey + "'"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CA_Account/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblCA_Account", "TblCA_Account", dt)
    End Sub
    '        'CashAccount From TblCashAccount
    Public Sub Get_CashAccount()
        'Dim qry As String = "Select AID,Store,CashAccount From TblCashAccount Where  rKey = '" + RegKey + "'"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CashAccount/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblCashAccount", "TblCashAccount", dt)
    End Sub
    Public Sub Get_StaffName()
        'Dim qry As String = "Select DISTINCT Staff From TblSale Where  rKey = '" + RegKey + "' and Staff <>''"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")

        ''Dim R As DataRow = dt.NewRow
        ''R("Staff") = ""
        ''dt.Rows.InsertAt(R, 0)
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_StaffName/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblStaff", "TblStaff", dt)
    End Sub
    Public Function Get_BankCADataTable(ByVal isBank As Integer, ByVal CashAccount As String, ByVal isIncludeCash As Boolean) As DataTable
        Try
            Dim k_ As String = " and isBank = '" & isBank & "'"
            Dim k_lite As String = " Where isBank = '" & isBank & "' and"
            If isIncludeCash Then
                k_ = ""
                k_lite = " Where "
            End If
            Dim dt As DataTable
            Dim ds As New DataSet
            If SrvCloud = "f" Then
                Dim str As String = " and CA_AID = (Select Top(1) AID From TblCashAccount Where CashAccount = N'" & CashAccount & "' and rKey ='" & RegKey & "')"
                Dim qry As String = "SELECT Account From TblCA_Account Where rKey = '" + RegKey + "'" & k_ & str
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(qry, conn)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else
                Dim str As String = " CA_AID = (Select AID From TblCashAccount Where CashAccount = '" & CashAccount & "' LIMIT 1)"
                Dim qry As String = "SELECT Account From TblCA_Account " & k_lite & str
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            End If
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function Get_CashAccountDataTable(ByVal Store As String) As DataTable
        Try
            'TblCashAccount        TOP (200) AID, Store, CashAccount, rKey
            'TblCA_Account AID, CA_AID, Account, isBank, rKey
            Dim st As String = ""
            Dim st_off As String = ""
            If Store <> "" Then
                st = " and Store = N'" & Store & "'"
                st_off = " where Store = '" & Store & "'"
            End If
            Dim dt As DataTable
            Dim ds As New DataSet
            If SrvCloud = "f" Then
                Dim qry As String = "SELECT CashAccount From TblCashAccount Where rKey = '" + RegKey + "'" & st
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(qry, conn)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else

                Dim qry As String = "SELECT CashAccount From TblCashAccount " & st_off
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            End If
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function Get_CustomerDataTable() As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            If SrvCloud = "f" Then
                Dim qry As String = "Select CName From TblCProfile"
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(qry, conn)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            End If
            Return dt

        Catch ex As Exception
            Return Nothing
        End Try

    End Function

    'Public Function Get_SupplierDataTable() As DataTable
    '    Try
    '        Dim dt As DataTable
    '        Dim ds As New DataSet
    '        If SrvCloud = "f" Then
    '            Dim qry As String = "Select SName From TblSProfile"
    '            Dim da As SqlDataAdapter
    '            da = New SqlDataAdapter(qry, conn)
    '            da.Fill(ds, "E")
    '            dt = ds.Tables("E")
    '        Else
    '            Dim da As SQLiteDataAdapter
    '            da = New SQLiteDataAdapter("Select SName From TblSProfile", con_off)
    '            da.Fill(ds, "E")
    '            dt = ds.Tables("E")
    '        End If
    '        Return dt

    '    Catch ex As Exception
    '        Return Nothing
    '    End Try

    'End Function
    Public Function Get_SuppliterDataTable() As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            ds = New DataSet()
            If SrvCloud = "f" Then
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter("Select  SName From TblSProfile Order By SName", conn)
                da.Fill(ds, "A")
            Else
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select  SName From TblSProfile Order By SName", con_off)
                da.Fill(ds, "A")
            End If
            dt = ds.Tables("A")
            Dim R As DataRow = ds.Tables("A").NewRow
            R("SName") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            Return dt

        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Sub FillCopy_SqLite_JsonAsp(ByVal TblName As String, ByVal Qry As String)
        If CreateTBL_Off("Delete From " & TblName) = True Then
            Try
                Dim dt As DataTable = Api_DtTable(Qry)
                If dt.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                End If
                            End With
                        Next
                        If k = dt.Rows.Count - 1 Then
                            Add_Dta = Add_Dta & ");"
                        Else
                            Add_Dta = Add_Dta & "),"
                        End If
                        Ins_1 = Ins_1 & Add_Dta
                    Next
                    CreateTBL_Off(Ins_1)
                End If

            Catch Ex As Exception
                MsgBox("Copy " & TblName & " Data to offline datebase error, Error Details: " & Ex.Message)
            End Try
        End If
        'End If
    End Sub
    Public Sub FillCopy_SqLite_FromDtTable(ByVal TblName As String, ByVal dt As DataTable)
        If CreateTBL_Off("Delete From " & TblName) = True Then
            Try
                'Dim dt As DataTable = Api_DtTable(Qry)
                If dt.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 3
                    For i As Integer = 1 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 1 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                End If
                            End With
                        Next
                        If k = dt.Rows.Count - 1 Then
                            Add_Dta = Add_Dta & ");"
                        Else
                            Add_Dta = Add_Dta & "),"
                        End If
                        Ins_1 = Ins_1 & Add_Dta
                    Next
                    CreateTBL_Off(Ins_1)
                End If

            Catch Ex As Exception
                MsgBox("Copy " & TblName & " Data to offline datebase error, Error Details: " & Ex.Message)
            End Try
        End If
        'End If
    End Sub
    Public Function loadPermission_off(ByVal UName As String, ByVal Pwd As String) As Integer
        Try
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            Dim Sq_ As String = "Select AID,ps_EdSale  from TblLogin Where UserName = '" & UName & "'  and PWD = '" & Pwd & "'"
            da = New SQLiteDataAdapter(Sq_, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows().Count > 0 Then
                ps_edSale = ChangeNumber(ds.Tables("E").Rows(0).Item("ps_EdSale").ToString)  'dt.Rows(0).Item("ps_EdSale")
                Return ds.Tables("E").Rows(0).Item("AID")
            Else
                ps_edSale = 0
                Return 0
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return 0
        End Try
    End Function
    'New Adding
    Public Sub Get_CloudCatg()
        'Dim qry As String = "Select DISTINCT Catg From TblStock  Where  rKey = '" + RegKey + "' and Catg <>'' and Catg IS NOT NULL" '
        '"Select DISTINCT Staff From TblSale Where  rKey = '" + RegKey + "' and Staff <>''"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudCatg/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblCatg", "TblCatg", dt)
    End Sub
    Public Sub Get_CloudSubCatg()
        'Dim qry As String = "Select DISTINCT SubCatg From TblStock  Where  rKey = '" + RegKey + "' and SubCatg <>'' and SubCatg IS NOT NULL" '
        '"Select DISTINCT Staff From TblSale Where  rKey = '" + RegKey + "' and Staff <>''"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudSubCatg/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblSubCatg", "TblSubCatg", dt)
    End Sub
    Public Sub Get_CloudBrdnName()
        'Dim qry As String = "Select DISTINCT BrdnName From TblStock  Where  rKey = '" + RegKey + "' and BrdnName <>'' and BrdnName IS NOT NULL" '
        '"Select DISTINCT Staff From TblSale Where  rKey = '" + RegKey + "' and Staff <>''"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudBrdnName/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblBrdnName", "TblBrdnName", dt)
    End Sub
    Public Sub Get_CloudPUnit()
        'Dim qry As String = "Select DISTINCT UName From TblStock  Where  rKey = '" + RegKey + "' and UName <>'' and UName IS NOT NULL" '
        '"Select DISTINCT Staff From TblSale Where  rKey = '" + RegKey + "' and Staff <>''"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudPUnit/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblUnit", "TblUnit", dt)
    End Sub
    'New ################
    Public Sub Get_CloudTblLogin()
        'Dim qry As String = "Select AID,UserName,PWD,ps_EdSale From TblLogin Where rKey = '" + RegKey + "'"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudTblLogin/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblLogin", "TblLogin", dt)
    End Sub
    Public Sub Get_CloudTblAccount()
        'Dim qry As String = "Select AID,UserName,Pwd,RegPhNo1,RegPhNo2,PrttStore as LoginType From TblAccount Where rKey = '" + RegKey + "'"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudTblAccount/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblAccount", "TblAccount", dt)
    End Sub
    Public Sub Get_CloudTblStore()
        'Dim qry As String = "Select AID,Store,StoreStd,StoreDate,StartVrNo,StartNum from TblStore As S Where rKey = '" + RegKey + "'"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudTblStore/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblStore", "TblStore", dt)
    End Sub
    Public Sub Get_CloudTblAppSett()

        'Dim qry As String = "Select Currency,NumSale,St_SaleInDis,St_SalePPrice,St_StockQtyNoSale," &
        '    "St_StockAdj,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate,St_SaleFocUsed," &
        '    "St_TaxInclude,get_TaxPer from TblAppSett As S Where rKey = '" + RegKey + "'"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudTblAppSett/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblAppSett", "TblAppSett", dt)
    End Sub
    Public Sub Get_CloudTblServices()
        'Dim qry As String = "Select SName,Max(UName) As UName,Max(Price) as Price From TblServices Where rKey = '" + RegKey + "' Group By SName"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudTblServices/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblServices", "TblServices", dt)
    End Sub
    Public Sub Get_CloudTblCurrency()
        'Dim qry As String = "Select Top(1) AID,Amt From TblCurrency Where rKey = '" + RegKey + "' Order By AID DESC"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudTblCurrency/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblCurrency", "TblCurrency", dt)
    End Sub
    Public Sub Get_CloudTblSaleUnit()
        'Dim qry As String = "Select pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty From TblSaleUnit Where rKey = '" + RegKey + "'"
        Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        dt = Api_DtTable("http://150.95.89.109:8090/api/Splesh/Get_CloudTblSaleUnit/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblSaleUnit", "TblSaleUnit", dt)
    End Sub
End Module
