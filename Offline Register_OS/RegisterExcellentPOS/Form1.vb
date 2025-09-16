Imports System.Data.SqlClient
Imports System.Management
Imports System.IO
Imports System.Data.SQLite
Public Class Form1
    Public conn As New SqlConnection()
    Public connDeclare As String = ""
    Public SerPosTemp As Integer
    Public SrvAddress As String
    Public SrvPassword As String
    Public DbName As String
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Select Case TxtSerial.Text
            Case ""
                MsgBox("Serial Key ထည့်ပါ။")
            Case TxtSerial.Text.Count <> 8
                MsgBox("Worng Serial Number, Try again")
            Case Else
                Dim DFG As String = NumToChar(SerPos(TxtSerial.Text.Trim))
                If DFG <> "" Then
                    If SerialCheck(TxtSerial.Text.Trim) = False Then
                        TxtRequest.Text = DFG & "-" & Today.Day & Today.Month & "#" & GenerateKey()
                        TxtSerial.Enabled = False
                        TxtSerial.ReadOnly = True
                        TxtRegister.Enabled = True
                        TxtRegister.ReadOnly = False
                        Button1.Enabled = False
                        Button2.Enabled = True
                    Else
                        MsgBox("Already Used Serial Number, Try with new serial number!")
                    End If
                Else
                    MsgBox("Worng Serial Number, Try again")
                End If
        End Select
    End Sub
    Public Function SerialCheck(ByVal MK As String) As Boolean
        Dim da As SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter("SELECT SerialKey FROM TblRegister", conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
                Dim Str As String = ds.Tables("E").Rows(i).Item("SerialKey").ToString()
                If MK = Str Then
                    Return True
                    Exit Function
                End If
            Next
        End If
        Return False
    End Function
    Public Function GetMbDatePOS(ByVal v1 As String) As String
        Dim G As String = ""
        Dim T As Boolean = False
        For i = 1 To Len(CStr(v1))
            Select Case Microsoft.VisualBasic.Mid(CStr(v1), i, 1)
                Case "#"
                    T = True
                Case Else
                    If T = False Then
                        G = G & Microsoft.VisualBasic.Mid(CStr(v1), i, 1)
                    End If
            End Select
        Next
        Return G
    End Function
    Public Function DateCheck(ByVal v1 As String) As Boolean
        Dim DateStr As String = Today.Day & Today.Month
        Dim pos As Integer = SerPos(TxtSerial.Text)
        Select Case (pos Mod 10)
            Case 0
                If PWDF0(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 1
                If PWDF1(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 2
                If PWDF2(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 3
                If PWDF3(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 4
                If PWDF4(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 5
                If PWDF5(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 6
                If PWDF6(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 7
                If PWDF7(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 8
                If PWDF8(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
            Case 9
                If PWDF9(DateStr) = v1 Then
                    Return True
                Else
                    Return False
                End If
        End Select

    End Function
    Public Function FillTblRegister() As Boolean
        Try
            Dim PID As String = GenerateKey()
            Dim sq As String = "INSERT INTO TblRegister (SerialKey,ProcessorID,RequestCode,ActivateCode) values ('"
            sq = sq & EnCer(TxtSerial.Text.Trim) & "','" & EnCer(PID) & "','" & EnCer(TxtRequest.Text.Trim) & "','" & EnCer(TxtRegister.Text.Trim) & "');"
            If CreateTBL(sq) = False Then
                MsgBox("Register fail!")
                Return False
            End If
            Return True
        Catch ex As Exception

            Return False
        End Try
    End Function
    'Private Sub SaveIni()
    '    Dim IniFileConfig As New IniFile
    '    IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
    '    IniFileConfig.SetKeyValue("CONFIG", "RegKey", EnCer(TxtSerial.Text))
    '    IniFileConfig.SetKeyValue("CONFIG", "DbName", EnCer(DbName))
    '    IniFileConfig.SetKeyValue("CONFIG", "SrvAddress", EnCer(SrvAddress))
    '    IniFileConfig.SetKeyValue("CONFIG", "SrvPassword", EnCer(SrvPassword))
    '    IniFileConfig.SetKeyValue("CONFIG", "RegPhNo", EnCer(txtPhNo.Text))
    '    IniFileConfig.SetKeyValue("CONFIG", "RegPhNo2", EnCer(txtPhNo.Text))
    '    IniFileConfig.SetKeyValue("CONFIG", "SrvCloud", "f")
    '    IniFileConfig.Save(Application.StartupPath & "\RegConfig.ini")
    'End Sub
    Public Function SaveIni() As Boolean
        Dim q_ As String = "Update TblConfig Set  Valx = '" & EnCer(TxtSerial.Text) & "' where Title = 'RegKey';" &
               "Update TblConfig Set  Valx = '" & EnCer(DbName) & "' where Title = 'DbName';" &
            "Update TblConfig Set  Valx = '" & EnCer(SrvAddress) & "' where Title = 'SrvAddress';" &
                "Update TblConfig Set  Valx = '" & EnCer(SrvPassword) & "' where Title = 'SrvPassword';" &
                 "Update TblConfig Set  Valx = '" & EnCer(txtPhNo.Text) & "' where Title = 'RegPhNo';" &
                  "Update TblConfig Set  Valx = '" & EnCer(txtPhNo.Text) & "' where Title = 'RegPhNo2';" &
                   "Update TblConfig Set  Valx = 'f' where Title = 'SrvCloud';"
        Return CreateTBL_Off(q_)

    End Function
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
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If txtPhNo.Text = "" Then
            MsgBox("fill ph no.")
            Exit Sub
        End If

        If TxtSerial.Text <> "" And TxtRequest.Text <> "" And TxtRegister.Text <> "" Then
            Dim Str As String = GetMbDatePOS(TxtRegister.Text)
            If DateCheck(Str) = True Then
                If RequestToRegisterCode() = True Then
                    If FillTblRegister() = True Then
                        'RegKey = TxtSerial.Text
                        NewUsr()
                        SaveIni()
                        MsgBox("Register Complete!")
                        Me.Close()
                        Process.Start(Application.StartupPath & "\Ex.m.POS_PRO.exe")
                    End If
                Else
                    MsgBox("Wrong Ativate Code, Tryagain !1")
                End If
            Else
                MsgBox("Wrong Ativate Code, Tryagain !2")
            End If
        Else
            MsgBox("Wrong Ativate Code, Tryagain !3")
        End If
    End Sub
    Public Sub NewUsr()
        Dim M_ As String = ""

        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett"
        M_ = M_ & " WHERE  rKey= '') BEGIN INSERT INTO TblAppSett (IDate,Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis," &
            "SalePPrice,CashType,St_StockQtyNoSale,rKey,St_SaleInSP,St_StockAdj)"
        M_ = M_ & " values ('" & Today.Date & "','','2','0','0','0','0','0','1','','0','0') End;"

        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) CashAccount FROM TblCashAccount" &
" WHERE CashAccount = N'Main Account' AND rKey= '' and Store = 'Main Store') BEGIN " &
"INSERT INTO TblCashAccount (Store,CashAccount,rKey) values (N'Main Store','Main Account','') End;"

        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
        M_ = M_ & " WHERE  rKey= '') BEGIN INSERT INTO TblStore (Store,rKey) values (N'Main Store','') End;"

        Dim ad As String = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,"
        ad = ad + "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,p_SC_IO"

        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin"
        M_ = M_ & " WHERE  rKey= '') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey,"
        M_ = M_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,"
        M_ = M_ & "p_Setting,ps_rePrint,ps_EdSale," + ad + ") values (N'"
        M_ = M_ & "Admin" & "',N'1',N'PC','','0','','1','1','1','1','"
        M_ = M_ & "1','1','1','1','1','1','1','"
        M_ = M_ & "1','1','1','1','1','1','"
        M_ = M_ & "1','1','1','1','1','1','1','1','"
        M_ = M_ & "1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1') End;"

        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblAccount Where UserName = 'Admin') BEGIN "
        M_ = M_ & "INSERT INTO TblAccount(UserName,Pwd,RegPhNo1,RegPhNo2,LoginType,Mac,LogInStd_79,rKey) Values ('"
        M_ = M_ & "Admin','1','" & txtPhNo.Text & "','" & txtPhNo.Text & "','PC','','0','') End;"

        If CreateTBL(M_) = True Then
            Dim c_aid As String = "(SELECT Top(1) AID FROM TblCashAccount WHERE CashAccount = N'Main Account' AND rKey= '' and Store = 'Main Store')"
            M_ = "IF NOT EXISTS (SELECT Top(1) CA_AID FROM TblCA_Account" &
" WHERE Account = N'CASH' AND rKey= '' and CA_AID = " & c_aid & ") BEGIN " &
"INSERT INTO TblCA_Account (CA_AID,Account,isBank,rKey) values (" & c_aid & ",'CASH','0','') End;"

            If CreateTBL(M_) = True Then
                FrmNewUsing.ShowDialog()
            Else
                MsgBox("Initial data insert error! 2")
            End If
            'FrmNewUsing.ShowDialog()
        Else
            MsgBox("register fail!")
            End
        End If
    End Sub
    Public Sub WriteW(ByVal v1 As String, ByVal v2 As String) 'PrintNum
        Dim fileLoc As String = Application.StartupPath & "\" & v1 & ".DAT"
        Dim fs As FileStream = Nothing
        If (Not File.Exists(fileLoc)) Then
            fs = File.Create(fileLoc)
            Using fs

            End Using
        End If
        If File.Exists(fileLoc) Then
            Using sw As StreamWriter = New StreamWriter(fileLoc)
                sw.Write(v2)
            End Using
        End If
    End Sub
    Public Function GenerateKey() As String
        Try
            'Return "Not found "
            Dim cpuInfo As String = String.Empty
            Dim mc As New ManagementClass("win32_processor")
            Dim moc As ManagementObjectCollection = mc.GetInstances()
            For Each mo As ManagementObject In moc
                If cpuInfo = "" Then
                    cpuInfo = mo.Properties("processorID").Value.ToString()
                    Exit For
                End If
            Next
            Dim K As String = cpuInfo
            Return PWDFMB(K)
        Catch ex As Exception
            MsgBox(ex.Message)
            Return ex.Message
        End Try
    End Function
    Public Function PWDFMB(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case " "
                    t = t & "8"
                Case Else
                    t = t & Microsoft.VisualBasic.Mid(CStr(j), i, 1)
            End Select
        Next i
        PWDFMB = t
    End Function
    Private Function SerPos(ByVal v1 As String) As String
        Dim ListCount As Integer = ListBox1.Items.Count
        Dim G As String = ""
        If ListCount > 0 Then
            For i As Integer = 0 To ListCount - 1
                Dim liststr As String = ListBox1.Items(i).ToString()
                If v1 = liststr Then
                    G = CStr(i + 1 + 4500)
                    Return G
                    Exit Function
                End If
            Next
        End If
        Return G
    End Function
    Public Function GetMb(ByVal v1 As String) As String
        Dim G As String = ""
        Dim T As Boolean = False
        For i = 1 To Len(CStr(v1))
            Select Case Microsoft.VisualBasic.Mid(CStr(v1), i, 1)
                Case "#"
                    T = True
                Case Else
                    If T = True Then
                        G = G & Microsoft.VisualBasic.Mid(CStr(v1), i, 1)
                    End If
            End Select
        Next
        Return G
    End Function
    Public Function RegisterCheck() As Boolean
        Dim da As SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter("SELECT * FROM TblRegister", conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            Dim MK As String = GenerateKey()
            For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
                Dim Str As String = ds.Tables("E").Rows(i).Item("ProcessorID").ToString()
                If MK = Str Then
                    Process.Start(Application.StartupPath & "\Ex.m.POS_PRO.exe")
                    End
                    Exit Function
                End If
            Next
        End If
    End Function
    Public Function RegisterCheck2() As Boolean
        Dim da As SqlClient.SqlDataAdapter
        Dim ds As New DataSet
        da = New SqlDataAdapter("SELECT * FROM TblRegister", conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetConfig()
        If DbName = "" Or SrvAddress = "" Or SrvPassword = "" Then
            MsgBox("Invalid database connection.")
            End
        End If
        conn.ConnectionString = "DATA SOURCE=" & SrvAddress & "; Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
        Dim D As String = EnCer("Rx3Kk3k8")
        Try
            RegisterCheck2()
        Catch ex As Exception
            MsgBox("EXCELLENT OFFLINE POS အသုံးပြုရန်လိုအပ်ချက် (" & ex.Message & ")")
            End
        End Try
    End Sub
    Public Function RequestToRegisterCode() As Boolean
        Dim RequestCode As String = GetMb(TxtRequest.Text)
        RequestCode = Mid(RequestCode, 4, RequestCode.Count)
        Dim pos As Integer = SerPos(TxtSerial.Text)
        'MsgBox(GetMb(TxtRegister.Text.Trim))
        Select Case (pos Mod 10)
            Case 0
                '   MsgBox(PWDF0(RequestCode))
                If PWDF0(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 1
                '        MsgBox(PWDF1(RequestCode))
                If PWDF1(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 2
                '    MsgBox(PWDF2(RequestCode))
                If PWDF2(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 3
                '       MsgBox(PWDF3(RequestCode))
                If PWDF3(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 4
                ' MsgBox(PWDF4(RequestCode))
                If PWDF4(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 5
                '     MsgBox(PWDF5(RequestCode))
                If PWDF5(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 6
                'MsgBox(PWDF6(RequestCode))
                If PWDF6(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 7
                'MsgBox(PWDF7(RequestCode))
                If PWDF7(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 8
                'MsgBox(PWDF8(RequestCode))
                If PWDF8(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
            Case 9
                'MsgBox(PWDF9(RequestCode))
                If PWDF9(RequestCode) = GetMb(TxtRegister.Text.Trim) Then
                    Return True
                Else
                    Return False
                End If
        End Select

    End Function
    Public Function DeCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Decrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
    End Function
    Public Function EnCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Encrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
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
            MsgBox("update Er. " & ex.Message & conn.ConnectionString)
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function PWDF0(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "G"  '1
                Case "B", "b"
                    t = t & "6"
                Case "C", "c"
                    t = t & "W"
                Case "D", "d"
                    t = t & "V"
                Case "E", "e"
                    t = t & "Z"
                Case "F", "f'"
                    t = t & "H"
                Case "G", "J"
                    t = t & "6"
                Case "H", "1'" '2
                    t = t & "S"
                Case "I", "i"
                    t = t & "9" '3
                Case "J", "j"
                    t = t & "T" '4
                Case "K", "k"
                    t = t & "2"
                Case "L", "l"
                    t = t & "R"
                Case "M", "m"
                    t = t & "3"
                Case "N", "n"
                    t = t & "Q"
                Case "O", "o" '5
                    t = t & "P"
                Case "P", "p"
                    t = t & "A"
                Case "Q", "q"
                    t = t & "7"
                Case "R", "r"
                    t = t & "E"
                Case "S", "s"
                    t = t & "4"
                Case "T", "t"
                    t = t & "4"
                Case "U", "u"
                    t = t & "B"
                Case "V", "v"
                    t = t & "N"
                Case "W", "w"
                    t = t & "S"
                Case "X", "x"
                    t = t & "D"
                Case "Y", "y"
                    t = t & "L"
                Case "Z", "z"
                    t = t & "V"
                    ' Serial Change
                Case "0"
                    t = t & "6" '6
                Case "1"
                    t = t & "5"
                Case "2"
                    t = t & "P"
                Case "3"
                    t = t & "W"
                Case "4"
                    t = t & "K"
                Case "5"
                    t = t & "H"
                Case "6"
                    t = t & "Z"
                Case "7"
                    t = t & "4"
                Case "8"
                    t = t & "3" '7
                Case "9"
                    t = t & "9"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF0 = t
    End Function
    Public Function PWDF1(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "F"  '1
                Case "B", "b"
                    t = t & "M"
                Case "C", "c"
                    t = t & "7"
                Case "D", "d"
                    t = t & "Z"
                Case "E", "e"
                    t = t & "X"
                Case "F", "f'"
                    t = t & "L"
                Case "G", "J"
                    t = t & "K"
                Case "H", "1'" '2
                    t = t & "4"
                Case "I", "i"
                    t = t & "T" '3
                Case "J", "j"
                    t = t & "Q" '4
                Case "K", "k"
                    t = t & "M"
                Case "L", "l"
                    t = t & "E"
                Case "M", "m"
                    t = t & "2"
                Case "N", "n"
                    t = t & "P"
                Case "O", "o" '5
                    t = t & "G"
                Case "P", "p"
                    t = t & "Y"
                Case "Q", "q"
                    t = t & "9"
                Case "R", "r"
                    t = t & "B"
                Case "S", "s"
                    t = t & "V"
                Case "T", "t"
                    t = t & "1"
                Case "U", "u"
                    t = t & "N"
                Case "V", "v"
                    t = t & "P"
                Case "W", "w"
                    t = t & "5"
                Case "X", "x"
                    t = t & "U"
                Case "Y", "y"
                    t = t & "F"
                Case "Z", "z"
                    t = t & "W"
                    ' Serial Change
                Case "0"
                    t = t & "A" '6
                Case "1"
                    t = t & "9"
                Case "2"
                    t = t & "K"
                Case "3"
                    t = t & "4"
                Case "4"
                    t = t & "L"
                Case "5"
                    t = t & "Z"
                Case "6"
                    t = t & "H"
                Case "7"
                    t = t & "H"
                Case "8"
                    t = t & "R" '7
                Case "9"
                    t = t & "0"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF1 = t
    End Function
    Public Function PWDF2(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "B"  '1
                Case "B", "b"
                    t = t & "J"
                Case "C", "c"
                    t = t & "D"
                Case "D", "d"
                    t = t & "1"
                Case "E", "e"
                    t = t & "2"
                Case "F", "f'"
                    t = t & "F"
                Case "G", "J"
                    t = t & "Q"
                Case "H", "1'" '2
                    t = t & "P"
                Case "I", "i"
                    t = t & "J" '3
                Case "J", "j"
                    t = t & "X" '4
                Case "K", "k"
                    t = t & "Y"
                Case "L", "l"
                    t = t & "G"
                Case "M", "m"
                    t = t & "V"
                Case "N", "n"
                    t = t & "5"
                Case "O", "o" '5
                    t = t & "H"
                Case "P", "p"
                    t = t & "E"
                Case "Q", "q"
                    t = t & "N"
                Case "R", "r"
                    t = t & "S"
                Case "S", "s"
                    t = t & "T"
                Case "T", "t"
                    t = t & "3"
                Case "U", "u"
                    t = t & "7"
                Case "V", "v"
                    t = t & "N"
                Case "W", "w"
                    t = t & "L"
                Case "X", "x"
                    t = t & "8"
                Case "Y", "y"
                    t = t & "9"
                Case "Z", "z"
                    t = t & "0"
                    ' Serial Change
                Case "0"
                    t = t & "F" '6
                Case "1"
                    t = t & "G"
                Case "2"
                    t = t & "8"
                Case "3"
                    t = t & "P"
                Case "4"
                    t = t & "V"
                Case "5"
                    t = t & "E"
                Case "6"
                    t = t & "Z"
                Case "7"
                    t = t & "C"
                Case "8"
                    t = t & "9" '7
                Case "9"
                    t = t & "L"
                Case " "
                    t = t & "*"
            End Select
        Next i
        PWDF2 = t
    End Function
    Public Function PWDF3(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "M"  '1
                Case "B", "b"
                    t = t & "n"
                Case "C", "c"
                    t = t & "N"
                Case "D", "d"
                    t = t & "m"
                Case "E", "e"
                    t = t & "M"
                Case "F", "f'"
                    t = t & "L"
                Case "G", "J"
                    t = t & "k"
                Case "H", "1'" '2
                    t = t & "K"
                Case "I", "i"
                    t = t & "j" '3
                Case "J", "j"
                    t = t & "J" '4
                Case "K", "k"
                    t = t & "h"
                Case "L", "l"
                    t = t & "H"
                Case "M", "m"
                    t = t & "g"
                Case "N", "n"
                    t = t & "G"
                Case "O", "o" '5
                    t = t & "f"
                Case "P", "p"
                    t = t & "F"
                Case "Q", "q"
                    t = t & "e"
                Case "R", "r"
                    t = t & "E"
                Case "S", "s"
                    t = t & "d"
                Case "T", "t"
                    t = t & "D"
                Case "U", "u"
                    t = t & "c"
                Case "V", "v"
                    t = t & "C"
                Case "W", "w"
                    t = t & "b"
                Case "X", "x"
                    t = t & "B"
                Case "Y", "y"
                    t = t & "a"
                Case "Z", "z"
                    t = t & "A"
                    ' Serial Change
                Case "0"
                    t = t & "A" '6
                Case "1"
                    t = t & "9"
                Case "2"
                    t = t & "K"
                Case "3"
                    t = t & "4"
                Case "4"
                    t = t & "L"
                Case "5"
                    t = t & "Z"
                Case "6"
                    t = t & "H"
                Case "7"
                    t = t & "H"
                Case "8"
                    t = t & "R" '7
                Case "9"
                    t = t & "0"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF3 = t
    End Function
    Public Function PWDF4(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "d"  '1
                Case "B", "b"
                    t = t & "S"
                Case "C", "c"
                    t = t & "s"
                Case "D", "d"
                    t = t & "R"
                Case "E", "e"
                    t = t & "r"
                Case "F", "f'"
                    t = t & "q"
                Case "G", "J"
                    t = t & "Q"
                Case "H", "1'" '2
                    t = t & "p"
                Case "I", "i"
                    t = t & "P" '3
                Case "J", "j"
                    t = t & "n" '4
                Case "K", "k"
                    t = t & "N"
                Case "L", "l"
                    t = t & "m"
                Case "M", "m"
                    t = t & "M"
                Case "N", "n"
                    t = t & "L"
                Case "O", "o" '5
                    t = t & "k"
                Case "P", "p"
                    t = t & "K"
                Case "Q", "q"
                    t = t & "j"
                Case "R", "r"
                    t = t & "J"
                Case "S", "s"
                    t = t & "i"
                Case "T", "t"
                    t = t & "I"
                Case "U", "u"
                    t = t & "h"
                Case "V", "v"
                    t = t & "H"
                Case "W", "w"
                    t = t & "g"
                Case "X", "x"
                    t = t & "G"
                Case "Y", "y"
                    t = t & "f"
                Case "Z", "z"
                    t = t & "F"
                    ' Serial Change
                Case "0"
                    t = t & "E" '6
                Case "1"
                    t = t & "e"
                Case "2"
                    t = t & "d"
                Case "3"
                    t = t & "D"
                Case "4"
                    t = t & "c"
                Case "5"
                    t = t & "C"
                Case "6"
                    t = t & "B"
                Case "7"
                    t = t & "B"
                Case "8"
                    t = t & "a" '7
                Case "9"
                    t = t & "A"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF4 = t
    End Function
    Public Function PWDF5(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "d"  '1
                Case "B", "b"
                    t = t & "D"
                Case "C", "c"
                    t = t & "H"
                Case "D", "d"
                    t = t & "s"
                Case "E", "e"
                    t = t & "S"
                Case "F", "f'"
                    t = t & "c"
                Case "G", "J"
                    t = t & "v"
                Case "H", "1'" '2
                    t = t & "B"
                Case "I", "i"
                    t = t & "R" '3
                Case "J", "j"
                    t = t & "Y" '4
                Case "K", "k"
                    t = t & "P"
                Case "L", "l"
                    t = t & "4"
                Case "M", "m"
                    t = t & "1"
                Case "N", "n"
                    t = t & "L"
                Case "O", "o" '5
                    t = t & "N"
                Case "P", "p"
                    t = t & "P"
                Case "Q", "q"
                    t = t & "Q"
                Case "R", "r"
                    t = t & "x"
                Case "S", "s"
                    t = t & "z"
                Case "T", "t"
                    t = t & "W"
                Case "U", "u"
                    t = t & "e"
                Case "V", "v"
                    t = t & "E"
                Case "W", "w"
                    t = t & "t"
                Case "X", "x"
                    t = t & "E"
                Case "Y", "y"
                    t = t & "f"
                Case "Z", "z"
                    t = t & "W"
                    ' Serial Change
                Case "0"
                    t = t & "8" '6
                Case "1"
                    t = t & "Z"
                Case "2"
                    t = t & "z"
                Case "3"
                    t = t & "v"
                Case "4"
                    t = t & "a"
                Case "5"
                    t = t & "1"
                Case "6"
                    t = t & "5"
                Case "7"
                    t = t & "2"
                Case "8"
                    t = t & "b" '7
                Case "9"
                    t = t & "D"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF5 = t
    End Function
    Public Function PWDF6(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "U"  '1
                Case "B", "b"
                    t = t & "S"
                Case "C", "c"
                    t = t & "s"
                Case "D", "d"
                    t = t & "R"
                Case "E", "e"
                    t = t & "B"
                Case "F", "f'"
                    t = t & "8"
                Case "G", "J"
                    t = t & "7"
                Case "H", "1'" '2
                    t = t & "P"
                Case "I", "i"
                    t = t & "3" '3
                Case "J", "j"
                    t = t & "P" '4
                Case "K", "k"
                    t = t & "M"
                Case "L", "l"
                    t = t & "N"
                Case "M", "m"
                    t = t & "X"
                Case "N", "n"
                    t = t & "8"
                Case "O", "o" '5
                    t = t & "F"
                Case "P", "p"
                    t = t & "x"
                Case "Q", "q"
                    t = t & "X"
                Case "R", "r"
                    t = t & "q"
                Case "S", "s"
                    t = t & "W"
                Case "T", "t"
                    t = t & "w"
                Case "U", "u"
                    t = t & "j"
                Case "V", "v"
                    t = t & "h"
                Case "W", "w"
                    t = t & "H"
                Case "X", "x"
                    t = t & "G"
                Case "Y", "y"
                    t = t & "c"
                Case "Z", "z"
                    t = t & "C"
                    ' Serial Change
                Case "0"
                    t = t & "0" '6
                Case "1"
                    t = t & "f"
                Case "2"
                    t = t & "t"
                Case "3"
                    t = t & "y"
                Case "4"
                    t = t & "U"
                Case "5"
                    t = t & "Y"
                Case "6"
                    t = t & "y"
                Case "7"
                    t = t & "3"
                Case "8"
                    t = t & "e" '7
                Case "9"
                    t = t & "D"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF6 = t
    End Function
    Public Function PWDF7(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "F"  '1
                Case "B", "b"
                    t = t & "M"
                Case "C", "c"
                    t = t & "7"
                Case "D", "d"
                    t = t & "Z"
                Case "E", "e"
                    t = t & "X"
                Case "F", "f'"
                    t = t & "L"
                Case "G", "J"
                    t = t & "K"
                Case "H", "1'" '2
                    t = t & "4"
                Case "I", "i"
                    t = t & "T" '3
                Case "J", "j"
                    t = t & "Q" '4
                Case "K", "k"
                    t = t & "M"
                Case "L", "l"
                    t = t & "E"
                Case "M", "m"
                    t = t & "2"
                Case "N", "n"
                    t = t & "P"
                Case "O", "o" '5
                    t = t & "G"
                Case "P", "p"
                    t = t & "Y"
                Case "Q", "q"
                    t = t & "9"
                Case "R", "r"
                    t = t & "B"
                Case "S", "s"
                    t = t & "V"
                Case "T", "t"
                    t = t & "1"
                Case "U", "u"
                    t = t & "N"
                Case "V", "v"
                    t = t & "P"
                Case "W", "w"
                    t = t & "5"
                Case "X", "x"
                    t = t & "U"
                Case "Y", "y"
                    t = t & "F"
                Case "Z", "z"
                    t = t & "W"
                    ' Serial Change
                Case "0"
                    t = t & "A" '6
                Case "1"
                    t = t & "9"
                Case "2"
                    t = t & "K"
                Case "3"
                    t = t & "4"
                Case "4"
                    t = t & "L"
                Case "5"
                    t = t & "Z"
                Case "6"
                    t = t & "H"
                Case "7"
                    t = t & "H"
                Case "8"
                    t = t & "R" '7
                Case "9"
                    t = t & "0"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF7 = t
    End Function
    Public Function PWDF8(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "r"  '1
                Case "B", "b"
                    t = t & "T"
                Case "C", "c"
                    t = t & "5"
                Case "D", "d"
                    t = t & "g"
                Case "E", "e"
                    t = t & "G"
                Case "F", "f'"
                    t = t & "T"
                Case "G", "J"
                    t = t & "G"
                Case "H", "1'" '2
                    t = t & "Y"
                Case "I", "i"
                    t = t & "r" '3
                Case "J", "j"
                    t = t & "m" '4
                Case "K", "k"
                    t = t & "M"
                Case "L", "l"
                    t = t & "c"
                Case "M", "m"
                    t = t & "E"
                Case "N", "n"
                    t = t & "J"
                Case "O", "o" '5
                    t = t & "S"
                Case "P", "p"
                    t = t & "T"
                Case "Q", "q"
                    t = t & "M"
                Case "R", "r"
                    t = t & "F"
                Case "S", "s"
                    t = t & "f"
                Case "T", "t"
                    t = t & "Y"
                Case "U", "u"
                    t = t & "U"
                Case "V", "v"
                    t = t & "v"
                Case "W", "w"
                    t = t & "w"
                Case "X", "x"
                    t = t & "z"
                Case "Y", "y"
                    t = t & "B"
                Case "Z", "z"
                    t = t & "c"
                    ' Serial Change
                Case "0"
                    t = t & "d" '6
                Case "1"
                    t = t & "D"
                Case "2"
                    t = t & "f"
                Case "3"
                    t = t & "p"
                Case "4"
                    t = t & "h"
                Case "5"
                    t = t & "E"
                Case "6"
                    t = t & "2"
                Case "7"
                    t = t & "y"
                Case "8"
                    t = t & "x" '7
                Case "9"
                    t = t & "E"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF8 = t
    End Function
    Public Function PWDF9(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case "A", "a"
                    t = t & "f"  '1
                Case "B", "b"
                    t = t & "c"
                Case "C", "c"
                    t = t & "P"
                Case "D", "d"
                    t = t & "E"
                Case "E", "e"
                    t = t & "W"
                Case "F", "f'"
                    t = t & "q"
                Case "G", "J"
                    t = t & "Q"
                Case "H", "1'" '2
                    t = t & "5"
                Case "I", "i"
                    t = t & "k" '3
                Case "J", "j"
                    t = t & "K" '4
                Case "K", "k"
                    t = t & "g"
                Case "L", "l"
                    t = t & "G"
                Case "M", "m"
                    t = t & "r"
                Case "N", "n"
                    t = t & "R"
                Case "O", "o" '5
                    t = t & "J"
                Case "P", "p"
                    t = t & "j"
                Case "Q", "q"
                    t = t & "b"
                Case "R", "r"
                    t = t & "B"
                Case "S", "s"
                    t = t & "x"
                Case "T", "t"
                    t = t & "X"
                Case "U", "u"
                    t = t & "n"
                Case "V", "v"
                    t = t & "N"
                Case "W", "w"
                    t = t & "M"
                Case "X", "x"
                    t = t & "m"
                Case "Y", "y"
                    t = t & "t"
                Case "Z", "z"
                    t = t & "T"
                    ' Serial Change
                Case "0"
                    t = t & "h" '6
                Case "1"
                    t = t & "H"
                Case "2"
                    t = t & "d"
                Case "3"
                    t = t & "4"
                Case "4"
                    t = t & "9"
                Case "5"
                    t = t & "7"
                Case "6"
                    t = t & "4"
                Case "7"
                    t = t & "f"
                Case "8"
                    t = t & "F" '7
                Case "9"
                    t = t & "3"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        PWDF9 = t
    End Function
    Public Function NumToChar(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                ' Serial Change
                Case "0"
                    t = t & "Z" '6
                Case "1"
                    t = t & "Y"
                Case "2"
                    t = t & "X"
                Case "3"
                    t = t & "W"
                Case "4"
                    t = t & "V"
                Case "5"
                    t = t & "U"
                Case "6"
                    t = t & "T"
                Case "7"
                    t = t & "S"
                Case "8"
                    t = t & "R" '7
                Case "9"
                    t = t & "Q"
                Case " "
                    t = t & "*"
                    'Case Else
                    '    t = t & "AZLANDTTH"
            End Select
        Next i
        NumToChar = t
    End Function
    Public Function GenerateOTP(Length As Integer) As String
        Dim _allowedChars As String = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789"
        Dim randNum As New Random()
        Dim chars As Char() = New Char(Length - 1) {}
        For i As Integer = 0 To Length - 1
            chars(i) = _allowedChars(Convert.ToInt32((_allowedChars.Length - 1) * randNum.NextDouble()))
        Next
        Return New String(chars)
    End Function
    'Public Sub LoadRegXml()
    '    Try
    '        Dim IniFileConfig As New IniFile
    '        IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
    '        DbName = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("DbName ").Value)
    '        SrvAddress = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvAddress").Value)
    '        SrvPassword = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvPassword").Value)
    '    Catch ex As Exception

    '        MsgBox("error:" & ex.Message & ", ပြန်လည်မှတ်ပုံတင်ပါ")
    '    End Try

    'End Sub
    Public Sub GetConfig()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Title,Valx From TblConfig", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(j)

                    If .Item("Title") = "DbName" Then DbName = DeCer(.Item("Valx"))
                    If .Item("Title") = "SrvAddress" Then SrvAddress = DeCer(.Item("Valx"))
                    If .Item("Title") = "SrvPassword" Then SrvPassword = DeCer(.Item("Valx"))

                End With
            Next
        End If
    End Sub
End Class
