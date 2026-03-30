
Imports System.IO
Imports System.Net.Http
Imports Newtonsoft.Json.Linq
Imports System.Security.Cryptography

Public Class FrmRegOffline

    Private Sub frmDataTransferMultiPOS_Load(sender As Object, e As EventArgs) Handles Me.Load
        GetDrLetter()
        'string srvAddr, string dbName, string dbPassword
        'Dim isOK As Boolean = Api_TrueFalse("http://" & ApiUrl & "/api/OffReg/GetOffDbName")
        'If isOK = False Then
        '    Button4.Text = "Create Database"
        'Else
        '    Button4.Text = "Save"
        'End If
    End Sub
    Private Sub GetDrLetter()
        cboDrive.Items.Clear()
        For Each drive In DriveInfo.GetDrives()
            If drive.DriveType <> DriveType.CDRom And drive.DriveType <> DriveType.Removable Then
                cboDrive.Items.Add(drive.ToString())
            End If
        Next
    End Sub

    Private Sub OfflineNewRegister(ByVal ad As String, ByVal pw As String)
        Dim q_ As String = "Update TblConfig Set Valx = '" & EnCer("ExcellentOfflinePOS_PRO") & "' Where Title = 'DbName';" &
         "Update TblConfig Set Valx = '" & EnCer(ad) & "' Where Title = 'SrvAddress';" &
           "Update TblConfig Set Valx = '" & EnCer(pw) & "' Where Title = 'SrvPassword';"
        CreateTBL_Off(q_)
        '   "Update TblConfig Set Valx = '" & EnCer(pw) & "' Where Title = 'SrvPassword';" 
        Dim api_ As String = GetID_to_String_off("Select  Title From TblConfig Where Title = 'ApiLink' LIMIT 1")
        Dim s_ As String = ""
        If api_ = "" Then
            s_ = "Insert Into TblConfig (Valx,Title) Values ('" & txtApiUrl.Text & "','ApiLink');"
        Else
            s_ = "Update TblConfig Set Valx = '" & txtApiUrl.Text & "' Where Title = 'ApiLink';"
        End If
        CreateTBL_Off(s_)
        ApiUrl = txtApiUrl.Text
        Dim std As Boolean = RegisterCheck()
        If std Then
            RegKey = ""
            Intr_Condi = False
            FrmLogin.Show()
            Me.Width = 1
            Me.Height = 1
            Me.Visible = False
            Me.ShowInTaskbar = False
            Me.Hide()
        Else
            Process.Start(Application.StartupPath & "\Register Offline POS_PRO.exe", ApiUrl)
            '  If System.IO.File.Exists(Application.StartupPath & "\DbBackground.exe") Then Process.Start(Application.StartupPath & "\DbBackground.exe", RegAcNo)
            End
        End If
    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'If Button4.Text = "Create Database" Then
        '    If cboDrive.Text <> "" Then
        '        Dim result As DialogResult = MessageBox.Show("Database အသစ်ဆောက်မည် (Yes), ထွက်မည် (No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
        '        Select Case result
        '            Case DialogResult.Yes
        'http://192.168.0.3:7070/api/Splesh/CheckPwd
        ApiUrl = txtApiUrl.Text
        Dim isOK As Boolean = Api_TrueFalse("http://" & ApiUrl & "/api/OffReg/GetOffDbName")
        If isOK = False Then
            DoDatabase()
        Else
            'Get Server IP and Pwd
            Dim Ip_ As String = ""
            Dim pwd_ As String = ""
            Dim responseDictnew As Dictionary(Of String, Object) = PostToApi("OffReg/GetExistingIpAndPwd")
            Dim gIp As String = ""
            Dim gPwd As String = ""
            If responseDictnew.ContainsKey("IpAdd") Then
                If responseDictnew("std") Then
                    gIp = responseDictnew("IpAdd")
                    gPwd = responseDictnew("Pwd")
                    OfflineNewRegister(gIp, gPwd)
                Else
                    MsgBox("Database get Ip and Pwd error!")
                End If
            End If
            'End
        End If
        '        End Select
        '    Else
        '        MsgBox("Fill data complete!")
        '    End If
        'Else
        'End If

    End Sub
    'Public Function GetSrvDbName(ByVal Srv As String, ByVal SrvConn As SqlConnection) As DataTable
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(Srv, SrvConn)
    '        da.Fill(ds, "E")
    '        Return ds.Tables("E")
    '    Catch ex As Exception
    '        Return Nothing
    '    End Try
    'End Function
    Private Function CkDbName(ByVal Dtl As DataTable, ByVal DbName As String) As Boolean
        For k As Integer = 0 To Dtl.Rows.Count - 1
            If Dtl.Rows(k).Item(0).ToString = DbName Then
                Return False
            End If
        Next
        Return True
    End Function
    'Private Function CreateNewDb(ByVal dbLoc As String, ByVal SrvAddd As String, ByVal DbName As String, ByVal dbPassword As String) As Boolean
    '    Dim myConn As SqlConnection = New SqlConnection("Server=" & SrvAddd & ",1433;uid=sa;pwd=" & dbPassword & ";database=master")
    '    Dim Str As String = "CREATE DATABASE " & DbName & " ON PRIMARY " &
    '    "(NAME = " & DbName & ",  FILENAME = '" & dbLoc & ".mdf',  SIZE = 4096KB, MAXSIZE = UNLIMITED,  FILEGROWTH = 1024KB)" &
    '    " LOG ON (NAME = " & DbName & "_Log,FILENAME = '" & dbLoc & "Log.ldf',SIZE = 768KB,MAXSIZE = UNLIMITED, FILEGROWTH = 10%)"
    '    Dim myCommand As SqlCommand = New SqlCommand(Str, myConn)
    '    Try
    '        myConn.Open()
    '        myCommand.ExecuteNonQuery()
    '        MessageBox.Show("Database is created successfully",
    '        DbName, MessageBoxButtons.OK,
    '        MessageBoxIcon.Information)
    '        Return True
    '    Catch ex As Exception
    '        MessageBox.Show(ex.ToString())
    '        Return False
    '    Finally
    '        If (myConn.State = ConnectionState.Open) Then
    '            myConn.Close()

    '        End If
    '    End Try
    'End Function
    Private Function CreateTable(ByVal Srv As String, ByVal db As String, ByVal SrvPwd As String) As Boolean

        Dim isOK As Boolean = Api_TrueFalse("http://" & ApiUrl & "/api/OffReg/CreateTable")
        Return isOK
        'Dim SrvConn As String = "DATA SOURCE=" & Srv & ",1433;Initial Catalog = " & db & ";User Id =sa; Password = " & SrvPwd & ";"
        'Dim SConn As New SqlConnection(SrvConn)
        'Dim SQL_Comd As String
        'SQL_Comd = Readfile("mPOS_Table.sql")
        'Dim cmd As SqlCommand
        'Try
        '    cmd = New SqlCommand(SQL_Comd, SConn)
        '    If SConn.State = ConnectionState.Closed Then SConn.Open()
        '    cmd.ExecuteNonQuery()
        '    If SConn.State = ConnectionState.Open Then SConn.Close()
        '    Return True
        'Catch ex As Exception
        '    Return False
        '    MsgBox("update Er. " & ex.Message)
        '    If SConn.State = ConnectionState.Open Then SConn.Close()
        'End Try
    End Function
    'Private Function CreateFunction(ByVal Srv As String, ByVal db As String, ByVal SrvPwd As String, ByVal sql_name As String) As Boolean
    '    Dim SrvConn As String = "DATA SOURCE=" & Srv & ",1433;Initial Catalog = " & db & ";User Id =sa; Password = " & SrvPwd & ";"
    '    Dim SConn As New SqlConnection(SrvConn)
    '    Dim SQL_Comd As String
    '    SQL_Comd = Readfile(sql_name & ".sql")
    '    Dim cmd As SqlCommand
    '    Try
    '        cmd = New SqlCommand(SQL_Comd, SConn)
    '        If SConn.State = ConnectionState.Closed Then SConn.Open()
    '        cmd.ExecuteNonQuery()
    '        If SConn.State = ConnectionState.Open Then SConn.Close()
    '        Return True
    '    Catch ex As Exception
    '        Return False
    '        MsgBox("update Er. " & ex.Message)
    '        If SConn.State = ConnectionState.Open Then SConn.Close()
    '    End Try
    'End Function
    'Private Function CreatedbString(ByVal Srv As String, ByVal db As String, ByVal SrvPwd As String, ByVal sql_name As String) As Boolean
    '    Dim SrvConn As String = "DATA SOURCE=" & Srv & ",1433;Initial Catalog = " & db & ";User Id =sa; Password = " & SrvPwd & ";"
    '    Dim SConn As New SqlConnection(SrvConn)

    '    Dim cmd As SqlCommand
    '    Try
    '        cmd = New SqlCommand(sql_name, SConn)
    '        If SConn.State = ConnectionState.Closed Then SConn.Open()
    '        cmd.ExecuteNonQuery()
    '        If SConn.State = ConnectionState.Open Then SConn.Close()
    '        Return True
    '    Catch ex As Exception
    '        Return False
    '        MsgBox("update Er. " & ex.Message)
    '        If SConn.State = ConnectionState.Open Then SConn.Close()
    '    End Try
    'End Function
    Private Sub DoDatabase()

        'If Not System.IO.Directory.Exists(cboDrive.Text & "ExcellentDatabase\") Then 'api ရေးရန်
        '    System.IO.Directory.CreateDirectory(cboDrive.Text & "ExcellentDatabase\")
        '    If Not System.IO.Directory.Exists(cboDrive.Text & "ExcellentDatabase\") Then
        '        MsgBox(cboDrive.Text & " တွင် ExcellentDatabase folder တည်ဆောက်ပါ။")
        '        Exit Sub
        '    End If
        'End If
        'Dim orderListnew As New List(Of Dictionary(Of String, String))()

        Dim isOK As Boolean = Api_TrueFalse("http://" & ApiUrl & "/api/OffReg/GetOffDbName")
        If isOK = False Then
            '//New
            'Dim orderListnew As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Drive") = cboDrive.Text
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostToApiNoDb("OffReg/CreateNewDb", jsonToSendnew) ' PostToApi("OffReg/CreateNewDb")
            Dim gIp As String = ""
            Dim gPwd As String = ""
            If responseDictnew.ContainsKey("std") Then
                If responseDictnew("std") Then
                    gIp = responseDictnew("ipAdd")
                    gPwd = responseDictnew("pwd")
                    'New Ins
                    Dim isTblCreate As Boolean = Api_TrueFalse("http://" & ApiUrl & "/api/OffReg/CreateTable")
                    If isTblCreate Then
                        MsgBox("Create database complete!")
                        OfflineNewRegister(gIp, gPwd)
                        'End If
                    Else
                        MsgBox("Db Error: Standard_ExcuteSale.sql")
                    End If
                    'End Ins
                Else
                    MsgBox(responseDictnew("error"))
                End If
            End If
            '//End
            Exit Sub
        Else
            MsgBox("Retry again!")
            Exit Sub
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Cursor = Cursors.WaitCursor
        If txtApiUrl.Text = "" Then
            MsgBox("Fill api address!")
            Exit Sub
        End If
        Dim apiResult As String = GetCheckPwd("http://" & txtApiUrl.Text & "/api/Splesh/CheckPwd")
        MsgBox(apiResult)
        '"http://150.95.89.109:7070/api/Splesh/CheckPwd"
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Shared Function GetCheckPwd(ByVal url As String) As String
        Dim result As String = ""
        Try
            Using client As New HttpClient()
                ' ✅ Server IP/Domain ကို သင့်အတိုင်း ပြောင်းပါ
                client.BaseAddress = New Uri(url)
                ' API GET request
                Dim response As HttpResponseMessage = client.GetAsync("CheckPwd").Result
                ' Response ပြန်လာတာ parse
                If response.IsSuccessStatusCode Then
                    result = response.Content.ReadAsStringAsync().Result
                Else
                    result = "Error: " & response.StatusCode.ToString()
                End If
            End Using
        Catch ex As Exception
            result = "Exception: " & ex.Message
        End Try
        Return result
    End Function
End Class