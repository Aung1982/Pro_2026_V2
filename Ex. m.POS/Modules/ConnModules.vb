Imports System.IO
Imports System.Drawing.Drawing2D
Imports System.Data.SqlClient
Imports System.Xml
Imports System.Management
Imports System.Windows.Input
Imports Seagull.BarTender.Print

Module ConnModules
    Public conn As New SqlConnection()
    Public connDeclare As String = ""
    Public LoginConn As New SqlConnection() 'connDeclare)
    Public Color1 As Color = Color.FromArgb(102, 102, 102) 'Color.White
    Public Color2 As Color = Color.FromArgb(102, 102, 102) '(191, 219, 255)
    Public Function load_msg_count(ByVal sdr As String, ByVal rec As String) As Integer
        Try
            Dim rtn As Integer = 0
            Dim dt As DataTable = New DataTable()
            Dim api_ As String = "http://150.95.91.28:8010/api/RptData/" + "load_msg_for_client/" + sdr + "/" + rec
            dt = Api_DtTable(api_)
            If dt.Rows.Count > 0 Then
                rtn = ChangeNumber(dt.Rows(0)(0).ToString())
            End If
            Return rtn
        Catch ex As Exception
            MsgBox(ex.Message)
            Return Nothing
        End Try
    End Function
    Public Sub LoadComboxAID(ByVal v1 As ComboBox, ByVal v2 As String)
        v1.Items.Clear()
        v1.Items.Add("")
        Dim sqladp As SqlDataAdapter = New SqlDataAdapter(v2, conn)
        Dim ds As New DataSet
        sqladp.Fill(ds, "Table")
        Dim Count As Integer = ds.Tables("Table").Rows.Count
        For i As Integer = 0 To Count - 1
            v1.Items.Add(ds.Tables("Table").Rows(i).Item(0).ToString())
        Next
    End Sub
    Public Function ReadConn(ByVal v1 As String) As String
        Dim fileLoc As String = Application.StartupPath & "\" & v1
        Dim fs As FileStream = Nothing
        If File.Exists(fileLoc) Then
            Dim strContents As String
            Dim objReader As StreamReader
            Try
                objReader = New StreamReader(fileLoc)
                strContents = objReader.ReadToEnd()
                objReader.Close()
                Return DeCer(strContents)
            Catch Ex As Exception
                MsgBox("Error_" & Ex.Message)
                Return ""
            End Try
        Else
            MsgBox("Connection is Missing!")
            End
            Return ""
        End If
    End Function
    Public Function GetID_to_String_TblCheck(ByVal v1 As String) As String
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return "ok"
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Function Readfile(ByVal v1 As String) As String
        Dim fileLoc As String = Application.StartupPath & "\" & v1
        Dim fs As FileStream = Nothing
        If File.Exists(fileLoc) Then
            Dim strContents As String
            Dim objReader As StreamReader
            Try
                objReader = New StreamReader(fileLoc)
                strContents = objReader.ReadToEnd()
                objReader.Close()
                Return strContents
            Catch Ex As Exception
                MsgBox("Error_" & Ex.Message)
                Return ""
            End Try
        End If
    End Function
    Public Function ChangeNumberToMyanDate(ByVal k As String) As String
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "0"
                        t = t & "၀"
                    Case "1"
                        t = t & "၁"
                    Case "2"
                        t = t & "၂"
                    Case "3"
                        t = t & "၃"
                    Case "4"
                        t = t & "၄"
                    Case "5"
                        t = t & "၅"
                    Case "6"
                        t = t & "၆"
                    Case "7"
                        t = t & "၇"
                    Case "8"
                        t = t & "၈"
                    Case "9"
                        t = t & "၉"
                        ' ENG
                    Case "၀"
                        t = t & "၀"
                    Case "၁"
                        t = t & "၁"
                    Case "၂"
                        t = t & "၂"
                    Case "၃"
                        t = t & "၃"
                    Case "၄"
                        t = t & "၄"
                    Case "၅"
                        t = t & "၅"
                    Case "၆"
                        t = t & "၆"
                    Case "၇"
                        t = t & "၇"
                    Case "၈"
                        t = t & "၈"
                    Case "၉"
                        t = t & "၉"
                    Case "."
                        t = t & "."
                    Case "-"
                        t = t & "-"
                    Case ":"
                        t = t & ":"
                    Case "/"
                        t = t & "/"
                    Case "\"
                        t = t & "\"
                        '  t = t & "/"
                End Select
            Next i
            If t <> "" Then
                If t = "." Then
                    ChangeNumberToMyanDate = "၀"
                Else
                    ChangeNumberToMyanDate = t
                End If
                ChangeNumberToMyanDate = t
            Else
                ChangeNumberToMyanDate = "၀"
            End If
        Catch ex As Exception
            ChangeNumberToMyanDate = "၀"
        End Try
    End Function

    Public Sub Form_Gradient(ByVal sender As Control, ByVal e As PaintEventArgs, ByVal color1 As Color, ByVal color2 As Color, ByVal Lgm As LinearGradientMode)
        Try
            Dim Oops As LinearGradientBrush
            Dim rec As Rectangle = New Rectangle(0, 0, sender.Width, sender.Height)
            Oops = New System.Drawing.Drawing2D.LinearGradientBrush(rec, color1, color2, Lgm)
            e.Graphics.FillRectangle(Oops, rec)
        Catch ex As Exception

        End Try
    End Sub
    Public Function Tp(ByVal v1 As String) As String
        '     v1.Text = 
        If v1 <> "" Then
            If x_VrInPoint = True Then
                Return Format(Double.Parse(v1), "###,###,###,###,###,###,##0.00")
            Else
                Return Format(Double.Parse(v1), "###,###,###,###,###,###,##0")
            End If
        Else
            Return 0.0
        End If
    End Function
    Public Function Tp2(ByVal v1 As String) As String
        '     v1.Text = 
        If v1 <> "" Then
            Return Format(Double.Parse(v1), "###,###,###,###,##0")
        Else
            Return 0.0
        End If
    End Function
    Public Function Tpc(ByVal v1 As String) As String
        If v1 <> "" Then
            If x_VrInPoint = True Then
                Return Format(Double.Parse(v1), "###,###,###,###,##0.00")
            Else
                Return Format(Double.Parse(v1), "###,###,###,###,##0")
            End If

        Else
            Return 0.0
        End If
    End Function
#Region "ChangeMyanmarZawgiToNumber"
    Public Function ChangeNumber(ByVal k As String) As Double
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "၀"
                        t = t & 0
                    Case "၁"
                        t = t & 1
                    Case "၂"
                        t = t & 2
                    Case "၃"
                        t = t & 3
                    Case "၄"
                        t = t & 4
                    Case "၅"
                        t = t & 5
                    Case "၆"
                        t = t & 6
                    Case "၇"
                        t = t & 7
                    Case "၈"
                        t = t & 8
                    Case "၉"
                        t = t & 9
                        ' ENG
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                    Case "."
                        t = t & "."
                    Case "-"
                        t = t & "-"
                End Select
            Next i
            If t <> "" Then
                If t = "." Then
                    ChangeNumber = "0"
                Else
                    ChangeNumber = t
                End If
                ChangeNumber = t
            Else
                ChangeNumber = "0"
            End If
        Catch ex As Exception
            ChangeNumber = "0"
        End Try
    End Function
#End Region
    Public Function ChangePhNoNumber(ByVal k As String) As String
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "၀"
                        t = t & 0
                    Case "၁"
                        t = t & 1
                    Case "၂"
                        t = t & 2
                    Case "၃"
                        t = t & 3
                    Case "၄"
                        t = t & 4
                    Case "၅"
                        t = t & 5
                    Case "၆"
                        t = t & 6
                    Case "၇"
                        t = t & 7
                    Case "၈"
                        t = t & 8
                    Case "၉"
                        t = t & 9
                        ' ENG
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                End Select
            Next i
            Return t
        Catch ex As Exception
            Return "0"
        End Try
    End Function
    Public Sub WriteToDLL(ByVal FileName As String, ByVal TxtBody As String) 'PrintNum
        Dim fileLoc As String = Application.StartupPath & "\" & FileName & ".dll"
        Dim fs As FileStream = Nothing
        If (Not File.Exists(fileLoc)) Then
            fs = File.Create(fileLoc)
            Using fs
            End Using
        End If
        If File.Exists(fileLoc) Then
            Using sw As StreamWriter = New StreamWriter(fileLoc)
                sw.Write(TxtBody)
            End Using
        End If
    End Sub
    Public Function ReadFromDLL(ByVal FileName As String) As String
        Dim fileLoc As String = Application.StartupPath & "\" & FileName & ".dll"
        Dim fs As FileStream = Nothing
        If File.Exists(fileLoc) Then
            Dim strContents As String
            Dim objReader As StreamReader
            Try
                objReader = New StreamReader(fileLoc)
                strContents = objReader.ReadToEnd()
                objReader.Close()
                Return strContents
            Catch Ex As Exception
                Return ""
            End Try
        Else
            Return ""
        End If
    End Function
    Public Sub WriteToFile(ByVal FileName As String, ByVal TxtBody As String) 'PrintNum
        Dim fileLoc As String = Application.StartupPath & "\" & FileName '& ".dll"
        Dim fs As FileStream = Nothing
        If (Not File.Exists(fileLoc)) Then
            fs = File.Create(fileLoc)
            Using fs
            End Using
        End If
        If File.Exists(fileLoc) Then
            Using sw As StreamWriter = New StreamWriter(fileLoc)
                sw.Write(TxtBody)
            End Using
        End If
    End Sub
    Public Sub CreateNewFile(ByVal FileName As String, ByVal TxtBody As String) 'PrintNum
        Dim fileLoc As String = Application.StartupPath & "\" & FileName '& ".dll"
        Dim fs As FileStream = Nothing
        If (Not File.Exists(fileLoc)) Then
            fs = File.Create(fileLoc)
            Using fs
            End Using

            If File.Exists(fileLoc) Then
                Using sw As StreamWriter = New StreamWriter(fileLoc)
                    sw.Write(TxtBody)
                End Using
            End If
        End If
    End Sub
    Public Function GetString_to_ID(ByVal v1 As String) As Integer
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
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
    Public Function GetString_to_ID_2Val(ByVal v1 As String) As Array
        Dim rtn() As Integer
        ReDim rtn(2)
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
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
    Public Function GetLocalMachineId() As String 'Guid
        Dim objMOS As New ManagementObjectSearcher("Select * From Win32_Processor")
        Dim computerinfo As String = My.Computer.Name
        For Each objMO As Management.ManagementObject In objMOS.Get
            computerinfo &= objMO("ProcessorID")
        Next
        Return computerinfo
    End Function

    Public Function ChkLoginUserStd() As String

        'Dim LoginSql As String = "Select Top(1) Mac From  TblAccount Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "'"
        Dim Std As String = GetDataFromApi("http://150.95.89.109:8090/api/Global/ChkLoginUserStd/" & RegAcNo & "/" & RegKey)
        'Dim Std As String = GetID_to_StringChkInternet(LoginSql)
        If GetLocalMachineId() = Std Then
            Return ""
        Else
            If Std = "error" Then
                Return "Internet connection မရပါ။"
            Else
                Return RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။"
            End If
        End If

    End Function
    Public Function GetID_to_StringChkInternet(ByVal v1 As String) As String
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ds.Tables("E").Rows(0).Item(0).ToString
            Else
                Return ""
            End If
        Catch ex As Exception
            Return "error"
        End Try
    End Function
    Public Function GetString_to_ID_Login(ByVal v1 As String) As Integer
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, LoginConn)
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
    Public Function GetID_to_String_Login(ByVal v1 As String) As String
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, LoginConn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ds.Tables("E").Rows(0).Item(0).ToString
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Public Function Chk_Db(ByVal v1 As String) As Boolean
        Try
            Dim sqladp As SqlDataAdapter = New SqlDataAdapter(v1, conn)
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

    Public Function getCashBook_SP_dt(ByVal st As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_CashBookSummaryToday", conn)
            cmd.CommandType = CommandType.StoredProcedure
            If st = "" Then
                cmd.Parameters.Add("@Store", SqlDbType.NVarChar, 50).Value = DBNull.Value
            Else
                cmd.Parameters.Add("@Store", SqlDbType.NVarChar, 50).Value = st
            End If
            cmd.Parameters.Add("@rKey", SqlDbType.NVarChar, 50).Value = RegKey
            ' DataAdapter & DataSet
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            ' Fill dataset
            da.Fill(ds)
            ' Access the first table
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_CreditCustomerLedger(ByVal ID As Integer, ByVal sd As String, ByVal ed As String, ByVal spName As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand(spName, conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@CAID", ID)
            cmd.Parameters.AddWithValue("@stDate", sd)
            cmd.Parameters.AddWithValue("@edDate", ed)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            ' Fill dataset
            da.Fill(ds)
            ' Access the first table
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_CashBookCAClosingDetails(ByVal st As String, ByVal spName As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand(spName, conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@Store", If(st = "", DBNull.Value, st)) 'If(String.IsNullOrEmpty(st), DBNull.Value, st))
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            ' Fill dataset
            da.Fill(ds)
            ' Access the first table
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_getCashAccountCashBankAmount() As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_getCashAccountCashBankAmount", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@CashAccount", LoginCashAccount)
            cmd.Parameters.AddWithValue("@Store", LoginStore)
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            ' Fill dataset
            da.Fill(ds)
            ' Access the first table
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function sp_ProfitLossGet_dt(ByVal st As String, ByVal yr As Integer, ByVal mth As Integer, ByVal GP_Type As Integer) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_ProfitLossGet", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@Store", If(st = "", DBNull.Value, st)) 'If(String.IsNullOrEmpty(st), DBNull.Value, st))
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@Yr", yr)
            cmd.Parameters.AddWithValue("@Mth", mth)
            cmd.Parameters.AddWithValue("@GP_Type", GP_Type)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            ' Fill dataset
            da.Fill(ds)
            ' Access the first table
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function getLedger_SP_dt(ByVal st As String, ByVal stDate As String, ByVal edDate As String, ByVal isLedger As Integer) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_LedgerGet", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@Store", If(st = "", DBNull.Value, st)) 'If(String.IsNullOrEmpty(st), DBNull.Value, st))
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@stDate", stDate)
            cmd.Parameters.AddWithValue("@edDate", edDate)
            cmd.Parameters.AddWithValue("@isLedger", isLedger)
            ' DataAdapter & DataSet @isLedger INT
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            ' Fill dataset
            da.Fill(ds)
            ' Access the first table
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_BalanceSheetGet_dt() As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_BalanceSheetGet", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_getCashFlow_dt(ByVal yr As Integer, ByVal mth As Integer, ByVal ToYr As Integer, ByVal ToMth As Integer) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_getCashFlow", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@Yr", yr)
            cmd.Parameters.AddWithValue("@Mth", mth)
            cmd.Parameters.AddWithValue("@EdYr", ToYr)
            cmd.Parameters.AddWithValue("@EdMth", ToMth)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_getLoginAllCashAccountAmount() As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_getLoginAllCashAccountAmount", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            ' Fill dataset
            da.Fill(ds)
            ' Access the first table
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    'Public Function UpdCurrentStock_Stj_StoProc(ByVal Store_ As String, ByVal bCode As String) As Boolean
    '    Try
    '        Dim com As SqlCommand = New SqlCommand("UpdCurrentStock_Stj", conn)
    '        com.CommandType = CommandType.StoredProcedure
    '        com.Parameters.AddWithValue("@Store", Store_)
    '        com.Parameters.AddWithValue("@Barcode", bCode)
    '        com.Parameters.AddWithValue("@RegKey", RegKey)
    '        com.Parameters.AddWithValue("@StAdj", St_StockAdj)
    '        If conn.State = ConnectionState.Closed Then conn.Open()
    '        com.ExecuteNonQuery()
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        'If returnValue.Value = 0 Then
    '        Return True
    '        'Else
    '        '    Return False
    '        'End If
    '    Catch __unusedException1__ As Exception
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        Return False
    '    End Try
    'End Function
    Public Function sp_ReportSaleBsetSelling_dt(ByVal sDt As String, ByVal eDt As String, ByVal p As Integer, ByVal st As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_ReportSaleBsetSelling", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@SDate", sDt)
            cmd.Parameters.AddWithValue("@EDate", eDt)
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@pPrice", p)
            If st <> "" Then cmd.Parameters.AddWithValue("@Store", st)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_ReportSaleByItem_dt(ByVal sDt As String, ByVal eDt As String, ByVal AsgPara As String, ByVal AsgValue As String, ByVal st As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_ReportSaleByItem", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@SDate", sDt)
            cmd.Parameters.AddWithValue("@EDate", eDt)
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            If AsgPara <> "" Then cmd.Parameters.AddWithValue(AsgPara, AsgValue)
            If st <> "" Then cmd.Parameters.AddWithValue("@Store", st)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_ReportSaleByItem_FocDisTax_dt(ByVal sDt As String, ByVal eDt As String, ByVal st As String, ByVal tp As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_ReportSaleByItem_FocDisTax", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@SDate", sDt)
            cmd.Parameters.AddWithValue("@EDate", eDt)
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            If st <> "" Then cmd.Parameters.AddWithValue("@Store", st)
            cmd.Parameters.AddWithValue("@Type", tp)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_ReportSaleByVoucher_dt(ByVal sDt As String, ByVal eDt As String, ByVal AsgPara As String, ByVal AsgValue As String, ByVal st As String, ByVal spName As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand(spName, conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@SDate", sDt)
            cmd.Parameters.AddWithValue("@EDate", eDt)
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            If AsgPara <> "" Then cmd.Parameters.AddWithValue(AsgPara, AsgValue)
            If st <> "" Then cmd.Parameters.AddWithValue("@Store", st)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_ReportExpired_dt(ByVal AsgValue As String, ByVal st As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_ReportExpired", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            If AsgValue <> "" Then cmd.Parameters.AddWithValue("@ExpDate", AsgValue)
            If st <> "" Then cmd.Parameters.AddWithValue("@Store", st)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_ReportStock_dt(ByVal typ As Integer, ByVal Odr As Integer, ByVal st As String, ByVal AsgPara As String, ByVal AsgValue As String) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_ReportStock", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@Type", typ)
            cmd.Parameters.AddWithValue("@Odr", Odr)
            If st <> "" Then cmd.Parameters.AddWithValue("@Store", st)
            If AsgPara <> "" Then cmd.Parameters.AddWithValue(AsgPara, AsgValue)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function sp_ReportCashAccountHistory_dt(ByVal sDt As String, ByVal eDt As String, ByVal CA As String, ByVal BN As String, ByVal isCash As Integer) As DataTable
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_ReportCashAccountHistory", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@CashAccount", CA)
            cmd.Parameters.AddWithValue("@BankName", BN)
            cmd.Parameters.AddWithValue("@SDate", sDt)
            cmd.Parameters.AddWithValue("@EDate", eDt)
            cmd.Parameters.AddWithValue("@isCash", isCash)
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet()
            da.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function sp_setAppStarting_String() As Integer
        Try
            Dim cmd As New SqlCommand("sp_setAppStarting", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            'cmd.Parameters.AddWithValue("@oDate", sDt)
            ' Return Value parameter
            Dim returnParam As New SqlParameter()
            returnParam.Direction = ParameterDirection.ReturnValue
            cmd.Parameters.Add(returnParam)
            conn.Open()
            cmd.ExecuteNonQuery()
            Dim result As Integer = Convert.ToInt32(returnParam.Value)
            Return result
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function sp_DeleteConversionItem_dt(ByVal bCode As String, ByVal Store As String, ByVal Usr As String, ByVal isConv As Integer, ByVal stkName As String) As String
        Try
            Dim cmd As SqlCommand = New SqlCommand("sp_DeleteConversionItem", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@Barcode", bCode)
            cmd.Parameters.AddWithValue("@Store", Store)
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@Usr", Usr)
            cmd.Parameters.AddWithValue("@isConvert", isConv)
            cmd.Parameters.AddWithValue("@StockName", stkName)
            'If ret = 1 Then
            '    Return "Success"
            'Else
            '    Return "Failed"
            'End If

            'Dim da As New SqlDataAdapter(cmd)
            ' 👉 OUTPUT parameter
            Dim outMsg As New SqlParameter("@ResultMsg", SqlDbType.NVarChar, 200)
            outMsg.Direction = ParameterDirection.Output
            cmd.Parameters.Add(outMsg)

            ' 👉 Return value parameter
            Dim retVal As New SqlParameter()
            retVal.Direction = ParameterDirection.ReturnValue
            cmd.Parameters.Add(retVal)

            If conn.State = ConnectionState.Closed Then conn.Open()
            ' Run the SP
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            ' Get values back
            Dim resultMessage As String = outMsg.Value.ToString()
            Dim returnValue As Integer = Convert.ToInt32(retVal.Value)

            'MessageBox.Show("Return Value: " & returnValue.ToString() &
            '                vbCrLf & "Message: " & resultMessage)

            Return resultMessage
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Public Async Function CreateTBLAsync(ByVal v1 As String) As Task(Of Boolean)
        Dim cmd As SqlCommand
        Try
            cmd = New SqlCommand(v1, conn)
            If conn.State = ConnectionState.Closed Then conn.Open()
            Await Task.Run(Function() cmd.ExecuteNonQuery())
            If conn.State = ConnectionState.Open Then conn.Close()
            Return True
        Catch ex As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function CreateTBL(ByVal v1 As String) As Boolean
        Dim cmd As SqlCommand
        Try
            cmd = New SqlCommand(v1, conn)
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            Return True
        Catch ex As Exception
            MsgBox("update Er. " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function CheckPRtnInQty(ByVal d_ As DataTable) As String
        Dim notEnoughItems As String = ""
        Try
            Dim cmd As New SqlCommand("chk_pRtn_qty_pro", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@SaleItems", d_)
            cmd.Parameters.AddWithValue("@rgKey", RegKey)
            Dim returnValue As New SqlParameter("@return_value", SqlDbType.NVarChar, -1)
            returnValue.Direction = ParameterDirection.Output
            cmd.Parameters.Add(returnValue)
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            notEnoughItems = returnValue.Value.ToString()
        Catch ex As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            notEnoughItems = ("message: " & ex.Message)
        End Try
        Return notEnoughItems
    End Function
    Public Function CheckSaledInQty(ByVal d_ As DataTable) As String
        Dim notEnoughItems As String = ""
        Try
            Dim cmd As New SqlCommand("chk_sale_qty_pro", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@SaleItems", d_)
            cmd.Parameters.AddWithValue("@rgKey", RegKey)
            Dim returnValue As New SqlParameter("@return_value", SqlDbType.NVarChar, -1)
            returnValue.Direction = ParameterDirection.Output
            cmd.Parameters.Add(returnValue)
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            notEnoughItems = returnValue.Value.ToString()
        Catch ex As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            notEnoughItems = ("message: " & ex.Message)
        End Try
        Return notEnoughItems
    End Function
    Public Function CheckPRtnIMEICheck(ByVal d_ As DataTable, ByVal bcode As String) As String
        Dim notEnoughItems As String = ""
        Try
            Dim cmd As New SqlCommand("chk_pRtn_Imei_pro", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@SaleItems", d_)
            cmd.Parameters.AddWithValue("@Barcode", bcode)
            cmd.Parameters.AddWithValue("@rgKey", RegKey)
            Dim returnValue As New SqlParameter("@return_value", SqlDbType.NVarChar, -1)
            returnValue.Direction = ParameterDirection.Output
            cmd.Parameters.Add(returnValue)
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            notEnoughItems = returnValue.Value.ToString()
        Catch ex As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            notEnoughItems = ("message: " & ex.Message)
        End Try
        Return notEnoughItems
    End Function

    Public Function sp_Purchase_Return_IMEI_PreCheck(bcode As String, vNo As String, imeiList As String) As String
        Dim result As String = ""
        Try
            Dim cmd As New SqlCommand("sp_Purchase_Return_IMEI_PreCheck", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@Barcode", bcode)
            cmd.Parameters.AddWithValue("@VNo", vNo)
            cmd.Parameters.AddWithValue("@ImeiList", imeiList)
            cmd.Parameters.AddWithValue("@rKey", RegKey) ' RegKey ကို သင့် project ထဲက global variable
            ' Output parameter
            Dim outParam As New SqlParameter("@Result", SqlDbType.NVarChar, -1)
            outParam.Direction = ParameterDirection.Output
            cmd.Parameters.Add(outParam)
            ' Run
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            ' Get output value
            result = outParam.Value.ToString()
        Catch ex As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        Return result
    End Function

    Public Function CheckPRtnExpireReduce(ByVal qry As String, ByVal d_ As DataTable, ByVal isExp As Integer, ByVal d_imei As DataTable, ByVal isImei As Integer) As String
        Try
            Using cmd As New SqlCommand("ExcuteExpired_PRtn", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@ExcuteQry", qry)
                cmd.Parameters.AddWithValue("@rKey", RegKey)
                cmd.Parameters.AddWithValue("@isExpired", isExp)
                cmd.Parameters.AddWithValue("@isIMEI", isImei)

                Dim p1 As SqlParameter = cmd.Parameters.AddWithValue("@SaleItems", d_)
                p1.SqlDbType = SqlDbType.Structured
                p1.TypeName = "dbo.Type_PRtnExpired"

                Dim p2 As SqlParameter = cmd.Parameters.AddWithValue("@IMEIItems", d_imei)
                p2.SqlDbType = SqlDbType.Structured
                p2.TypeName = "dbo.Type_pReturn_IMEI"

                Dim returnValue As New SqlParameter()
                returnValue.Direction = ParameterDirection.ReturnValue
                cmd.Parameters.Add(returnValue)

                If conn.State = ConnectionState.Closed Then conn.Open()
                cmd.ExecuteNonQuery()
                If conn.State = ConnectionState.Open Then conn.Close()
                Dim result As Integer = Convert.ToInt32(returnValue.Value)
                If result = 0 Then
                    Return "Success"
                Else
                    Return "Error number from SQL: " & result.ToString()
                End If
            End Using
        Catch ex As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
        '    Dim cmd As New SqlCommand("ExcuteExpired_PRtn", conn)
        '    cmd.CommandType = CommandType.StoredProcedure
        '    cmd.Parameters.AddWithValue("@ExcuteQry", qry)
        '    cmd.Parameters.AddWithValue("@rKey", RegKey)
        '    cmd.Parameters.AddWithValue("@isExpired", isExp)
        '    cmd.Parameters.AddWithValue("@isIMEI", isImei)
        '    cmd.Parameters.AddWithValue("@SaleItems", d_)
        '    cmd.Parameters.AddWithValue("@IMEIItems", d_imei) '@IMEIItems

        '    Dim returnValue As New SqlParameter("@return_value", SqlDbType.NVarChar, -1)
        '    returnValue.Direction = ParameterDirection.Output
        '    cmd.Parameters.Add(returnValue)
        '    If conn.State = ConnectionState.Closed Then conn.Open()
        '    cmd.ExecuteNonQuery()
        '    If conn.State = ConnectionState.Open Then conn.Close()
        '    If returnValue.Value = 0 Then
        '        Return True
        '    Else
        '        Return False
        '    End If
    End Function
    Public Function ExcuteConsign_SRtn(ByVal qry As String, ByVal d_ As DataTable, ByVal isConsign As Integer) As Boolean
        'Dim notEnoughItems As String = ""
        Try
            Dim cmd As New SqlCommand("ExcuteConsign_SRtn", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@ExcuteQry", qry)
            cmd.Parameters.AddWithValue("@rKey", RegKey)
            cmd.Parameters.AddWithValue("@isConsign", isConsign)
            cmd.Parameters.AddWithValue("@SaleItems", d_)
            Dim returnValue As SqlParameter = New SqlParameter()
            returnValue.Direction = ParameterDirection.ReturnValue
            cmd.Parameters.Add(returnValue)
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            If returnValue.Value = 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try

    End Function
    Public Function ExcuteUseDmg(ByVal qy As String, ByVal isConsg As Integer, ByVal d_ As DataTable, ByVal exp_ As DataTable, ByVal isExp As Integer) As Boolean
        Try
            Dim com As SqlCommand = New SqlCommand("ExcuteUseDmg", conn)
            com.CommandType = CommandType.StoredProcedure
            com.Parameters.AddWithValue("@ExcuteQry", qy)
            com.Parameters.AddWithValue("@rKey", RegKey)
            com.Parameters.AddWithValue("@isConsig", isConsg)
            com.Parameters.AddWithValue("@SaleItems", d_)
            com.Parameters.AddWithValue("@Exp_Dt", exp_)
            com.Parameters.AddWithValue("@isExp", isExp)
            Dim returnValue As SqlParameter = New SqlParameter()
            returnValue.Direction = ParameterDirection.ReturnValue
            com.Parameters.Add(returnValue)
            If conn.State = ConnectionState.Closed Then conn.Open()
            com.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            If returnValue.Value = 0 Then
                Return True
            Else
                Return False
            End If
        Catch __unusedException1__ As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function DoSaleProcedure(ByVal qy As String, ByVal vrNo As String, ByVal isConsg As Integer, ByVal d_ As DataTable, ByVal exp_ As DataTable, ByVal isExp As Integer) As Boolean
        Try
            Dim com As SqlCommand = New SqlCommand("ExcuteSaleV6", conn)
            com.CommandType = CommandType.StoredProcedure
            com.Parameters.AddWithValue("@ExcuteQry", qy)
            com.Parameters.AddWithValue("@VNo", vrNo)
            com.Parameters.AddWithValue("@rKey", RegKey)
            com.Parameters.AddWithValue("@isConsig", isConsg)
            com.Parameters.AddWithValue("@SaleItems", d_)
            com.Parameters.AddWithValue("@Exp_Dt", exp_)
            com.Parameters.AddWithValue("@isExp", isExp)
            Dim returnValue As SqlParameter = New SqlParameter()
            returnValue.Direction = ParameterDirection.ReturnValue
            com.Parameters.Add(returnValue)
            If conn.State = ConnectionState.Closed Then conn.Open()
            com.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            If returnValue.Value = 0 Then
                Return True
            Else
                Return False
            End If
        Catch __unusedException1__ As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function DoPurchaseProcedure(ByVal qy As String, ByVal vrNo As String) As Boolean
        Try
            Dim com As SqlCommand = New SqlCommand("ExcutePurchase", conn)
            com.CommandType = CommandType.StoredProcedure
            com.Parameters.AddWithValue("@ExcuteQry", qy)
            com.Parameters.AddWithValue("@VNo", vrNo)
            com.Parameters.AddWithValue("@rKey", RegKey)
            Dim returnValue As SqlParameter = New SqlParameter()
            returnValue.Direction = ParameterDirection.ReturnValue
            com.Parameters.Add(returnValue)
            If conn.State = ConnectionState.Closed Then conn.Open()
            com.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            If returnValue.Value = 0 Then
                Return True
            Else
                Return False
            End If
        Catch __unusedException1__ As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function DoQryProcedure(ByVal qy As String) As Boolean
        Try
            Dim com As SqlCommand = New SqlCommand("ExcuteQry", conn)
            com.CommandType = CommandType.StoredProcedure
            com.Parameters.AddWithValue("@ExcuteQry", qy)
            Dim returnValue As SqlParameter = New SqlParameter()
            returnValue.Direction = ParameterDirection.ReturnValue
            com.Parameters.Add(returnValue)
            If conn.State = ConnectionState.Closed Then conn.Open()
            com.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            If returnValue.Value = 0 Then
                Return True
            Else
                Return False
            End If
        Catch __unusedException1__ As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function CreateTBL_LogIn(ByVal v1 As String) As Boolean
        Dim cmd As SqlCommand
        Try
            cmd = New SqlCommand(v1, LoginConn)
            If LoginConn.State = ConnectionState.Closed Then LoginConn.Open()
            cmd.ExecuteNonQuery()
            If LoginConn.State = ConnectionState.Open Then LoginConn.Close()
            Return True
        Catch ex As Exception
            MsgBox("update Er. " & ex.Message)
            If LoginConn.State = ConnectionState.Open Then LoginConn.Close()
            Return False
        End Try
    End Function
    Public Function GetString_to_LogIn2Val(ByVal v1 As String) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, LoginConn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Rtn(0) = ds.Tables("E").Rows(0).Item(0)
                Rtn(1) = ds.Tables("E").Rows(0).Item(1)
                Return Rtn
            Else
                Rtn(0) = 0
                Rtn(1) = 0
                Return Rtn
            End If
        Catch ex As Exception
            Rtn(0) = 0
            Rtn(1) = 0
            Return Rtn
        End Try

    End Function
    Public Function GetString_to_LogIn3Val(ByVal v1 As String) As Array
        Dim Rtn() As String
        ReDim Rtn(2)
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, LoginConn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Rtn(0) = ds.Tables("E").Rows(0).Item(0)
                Rtn(1) = ds.Tables("E").Rows(0).Item(1)
                Rtn(2) = ds.Tables("E").Rows(0).Item(2)
                Return Rtn
            Else
                Rtn(0) = 0
                Rtn(1) = 0
                Rtn(2) = 0
                Return Rtn
            End If
        Catch ex As Exception
            Rtn(0) = 0
            Rtn(1) = 0
            Rtn(2) = 0
            Return Rtn
        End Try

    End Function
    Public Function GetID_to_String2Val(ByVal v1 As String) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Rtn(0) = ds.Tables("E").Rows(0).Item(0).ToString
                Rtn(1) = ds.Tables("E").Rows(0).Item(1).ToString
                Return Rtn
            Else
                Rtn(0) = ""
                Rtn(1) = ""
                Return Rtn
            End If
        Catch ex As Exception
            Rtn(0) = ""
            Rtn(1) = ""
            Return Rtn
        End Try

    End Function
    Public Function GetID_to_String(ByVal v1 As String) As String
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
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
    'LoginConn
    Public Function GetString_to_DoubleLogin(ByVal v1 As String) As Double
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, LoginConn)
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
    Public Function GetString_to_Double2Val(ByVal v1 As String) As Array
        Dim Rtn() As Double
        ReDim Rtn(1)
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Rtn(0) = ds.Tables("E").Rows(0).Item(0)
                Rtn(1) = ds.Tables("E").Rows(0).Item(1)
                Return Rtn
            Else
                Rtn(0) = 0
                Rtn(1) = 0
                Return Rtn
            End If
        Catch ex As Exception
            Rtn(0) = 0
            Rtn(1) = 0
            Return Rtn
        End Try
    End Function
    Public Function GetString_to_Double4Val(ByVal v1 As String) As Array
        Dim Rtn() As Double
        ReDim Rtn(3)
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Rtn(0) = ds.Tables("E").Rows(0).Item(0)
                Rtn(1) = ds.Tables("E").Rows(0).Item(1)
                Rtn(2) = ds.Tables("E").Rows(0).Item(2)
                Rtn(3) = ds.Tables("E").Rows(0).Item(3)
                Return Rtn
            Else
                Rtn(0) = 0
                Rtn(1) = 0
                Rtn(2) = 0
                Rtn(3) = 0
                Return Rtn
            End If
        Catch ex As Exception
            Rtn(0) = 0
            Rtn(1) = 0
            Rtn(2) = 0
            Rtn(3) = 0
            Return Rtn
        End Try
    End Function
    Public Function GetString_to_Double3Val(ByVal v1 As String) As Array
        Dim Rtn() As Double
        ReDim Rtn(2)
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Rtn(0) = ds.Tables("E").Rows(0).Item(0).ToString
                Rtn(1) = ds.Tables("E").Rows(0).Item(1).ToString
                Rtn(2) = ds.Tables("E").Rows(0).Item(2).ToString
                Return Rtn
            Else
                Rtn(0) = 0
                Rtn(1) = 0
                Rtn(2) = 0
                Return Rtn
            End If
        Catch ex As Exception
            Rtn(0) = 0
            Rtn(1) = 0
            Rtn(2) = 0
            Return Rtn
        End Try

    End Function
    Public Function GetString_to_Double(ByVal v1 As String) As Double
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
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
    Public Function GetString_to_2Val(ByVal v1 As String) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Try
            Dim ds As New DataSet
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Rtn(0) = ds.Tables("E").Rows(0).Item(0)
                Rtn(1) = ds.Tables("E").Rows(0).Item(1)
                Return Rtn 'ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
            Else
                Rtn(0) = 0
                Rtn(1) = 0
                Return Rtn
            End If
        Catch ex As Exception
            Rtn(0) = 0
            Rtn(1) = 0
            Return Rtn
        End Try
    End Function
    Public Function GetMonth(ByVal val As Integer) As String
        Select Case val
            Case 1
                Return "January"
            Case 2
                Return "February"
            Case 3
                Return "March"
            Case 4
                Return "April"
            Case 5
                Return "May"
            Case 6
                Return "June"
            Case 7
                Return "July"
            Case 8
                Return "August"
            Case 9
                Return "September"
            Case 10
                Return "October"
            Case 11
                Return "November"
            Case 12
                Return "December"
            Case Else
                Return ""
        End Select
    End Function

    Public Sub ReadXmlPSetUp(ByVal FName As String)
        Dim fileLoc As String = Application.StartupPath & "\" & FName & ".xml"
        If File.Exists(fileLoc) = True Then
            Dim Docu As XmlReader = New XmlTextReader(fileLoc)
            While (Docu.Read())
                Dim Type_ = Docu.NodeType
                If (Type_ = XmlNodeType.Element) Then
                    If (Docu.Name = "PaperKind") Then
                        Select Case Docu.ReadInnerXml.ToString
                            Case "A3"
                                Paper_Kind = Printing.PaperKind.A3
                            Case "A4"
                                Paper_Kind = Printing.PaperKind.A4
                            Case "A5"
                                Paper_Kind = Printing.PaperKind.A5
                            Case "B4(JIS)"
                                Paper_Kind = Printing.PaperKind.B4JisRotated
                            Case "B5(JIS)"
                                Paper_Kind = Printing.PaperKind.B5JisRotated
                            Case "Legal"
                                Paper_Kind = Printing.PaperKind.Legal
                            Case "Letter"
                                Paper_Kind = Printing.PaperKind.Letter
                            Case "Statement"
                                Paper_Kind = Printing.PaperKind.Statement
                            Case "Tabloid"
                                Paper_Kind = Printing.PaperKind.Tabloid
                            Case Else
                                Paper_Kind = Printing.PaperKind.A4
                        End Select
                        '     MsgBox("Paper Size: " & Docu.ReadInnerXml.ToString)
                    End If
                    If (Docu.Name = "Landscape") Then
                        If Docu.ReadInnerXml.ToString = "1" Then
                            Paper_Lansc = True
                        Else
                            Paper_Lansc = False
                        End If
                    End If
                    If (Docu.Name = "Left") Then
                        Paper_Left = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                        'MsgBox("Paper Size: " & Docu.ReadInnerXml.ToString)
                    End If
                    If (Docu.Name = "Right") Then
                        Paper_Right = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                    If (Docu.Name = "Top") Then
                        Paper_Top = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                    If (Docu.Name = "Bottom") Then
                        Paper_Bottom = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                End If
            End While
        Else
            Paper_Kind = Printing.PaperKind.A4
            Paper_Lansc = False
            Paper_Left = 50
            Paper_Right = 50
            Paper_Top = 50
            Paper_Bottom = 50
        End If
        '  ReadXml()
    End Sub
    Public Function GetOnlyInt(ByVal k As String) As Integer
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                    Case "."
                        Return CInt(t)
                End Select
            Next i
            Return CInt(t)
        Catch ex As Exception
            Return 0
        End Try
    End Function
End Module
