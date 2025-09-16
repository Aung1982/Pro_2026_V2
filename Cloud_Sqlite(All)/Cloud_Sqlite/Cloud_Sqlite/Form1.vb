Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class Form1
    Public Sub SqLite_IniCopy(ByVal tp As String)
        SrvIPAddress = SrvAddress.Replace("-", ".")
        wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
        wSrvPassword = KeyHide(SrvPassword).Replace("/", "£")
        wDbName = KeyHide(DbName).Replace("/", "£")
        Dim complete_ As String = ""
        BackgroundWorker2.ReportProgress(5)
        If tp = "0" Then
            complete_ = AllUpload()
            If complete_ = "" Then Exit Sub
        End If
        If tp = "1" Then
            complete_ = FroOne()
            If complete_ = "" Then Exit Sub
        End If
        If tp = "2" Then
            complete_ = ForTow()
            If complete_ = "" Then Exit Sub
        End If
        If tp <> "0" And tp <> "1" And tp <> "2" And tp <> "" Then
            complete_ = complete_ & tp & "^"
        End If
        Dim SrvC As String = "DATA SOURCE=" & SrvAddress & ",1433;Initial Catalog = " & DbName & ";User Id =sa; Password = " & SrvPassword & ";"
        Dim SConn As New SqlConnection(SrvC)
        Dim Str() As String = complete_.Split("^")
        For i As Integer = 0 To Str.Count - 1
            Select Case Str(i)
                Case "TblStore"
                    Dim Qry_Store As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getStore/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                    FillCopy_SqLite_JsonAsp("TblStore", Qry_Store)
                    BackgroundWorker2.ReportProgress(10)

                Case "TblCounter"
                    Dim Qry_Ctr As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCounter/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                    FillCopy_SqLite_JsonAsp("TblCounter", Qry_Ctr)
                    BackgroundWorker2.ReportProgress(15)

                Case "TblAccount"
                    Dim Qry_Acc As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getAccount/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                    FillCopy_SqLite_JsonAsp("TblAccount", Qry_Acc)
                    BackgroundWorker2.ReportProgress(20)

                Case "TblTopup"
                    Dim Qry_Topup As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getTopup/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                    FillCopy_SqLite_JsonAsp("TblTopup", Qry_Topup)

                Case "TblServices"
                    Dim Qry_Srv As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getServices/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                    FillCopy_SqLite_JsonAsp("TblServices", Qry_Srv)

                'Case "Catg"
                '    Dim Qry_Catg As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCatg/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                '    FillCopy_SqLite_JsonAsp("TblCatg", Qry_Catg)

                Case "TblCurrency"
                    Dim Qry_cury As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCurrency/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                    FillCopy_SqLite_JsonAsp("TblCurrency", Qry_cury)

                'Case "TblUnit"
                '    Dim Qry_Unit As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getUnit/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                '    FillCopy_SqLite_JsonAsp("TblUnit", Qry_Unit)

                Case "TblCProfile"
                    'Dim Qry_Cust As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCProfileV15/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/ Where rKey = '" & RegKey & "'"
                    'FillCopy_SqLite_JsonAsp("TblCProfile", Qry_Cust)
                    Get_Customer()
                Case "TblSProfile"
                    Get_Supplier()
                    'Case "TblSaleUnit"
                    '    Dim Qry_SUnit As String = "http://" & SrvIPAddress & ":8090/api/RptPro/getSaleUnit/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                    '    FillCopy_SqLite_JsonAsp("TblSaleUnit", Qry_SUnit)
            End Select
        Next
    End Sub
    Public Function Get_Customer() As String
        'Dim QQ As String = "((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + RegKey + "' Group By D.CID),0) + S.OAmt) "
        'QQ = QQ + " - ISNULL((Select Sum(InAmt  + DisAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + RegKey + "' Group By D1.CAID),0)) As Balance"
        Dim qry As String = "Select AID,CName,PhNo,Address,OAmt,0 as Balance,ISNULL(limitAmt,0) as limitAmt from TblCProfile As S Where rKey = '" & RegKey & "' Order By AID DESC"

        Dim SrvConn As String = "DATA SOURCE=" & SrvAddress & ",1433;Initial Catalog = " & DbName & ";User Id =sa; Password = " & SrvPassword & ";"
        Dim S_Conn As New SqlConnection(SrvConn)

        Dim dt_s As DataTable
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter(qry, S_Conn)
        da.Fill(ds, "E")
        dt_s = ds.Tables("E")
        Return FillCopy_SqLite_Dt("Delete From TblCProfile", "TblCProfile", dt_s)
    End Function
    Public Function Get_Supplier() As String
        'Dim QQ As String = "((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + RegKey + "' Group By D.CID),0) + S.OAmt) "
        'QQ = QQ + " - ISNULL((Select Sum(InAmt  + DisAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + RegKey + "' Group By D1.CAID),0)) As Balance"
        Dim qry As String = "Select Remark,AID,SName,PhNo,Address,OAmt,FAmt,0 as Amt,0 as FrAmt from TblSProfile As S Where rKey = '" & RegKey & "' Order By AID DESC"

        Dim SrvConn As String = "DATA SOURCE=" & SrvAddress & ",1433;Initial Catalog = " & DbName & ";User Id =sa; Password = " & SrvPassword & ";"
        Dim S_Conn As New SqlConnection(SrvConn)

        Dim dt_s As DataTable
        Dim da As SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter(qry, S_Conn)
        da.Fill(ds, "E")
        dt_s = ds.Tables("E")
        Return FillCopy_SqLite_Dt("Delete From TblSProfile", "TblSProfile", dt_s)
    End Function
    Public Function FillCopy_SqLite_Dt(ByVal sLiteQry As String, ByVal tname As String, ByVal dt As DataTable) As String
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
                Return ""
            Catch Ex As Exception
                MsgBox("Copy " & tname & " Data to offline datebase error, Error Details: " & Ex.Message)
                Return tname
            End Try
        End If
        'End If
    End Function
    Private Function ForTow() As String
        Dim Rtn As String = ""

        Dim Qry_Topup As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getTopup/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblTopup", Qry_Topup) <> "" Then Rtn = Rtn & "TblTopup^"

        Dim Qry_Srv As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getServices/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblServices", Qry_Srv) <> "" Then Rtn = Rtn & "TblServices^"

        Dim Qry_Catg As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCatg/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblCatg", Qry_Catg) <> "" Then Rtn = Rtn & "TblCatg^"

        Dim Qry_cury As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCurrency/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblCurrency", Qry_cury) <> "" Then Rtn = Rtn & "TblCurrency^"

        'Dim Qry_Unit As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getUnit/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'If FillCopy_SqLite_JsonAsp("TblUnit", Qry_Unit) <> "" Then Rtn = Rtn & "TblUnit^"

        Dim Qry_SUnit As String = "http://" & SrvIPAddress & ":8090/api/RptPro/getSaleUnit/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        FillCopy_SqLite_JsonAsp("TblSaleUnit", Qry_SUnit)

        'Dim Qry_Cust As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCProfileV15/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/ Where rKey = '" & RegKey & "'"
        'If FillCopy_SqLite_JsonAsp("TblCProfile", Qry_Cust) <> "" Then Rtn = Rtn & "TblCProfile^"
        If Get_Customer() <> "" Then Rtn = Rtn & "TblCProfile^"
        If Get_Supplier() <> "" Then Rtn = Rtn & "TblSProfile^"
        Return Rtn
    End Function
    Private Function FroOne() As String
        Dim Rtn As String = ""
        Dim Qry_Store As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getStore/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblStore", Qry_Store) <> "" Then Rtn = Rtn & "TblStore^"

        Dim Qry_Ctr As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCounter/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblCounter", Qry_Ctr) <> "" Then Rtn = Rtn & "TblCounter^"

        Dim Qry_Acc As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getAccount/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblAccount", Qry_Acc) <> "" Then Rtn = Rtn & "TblAccount^"

        Return Rtn
    End Function
    Private Function AllUpload() As String
        Dim Rtn As String = ""
        Dim Qry_Store As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getStore/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblStore", Qry_Store) <> "" Then Rtn = Rtn & "TblStore^"

        Dim Qry_Ctr As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCounter/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblCounter", Qry_Ctr) <> "" Then Rtn = Rtn & "TblCounter^"

        Dim Qry_Acc As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getAccount/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblAccount", Qry_Acc) <> "" Then Rtn = Rtn & "TblAccount^"

        Dim Qry_Topup As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getTopup/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblTopup", Qry_Topup) <> "" Then Rtn = Rtn & "TblTopup^"

        Dim Qry_Srv As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getServices/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblServices", Qry_Srv) <> "" Then Rtn = Rtn & "TblServices^"

        'Dim Qry_Catg As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCatg/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'If FillCopy_SqLite_JsonAsp("TblCatg", Qry_Catg) <> "" Then Rtn = Rtn & "TblCatg^"

        Dim Qry_cury As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCurrency/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblCurrency", Qry_cury) <> "" Then Rtn = Rtn & "TblCurrency^"

        'Dim Qry_Unit As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getUnit/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        'If FillCopy_SqLite_JsonAsp("TblUnit", Qry_Unit) <> "" Then Rtn = Rtn & "TblUnit^"

        Dim Qry_SUnit As String = "http://" & SrvIPAddress & ":8090/api/RptPro/getSaleUnit/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        If FillCopy_SqLite_JsonAsp("TblSaleUnit", Qry_SUnit) <> "" Then Rtn = Rtn & "TblSaleUnit^"

        'Dim Qry_Cust As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCProfileV15/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/ Where rKey = '" & RegKey & "'"
        'If FillCopy_SqLite_JsonAsp("TblCProfile", Qry_Cust) <> "" Then Rtn = Rtn & "TblCProfile^"
        If Get_Customer() <> "" Then Rtn = Rtn & "TblCProfile^"

        If Get_Supplier() <> "" Then Rtn = Rtn & "TblSProfile^"
        Return Rtn
    End Function

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        SqLite_IniCopy(e.Argument)
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        End
    End Sub
    Public Function FillCopy_SqLite_JsonAsp(ByVal TblName As String, ByVal Qry As String) As String
        Dim DelSq As String = ""
        If TblName = "TblTopup" Then
            DelSq = "Delete From TblTopup where Remark !='offline paid'"
        Else
            DelSq = "Delete From " & TblName
        End If
        If CreateTBL_Off(DelSq) = True Then
            Try
                ServicePointManager.Expect100Continue = True
                ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
                Dim tClient As WebClient = New WebClient
                Dim Str = tClient.DownloadData(Qry)
                Dim get_ As String = Encoding.UTF8.GetString(Str)
                Dim dt As DataTable = CType(JsonConvert.DeserializeObject(get_, (GetType(DataTable))), DataTable) ' JsonToDatable(json)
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
                Return ""
            Catch Ex As Exception
                Return TblName
            End Try
        Else
            Return ""
        End If
    End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        GetConfig()

        If RegKey = "" Or DbName = "" Or SrvAddress = "" Or SrvPassword = "" Then
            End
        End If
        SrvIPAddress = SrvAddress.Replace("-", ".")
        Dim Get_AppData = ChkOwner()
        BackgroundWorker2.RunWorkerAsync(Get_AppData)
    End Sub
    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return AA ' "mPosReg1£Ex_mPOS2021819_113758£150.95.88.201£tdwfZJvefhjrefrm@2021£9961116111£95385797£"
    End Function

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged

    End Sub
End Class
