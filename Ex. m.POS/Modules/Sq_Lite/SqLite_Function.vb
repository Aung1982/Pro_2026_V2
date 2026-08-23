Imports System.ComponentModel
Imports System.Data.SQLite
Imports System.Text
Imports Newtonsoft.Json.Linq

Module SqLite_Function
    Private ReadOnly _unitConversionV2SyncLock As New Threading.SemaphoreSlim(1, 1)
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)
    Dim UC_Shop As UCShop = New UCShop
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut
    Public Store_Table As DataTable = Nothing
    Public Store_Table_with_All As DataTable = Nothing
    Public Store_AccLogin As String = ""
    Public CAccount_AccLogin As String = ""
    Public Store_TableForTransfer As DataTable = Nothing
    Dim UC_Pur As UCPurchase = New UCPurchase
    Public Function Get_DeliOff() As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            Dim qry As String = "SELECT DName From TblDProfile"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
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
            Dim Dli As String = "(Select AID From TblDProfile Where DName = '" & dName & "' LIMIT 1)"
            Dim qry As String = "SELECT MName From TblDMenProfile Where DAID =  " & Dli
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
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
            Dim qry As String = "SELECT MName From TblDMenProfile"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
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
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
        da.Fill(ds, "A")
        Dim R_ As DataRow = ds.Tables("A").NewRow
        R_("Store") = ""
        ds.Tables("A").Rows.InsertAt(R_, 0)
        Store_TableForTransfer = ds.Tables("A")
        'Store_TableForTransfer.Rows.Remove()
    End Sub
    Public Sub AllStoreLoad()
        If Store_AccLogin = "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            da.Fill(ds, "A")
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
        StoreLoadWithAll()
        FrmCashAccountName.cboStore.DataSource = Store_Table 'ds.Tables("A")
        FrmCashAccountName.cboStore.DisplayMember = "Store"
    End Sub
    Public Sub StoreLoadWithAll()
        If Store_AccLogin = "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            da.Fill(ds, "A")
            Dim R As DataRow = ds.Tables("A").NewRow
            R("Store") = "All"
            ds.Tables("A").Rows.InsertAt(R, 0)
            Store_Table_with_All = ds.Tables("A")
        Else
            Dim dt_Src As New DataTable()
            dt_Src.Columns.AddRange(New DataColumn() {
              New DataColumn("Store", GetType(String))})
            Dim StDta() As String = Store_AccLogin.Split("£")
            For i As Integer = 0 To StDta.Length - 1
                dt_Src.Rows.Add(StDta(i))
            Next
            Dim R As DataRow = dt_Src.NewRow
            R("Store") = "All"
            dt_Src.Rows.InsertAt(R, 0)
            Store_Table_with_All = dt_Src
        End If
        'StoreTransferLoad()

    End Sub

    Public Sub create_sqlite_database()
        Dim PosDb As String = Application.StartupPath & "\ExPosOffile.db3"
        If Not My.Computer.FileSystem.FileExists(PosDb) Then
            Try
                SQLiteConnection.CreateFile(PosDb)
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
    Public Function SaveOfflineSale(json As String, ByVal tbl As String) As Boolean
        Try
            Dim jobj As JObject = JObject.Parse(json)

            Dim vno As String = ""
            If jobj("P_Vrlist") IsNot Nothing AndAlso jobj("P_Vrlist").Count() > 3 Then
                vno = jobj("P_Vrlist")(3)("Label").ToString()
            End If

            If String.IsNullOrWhiteSpace(vno) Then
                MsgBox("VrNo မရှိပါ")
                Return False
            End If

            If con_off.State = ConnectionState.Closed Then con_off.Open()

            Using cmd As New SQLiteCommand(
            "INSERT INTO " & tbl & " (IDate,VrNo,SvData) VALUES (@IDate,@VrNo,@SvData)", con_off)

                cmd.Parameters.AddWithValue("@IDate", DateTime.Now.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@VrNo", vno)
                cmd.Parameters.AddWithValue("@SvData", jobj.ToString(Newtonsoft.Json.Formatting.None))

                Dim rows As Integer = cmd.ExecuteNonQuery()

                Return rows > 0
            End Using

        Catch ex As Exception
            MsgBox("SqLite Er. " & ex.Message)
            Return False

        Finally
            If con_off.State = ConnectionState.Open Then con_off.Close()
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
    Public Function GetString_to_ID_off3Val(ByVal v1 As String) As Array
        Dim rtn() As Integer
        ReDim rtn(3)
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                rtn(0) = ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
                rtn(1) = ChangeNumber(ds.Tables("E").Rows(0).Item(1).ToString)
                rtn(2) = ChangeNumber(ds.Tables("E").Rows(0).Item(2).ToString)
            Else
                rtn(0) = 0
                rtn(1) = 0
                rtn(2) = 0
            End If
            Return rtn
        Catch ex As Exception
            rtn(0) = 0
            rtn(1) = 0
            rtn(2) = 0
        End Try
        Return rtn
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
            Return ""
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
            dt_s = Api_DtTable_no_Anyc(HttpPrefix & "/api/Splesh/Get_Customer/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblCProfile", "TblCProfile", dt_s)
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Get_OtherName()
        Try
            Dim dt_s As DataTable
            dt_s = Api_DtTable_no_Anyc(HttpPrefix & "/api/Splesh/Get_OtherName/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblOProfile", "TblOProfile", dt_s)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub Get_Township()
        Try
            Dim aid_ As Integer = GetString_to_ID_off("Select AID From tbltownship LIMIT 1")
            If aid_ = 0 Then
                Dim dt_s As DataTable
                dt_s = Api_DtTable_no_Anyc(HttpPrefix & "/api/Splesh/Get_Township/" & DbName)
                FillCopy_SqLite_Dt("Delete From tbltownship", "tbltownship", dt_s)
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Async Sub Get_LogTitle()
        Try

            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_LogTitle/" & DbName & "/" & RegKey)
            If dt.Rows.Count = 0 Then
                Dim dt_temp As DataTable = New DataTable()
                dt_temp.Columns.AddRange(New DataColumn() {
                  New DataColumn("Action", GetType(String))
                   })
                dt = dt_temp
            End If
            Dim R As DataRow = dt.NewRow
            R("Action") = ""
            dt.Rows.InsertAt(R, 0)
            LogActionTitle_Table = dt
        Catch ex As Exception

        End Try

    End Sub
    Public Sub Get_BS_SaveDate_Table()
        Try
            'Dim qry As String = "Select DISTINCT Action From TblLog Where  rKey = '" + RegKey + "' and Action <>''"
            Dim dt As DataTable
            dt = Api_DtTable_no_Anyc(HttpPrefix & "/api/RptPro/BalanceSheetGet_dt_BgyDate/" & DbName & "/" & RegKey)
            If dt.Rows.Count = 0 Then
                Dim dt_temp As DataTable = New DataTable()
                dt_temp.Columns.AddRange(New DataColumn() {
                  New DataColumn("IDate", GetType(String))
                   })
                dt = dt_temp
            End If
            BS_SaveDate_Table = dt
        Catch ex As Exception

        End Try
        'FillCopy_SqLite_Dt("Delete From TbFixedAccess", "TbFixedAccess", dt)
    End Sub
    Public Sub Set_ExpenseTitle()
        Try
            Dim qry As String = "Select Abt,Type From TblTitle Order By AID" ' "' and " & ftr
            Dim dt As DataTable
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            ExpenseTitle_Table = dt
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Set_CashFlowTitle()
        Try
            Dim qry As String = "Select Description,Type From TblCfTitle Order By AID"
            Dim dt As DataTable
            Dim da As SQLiteDataAdapter
            Dim ds As New DataSet
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            CashFlowTitle_Table = dt
        Catch Ex As Exception

        End Try
    End Sub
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
            Dim dt As DataTable = Api_DtTable_no_Anyc(HttpPrefix & "/api/Splesh/Get_SupplierCloudToOff/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblSProfile", "TblSProfile", dt)
        Catch ex As Exception

        End Try
    End Sub
    Public Async Sub Get_CA_Account()
        Dim dt As DataTable
        dt = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_CA_Account/" & DbName & "/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblCA_Account", "TblCA_Account", dt)
    End Sub
    'CashAccount From TblCashAccount
    Public Async Sub Get_CashAccount()
        Dim dt As DataTable
        dt = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_CashAccount/" & DbName & "/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblCashAccount", "TblCashAccount", dt)
    End Sub
    Public Async Sub Get_StaffName()
        Dim dt As DataTable
        dt = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_StaffName/" & DbName & "/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblStaff", "TblStaff", dt)
    End Sub
    Public Function Get_BankCADataTable(ByVal isBank As Integer, ByVal CashAccount As String, ByVal isIncludeCash As Boolean) As DataTable
        Try
            Dim dt As DataTable
            If CashAccount = "Owner Account" Then
                Dim k_ As String = " and isBank = '" & isBank & "'"
                Dim k_lite As String = " Where isBank = '" & isBank & "' and"
                If isIncludeCash Then
                    k_ = ""
                    k_lite = " Where "
                End If

                Dim ds As New DataSet
                Dim str As String = " CA_AID = (Select AID From TblCashAccount Where CashAccount = '" & CashAccount & "' LIMIT 1)"
                Dim qry As String = "SELECT Account From TblCA_Account " & k_lite & str
                'Dim qry As String = "SELECT Account From TblCA_Account" ' Where Account <> 'CASH'"
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else
                dt = New DataTable
                dt.Columns.Add("Account", GetType(String))
                dt.Rows.Add("CASH")
            End If
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function Get_CashAccountDataTable_M_Transfer(ByVal Store As String) As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            Dim qry As String = "SELECT CashAccount From TblCashAccount where Store = '" & Store & "'"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
            dt = ds.Tables("E")
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function Get_CashAccountDataTable(ByVal Store As String) As DataTable
        Try
            Dim dt As DataTable
            If CAccount_AccLogin = "" Then
                Dim st_off As String = ""
                If Store <> "" Then
                    st_off = " where Store = '" & Store & "'"
                End If
                Dim ds As New DataSet
                Dim qry As String = "SELECT CashAccount From TblCashAccount " & st_off
                Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter(qry, con_off)
                da.Fill(ds, "E")
                dt = ds.Tables("E")
            Else
                dt = New DataTable
                dt.Columns.Add("CashAccount", GetType(String))
                For Each acc_g As String In CAccount_AccLogin.Split("£"c)
                    If acc_g.Trim <> "" Then
                        dt.Rows.Add(acc_g.Trim)
                    End If
                Next
            End If
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function Get_CashAccountDataTable_Filter(ByVal Store As String, ByVal Acc As String) As DataTable
        Try
            Dim dt As New DataTable
            Dim sql As String = "SELECT CashAccount,IFNULL(PaymentAccountId,0) AS PaymentAccountId FROM TblCashAccount WHERE 1=1"
            If Store <> "" Then sql &= " AND Store=@Store"
            'Preserve the legacy permission behavior: an explicit Cash Account permission list wins.
            If CAccount_AccLogin = "" AndAlso isOwnerAccount(Acc) = False Then sql &= " AND CashAccount <> 'Owner Account'"
            sql &= " ORDER BY AID"

            Using cmd As New SQLiteCommand(sql, con_off)
                If Store <> "" Then cmd.Parameters.AddWithValue("@Store", Store)
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            'User permission still filters by the legacy account names, but the returned row keeps the V2 ID.
            If CAccount_AccLogin <> "" Then
                Dim allowed As New System.Collections.Generic.HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                For Each acc_g As String In CAccount_AccLogin.Split("£"c)
                    If acc_g.Trim <> "" Then allowed.Add(acc_g.Trim)
                Next

                Dim filtered As DataTable = dt.Clone()
                For Each r As DataRow In dt.Rows
                    If allowed.Contains(r("CashAccount").ToString().Trim()) Then filtered.ImportRow(r)
                Next
                dt = filtered
            End If
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function Get_LoginCashAccountId_Local(ByVal Store As String, ByVal CashAccount As String) As Integer
        Dim openedHere As Boolean = False
        Try
            If String.IsNullOrWhiteSpace(Store) OrElse String.IsNullOrWhiteSpace(CashAccount) Then Return 0
            Dim ids As New List(Of Integer)
            Const sql As String = "SELECT IFNULL(PaymentAccountId,0) PaymentAccountId FROM TblCashAccount " &
                                  "WHERE UPPER(Store)=UPPER(@Store) AND UPPER(CashAccount)=UPPER(@CashAccount) LIMIT 2"
            Using cmd As New SQLiteCommand(sql, con_off)
                cmd.Parameters.AddWithValue("@Store", Store.Trim())
                cmd.Parameters.AddWithValue("@CashAccount", CashAccount.Trim())
                If con_off.State = ConnectionState.Closed Then
                    con_off.Open()
                    openedHere = True
                End If
                Using rd As SQLiteDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        Dim id As Integer = 0
                        Integer.TryParse(Convert.ToString(rd("PaymentAccountId")), id)
                        If id > 0 Then ids.Add(id)
                    End While
                End Using
            End Using
            If ids.Count = 1 Then Return ids(0)
            Return 0
        Catch
            Return 0
        Finally
            If openedHere AndAlso con_off.State = ConnectionState.Open Then con_off.Close()
        End Try
    End Function
    Public Function Get_SuppliterDataTable() As DataTable
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select  SName From TblSProfile Order By SName", con_off)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
            Dim R As DataRow = ds.Tables("A").NewRow
            R("SName") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            Return dt

        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Async Sub FillCopy_SqLite_JsonAsp(ByVal TblName As String, ByVal Qry As String)
        If CreateTBL_Off("Delete From " & TblName) = True Then
            Try
                Dim dt As DataTable = Await Api_DtTable(Qry)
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

    Public Async Sub Get_CloudPUnit()
        Dim dt As DataTable
        dt = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_CloudPUnit/" & DbName & "/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblUnit", "TblUnit", dt)
    End Sub

    Public Async Sub Get_CloudTblServicesNewAll()
        Try
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/loadDGV_ServiceNewAll/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblServicesNew", "TblServicesNew", dt)
        Catch Ex As Exception

        End Try
    End Sub
    Public Async Sub Get_CloudTblServicesSub()
        Try
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/loadDGV_SubServiceAll/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblServicesSub", "TblServicesSub", dt)
        Catch Ex As Exception

        End Try
    End Sub
    '        'TblExpTitle AID,tName,rKey
    Public Async Sub getExpenseTitle()
        Try
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/getExpenseTitle/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblExpTitle", "TblExpTitle", dt)
        Catch Ex As Exception

        End Try
    End Sub
    Public Async Sub getExpenseSubTitle()
        Try
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/getExpenseSubTitle/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblExpSubTitle", "TblExpSubTitle", dt)
        Catch Ex As Exception

        End Try
    End Sub
    Public Async Sub Get_CloudTblServices2()
        Try
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/loadDGV_Service2/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblServices", "TblServices", dt)
        Catch Ex As Exception

        End Try
    End Sub

    Private Function UnitV2JsonText(ByVal payload As JObject, ByVal name As String) As Object
        If payload Is Nothing OrElse payload(name) Is Nothing OrElse payload(name).Type = Newtonsoft.Json.Linq.JTokenType.Null Then Return DBNull.Value
        Return payload(name).ToString()
    End Function

    Private Function UnitV2JsonLong(ByVal payload As JObject, ByVal name As String) As Object
        If payload Is Nothing OrElse payload(name) Is Nothing OrElse payload(name).Type = Newtonsoft.Json.Linq.JTokenType.Null Then Return DBNull.Value
        Dim v As Long
        If Long.TryParse(payload(name).ToString(), v) Then Return v
        Return DBNull.Value
    End Function

    Private Function UnitV2JsonInt(ByVal payload As JObject, ByVal name As String) As Object
        If payload Is Nothing OrElse payload(name) Is Nothing OrElse payload(name).Type = Newtonsoft.Json.Linq.JTokenType.Null Then Return DBNull.Value
        Dim v As Integer
        If Integer.TryParse(payload(name).ToString(), v) Then Return v
        Return DBNull.Value
    End Function

    Private Function UnitV2JsonBoolInt(ByVal payload As JObject, ByVal name As String) As Integer
        If payload Is Nothing OrElse payload(name) Is Nothing OrElse payload(name).Type = Newtonsoft.Json.Linq.JTokenType.Null Then Return 0
        Dim s As String = payload(name).ToString().Trim()
        If s.Equals("true", StringComparison.OrdinalIgnoreCase) OrElse s = "1" Then Return 1
        Return 0
    End Function

    Private Sub ApplyUnitConversionV2Change(ByVal row As DataRow, ByVal tx As SQLiteTransaction)
        Dim entityType As String = Convert.ToString(row("EntityType")).Trim().ToUpperInvariant()
        If entityType = "STATE" Then Exit Sub

        Dim payloadText As String = Convert.ToString(row("PayloadJson"))
        If String.IsNullOrWhiteSpace(payloadText) Then Exit Sub
        Dim payload As JObject = JObject.Parse(payloadText)
        Dim syncVersion As Long = Convert.ToInt64(row("SyncVersion"))

        Dim sql As String = ""
        Select Case entityType
            Case "PROFILE"
                sql = "INSERT OR REPLACE INTO UnitConversionProfileV2 " &
                    "(UnitProfileId,TenantKey,ProfileName,PurchaseUnit,BaseUnit,LegacySaleUnitAID,IsActive,IsValid,ValidationMessage,SyncVersion,UpdatedAt) " &
                    "VALUES (@Id,@TenantKey,@ProfileName,@PurchaseUnit,@BaseUnit,@LegacySaleUnitAID,@IsActive,@IsValid,@ValidationMessage,@SyncVersion,@UpdatedAt)"
            Case "DETAIL"
                sql = "INSERT OR REPLACE INTO UnitConversionDetailV2 " &
                    "(UnitDetailId,UnitProfileId,TenantKey,UnitName,SortOrder,FactorToBase,IsBaseUnit,LegacySlot,IsActive,SyncVersion,UpdatedAt) " &
                    "VALUES (@Id,@UnitProfileId,@TenantKey,@UnitName,@SortOrder,@FactorToBase,@IsBaseUnit,@LegacySlot,@IsActive,@SyncVersion,@UpdatedAt)"
            Case "ITEM"
                sql = "INSERT OR REPLACE INTO ItemUnitConfigV2 " &
                    "(ItemUnitConfigId,TenantKey,StoreName,Barcode,LegacyStockAID,LegacyProfileName,UnitProfileId,PurchaseUnitDetailId,PurchaseUnit,BaseUnit,PurchaseFactorToBase,IsActive,IsValid,ValidationMessage,SyncVersion,UpdatedAt) " &
                    "VALUES (@Id,@TenantKey,@StoreName,@Barcode,@LegacyStockAID,@LegacyProfileName,@UnitProfileId,@PurchaseUnitDetailId,@PurchaseUnit,@BaseUnit,@PurchaseFactorToBase,@IsActive,@IsValid,@ValidationMessage,@SyncVersion,@UpdatedAt)"
            Case "PRICE"
                sql = "INSERT OR REPLACE INTO ItemUnitPriceV2 " &
                    "(ItemUnitPriceId,ItemUnitConfigId,TenantKey,StoreName,Barcode,UnitProfileId,UnitDetailId,UnitName,PriceLevelCode,CurrencyCode,SalePrice,MarkupPercent,SourceSystem,IsActive,SyncVersion,UpdatedAt) " &
                    "VALUES (@Id,@ItemUnitConfigId,@TenantKey,@StoreName,@Barcode,@UnitProfileId,@UnitDetailId,@UnitName,@PriceLevelCode,@CurrencyCode,@SalePrice,@MarkupPercent,@SourceSystem,@IsActive,@SyncVersion,@UpdatedAt)"
            Case Else
                Exit Sub
        End Select

        Using cmd As New SQLiteCommand(sql, con_off, tx)
            cmd.Parameters.AddWithValue("@Id", Convert.ToInt64(row("EntityId")))
            cmd.Parameters.AddWithValue("@SyncVersion", syncVersion)

            Select Case entityType
                Case "PROFILE"
                    cmd.Parameters.AddWithValue("@TenantKey", UnitV2JsonText(payload, "tenantKey"))
                    cmd.Parameters.AddWithValue("@ProfileName", UnitV2JsonText(payload, "profileName"))
                    cmd.Parameters.AddWithValue("@PurchaseUnit", UnitV2JsonText(payload, "purchaseUnit"))
                    cmd.Parameters.AddWithValue("@BaseUnit", UnitV2JsonText(payload, "baseUnit"))
                    cmd.Parameters.AddWithValue("@LegacySaleUnitAID", UnitV2JsonInt(payload, "legacySaleUnitAID"))
                    cmd.Parameters.AddWithValue("@IsActive", UnitV2JsonBoolInt(payload, "isActive"))
                    cmd.Parameters.AddWithValue("@IsValid", UnitV2JsonBoolInt(payload, "isValid"))
                    cmd.Parameters.AddWithValue("@ValidationMessage", UnitV2JsonText(payload, "validationMessage"))
                    cmd.Parameters.AddWithValue("@UpdatedAt", UnitV2JsonText(payload, "updatedAt"))
                Case "DETAIL"
                    cmd.Parameters.AddWithValue("@UnitProfileId", UnitV2JsonLong(payload, "unitProfileId"))
                    cmd.Parameters.AddWithValue("@TenantKey", UnitV2JsonText(payload, "tenantKey"))
                    cmd.Parameters.AddWithValue("@UnitName", UnitV2JsonText(payload, "unitName"))
                    cmd.Parameters.AddWithValue("@SortOrder", UnitV2JsonInt(payload, "sortOrder"))
                    cmd.Parameters.AddWithValue("@FactorToBase", UnitV2JsonText(payload, "factorToBase"))
                    cmd.Parameters.AddWithValue("@IsBaseUnit", UnitV2JsonBoolInt(payload, "isBaseUnit"))
                    cmd.Parameters.AddWithValue("@LegacySlot", UnitV2JsonInt(payload, "legacySlot"))
                    cmd.Parameters.AddWithValue("@IsActive", UnitV2JsonBoolInt(payload, "isActive"))
                    cmd.Parameters.AddWithValue("@UpdatedAt", UnitV2JsonText(payload, "updatedAt"))
                Case "ITEM"
                    cmd.Parameters.AddWithValue("@TenantKey", UnitV2JsonText(payload, "tenantKey"))
                    cmd.Parameters.AddWithValue("@StoreName", UnitV2JsonText(payload, "storeName"))
                    cmd.Parameters.AddWithValue("@Barcode", UnitV2JsonText(payload, "barcode"))
                    cmd.Parameters.AddWithValue("@LegacyStockAID", UnitV2JsonInt(payload, "legacyStockAID"))
                    cmd.Parameters.AddWithValue("@LegacyProfileName", UnitV2JsonText(payload, "legacyProfileName"))
                    cmd.Parameters.AddWithValue("@UnitProfileId", UnitV2JsonLong(payload, "unitProfileId"))
                    cmd.Parameters.AddWithValue("@PurchaseUnitDetailId", UnitV2JsonLong(payload, "purchaseUnitDetailId"))
                    cmd.Parameters.AddWithValue("@PurchaseUnit", UnitV2JsonText(payload, "purchaseUnit"))
                    cmd.Parameters.AddWithValue("@BaseUnit", UnitV2JsonText(payload, "baseUnit"))
                    cmd.Parameters.AddWithValue("@PurchaseFactorToBase", UnitV2JsonText(payload, "purchaseFactorToBase"))
                    cmd.Parameters.AddWithValue("@IsActive", UnitV2JsonBoolInt(payload, "isActive"))
                    cmd.Parameters.AddWithValue("@IsValid", UnitV2JsonBoolInt(payload, "isValid"))
                    cmd.Parameters.AddWithValue("@ValidationMessage", UnitV2JsonText(payload, "validationMessage"))
                    cmd.Parameters.AddWithValue("@UpdatedAt", UnitV2JsonText(payload, "updatedAt"))
                Case "PRICE"
                    cmd.Parameters.AddWithValue("@ItemUnitConfigId", UnitV2JsonLong(payload, "itemUnitConfigId"))
                    cmd.Parameters.AddWithValue("@TenantKey", UnitV2JsonText(payload, "tenantKey"))
                    cmd.Parameters.AddWithValue("@StoreName", UnitV2JsonText(payload, "storeName"))
                    cmd.Parameters.AddWithValue("@Barcode", UnitV2JsonText(payload, "barcode"))
                    cmd.Parameters.AddWithValue("@UnitProfileId", UnitV2JsonLong(payload, "unitProfileId"))
                    cmd.Parameters.AddWithValue("@UnitDetailId", UnitV2JsonLong(payload, "unitDetailId"))
                    cmd.Parameters.AddWithValue("@UnitName", UnitV2JsonText(payload, "unitName"))
                    cmd.Parameters.AddWithValue("@PriceLevelCode", UnitV2JsonText(payload, "priceLevelCode"))
                    cmd.Parameters.AddWithValue("@CurrencyCode", UnitV2JsonText(payload, "currencyCode"))
                    cmd.Parameters.AddWithValue("@SalePrice", UnitV2JsonText(payload, "salePrice"))
                    cmd.Parameters.AddWithValue("@MarkupPercent", UnitV2JsonText(payload, "markupPercent"))
                    cmd.Parameters.AddWithValue("@SourceSystem", UnitV2JsonText(payload, "sourceSystem"))
                    cmd.Parameters.AddWithValue("@IsActive", UnitV2JsonBoolInt(payload, "isActive"))
                    cmd.Parameters.AddWithValue("@UpdatedAt", UnitV2JsonText(payload, "updatedAt"))
            End Select
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Async Function Get_CloudUnitConversionV2(Optional ByVal forceFull As Boolean = False) As Task(Of Boolean)
        Await _unitConversionV2SyncLock.WaitAsync()
        Try
            If EnsureUnitConversionV2Sqlite() = False Then Return False
            If String.IsNullOrWhiteSpace(RegKey) OrElse String.IsNullOrWhiteSpace(DbName) Then Return False

            Dim afterVersion As Long = 0
            If forceFull = False Then
                Dim stateOpenedHere As Boolean = False
                Try
                    If con_off.State = ConnectionState.Closed Then
                        con_off.Open()
                        stateOpenedHere = True
                    End If
                    Using cmd As New SQLiteCommand("SELECT IFNULL(LastSyncVersion,0) FROM UnitConversionSyncStateV2 WHERE TenantKey=@TenantKey LIMIT 1", con_off)
                        cmd.Parameters.AddWithValue("@TenantKey", RegKey)
                        Dim value As Object = cmd.ExecuteScalar()
                        If value IsNot Nothing AndAlso value IsNot DBNull.Value Then Long.TryParse(value.ToString(), afterVersion)
                    End Using
                Finally
                    If stateOpenedHere AndAlso con_off.State = ConnectionState.Open Then con_off.Close()
                End Try
            End If

            Dim url As String = HttpPrefix & "/api/UnitConversionV2/GetChanges/" &
                Uri.EscapeDataString(DbName) & "/" & Uri.EscapeDataString(RegKey) & "/" & afterVersion.ToString()
            Dim dt As DataTable = Await Api_DtTable(url)
            If dt Is Nothing Then Return False

            Dim serverVersion As Long = 0
            For Each row As DataRow In dt.Rows
                If row.Table.Columns.Contains("CurrentVersion") AndAlso row("CurrentVersion") IsNot DBNull.Value Then
                    Dim v As Long
                    If Long.TryParse(row("CurrentVersion").ToString(), v) Then serverVersion = v
                    Exit For
                End If
            Next

            'A restored/rebuilt cloud database can legitimately have a lower sync version
            'than the local SQLite token. In that case, rebuild only the Unit V2 cache.
            If forceFull = False AndAlso serverVersion < afterVersion Then
                forceFull = True
                afterVersion = 0
                url = HttpPrefix & "/api/UnitConversionV2/GetChanges/" &
                    Uri.EscapeDataString(DbName) & "/" & Uri.EscapeDataString(RegKey) & "/0"
                dt = Await Api_DtTable(url)
                If dt Is Nothing Then Return False
                serverVersion = 0
                For Each row As DataRow In dt.Rows
                    If row.Table.Columns.Contains("CurrentVersion") AndAlso row("CurrentVersion") IsNot DBNull.Value Then
                        Dim v As Long
                        If Long.TryParse(row("CurrentVersion").ToString(), v) Then serverVersion = v
                        Exit For
                    End If
                Next
            End If

            Dim currentVersion As Long = serverVersion

            Dim openedHere As Boolean = False
            Try
                If con_off.State = ConnectionState.Closed Then
                    con_off.Open()
                    openedHere = True
                End If
                Using tx As SQLiteTransaction = con_off.BeginTransaction()
                    Try
                        If forceFull Then
                            Using clearCmd As New SQLiteCommand("DELETE FROM ItemUnitPriceV2;DELETE FROM ItemUnitConfigV2;DELETE FROM UnitConversionDetailV2;DELETE FROM UnitConversionProfileV2;", con_off, tx)
                                clearCmd.ExecuteNonQuery()
                            End Using
                        End If

                        For Each row As DataRow In dt.Rows
                            ApplyUnitConversionV2Change(row, tx)
                        Next

                        Using stateCmd As New SQLiteCommand(
                            "INSERT OR REPLACE INTO UnitConversionSyncStateV2(TenantKey,LastSyncVersion,LastSyncAt) VALUES(@TenantKey,@Version,@SyncAt)", con_off, tx)
                            stateCmd.Parameters.AddWithValue("@TenantKey", RegKey)
                            stateCmd.Parameters.AddWithValue("@Version", currentVersion)
                            stateCmd.Parameters.AddWithValue("@SyncAt", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"))
                            stateCmd.ExecuteNonQuery()
                        End Using
                        tx.Commit()
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            Finally
                If openedHere AndAlso con_off.State = ConnectionState.Open Then con_off.Close()
            End Try
            Return True
        Catch
            Return False
        Finally
            _unitConversionV2SyncLock.Release()
        End Try
    End Function

    Public Async Sub Get_CloudTblSaleUnit()
        Try
            'Keep the legacy cache for screens that have not yet migrated to Unit Conversion V2.
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_CloudTblSaleUnit/" & DbName & "/" & RegKey)
            If dt IsNot Nothing Then FillCopy_SqLite_Dt("Delete From TblSaleUnit", "TblSaleUnit", dt)
            Await Get_CloudUnitConversionV2()
        Catch Ex As Exception

        End Try
    End Sub
    Public Async Sub Get_DeliMen()
        Try
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_DeliMen/" & DbName & "/" & RegKey)
            FillCopy_SqLite_Dt("Delete From TblDMenProfile", "TblDMenProfile", dt)
        Catch ex As Exception

        End Try
    End Sub
    Public Async Sub Get_Deli()
        Dim dt_s As DataTable
        dt_s = Await Api_DtTable(HttpPrefix & "/api/Splesh/Get_Deli/" & DbName & "/" & RegKey)
        FillCopy_SqLite_Dt("Delete From TblDProfile", "TblDProfile", dt_s)
    End Sub
    Public Sub Get_SpleshData()
        Try
            Dim dt_s As DataTable
            dt_s = Api_DtTable_no_Anyc(HttpPrefix & "/api/Splesh/Get_SpleshData/" & DbName & "/" & RegKey)
            If dt_s.Rows.Count > 0 Then
                Dim dl As String = "Delete From   TblAccount;" +
                "Delete From   TblStore;" +
              "Delete From     TblAppSett;" +
               "Delete From    TblServices;" +
               "Delete From    TblServicesNew;" +
               "Delete From    TblServicesSub;" +
                 "Delete From  TblDMenProfile;" +
                "Delete From   TblDProfile;" +
                "Delete From   TblSaleUnit;" +
                 "Delete From  TblCA_Account;" +
              "Delete From     TblCashAccount;" +
              "Delete From     TblStaff;" +
              "Delete From     TblCatg;" +
                "Delete From   TblBrdnName;" +
              "Delete From     TblUnit;" +
              "Delete From     TblCProfile;" +
              "Delete From     TblSProfile;" +
              "Delete From     TblTitle;" +
               "Delete From    TblOProfile;" +
               "Delete From    TblCfTitle;" +
                "Delete From   TblStockIMEI;" +
                 "Delete From   TblExpTitle;" +
                  "Delete From   TblExpSubTitle;" +
                    "Delete From   TblCashBookTitle;" +
               "Delete From    TblPurchasePrice;" +
                "Delete From    TblCashBookSubTitle;" +
                  "Delete From    TblPromotion;"
                'TblPromotion PromotionID,rKey,Store,Barcode,StartDate,EndDate,DiscountP1,DiscountP2,DiscountP3
                '"Delete From    TblBnkProfile;" +
                If CreateTBL_Off(dl) Then
                    Dim exSlite As String = ""
                    If dt_s.Rows().Count > 0 Then
                        For j As Integer = 0 To dt_s.Rows().Count - 1
                            With dt_s.Rows(j)
                                Dim cl As String = .Item("sColumns").ToString()
                                Dim dat As String = .Item("sData").ToString().Replace("¢", "'")
                                exSlite = exSlite & cl & dat & ";"
                            End With
                            If (j > 0 And j Mod 100) = 0 Then
                                If CreateTBL_Off(exSlite) Then
                                    exSlite = ""
                                End If
                            End If
                        Next
                    End If
                    If exSlite <> "" Then
                        CreateTBL_Off(exSlite)
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

End Module
